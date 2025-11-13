using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using System.Text.RegularExpressions;

namespace Nop.Plugin.SITA.ManagerPortal.Services
{
    /// <summary>
    /// Service for managing manager-buyer relationships using existing Customer table
    /// </summary>
    public partial class ManagerBuyerService : IManagerBuyerService
    {
        #region Fields

        private readonly ICustomerService _customerService;

        #endregion

        #region Ctor

        public ManagerBuyerService(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Assign a manager to a buyer using Customer.AdminComment field
        /// </summary>
        /// <param name="buyerId">Buyer customer ID</param>
        /// <param name="managerId">Manager customer ID</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task AssignManagerToBuyerAsync(int buyerId, int managerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            var manager = await _customerService.GetCustomerByIdAsync(managerId);

            if (buyer == null)
                throw new ArgumentException("Buyer not found", nameof(buyerId));

            if (manager == null)
                throw new ArgumentException("Manager not found", nameof(managerId));

            // Verify manager has manager role
            if (!await IsManagerAsync(managerId))
                throw new ArgumentException("Customer is not a manager", nameof(managerId));

            // Remove existing manager assignment from AdminComment
            var adminComment = buyer.AdminComment ?? string.Empty;
            var regex = new Regex(@"AssignedManagerId:\d+;?\s*");
            adminComment = regex.Replace(adminComment, "").Trim();

            // Add new manager assignment
            if (!string.IsNullOrEmpty(adminComment))
                adminComment += "; ";
            adminComment += $"AssignedManagerId:{managerId}";

            buyer.AdminComment = adminComment;
            await _customerService.UpdateCustomerAsync(buyer);
        }

        /// <summary>
        /// Remove manager assignment from a buyer
        /// </summary>
        /// <param name="buyerId">Buyer customer ID</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task RemoveManagerFromBuyerAsync(int buyerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                return;

            // Remove manager assignment from AdminComment
            var adminComment = buyer.AdminComment ?? string.Empty;
            var regex = new Regex(@"AssignedManagerId:\d+;?\s*");
            adminComment = regex.Replace(adminComment, "").Trim();

            // Clean up any trailing semicolons or spaces
            adminComment = adminComment.TrimEnd(';', ' ');

            buyer.AdminComment = adminComment;
            await _customerService.UpdateCustomerAsync(buyer);
        }

        /// <summary>
        /// Get the assigned manager for a buyer
        /// </summary>
        /// <param name="buyerId">Buyer customer ID</param>
        /// <returns>Manager customer or null if not assigned</returns>
        public virtual async Task<Customer> GetAssignedManagerAsync(int buyerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                return null;

            var managerId = GetManagerIdFromAdminComment(buyer.AdminComment);
            if (managerId.HasValue)
                return await _customerService.GetCustomerByIdAsync(managerId.Value);

            return null;
        }

        /// <summary>
        /// Get all buyers assigned to a manager
        /// </summary>
        /// <param name="managerId">Manager customer ID</param>
        /// <returns>List of buyer customers</returns>
        public virtual async Task<IList<Customer>> GetBuyersForManagerAsync(int managerId)
        {
            var allCustomers = await _customerService.GetAllCustomersAsync();
            var buyers = new List<Customer>();

            foreach (var customer in allCustomers)
            {
                var assignedManagerId = GetManagerIdFromAdminComment(customer.AdminComment);
                if (assignedManagerId == managerId)
                {
                    buyers.Add(customer);
                }
            }

            return buyers;
        }

        /// <summary>
        /// Get managers in the same department as a customer
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <returns>List of managers in same department</returns>
        public virtual async Task<IList<Customer>> GetManagersInSameDepartmentAsync(int customerId)
        {
            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            if (customer == null || string.IsNullOrEmpty(customer.Company))
                return new List<Customer>();

            // Get all customers with manager role in same department
            var allCustomers = await _customerService.GetAllCustomersAsync();
            var managers = new List<Customer>();

            foreach (var potentialManager in allCustomers)
            {
                if (await IsManagerAsync(potentialManager.Id) && 
                    string.Equals(potentialManager.Company, customer.Company, StringComparison.OrdinalIgnoreCase))
                {
                    managers.Add(potentialManager);
                }
            }

            return managers;
        }

        /// <summary>
        /// Check if a customer is a manager
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <returns>True if customer is a manager</returns>
        public virtual async Task<bool> IsManagerAsync(int customerId)
        {
            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            if (customer == null)
                return false;

            return await _customerService.IsInCustomerRoleAsync(customer, "Managers");
        }

        /// <summary>
        /// Check if a buyer has an assigned manager
        /// </summary>
        /// <param name="buyerId">Buyer customer ID</param>
        /// <returns>True if buyer has assigned manager</returns>
        public virtual async Task<bool> HasAssignedManagerAsync(int buyerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                return false;

            return GetManagerIdFromAdminComment(buyer.AdminComment).HasValue;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Extract manager ID from AdminComment field
        /// </summary>
        /// <param name="adminComment">Admin comment string</param>
        /// <returns>Manager ID or null if not found</returns>
        private int? GetManagerIdFromAdminComment(string adminComment)
        {
            if (string.IsNullOrEmpty(adminComment))
                return null;

            var match = Regex.Match(adminComment, @"AssignedManagerId:(\d+)");
            if (match.Success && int.TryParse(match.Groups[1].Value, out var managerId))
                return managerId;

            return null;
        }

        #endregion
    }

    /// <summary>
    /// Interface for manager-buyer service
    /// </summary>
    public partial interface IManagerBuyerService
    {
        /// <summary>
        /// Assign a manager to a buyer
        /// </summary>
        Task AssignManagerToBuyerAsync(int buyerId, int managerId);

        /// <summary>
        /// Remove manager assignment from a buyer
        /// </summary>
        Task RemoveManagerFromBuyerAsync(int buyerId);

        /// <summary>
        /// Get the assigned manager for a buyer
        /// </summary>
        Task<Customer> GetAssignedManagerAsync(int buyerId);

        /// <summary>
        /// Get all buyers assigned to a manager
        /// </summary>
        Task<IList<Customer>> GetBuyersForManagerAsync(int managerId);

        /// <summary>
        /// Get managers in the same department as a customer
        /// </summary>
        Task<IList<Customer>> GetManagersInSameDepartmentAsync(int customerId);

        /// <summary>
        /// Check if a customer is a manager
        /// </summary>
        Task<bool> IsManagerAsync(int customerId);

        /// <summary>
        /// Check if a buyer has an assigned manager
        /// </summary>
        Task<bool> HasAssignedManagerAsync(int buyerId);
    }
}