using Microsoft.AspNetCore.Components;
using GlobalAid.Shared.Interfaces;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Helpers // O el namespace que estés usando
{
    public class NavigationService : INavigationService
    {
        private NavigationManager _navigationManager;

        // Constructor vacío, NO pidas nada aquí
        public NavigationService()
        {
        }

        public void Inicializar(NavigationManager navManager)
        {
            // Guardamos el manager real cuando la UI ya cargó
            _navigationManager = navManager;
        }

        public Task NavigateTo(PagesKeys pageKey)
        {
            var ruta = Routes.ObtenerRuta(pageKey); // Tu clase Routes

            if (_navigationManager != null)
            {
                _navigationManager.NavigateTo(ruta);
            }
            return Task.CompletedTask;
        }

        public Task GoBack() => Task.CompletedTask;
    }
}