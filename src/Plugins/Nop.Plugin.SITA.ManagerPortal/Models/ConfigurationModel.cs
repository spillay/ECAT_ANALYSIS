namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    /// <summary>
    /// Manager Portal configuration model
    /// </summary>
    public class ConfigurationModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether manager approval is enabled for RFQs
        /// </summary>
        public bool EnableManagerApproval { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a manager is required for RFQ submission
        /// </summary>
        public bool RequireManagerForRFQ { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to auto-assign manager if only one in department
        /// </summary>
        public bool AutoAssignSingleManager { get; set; }

        /// <summary>
        /// Gets or sets the default approval timeout in days
        /// </summary>
        public int DefaultApprovalTimeoutDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to send approval notifications
        /// </summary>
        public bool SendApprovalNotifications { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to send reminder notifications
        /// </summary>
        public bool SendReminderNotifications { get; set; }
    }
}