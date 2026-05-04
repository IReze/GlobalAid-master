using Microsoft.AspNetCore.Components;
using GlobalAid.Shared.Helpers;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Interfaces
{
    public interface INavigationService
    {
        // Con esto le pasaremos el componente "vivo"
        void Inicializar(NavigationManager navManager);

        Task NavigateTo(PagesKeys pageKey);
        Task GoBack();
    }
}