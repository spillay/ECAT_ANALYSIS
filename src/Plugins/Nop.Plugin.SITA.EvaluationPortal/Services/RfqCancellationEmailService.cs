using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Vendors;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Services;
using Nop.Plugin.SITA.EvaluationPortal.Services.Mail;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Services.Customers;
using Nop.Services.Logging;
using Nop.Services.Vendors;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class RFQCancellationEmailService : IRFQCancellationEmailService
    {
        #region Fields

        private readonly ICustomEmailService _customEmailService;
        private readonly ICustomerService _customerService;
        private readonly IVendorService _vendorService;
        private readonly IRepository<RFQNotification> _rfqNotificationRepository;
        private readonly IRepository<SitaRFQ> _sitaRfqRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public RFQCancellationEmailService(
            ICustomEmailService customEmailService,
            ICustomerService customerService,
            IVendorService vendorService,
            IRepository<RFQNotification> rfqNotificationRepository,
            IRepository<SitaRFQ> sitaRfqRepository,
            IWebHostEnvironment webHostEnvironment,
            ILogger logger)
        {
            _customEmailService = customEmailService;
            _customerService = customerService;
            _vendorService = vendorService;
            _rfqNotificationRepository = rfqNotificationRepository;
            _sitaRfqRepository = sitaRfqRepository;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        #endregion

        #region Methods

        public async Task SendCancellationNotificationToSuppliersAsync(int orderId, string cancellationReason, byte[] pdfAttachment = null, string fileName = null, Customer buyer = null)
        {
            try
            {
                await _logger.InformationAsync($"Starting cancellation notification process for Order ID: {orderId}");

                // Test email connection first
                var connectionTest = await _customEmailService.TestConnectionAsync();
                if (!connectionTest)
                {
                    await _logger.ErrorAsync("Custom email service is not configured properly. Skipping email notifications.");
                    return;
                }

                // STEP 1: Find the RFQ using OrderId (from view)
                var rfq = await _sitaRfqRepository.Table
                    .FirstOrDefaultAsync(r => r.OrderId == orderId);

                if (rfq == null)
                {
                    await _logger.ErrorAsync($"RFQ with OrderId {orderId} not found in SitaRFQ table");
                    return;
                }

                string rfqNumber = rfq.RfqNumber;
                string rfqTitle = rfq.Title;

                await _logger.InformationAsync($"Found RFQ: Id={rfq.Id}, OrderId={rfq.OrderId}, RfqNumber={rfqNumber}");

                // STEP 2: Find all notifications for this RFQ using RFQ ID (not OrderId)
                var supplierNotifications = await _rfqNotificationRepository.Table
                    .Where(n => n.RFQId == rfq.Id)  // Use rfq.Id, not orderId
                    .Select(n => n.SupplierId)
                    .Distinct()
                    .ToListAsync();

                await _logger.InformationAsync($"Found {supplierNotifications.Count} unique supplier IDs in RFQNotification for RFQ ID {rfq.Id}");

                if (!supplierNotifications.Any())
                {
                    await _logger.WarningAsync($"No supplier notifications found for RFQ ID {rfq.Id}. No emails will be sent.");
                    return;
                }

                // Debug: Log all supplier IDs found
                await _logger.InformationAsync($"Supplier IDs found: {string.Join(", ", supplierNotifications)}");

                // SIMPLIFIED APPROACH: Send to ALL suppliers found in RFQNotification
                var allSuppliers = new List<Customer>();
                var failedToLoadSuppliers = new List<int>();

                foreach (var supplierId in supplierNotifications)
                {
                    try
                    {
                        var supplier = await _customerService.GetCustomerByIdAsync(supplierId);
                        if (supplier != null && !string.IsNullOrEmpty(supplier.Email))
                        {
                            allSuppliers.Add(supplier);
                            await _logger.InformationAsync($"Found supplier: {supplier.Email} (ID: {supplier.Id})");
                        }
                        else
                        {
                            await _logger.WarningAsync($"Supplier ID {supplierId} not found or has no email address");
                            failedToLoadSuppliers.Add(supplierId);
                        }
                    }
                    catch (Exception ex)
                    {
                        await _logger.ErrorAsync($"Error loading supplier ID {supplierId}: {ex.Message}");
                        failedToLoadSuppliers.Add(supplierId);
                    }
                }

                await _logger.InformationAsync($"Ready to send cancellation emails to {allSuppliers.Count} suppliers for RFQ {rfqNumber}");

                // Send email to each supplier
                var successfulEmails = 0;
                var failedEmails = 0;

                foreach (var supplier in allSuppliers)
                {
                    try
                    {
                        // Get vendor info for the email template (but don't block sending if no vendor)
                        Vendor vendor = null;
                        try
                        {
                            if (supplier.VendorId > 0)
                            {
                                vendor = await _vendorService.GetVendorByIdAsync(supplier.VendorId);
                            }
                        }
                        catch (Exception ex)
                        {
                            await _logger.WarningAsync($"Could not load vendor for supplier {supplier.Email}: {ex.Message}");
                            // Continue anyway - we'll send the email without vendor details
                        }

                        var success = await SendCancellationEmailToSupplierAsync(supplier, vendor, rfqNumber, rfqTitle, cancellationReason, pdfAttachment, fileName, buyer);
                        if (success)
                        {
                            successfulEmails++;
                            await _logger.InformationAsync($"Email successfully sent to {supplier.Email}");
                        }
                        else
                        {
                            failedEmails++;
                            await _logger.ErrorAsync($"Failed to send email to {supplier.Email}");
                        }
                    }
                    catch (Exception ex)
                    {
                        failedEmails++;
                        await _logger.ErrorAsync($"Error sending email to {supplier.Email}: {ex.Message}");
                    }
                }

                await _logger.InformationAsync($"FINAL SUMMARY - RFQ {rfqNumber}: {successfulEmails} successful, {failedEmails} failed, {failedToLoadSuppliers.Count} couldn't load");

                // If all emails failed, log a critical error
                if (successfulEmails == 0 && allSuppliers.Count > 0)
                {
                    await _logger.ErrorAsync($"CRITICAL: All {allSuppliers.Count} emails failed to send for RFQ {rfqNumber}. Check email service configuration.");
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending cancellation notifications for Order ID {orderId}: {ex.Message}", ex);
                throw;
            }
        }

        public async Task SendCancellationConfirmationToCustomerAsync(int customerId, string rfqNumber, string cancellationReason)
        {
            try
            {
                await _logger.InformationAsync($"Starting cancellation confirmation for customer {customerId}, RFQ {rfqNumber}");

                // Test email connection first
                var connectionTest = await _customEmailService.TestConnectionAsync();
                if (!connectionTest)
                {
                    await _logger.ErrorAsync("Custom email service is not configured properly. Skipping confirmation email.");
                    return;
                }

                var customer = await _customerService.GetCustomerByIdAsync(customerId);
                if (customer == null || string.IsNullOrEmpty(customer.Email))
                {
                    await _logger.WarningAsync($"Customer {customerId} not found or has no email for cancellation confirmation");
                    return;
                }

                // Create professional email template
                var subject = $"RFQ Cancellation Confirmation: {rfqNumber}";
                var body = CreateCustomerConfirmationEmail(customer.FirstName, customer.LastName, rfqNumber, cancellationReason);

                var success = await _customEmailService.SendEmailAsync(
                    toEmail: customer.Email,
                    toName: $"{customer.FirstName} {customer.LastName}",
                    subject: subject,
                    body: body);

                if (success)
                {
                    await _logger.InformationAsync($"Cancellation confirmation successfully sent to customer {customer.Email} for RFQ {rfqNumber}");
                }
                else
                {
                    await _logger.ErrorAsync($"Failed to send cancellation confirmation to customer {customer.Email}");
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending cancellation confirmation to customer {customerId}: {ex.Message}", ex);
                throw;
            }
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Verifies that a customer is actually a valid vendor/supplier using multiple approaches
        /// </summary>
        private async Task<(bool IsValidSupplier, Vendor Vendor)> VerifySupplierIsVendorAsync(Customer customer)
        {
            try
            {
                // APPROACH 1: Check if customer has a valid VendorId and vendor exists
                if (customer.VendorId > 0)
                {
                    var vendor = await _vendorService.GetVendorByIdAsync(customer.VendorId);
                    if (vendor != null && vendor.Active && !vendor.Deleted)
                    {
                        await _logger.InformationAsync($"Supplier verified via VendorId: {customer.Email} (Customer ID: {customer.Id}, Vendor ID: {vendor.Id})");
                        return (true, vendor);
                    }
                    else
                    {
                        await _logger.WarningAsync($"Vendor not found or inactive for Customer {customer.Email} (Customer ID: {customer.Id}, Vendor ID: {customer.VendorId})");
                    }
                }

                // APPROACH 2: Check if customer has supplier/vendor role
                var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
                var hasSupplierRole = customerRoles.Any(cr =>
                    cr.SystemName?.Equals("Suppliers", StringComparison.OrdinalIgnoreCase) == true ||
                    cr.SystemName?.Equals("Vendors", StringComparison.OrdinalIgnoreCase) == true ||
                    cr.SystemName?.Equals("Supplier", StringComparison.OrdinalIgnoreCase) == true);

                if (hasSupplierRole)
                {
                    await _logger.InformationAsync($"Supplier verified via role: {customer.Email} (Customer ID: {customer.Id})");

                    // Try to find vendor by email if we don't have one yet
                    Vendor vendor = null;
                    if (!string.IsNullOrEmpty(customer.Email))
                    {
                        var allVendors = await _vendorService.GetAllVendorsAsync();
                        vendor = allVendors.FirstOrDefault(v =>
                            !string.IsNullOrEmpty(v.Email) &&
                            v.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase) &&
                            v.Active && !v.Deleted);
                    }

                    return (true, vendor);
                }

                // APPROACH 3: Try to find vendor by email
                if (!string.IsNullOrEmpty(customer.Email))
                {
                    var allVendors = await _vendorService.GetAllVendorsAsync();
                    var vendorByEmail = allVendors.FirstOrDefault(v =>
                        !string.IsNullOrEmpty(v.Email) &&
                        v.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase) &&
                        v.Active && !v.Deleted);

                    if (vendorByEmail != null)
                    {
                        await _logger.InformationAsync($"Supplier verified via email match: {customer.Email} (Customer ID: {customer.Id}, Vendor ID: {vendorByEmail.Id})");
                        return (true, vendorByEmail);
                    }
                }

                // APPROACH 4: Final fallback - if customer exists in RFQNotification as supplier, consider them valid
                // This is the most lenient approach for edge cases
                var existsInNotifications = await _rfqNotificationRepository.Table
                    .AnyAsync(n => n.SupplierId == customer.Id && n.RFQId > 0);

                if (existsInNotifications)
                {
                    await _logger.WarningAsync($"Using fallback verification for {customer.Email} (Customer ID: {customer.Id}) - exists in RFQNotification but no vendor link found");
                    return (true, null);
                }

                await _logger.WarningAsync($"Customer {customer.Email} (ID: {customer.Id}) failed all supplier verification methods");
                return (false, null);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error verifying supplier {customer.Email} (ID: {customer.Id}): {ex.Message}", ex);
                return (false, null);
            }
        }

        private async Task<bool> SendCancellationEmailToSupplierAsync(Customer supplier, Vendor vendor, string rfqNumber, string rfqTitle, string cancellationReason, byte[] pdfAttachment, string fileName, Customer buyer)
        {
            try
            {
                await _logger.InformationAsync($"Attempting to send email to: {supplier.Email}");

                // Create professional email template
                var subject = $"CANCELLATION NOTICE: RFQ {rfqNumber}";
                var body = CreateSupplierCancellationEmail(
                    vendor?.Name ?? $"{supplier.FirstName} {supplier.LastName}",
                    rfqNumber,
                    rfqTitle,
                    cancellationReason,
                    buyer
                );

                // Determine reply-to information
                string replyToEmail = buyer?.Email;
                string replyToName = buyer != null ? $"{buyer.FirstName} {buyer.LastName}" : null;

                await _logger.InformationAsync($"Sending cancellation email to supplier: {supplier.Email} for RFQ {rfqNumber} with reply-to: {replyToEmail}");

                // Send email with attachment and reply-to using CustomEmailService
                var success = await _customEmailService.SendEmailAsync(
                    toEmail: supplier.Email,
                    toName: vendor?.Name ?? $"{supplier.FirstName} {supplier.LastName}",
                    subject: subject,
                    body: body,
                    attachment: pdfAttachment,
                    attachmentFileName: fileName,
                    replyToEmail: replyToEmail,
                    replyToName: replyToName);

                if (success)
                {
                    await _logger.InformationAsync($"Cancellation notification successfully sent to supplier {supplier.Email} for RFQ {rfqNumber} with reply-to {replyToEmail}");
                    return true;
                }
                else
                {
                    await _logger.ErrorAsync($"Failed to send cancellation notification to supplier {supplier.Email}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending cancellation email to supplier {supplier.Email}: {ex.Message}", ex);
                return false;
            }
        }

        private string CreateSupplierCancellationEmail(string supplierName, string rfqNumber, string rfqTitle, string cancellationReason, Customer buyer)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #0055a4, #007cba); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .alert-box {{ background: #fff3cd; border: 1px solid #ffeaa7; border-radius: 5px; padding: 15px; margin: 20px 0; }}
        .details-box {{ background: white; border: 1px solid #ddd; border-radius: 5px; padding: 20px; margin: 20px 0; }}
        .footer {{ background: #f8f9fa; padding: 20px; text-align: center; border-radius: 5px; margin-top: 20px; font-size: 12px; color: #666; }}
        .contact-info {{ background: #e9ecef; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .button {{ background: #dc3545; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; display: inline-block; margin: 10px 0; }}
        .label {{ font-weight: bold; color: #0055a4; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>RFQ Cancellation Notice</h1>
            <p>SITA Procurement Portal</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{supplierName}</strong>,</p>
            
            <div class='alert-box'>
                <h3>Important Notification</h3>
                <p>This is to formally notify you that a Request for Quotation you were invited to has been cancelled.</p>
            </div>

            <div class='details-box'>
                <h3>RFQ Details</h3>
                <table style='width: 100%; border-collapse: collapse;'>
                    <tr>
                        <td style='padding: 8px 0;'><span class='label'>RFQ Number:</span></td>
                        <td style='padding: 8px 0;'><strong>{rfqNumber}</strong></td>
                    </tr>
                    <tr>
                        <td style='padding: 8px 0;'><span class='label'>RFQ Title:</span></td>
                        <td style='padding: 8px 0;'>{rfqTitle}</td>
                    </tr>
                    <tr>
                        <td style='padding: 8px 0;'><span class='label'>Cancellation Date:</span></td>
                        <td style='padding: 8px 0;'>{DateTime.UtcNow:dd MMMM yyyy 'at' HH:mm} UTC</td>
                    </tr>
                </table>
            </div>

            <div class='details-box'>
                <h3>Cancellation Reason</h3>
                <p style='background: #f8f9fa; padding: 15px; border-radius: 5px; border-left: 4px solid #dc3545;'>
                    {cancellationReason}
                </p>
            </div>

            <div style='background: #d4edda; padding: 15px; border-radius: 5px; border-left: 4px solid #28a745; margin: 20px 0;'>
                <h4>Important Notes:</h4>
                <ul>
                    <li>This RFQ is no longer available for bidding</li>
                    <li>Any submissions made will not be considered</li>
                    <li>A formal cancellation document is attached for your records</li>
                </ul>
            </div>

            <div class='contact-info'>
                <h4>Need More Information?</h4>
                <p>For inquiries regarding this cancellation, please reply directly to this email.</p>
                {(buyer != null ?
                    $@"<p><strong>Primary Contact:</strong> {buyer.FirstName} {buyer.LastName} ({buyer.Email})</p>" :
                    "")}
                <p><strong>Procurement Support:</strong> procurement@sita.co.za | +27 11 517 6000</p>
            </div>

            <p>Thank you for your understanding and continued partnership with SITA.</p>
            
            <p>Best regards,<br>
            <strong>Procurement Team</strong><br>
            SITA Procurement Portal</p>
        </div>

        <div class='footer'>
            <p>© {DateTime.UtcNow.Year} SITA Procurement Portal. All rights reserved.</p>
            <p>This is an automated notification. Please do not reply to this email address.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string CreateCustomerConfirmationEmail(string firstName, string lastName, string rfqNumber, string cancellationReason)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #28a745, #20c997); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .success-box {{ background: #d4edda; border: 1px solid #c3e6cb; border-radius: 5px; padding: 15px; margin: 20px 0; }}
        .details-box {{ background: white; border: 1px solid #ddd; border-radius: 5px; padding: 20px; margin: 20px 0; }}
        .footer {{ background: #f8f9fa; padding: 20px; text-align: center; border-radius: 5px; margin-top: 20px; font-size: 12px; color: #666; }}
        .contact-info {{ background: #e9ecef; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .label {{ font-weight: bold; color: #28a745; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>RFQ Cancellation Confirmed</h1>
            <p>SITA Procurement Portal</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{firstName} {lastName}</strong>,</p>
            
            <div class='success-box'>
                <h3>Cancellation Successful</h3>
                <p>Your Request for Quotation has been successfully cancelled and all relevant parties have been notified.</p>
            </div>

            <div class='details-box'>
                <h3>Cancellation Summary</h3>
                <table style='width: 100%; border-collapse: collapse;'>
                    <tr>
                        <td style='padding: 8px 0;'><span class='label'>RFQ Number:</span></td>
                        <td style='padding: 8px 0;'><strong>{rfqNumber}</strong></td>
                    </tr>
                    <tr>
                        <td style='padding: 8px 0;'><span class='label'>Cancellation Date:</span></td>
                        <td style='padding: 8px 0;'>{DateTime.UtcNow:dd MMMM yyyy 'at' HH:mm} UTC</td>
                    </tr>
                    <tr>
                        <td style='padding: 8px 0;'><span class='label'>Status:</span></td>
                        <td style='padding: 8px 0;'><span style='color: #dc3545; font-weight: bold;'>CANCELLED</span></td>
                    </tr>
                </table>
            </div>

            <div class='details-box'>
                <h3>Cancellation Reason Recorded</h3>
                <p style='background: #f8f9fa; padding: 15px; border-radius: 5px; border-left: 4px solid #28a745;'>
                    {cancellationReason}
                </p>
            </div>

            <div style='background: #fff3cd; padding: 15px; border-radius: 5px; border-left: 4px solid #ffc107; margin: 20px 0;'>
                <h4>What Happens Next?</h4>
                <ul>
                    <li>The RFQ has been removed from the supplier portal</li>
                    <li>All linked suppliers have been notified of the cancellation</li>
                    <li>No further action is required from your side</li>
                </ul>
            </div>

            <div class='contact-info'>
                <h4>Need Assistance?</h4>
                <p>If you did not initiate this cancellation or believe this was done in error, please contact our procurement department immediately.</p>
                <p><strong>Procurement Support:</strong> procurement@sita.co.za | +27 11 517 6000</p>
            </div>

            <p>Thank you for using the SITA Procurement Portal.</p>
            
            <p>Best regards,<br>
            <strong>Procurement Team</strong><br>
            SITA Procurement Portal</p>
        </div>

        <div class='footer'>
            <p>© {DateTime.UtcNow.Year} SITA Procurement Portal. All rights reserved.</p>
            <p>This is an automated confirmation. Please do not reply to this email address.</p>
        </div>
    </div>
</body>
</html>";
        }

        #endregion
    }
}