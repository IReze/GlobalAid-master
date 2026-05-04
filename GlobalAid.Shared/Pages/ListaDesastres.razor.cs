using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.ViewModels;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Pages
{
    public partial class ListaDesastres : ComponentBase
    {
        public MainVM viewmodel = new MainVM();
        public NavViewModel Nav = new NavViewModel();

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        protected void IrAVictimas(Guid idDesastre)
        {
            // Navegamos directamente construyendo la URL con el ID
            NavigationManager.NavigateTo($"/Victimas/{idDesastre}");
        }

        // ── Estados de modales ───────────────────────────────────────
        protected bool mostrarAgregar = false;
        protected bool mostrarEditar = false;
        protected bool mostrarEliminar = false;
        protected bool verDetalle = false;

        // ── Toast ────────────────────────────────────────────────────
        protected bool showToast = false;
        protected string toastMessage = string.Empty;
        protected bool toastSuccess = false;

        // Objeto seleccionado para Ver Detalle y Eliminar
        protected DesastresResponse? desastreSeleccionado;

        protected override async Task OnInitializedAsync()
        {
            viewmodel.PropertyChanged += (s, e) => InvokeAsync(StateHasChanged);

            await viewmodel.ConsultarGravedad();
            await viewmodel.ConsultarTiposDesastres();
            await viewmodel.ConsultarPaises();
            await viewmodel.ConsultarEstados();
            await viewmodel.ListaDesastres();

            // ── Delegados del ViewModel ──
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

            viewmodel.CloseAddModal = () =>
            {
                InvokeAsync(() =>
                {
                    mostrarAgregar = false;
                    StateHasChanged();
                });
            };

            viewmodel.CloseEditModal = () =>
            {
                InvokeAsync(() =>
                {
                    mostrarEditar = false;
                    StateHasChanged();
                });
            };

            viewmodel.CloseDeleteModal = () =>
            {
                InvokeAsync(() =>
                {
                    mostrarEliminar = false;
                    StateHasChanged();
                });
            };
        }

        // ── Acciones de Interfaz ─────────────────────────────────────
        protected void AbrirAgregar()
        {
            viewmodel.DesastreDatos = new(); // Limpiamos form
            mostrarAgregar = true;
        }

        protected void AbrirVerDetalle(DesastresResponse item)
        {
            desastreSeleccionado = item;
            verDetalle = true;
        }

        protected void AbrirEditar(DesastresResponse item)
        {
            // Ejecutamos el método Mapear en el VM para pre-llenar los inputs
            viewmodel.MapearDesastre(item);
            mostrarEditar = true;
        }

        protected void AbrirEliminar(DesastresResponse item)
        {
            desastreSeleccionado = item;
            mostrarEliminar = true;
        }

        protected void CerrarTodo()
        {
            mostrarAgregar = false;
            mostrarEditar = false;
            mostrarEliminar = false;
            verDetalle = false;
        }

        // ── Toast ────────────────────────────────────────────────────
        protected void HideToast()
        {
            showToast = false;
            StateHasChanged();
        }

        // ── Helper gravedad ──────────────────────────────────────────
        protected string GetGravedadClass(string gravedad) =>
            gravedad?.ToLower() switch
            {
                var g when g?.Contains("crít") == true || g?.Contains("crit") == true => "critica",
                var g when g?.Contains("alta") == true || g?.Contains("alto") == true => "alta",
                var g when g?.Contains("med") == true => "media",
                var g when g?.Contains("baj") == true => "baja",
                _ => "media"
            };
    }
}