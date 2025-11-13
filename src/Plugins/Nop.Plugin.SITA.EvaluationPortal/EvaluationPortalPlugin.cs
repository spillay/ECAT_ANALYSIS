using Nop.Core;
using Nop.Core.Domain.Messages;
using Nop.Data;
using Nop.Services.Plugins;
using Nop.Services.Localization;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal;

public class EvaluationPortalPlugin : BasePlugin
{
    #region Fields

    private readonly INopDataProvider _dataProvider;
    private readonly ILocalizationService _localizationService;
    private readonly IRepository<MessageTemplate> _messageTemplateRepository;

    #endregion

    #region Ctor

    public EvaluationPortalPlugin(
        INopDataProvider dataProvider,
        ILocalizationService localizationService,
        IRepository<MessageTemplate> messageTemplateRepository)
    {
        _dataProvider = dataProvider;
        _localizationService = localizationService;
        _messageTemplateRepository = messageTemplateRepository;
    }

    #endregion

    #region Methods

    public override async Task InstallAsync()
    {
        // Install message templates
        await InstallMessageTemplatesAsync();

        // Install localization resources
        await InstallLocalizationResourcesAsync();

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        // Delete message templates
        await UninstallMessageTemplatesAsync();

        // Delete localization resources
        await DeleteLocalizationResourcesAsync();

        await base.UninstallAsync();
    }

    public override string GetConfigurationPageUrl()
    {
        return null; // No configuration page for this plugin
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Install message templates
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task InstallMessageTemplatesAsync()
    {
        var messageTemplates = new List<MessageTemplate>
        {
            new MessageTemplate
            {
                Name = "EvaluationMessage.Notification",
                Subject = "New Message from Evaluator - %EvaluationMessage.ReferenceNumber%",
                Body = @"<p>Dear %Supplier.FullName%,</p>
                        <p>You have received a new message from an evaluator regarding your bid submission.</p>
                        <p><strong>Reference:</strong> %EvaluationMessage.ReferenceNumber%</p>
                        <p><strong>Subject:</strong> %EvaluationMessage.Subject%</p>
                        <p><strong>Message:</strong></p>
                        <div>%EvaluationMessage.Body%</div>
                        <p>Please log in to the supplier portal to respond.</p>",
                IsActive = true,
                EmailAccountId = 1
            },
            new MessageTemplate
            {
                Name = "EvaluationReply.Notification",
                Subject = "Reply Received - %EvaluationReply.ReferenceNumber%",
                Body = @"<p>Dear Evaluator,</p>
                        <p>You have received a reply from %Supplier.FullName% regarding bid evaluation.</p>
                        <p><strong>Reference:</strong> %EvaluationReply.ReferenceNumber%</p>
                        <p><strong>Subject:</strong> %EvaluationReply.Subject%</p>
                        <p><strong>Reply:</strong></p>
                        <div>%EvaluationReply.Body%</div>
                        <p>Please log in to the evaluation portal to view the full conversation.</p>",
                IsActive = true,
                EmailAccountId = 1
            }
        };

        await _messageTemplateRepository.InsertAsync(messageTemplates);
    }

    /// <summary>
    /// Install localization resources
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task InstallLocalizationResourcesAsync()
    {
        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.SITA.EvaluationPortal.Fields.MessageSubject"] = "Subject",
            ["Plugins.SITA.EvaluationPortal.Fields.MessageBody"] = "Message",
            ["Plugins.SITA.EvaluationPortal.Fields.MessageType"] = "Message Type",
            ["Plugins.SITA.EvaluationPortal.Fields.IsUrgent"] = "Mark as urgent",
            ["Plugins.SITA.EvaluationPortal.Fields.ResponseDeadline"] = "Response Deadline",

            ["Plugins.SITA.EvaluationPortal.MessageType.Clarification"] = "Clarification Request",
            ["Plugins.SITA.EvaluationPortal.MessageType.TechnicalQuery"] = "Technical Query",
            ["Plugins.SITA.EvaluationPortal.MessageType.ComplianceQuery"] = "Compliance Query",
            ["Plugins.SITA.EvaluationPortal.MessageType.GeneralInquiry"] = "General Inquiry",
            ["Plugins.SITA.EvaluationPortal.MessageType.AdminNotice"] = "Administrative Notice",
            ["Plugins.SITA.EvaluationPortal.MessageType.DocumentClarification"] = "Document Clarification",
            ["Plugins.SITA.EvaluationPortal.MessageType.PricingClarification"] = "Pricing Clarification",

            ["Plugins.SITA.EvaluationPortal.Messages.MessageSent"] = "Message sent successfully",
            ["Plugins.SITA.EvaluationPortal.Messages.MessageSendError"] = "Failed to send message",
            ["Plugins.SITA.EvaluationPortal.Messages.AccessDenied"] = "You are not authorized to perform this action",
            ["Plugins.SITA.EvaluationPortal.Messages.InvalidData"] = "Please correct the errors below",

            ["Admin.EvaluationPortal.Menu.EvaluationPortal"] = "Evaluation Portal",
            ["Admin.EvaluationPortal.Menu.Messages"] = "Messages"
        });
    }

    /// <summary>
    /// Delete message templates
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task UninstallMessageTemplatesAsync()
    {
        var messageTemplateNames = new[]
        {
            "EvaluationMessage.Notification",
            "EvaluationReply.Notification"
        };

        var messageTemplates = await _messageTemplateRepository.GetAllAsync(query =>
        {
            return query.Where(mt => messageTemplateNames.Contains(mt.Name));
        });

        await _messageTemplateRepository.DeleteAsync(messageTemplates);
    }

    /// <summary>
    /// Delete localization resources
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task DeleteLocalizationResourcesAsync()
    {
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.SITA.EvaluationPortal");
        await _localizationService.DeleteLocaleResourcesAsync("Admin.EvaluationPortal");
    }

    #endregion
}
