using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Data;
using GlobalAid.Shared.Helpers;
using System;
using System.Threading.Tasks;

namespace GlobalAid.Shared.BL
{
    public class SeguridadBL
    {
        SeguridadService seguridadDAL = new SeguridadService();

        public async Task<Apiresponse<UsuarioResponse>> IniciarSesion(UsuarioRequest data)
        {
            // 1. Validación de Formato
            if (string.IsNullOrWhiteSpace(data.Usuario) || data.Usuario.Length < 4)
            {
                LoggerForense.RegistrarEvento(data.Usuario ?? "ANONYMOUS", "LOGIN_ATTEMPT", "REJECTED - Formato inválido");
                return new Apiresponse<UsuarioResponse> { Exito = false, Mensaje = "El identificador de operador no cumple con el estándar." };
            }

            try
            {
                // 2. Consulta al DAL
                var response = await seguridadDAL.Login(data);

                // Si el SP dice que está bloqueado o no existe
                if (!response.Exito)
                {
                    LoggerForense.RegistrarEvento(data.Usuario, "LOGIN_ATTEMPT", $"FAILED - {response.Mensaje}");
                    return response;
                }

                if (response.data != null)
                {
                    bool passwordValido = BCrypt.Net.BCrypt.Verify(data.Contrasena, response.data.Contrasena);

                    if (!passwordValido)
                    {
                        var falloRes = await seguridadDAL.RegistrarFallo(response.data.Id);
                        LoggerForense.RegistrarEvento(data.Usuario, "LOGIN_ATTEMPT", $"FAILED - Bad Password. {falloRes.Mensaje}");

                        return new Apiresponse<UsuarioResponse>
                        {
                            Exito = false,
                            Mensaje = falloRes.Mensaje
                        };
                    }

                    // 4. Éxito
                    await seguridadDAL.Autenticado(response.data.Id);

                    SharedValues.Usuario = response.data.Nombre;
                    SharedValues.IdUsuario = response.data.Id;
                    SharedValues.Key = response.data.Contrasena;

                    LoggerForense.RegistrarEvento(data.Usuario, "LOGIN_ATTEMPT", "SUCCESS - Acceso concedido");

                    return new Apiresponse<UsuarioResponse> { Exito = true, Mensaje = "Acceso validado.", data = response.data };
                }

                return response;
            }
            catch (Exception ex)
            {
                LoggerForense.RegistrarEvento(data.Usuario, "LOGIN_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new Apiresponse<UsuarioResponse> { Exito = false, Mensaje = "Error crítico: El nodo de seguridad no responde." };
            }
        }

        public async Task<Apiresponse<bool>> CambiarContrasena(string Contrasena)
        {
            string currentUser = string.IsNullOrWhiteSpace(SharedValues.Usuario) ? "UNKNOWN_USER" : SharedValues.Usuario;

            if (string.IsNullOrWhiteSpace(Contrasena) || Contrasena.Length < 8)
            {
                LoggerForense.RegistrarEvento(currentUser, "PASSWORD_CHANGE", "REJECTED - No cumple complejidad");
                return new Apiresponse<bool> { Exito = false, Mensaje = "La nueva contraseña no cumple con los requisitos de seguridad." };
            }

            try
            {
                var response = await seguridadDAL.CambioContrasena(Contrasena);

                if (response.Exito)
                    LoggerForense.RegistrarEvento(currentUser, "PASSWORD_CHANGE", "SUCCESS - Contraseña actualizada");
                else
                    LoggerForense.RegistrarEvento(currentUser, "PASSWORD_CHANGE", $"FAILED - {response.Mensaje}");

                return response;
            }
            catch (Exception ex)
            {
                LoggerForense.RegistrarEvento(currentUser, "PASSWORD_CHANGE_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new Apiresponse<bool> { Exito = false, Mensaje = "Error crítico: El nodo de seguridad no responde." };
            }
        }
    }
}