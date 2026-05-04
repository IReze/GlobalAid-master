using Microsoft.Data.SqlClient;
using System.Data;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Custom;

namespace GlobalAid.Shared.Data
{
    public class UsuarioService
    {
     
        public async Task<SimpleResponse> AltaUsuario(AltaUsuarioRequest usuario)
        {
            Apiresponse<List<UsuarioRequestDTO>> response = new();
            bool errors = false;
          
            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_ManejoUsuarios]";
                command.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter exito = new SqlParameter();
                exito.ParameterName = "@Exito";
                exito.SqlDbType = SqlDbType.Bit;
                exito.Direction = ParameterDirection.Output;
                command.Parameters.Add(exito);
                SqlParameter mensaje = new SqlParameter();
                mensaje.ParameterName = "@Mensaje";
                mensaje.SqlDbType = SqlDbType.VarChar;
                mensaje.Size = int.MaxValue;
                mensaje.Direction = ParameterDirection.Output;
                command.Parameters.Add(mensaje);
                command.Parameters.AddWithValue("@OP", "AltaUsuario");
                command.Parameters.AddWithValue("@IdRol", usuario.IdRol);
                command.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                command.Parameters.AddWithValue("@Paterno", usuario.Paterno);
                command.Parameters.AddWithValue("@Materno", usuario.Materno);
                command.Parameters.AddWithValue("@Usuario", usuario.Usuario);
                command.Parameters.AddWithValue("@Contrasena", usuario.Contrasena);
                command.Parameters.AddWithValue("@IdUsuario", SharedValues.IdUsuario);

                try
                {
                    await conexion.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
                catch (SqlException ex)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = ex.Message;
                }
                catch (Exception e)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = e.Message;
                }
                conexion.Close();
                if (!errors)
                {
                    response.Exito = (bool)exito.Value;
                    response.Mensaje = mensaje.Value.ToString();
                }
            }
            return response;



        }

        public async Task<Apiresponse<List<ListaUsuarios>>> ListadoUsuarios()
        {
            var response = new Apiresponse<List<ListaUsuarios>>
            {
                data = new List<ListaUsuarios>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_ManejoUsuarios]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ListadoUsuarios");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add( new ListaUsuarios()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Usuario = reader.GetString(reader.GetOrdinal("Usuario")),
                            Rol = reader.GetString(reader.GetOrdinal("Rol")),
                            Estado = reader.GetString(reader.GetOrdinal("Estado")),
                            FechaUltAcceso = reader.GetDateTime(reader.GetOrdinal("FechaUltAcceso"))
                        });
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


        public async Task<SimpleResponse> ActualizarUsuario(AltaUsuarioRequest usuario)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_ManejoUsuarios]";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };

                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "ActualizarUsuario");
                command.Parameters.AddWithValue("@IdObjetivo", usuario.Id); // ID del usuario a modificar
                command.Parameters.AddWithValue("@IdRol", usuario.IdRol);
                command.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                command.Parameters.AddWithValue("@Paterno", usuario.Paterno);
                command.Parameters.AddWithValue("@Materno", usuario.Materno);
                command.Parameters.AddWithValue("@Usuario", usuario.Usuario);

                // Si la contraseña viene nula, mandamos vacío para que el SP no la sobrescriba
                command.Parameters.AddWithValue("@IdUsuario", SharedValues.IdUsuario); // Usuario que hace la modificación

                try
                {
                    await conexion.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
                catch (SqlException ex)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = ex.Message;
                }
                catch (Exception e)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = e.Message;
                }

                if (!errors)
                {
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            return response;
        }

        public async Task<SimpleResponse> DesactivarUsuario(Guid idUsuarioObjetivo)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_ManejoUsuarios]";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };

                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "DesactivarUsuario");
                command.Parameters.AddWithValue("@IdObjetivo", idUsuarioObjetivo);
                command.Parameters.AddWithValue("@IdUsuario", SharedValues.IdUsuario);

                try
                {
                    await conexion.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
                catch (SqlException ex)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = ex.Message;
                }
                catch (Exception e)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = e.Message;
                }

                if (!errors)
                {
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            return response;
        }

        public async Task<Apiresponse<ListaUsuarios>> ObtenerUsuario(Guid idUsuarioObjetivo)
        {
            var response = new Apiresponse<ListaUsuarios>();

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_ManejoUsuarios]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ObtenerUsuario");
                    command.Parameters.AddWithValue("@IdObjetivo", idUsuarioObjetivo);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        response.data = new ListaUsuarios()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                            Materno = reader.GetString(reader.GetOrdinal("Materno")),
                            Usuario = reader.GetString(reader.GetOrdinal("Usuario")),
                            IdRol = reader.IsDBNull(reader.GetOrdinal("IdRol")) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal("IdRol"))
                        };
                    }

                    await reader.CloseAsync();
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            catch (SqlException sqlex)
            {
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

    }
}