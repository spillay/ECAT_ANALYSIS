using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    /// <summary>
    /// Represents the manager selection model
    /// </summary>
    public partial record ManagerSelectionModel : BaseNopModel
    {
        public ManagerSelectionModel()
        {
            AvailableManagers = new List<ManagerOption>();
        }

        /// <summary>
        /// Gets or sets whether this is for registration or profile update
        /// </summary>
        public bool IsRegistration { get; set; }

        /// <summary>
        /// Gets or sets the selected manager identifier
        /// </summary>
        public int? SelectedManagerId { get; set; }

        /// <summary>
        /// Gets or sets the list of available managers
        /// </summary>
        public IList<ManagerOption> AvailableManagers { get; set; }

        /// <summary>
        /// Gets or sets whether manager selection is required
        /// </summary>
        public bool IsRequired { get; set; } = false;

        /// <summary>
        /// Gets or sets the message to display when no manager is selected
        /// </summary>
        public string NoManagerMessage { get; set; } = "You can continue registration without selecting a manager. However, you will need to link to a manager before submitting RFQs for approval.";
    }

    /// <summary>
    /// Represents a manager option
    /// </summary>
    public partial record ManagerOption : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the manager identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the manager name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the manager email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the manager department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets whether this manager is currently selected
        /// </summary>
        public bool IsSelected { get; set; }
    }
}