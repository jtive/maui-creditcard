using MauiAppPersonalInfo.Pages;

namespace MauiAppPersonalInfo
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Register routes for person detail pages
            Routing.RegisterRoute("person", typeof(ViewPersonPage));
            Routing.RegisterRoute("editperson", typeof(EditPersonPage));
            // Address routes
            Routing.RegisterRoute("addaddress", typeof(Pages.AddAddressPage));
            Routing.RegisterRoute("address", typeof(Pages.ViewAddressPage));
            Routing.RegisterRoute("editaddress", typeof(Pages.EditAddressPage));
        }
    }
}
