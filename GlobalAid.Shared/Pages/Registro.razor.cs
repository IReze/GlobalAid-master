using Microsoft.AspNetCore.Components;
using GlobalAid.Shared.ViewModels;
using GlobalAid.Shared.Models.Response;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Pages
{
    public partial class Registro : ComponentBase
    {
        // ── ViewModel ────────────────────────────────────────────────
        public UsuarioVModel vw = new UsuarioVModel();

        // ── Estados modales de formulario ───────────────────────────
        protected bool mostrarAgregar = false;
        protected bool mostrarEditar = false;
        protected bool mostrarEliminar = false;

        // Objeto seleccionado para Editar y Desactivar
        protected ListaUsuarios? usuarioSeleccionado;

        // ── Estados del MessageModal ─────────────────────────────────
        protected bool showToast = false;
        protected string toastMessage = string.Empty;
        protected bool toastSuccess = false;

        // ────────────────────────────────────────────────────────────
        protected override async Task OnInitializedAsync()
        {
            vw.PropertyChanged += (s, e) => InvokeAsync(StateHasChanged);

            await vw.ConsultarUsuarios();
            await vw.ConsultarRoles();

            // ── Delegados del ViewModel para UI ──
            vw.ShowMessage = (msg, success) =>
            {
                InvokeAsync(() =>
                {
                    toastMessage = msg;
                    toastSuccess = success;
                    showToast = true;
                    StateHasChanged();
                });
            };

            vw.CloseAddModal = () => InvokeAsync(() => { mostrarAgregar = false; StateHasChanged(); });
            vw.CloseEditModal = () => InvokeAsync(() => { mostrarEditar = false; StateHasChanged(); });
            vw.CloseDeleteModal = () => InvokeAsync(() => { mostrarEliminar = false; StateHasChanged(); });
        }

        // ── Acciones de Interfaz (Modales) ───────────────────────────
        protected void AbrirAgregar()
        {
            vw.UsuarioDatos = new(); // Limpiamos formulario
            mostrarAgregar = true;
        }

        protected async Task AbrirEditar(ListaUsuarios item)
        {
            // Mandamos a llamar al BL para que traiga Paterno, Materno y Rol exacto
            await vw.MapearUsuario(item.Id);
            mostrarEditar = true;
        }

        protected void AbrirEliminar(ListaUsuarios item)
        {
            usuarioSeleccionado = item;
            mostrarEliminar = true;
        }

        protected void CerrarTodo()
        {
            mostrarAgregar = false;
            mostrarEditar = false;
            mostrarEliminar = false;
        }

        // ── Cerrar toast ─────────────────────────────────────────────
        protected void HideToast()
        {
            showToast = false;
            StateHasChanged();
        }
    }
}