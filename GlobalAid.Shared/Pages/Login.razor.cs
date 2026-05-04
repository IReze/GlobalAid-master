using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using GlobalAid.Shared.ViewModels;
using GlobalAid.Shared.Locator;


namespace GlobalAid.Shared.Pages
{
    public partial class Login : ComponentBase
    {
        public LoginVModel vw = new LoginVModel();


        protected override void OnInitialized()
        {
            // Suscribirse a los cambios del ViewModel para que la UI se actualice
            vw.PropertyChanged += (sender, e) => StateHasChanged();

        }
    }
}