using GlobalAid.Shared.ViewModels;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Pages
{
    public partial class Sincronizacion : ComponentBase
    {
        // ── INYECTAMOS EL VIEWMODEL ──
        public SyncVModel viewmodel = new SyncVModel();

        // ── ESTADOS DEL TOAST ──
        protected bool showToast = false;
        protected string toastMessage = string.Empty;
        protected bool toastSuccess = false;

        // ¡AQUÍ ESTÁ LA MAGIA! Cambiamos OnInitialized por OnInitializedAsync
        protected override async Task OnInitializedAsync()
        {
            // Para que la vista se actualice cuando cambien las variables del VM (ej. StatusText o Procesando)
            viewmodel.PropertyChanged += (s, e) => InvokeAsync(StateHasChanged);

            // Cargar estadísticas al iniciar la página
            await viewmodel.CargarEstadisticasAsync();

            // ── DELEGADO PARA MOSTRAR MENSAJES ──
            viewmodel.ShowMessage = (msg, success) =>
            {
                InvokeAsync(() =>
                {
                    toastMessage = msg;
                    toastSuccess = success;
                    showToast = true;
                    StateHasChanged();
                });
            };
        }

        // ── CERRAR TOAST ──
        protected void HideToast()
        {
            showToast = false;
            StateHasChanged();
        }
    }
}