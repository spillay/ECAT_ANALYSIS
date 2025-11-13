using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Data;
using Nop.Plugin.SITA.BuyerManager.Domain;
using Nop.Plugin.SITA.BuyerManager.Models;
using Nop.Services.Customers;
using System.Linq;
using System.Threading.Tasks;
using static Nop.Services.Security.StandardPermission;

namespace Nop.Plugin.SITA.BuyerManager.Components
{
	[ViewComponent(Name = "BuyerManagerRegistration")]
	public class BuyerManagerRegistrationViewComponent : ViewComponent
	{
		private readonly ICustomerService _customerService;
		private readonly IRepository<SitaDepartment> _sitaDepartmentRepository;

		public BuyerManagerRegistrationViewComponent(
			ICustomerService customerService,
			IRepository<SitaDepartment> sitaDepartmentRepository)
		{
			_customerService = customerService;
			_sitaDepartmentRepository = sitaDepartmentRepository;
		}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			var model = new BuyerManagerModel();

			// Example: Fetch all users with Manager role
			var managers = await _customerService.GetAllCustomersAsync();
			model.AvailableManagers = managers
				.Where(c => !string.IsNullOrEmpty(c.FirstName)
							&& !string.IsNullOrEmpty(c.LastName))
				.OrderBy(c => c.LastName)
				.ThenBy(c => c.FirstName)
				.Select(c => new SelectListItem
				{
					Text = $"{c.FirstName} {c.LastName}",
					Value = c.Id.ToString()
				})
				.ToList();

			model.AvailableCompanies = _sitaDepartmentRepository.Table
				.Select(d => new SelectListItem
				{
					Text = d.Name, 
					Value = d.Id.ToString()
				}).ToList();
				

			// Example departments (you’ll eventually load these from DB)
			model.AvailableDepartments = new List<SelectListItem>
			{
				new SelectListItem("Strategic Procurement & Commercial", "1"),
				new SelectListItem("Strategic Procurement / Commercial Management", "2"),
				new SelectListItem("Group Commercial Directorate", "3"),
				new SelectListItem("Goods & Services Procurement", "4"),
				new SelectListItem("Major Projects Delivery (Rail Projects)", "5"),
				new SelectListItem("Infrastructure & Transport Commercial", "6"),
				new SelectListItem("Commercial & Contract Management", "7"),
				new SelectListItem("Infrastructure Delivery", "8"),
				new SelectListItem("Transport Infrastructure & Services Procurement Council", "9"),
				new SelectListItem("Procurement & Commercial Services", "10")
			};

			return View("~/Plugins/SITA.BuyerManager/Views/RegisterExtention.cshtml", model);

		}
	}
}
