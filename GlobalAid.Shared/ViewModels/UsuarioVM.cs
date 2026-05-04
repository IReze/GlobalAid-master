using GlobalAid.Shared.BL;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Custom;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.MVVM;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

namespace GlobalAid.Shared.ViewModels
{
    public class UsuarioVModel : ViewModelBase
    {
        #region Constructor  
        readonly UsuarioBL usuarioBL;
        readonly CatalogosBL ctgBL;
        NavViewModel Nav = new NavViewModel();
        public UsuarioVModel()
        {
            this.usuarioBL = new UsuarioBL();
            this.ctgBL = new CatalogosBL();
        }
        #endregion

        #region Propiedades
        private UsuarioRequestDTO usuarioDatos = new UsuarioRequestDTO();
        public UsuarioRequestDTO UsuarioDatos { get => usuarioDatos; set => Set(ref usuarioDatos, value); }

        // Delegados para controlar la Interfaz (Toast y Modales)
        public Action<string, bool>? ShowMessage { get; set; }
        public Action? CloseAddModal { get; set; }
        public Action? CloseEditModal { get; set; }
        public Action? CloseDeleteModal { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        private List<ListaUsuarios> listadoUsuarios = new List<ListaUsuarios>();
        public List<ListaUsuarios> ListadoUsuarios { get => listadoUsuarios; set => Set(ref listadoUsuarios, value); }

        private List<CtgRoles> roles = new List<CtgRoles>();
        public List<CtgRoles> Roles { get => roles; set => Set(ref roles, value); }

        #endregion

        #region Metodos

        public async Task ConsultarUsuarios()
        {
            Procesando = true;
            try
            {
                var response = await usuarioBL.ListadoUsuarios();
                if (response.Exito)
                {
                    ListadoUsuarios = response.data;
                }
                else
                {
                    Console.WriteLine("Error: " + response.Mensaje);
                    ListadoUsuarios = new List<ListaUsuarios>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al consultar los usuarios: " + ex.Message);
                ListadoUsuarios = new List<ListaUsuarios>();
            }
            finally
            {
                Procesando = false;
            }
        }

        public async Task ConsultarRoles()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgRoles();
                if (response.Exito)
                {
                    Roles = response.data;
                }
                else
                {
                    Console.WriteLine("Error: " + response.Mensaje);
                    Roles = new List<CtgRoles>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al consultar " + ex.Message);
                Roles = new List<CtgRoles>();
            }
            finally
            {
                Procesando = false;
            }
        }

        // Método para cargar la información de un usuario específico antes de editarlo
        public async Task MapearUsuario(Guid idUsuario)
        {
            Procesando = true;
            var response = await usuarioBL.ObtenerUsuario(idUsuario);

            if (response.Exito && response.data != null)
            {
                UsuarioDatos = new UsuarioRequestDTO
                {
                    Id = response.data.Id,
                    Nombre = response.data.Nombre,
                    Paterno = response.data.Paterno,
                    Materno = response.data.Materno,
                    Usuario = response.data.Usuario,
                    IdRol = response.data.IdRol,
                    Contrasena = "" // Lo dejamos vacío para que el usuario decida si cambiarla o no
                };
            }
            else
            {
                ShowMessage?.Invoke(response.Mensaje ?? "Error al cargar la información del usuario.", false);
            }
            Procesando = false;
        }

        #endregion

        #region Comandos

        private RelayCommand? agregarUsuarioCommand;
        public RelayCommand AgregarUsuarioCommand
        {
            get
            {
                return agregarUsuarioCommand ??= new RelayCommand(async () =>
                {
                    // ── VALIDACIÓN FRONTEND ──
                    if (string.IsNullOrWhiteSpace(UsuarioDatos.Nombre) ||
                        string.IsNullOrWhiteSpace(UsuarioDatos.Paterno) ||
                        string.IsNullOrWhiteSpace(UsuarioDatos.Usuario) ||
                        string.IsNullOrWhiteSpace(UsuarioDatos.Contrasena) ||
                        UsuarioDatos.IdRol == Guid.Empty)
                    {
                        ShowMessage?.Invoke("Por favor, complete todos los campos y asigne un rol.", false);
                        return;
                    }

                    this.Procesando = true;

                    var request = new AltaUsuarioRequest
                    {
                        Nombre = UsuarioDatos.Nombre.Trim(),
                        Paterno = UsuarioDatos.Paterno.Trim(),
                        Materno = string.IsNullOrWhiteSpace(UsuarioDatos.Materno) ? "" : UsuarioDatos.Materno.Trim(),
                        Usuario = UsuarioDatos.Usuario.Trim(),
                        Contrasena = UsuarioDatos.Contrasena,
                        IdRol = UsuarioDatos.IdRol,
                    };

                    var response = await usuarioBL.AltaUsuario(request);

                    if (response.Exito)
                    {
                        UsuarioDatos = new UsuarioRequestDTO();
                        CloseAddModal?.Invoke();
                        await ConsultarUsuarios();
                        ShowMessage?.Invoke("Usuario registrado con éxito.", true);
                    }
                    else
                    {
                        this.ExisteError = true;
                        ShowMessage?.Invoke(response.Mensaje ?? "Error al registrar el usuario.", false);
                    }

                    this.Procesando = false;
                });
            }
        }

        private RelayCommand? editarUsuarioCommand;
        public RelayCommand EditarUsuarioCommand
        {
            get
            {
                return editarUsuarioCommand ??= new RelayCommand(async () =>
                {
                    // ── VALIDACIÓN FRONTEND ──
                    // Nota: En edición no exigimos contraseña, se maneja por separado
                    if (string.IsNullOrWhiteSpace(UsuarioDatos.Nombre) ||
                        string.IsNullOrWhiteSpace(UsuarioDatos.Paterno) ||
                        string.IsNullOrWhiteSpace(UsuarioDatos.Usuario) ||
                        UsuarioDatos.IdRol == Guid.Empty)
                    {
                        ShowMessage?.Invoke("El nombre, apellidos, usuario y rol son obligatorios.", false);
                        return;
                    }

                    this.Procesando = true;

                    var request = new AltaUsuarioRequest
                    {
                        Id = UsuarioDatos.Id,
                        Nombre = UsuarioDatos.Nombre.Trim(),
                        Paterno = UsuarioDatos.Paterno.Trim(),
                        Materno = string.IsNullOrWhiteSpace(UsuarioDatos.Materno) ? "" : UsuarioDatos.Materno.Trim(),
                        Usuario = UsuarioDatos.Usuario.Trim(),
                        IdRol = UsuarioDatos.IdRol,
                    };

                    var response = await usuarioBL.ActualizarUsuario(request);

                    if (response.Exito)
                    {
                        UsuarioDatos = new UsuarioRequestDTO();
                        CloseEditModal?.Invoke();
                        await ConsultarUsuarios();
                        ShowMessage?.Invoke("Usuario actualizado con éxito.", true);
                    }
                    else
                    {
                        this.ExisteError = true;
                        ShowMessage?.Invoke(response.Mensaje ?? "Error al actualizar el usuario.", false);
                    }

                    this.Procesando = false;
                });
            }
        }

        private RelayCommand<object>? desactivarUsuarioCommand;
        public RelayCommand<object> DesactivarUsuarioCommand
        {
            get
            {
                return desactivarUsuarioCommand ??= new RelayCommand<object>(async (param) =>
                {
                    if (param is Guid idUsuario)
                    {
                        this.Procesando = true;

                        var response = await usuarioBL.DesactivarUsuario(idUsuario);

                        if (response.Exito)
                        {
                            CloseDeleteModal?.Invoke();
                            await ConsultarUsuarios();
                            ShowMessage?.Invoke("Usuario desactivado correctamente.", true);
                        }
                        else
                        {
                            this.ExisteError = true;
                            ShowMessage?.Invoke(response.Mensaje ?? "Error al desactivar el usuario.", false);
                        }

                        this.Procesando = false;
                    }
                });
            }
        }

        #endregion
    }
}