using GlobalAid.Shared.MVVM;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Locator;
using System.Threading.Tasks;

namespace GlobalAid.Shared.ViewModels
{
    public class NavViewModel : ViewModelBase
    {
        public NavViewModel()
        {
            NavigateLoginCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.Login));
            NavigateDashboardCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.Dashboard));
            NavigateRegistroUsuariosCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.RegistroUsuarios));
            NavigateFormularioDesastresCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.ListaDesastres));
            NavigateToHomeCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.Home));
            NavigateConfigCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.Configuracion));
            LogOutCommand = new RelayCommand(async () => await LogOutAsync());
            NavigateVictimasCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.Victimas));
            NavigateSyncCommand = new RelayCommand(async () => await NavigateAsync(PagesKeys.Sincronizacion));

        }

        public RelayCommand NavigateLoginCommand { get; }
        public RelayCommand NavigateDashboardCommand { get; }
        public RelayCommand NavigateRegistroUsuariosCommand { get; }
        public RelayCommand NavigateFormularioDesastresCommand { get; }
        public RelayCommand LogOutCommand { get; }
        public RelayCommand NavigateToHomeCommand { get; }
        public RelayCommand NavigateConfigCommand { get; }
        public RelayCommand NavigateVictimasCommand { get; }
        public RelayCommand NavigateSyncCommand { get; }



        private async Task NavigateAsync(PagesKeys page)
        {
            // Ahora 'NavigationService' ya existe en el Locator
            await Locator.Locator.NavigationService.NavigateTo(page);
        }

        private async Task LogOutAsync()
        {
            SharedValues.Usuario = string.Empty;
            await NavigateAsync(PagesKeys.Login);
        }
    }
}