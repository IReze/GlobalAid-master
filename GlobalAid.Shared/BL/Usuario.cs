using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Data;
using GlobalAid.Shared.Helpers;
using System.Text.RegularExpressions;
using System;
using System.Threading.Tasks;

namespace GlobalAid.Shared.BL
{
    public class UsuarioBL
    {
        UsuarioService usuarioDAL = new UsuarioService();

        public async Task<SimpleResponse> AltaUsuario(AltaUsuarioRequest data)
        {
            string currentUser = string.IsNullOrWhiteSpace(SharedValues.Usuario) ? "SYSTEM" : SharedValues.Usuario;

            try
            {
                // ── VALIDACIÓN DE INTEGRIDAD BACKEND ──
                if (data == null) return new SimpleResponse { Exito = false, Mensaje = "Petición rechazada: Datos nulos." };
                if (string.IsNullOrWhiteSpace(data.Nombre) || string.IsNullOrWhiteSpace(data.Usuario) || data.IdRol == Guid.Empty)
                {
                    LoggerForense.RegistrarEvento(currentUser, "USER_CREATE_REJECTED", "Faltan campos obligatorios");
                    return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Faltan campos obligatorios." };
                }

                // POLÍTICA DE COMPLEJIDAD
                if (!ValidarComplejidad(data.Contrasena))
                {
                    LoggerForense.RegistrarEvento(currentUser, "USER_CREATE_REJECTED", "Contraseña no cumple políticas");
                    return new SimpleResponse { Exito = false, Mensaje = "La contraseña debe tener al menos 8 caracteres, una mayúscula, un número y un carácter especial." };
                }

                // HASH SEGURO
                data.Contrasena = BCrypt.Net.BCrypt.HashPassword(data.Contrasena);

                var response = await usuarioDAL.AltaUsuario(data);

                // ── LOG FORENSE ──
                if (response.Exito)
                    LoggerForense.RegistrarEvento(currentUser, "USER_CREATE_SUCCESS", $"Se creó el usuario: {data.Usuario}");
                else
                    LoggerForense.RegistrarEvento(currentUser, "USER_CREATE_FAILED", response.Mensaje);

                return response;
            }
            catch (Exception ex)
            {
                LoggerForense.RegistrarEvento(currentUser, "USER_CREATE_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico en la capa de negocio." };
            }
        }

        private bool ValidarComplejidad(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8) return false;
            var hasUpper = new Regex(@"[A-Z]+");
            var hasNumber = new Regex(@"[0-9]+");
            var hasChar = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

            return hasUpper.IsMatch(password) && hasNumber.IsMatch(password) && hasChar.IsMatch(password);
        }

        public async Task<Apiresponse<List<ListaUsuarios>>> ListadoUsuarios()
        {
            try
            {
                return await usuarioDAL.ListadoUsuarios();
            }
            catch (Exception ex)
            {
                return new Apiresponse<List<ListaUsuarios>> { Exito = false, Mensaje = "Error al listar usuarios.", data = new List<ListaUsuarios>() };
            }
        }

        public async Task<SimpleResponse> ActualizarUsuario(AltaUsuarioRequest data)
        {
            string currentUser = string.IsNullOrWhiteSpace(SharedValues.Usuario) ? "SYSTEM" : SharedValues.Usuario;

            try
            {
                // ── VALIDACIÓN DE INTEGRIDAD BACKEND ──
                if (data == null || data.Id == Guid.Empty) return new SimpleResponse { Exito = false, Mensaje = "Petición rechazada: Identificador inválido." };
                if (string.IsNullOrWhiteSpace(data.Nombre) || string.IsNullOrWhiteSpace(data.Usuario) || data.IdRol == Guid.Empty)
                {
                    LoggerForense.RegistrarEvento(currentUser, "USER_UPDATE_REJECTED", "Faltan campos obligatorios");
                    return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Faltan campos obligatorios." };
                }

                var response = await usuarioDAL.ActualizarUsuario(data);

                // ── LOG FORENSE ──
                if (response.Exito)
                    LoggerForense.RegistrarEvento(currentUser, "USER_UPDATE_SUCCESS", $"Se actualizó el usuario ID: {data.Id}");
                else
                    LoggerForense.RegistrarEvento(currentUser, "USER_UPDATE_FAILED", response.Mensaje);

                return response;
            }
            catch (Exception ex)
            {
                LoggerForense.RegistrarEvento(currentUser, "USER_UPDATE_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico al actualizar el usuario." };
            }
        }

        public async Task<SimpleResponse> DesactivarUsuario(Guid idUsuarioObjetivo)
        {
            string currentUser = string.IsNullOrWhiteSpace(SharedValues.Usuario) ? "SYSTEM" : SharedValues.Usuario;

            try
            {
                if (idUsuarioObjetivo == SharedValues.IdUsuario)
                {
                    LoggerForense.RegistrarEvento(currentUser, "USER_DEACTIVATE_REJECTED", "Intento de auto-desactivación bloqueado");
                    return new SimpleResponse { Exito = false, Mensaje = "Por políticas de seguridad, no puedes desactivar tu propia cuenta activa." };
                }

                var response = await usuarioDAL.DesactivarUsuario(idUsuarioObjetivo);

                // ── LOG FORENSE ──
                if (response.Exito)
                    LoggerForense.RegistrarEvento(currentUser, "USER_DEACTIVATE_SUCCESS", $"Se desactivó (soft-delete) el usuario ID: {idUsuarioObjetivo}");
                else
                    LoggerForense.RegistrarEvento(currentUser, "USER_DEACTIVATE_FAILED", response.Mensaje);

                return response;
            }
            catch (Exception ex)
            {
                LoggerForense.RegistrarEvento(currentUser, "USER_DEACTIVATE_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico al desactivar el usuario." };
            }
        }

        public async Task<Apiresponse<ListaUsuarios>> ObtenerUsuario(Guid idUsuarioObjetivo)
        {
            try
            {
                return await usuarioDAL.ObtenerUsuario(idUsuarioObjetivo);
            }
            catch (Exception ex)
            {
                return new Apiresponse<ListaUsuarios> { Exito = false, Mensaje = "Error crítico al obtener la información del usuario.", data = new ListaUsuarios() };
            }
        }
    }
}