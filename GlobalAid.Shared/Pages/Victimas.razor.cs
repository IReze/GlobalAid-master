using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.ViewModels;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System;

namespace GlobalAid.Shared.Pages
{
    public partial class Victimas : ComponentBase
    {
        // ── Parámetro recibido por la URL ──
        [Parameter]
        public Guid IdDesastreParam { get; set; }

        public MainVM viewmodel = new MainVM();
        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        // Método para volver a la pantalla anterior
        protected void VolverAtras()
        {
            // Navegamos de regreso a la ruta principal de emergencias
            NavigationManager.NavigateTo("/ListaDesastres");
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

        // Objeto seleccionado para Ver Detalle y (futuro) Eliminar
        protected VictimaResponse? victimaSeleccionada;

        protected override async Task OnInitializedAsync()
        {
            viewmodel.PropertyChanged += (s, e) => InvokeAsync(StateHasChanged);

            await viewmodel.ConsultarUrgencia();
            await viewmodel.ConsultarServicios();

            // Le pasamos el ID que viene en la ruta
            await viewmodel.ListarVictimas(IdDesastreParam);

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

            viewmodel.CloseAddModal = () => InvokeAsync(() => { mostrarAgregar = false; StateHasChanged(); });
            viewmodel.CloseEditModal = () => InvokeAsync(() => { mostrarEditar = false; StateHasChanged(); });
            viewmodel.CloseDeleteModal = () => InvokeAsync(() => { mostrarEliminar = false; StateHasChanged(); });
        }

        // ── Acciones de Interfaz ─────────────────────────────────────
        protected void AbrirAgregar()
        {
            // Limpiamos el formulario y le inyectamos el IdDesastre de la URL
            viewmodel.VictimaDatos = new GlobalAid.Shared.Models.Custom.VictimaRequestDTO
            {
                IdDesastre = IdDesastreParam
            };
            mostrarAgregar = true;
        }

        protected void AbrirVerDetalle(VictimaResponse item)
        {
            victimaSeleccionada = item;
            verDetalle = true;
        }

        protected void AbrirEditar(VictimaResponse item)
        {
            // Llenamos el DTO para que los campos tengan información
            viewmodel.MapearVictima(item);
            mostrarEditar = true;
        }

        // Dejado por si luego lo habilitas
        protected void AbrirEliminar(VictimaResponse item)
        {
            victimaSeleccionada = item;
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

        // ── Helpers ──────────────────────────────────────────────────
        protected string GetIniciales(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "?";
            var partes = nombre.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length >= 2)
                return $"{partes[0][0]}{partes[1][0]}".ToUpper();
            return nombre[0].ToString().ToUpper();
        }

        protected string GetUrgenciaClass(string urgencia) =>
            urgencia?.ToLower() switch
            {
                var u when u?.Contains("crít") == true || u?.Contains("crit") == true => "critica",
                var u when u?.Contains("alta") == true || u?.Contains("alto") == true => "alta",
                var u when u?.Contains("med") == true => "media",
                var u when u?.Contains("baj") == true || u?.Contains("leve") == true => "baja",
                _ => "media"
            };
    }
}