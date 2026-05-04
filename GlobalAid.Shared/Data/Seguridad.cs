using Microsoft.Data.SqlClient;
using System.Data;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Helpers;

namespace GlobalAid.Shared.Data
{
    public class SeguridadService
    {
        public async Task<Apiresponse<UsuarioResponse>> Login(UsuarioRequest usuario)
        {
            var response = new Apiresponse<UsuarioResponse>();

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Seguridad]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA; 

                    command.Parameters.AddWithValue("@OP", "Login");
                    command.Parameters.AddWithValue("@Usuario", usuario.Usuario);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        response.data = new UsuarioResponse
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Contrasena = reader.GetString(reader.GetOrdinal("Contrasena")) 
                        };
                    }

                    await reader.CloseAsync();
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            catch (SqlException sqlex)
            {
                // Registro interno (Forense) - Aquí iría tu log inmutable
                // System.Diagnostics.Debug.WriteLine(sqlex.Message); 

                response.Exito = false;
                response.Mensaje = "Error de comunicación con el nodo de seguridad."; 
            }
            catch (Exception ex)
            {
                response.Exito = false;
                 response.Mensaje = "Se ha producido un error inesperado en el sistema."; 
    }

            return response;
        }

        public async Task<Apiresponse<bool>> RegistrarFallo(Guid IdUsuario)
        {
            var response = new Apiresponse<bool>();

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Seguridad]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "RegistrarFallo");
                    command.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    await command.ExecuteNonQueryAsync();

                    

                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            catch (SqlException sqlex)
            {
                // Registro interno (Forense) - Aquí iría tu log inmutable
                // System.Diagnostics.Debug.WriteLine(sqlex.Message); 

                response.Exito = false;
                response.Mensaje = "Error de comunicación con el nodo de seguridad.";
            }
            catch (Exception ex)
            {
                response.Exito = false;
                response.Mensaje = "Se ha producido un error inesperado en el sistema.";
            }

            return response;
        }

        public async Task<Apiresponse<bool>> Autenticado(Guid IdUsuario)
        {
            
            var response = new Apiresponse<bool> { Exito = false, Mensaje = "Iniciando operación" };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Seguridad]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "Autenticado");
                    command.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();

                    
                    await command.ExecuteNonQueryAsync();

               
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            catch (SqlException)
            {
                
                response.Exito = false;
                response.Mensaje = "Error de comunicación con el nodo de seguridad.";
            }
            catch (Exception)
            {
                response.Exito = false;
                response.Mensaje = "Se ha producido un error inesperado en el sistema.";
            }

            return response;
        }

        public async Task<Apiresponse<bool>> CambioContrasena( string Contrasena)
        {

            var response = new Apiresponse<bool> { Exito = false, Mensaje = "Iniciando operación" };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Seguridad]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CambioContrasena");
                    command.Parameters.AddWithValue("@Contrasena", Contrasena);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();


                    await command.ExecuteNonQueryAsync();


                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            catch (SqlException)
            {

                response.Exito = false;
                response.Mensaje = "Error de comunicación con el nodo de seguridad.";
            }
            catch (Exception)
            {
                response.Exito = false;
                response.Mensaje = "Se ha producido un error inesperado en el sistema.";
            }

            return response;
        }
    }
}