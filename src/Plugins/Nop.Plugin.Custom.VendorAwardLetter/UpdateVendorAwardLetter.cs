using Autofac;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.UpdateVendorAwardLetter.Services;
using Nop.Services.Plugins;
using Nop.Web.Framework.Menu;

namespace Nop.Plugin.Custom.UpdateVendorAwardLetter
{
    public class UpdateVendorAwardLetterPlugin : BasePlugin, IAdminMenuPlugin
    {
        public Task ManageSiteMapAsync(AdminMenuItem rootNode)
        {
            if (rootNode.ChildNodes == null)
            {
                rootNode.ChildNodes = new List<AdminMenuItem>();
            }
            var customersNode = rootNode.ChildNodes.FirstOrDefault(x => x.SystemName == "Customers");

            if (customersNode == null)
            {
                customersNode = new AdminMenuItem()
                {
                    SystemName = "Customers",
                    Title = "Customers",
                    Url = "/Admin/Customer/List",
                    Visible = true
                };
                rootNode.ChildNodes.Add(customersNode);
            }

            customersNode.ChildNodes.Add(new AdminMenuItem()
            {
                SystemName = "VendorAwardLetters",
                Title = "Vendor Awards",
                Url = "/Admin/UpdateVendorAwardLetter/List",
                IconClass = "fas fa-award", 
                Visible = true
            });

            return Task.CompletedTask;
        }
        public override string GetConfigurationPageUrl()
        {
            return "/Admin/UpdateVendorAwardLetter/List"; // Ensure this path is correct
        }

        public override async Task InstallAsync()
        {
            
            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            // Cleanup logic (e.g., remove database entries)
            await base.UninstallAsync();
        }

        public void Configure(ContainerBuilder builder, ITypeFinder typeFinder)
        {
            // Ensure that UpdateVendorAwardLetterService implements the appropriate interface
            builder.RegisterType<UpdateVendorAwardLetterService>()
                   .As<IUpdateVendorAwardLetterService>()  
                   .InstancePerLifetimeScope();
        }

		/*public Task ManageSiteMapAsync(AdminMenuItem rootNode)
		{
			throw new NotImplementedException();
		}*/
	}
}
