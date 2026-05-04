using Microsoft.Data.SqlClient;
using System.Data;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Custom;

namespace GlobalAid.Shared.Data
{
    public class MainService
    {

        public async Task<SimpleResponse> AltaDesastre(DesastresRequest desastre)
        {
            Apiresponse<List<DesastresRequestDTO>> response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_Desastres]";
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
                command.Parameters.AddWithValue("@OP", "AltaDesastre");
                command.Parameters.AddWithValue("@IdTipoDesastre", desastre.IdTipoDesastre);
                command.Parameters.AddWithValue("@IdTipoGravedad", desastre.IdTipoGravedad);
                command.Parameters.AddWithValue("@IdPais", desastre.IdPais);
                command.Parameters.AddWithValue("@IdEstado", desastre.IdEstado);
                command.Parameters.AddWithValue("@Observaciones", desastre.Observaciones);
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


        public async Task<Apiresponse<List<DesastresResponse>>> ListadoDesastres()
        {
            var response = new Apiresponse<List<DesastresResponse>>
            {
                data = new List<DesastresResponse>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Desastres]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ListadoDesastres");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new DesastresResponse()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            Evento = reader.GetString(reader.GetOrdinal("Evento")),
                            Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                            Gravedad = reader.GetString(reader.GetOrdinal("Gravedad")),
                            Ubicacion = reader.GetString(reader.GetOrdinal("Ubicacion")),
                            FechaOcurrido = reader.GetDateTime(reader.GetOrdinal("FechaOcurrido")),
                            Estatus = reader.GetBoolean(reader.GetOrdinal("Estatus")),

                            // ¡AGREGAMOS ESTO PARA QUE FUNCIONEN LOS MODALES!
                            IdTipoDesastre = reader.GetInt32(reader.GetOrdinal("IdTipoDesastre")),
                            IdTipoGravedad = reader.GetInt32(reader.GetOrdinal("IdTipoGravedad")),
                            IdPais = reader.GetInt32(reader.GetOrdinal("IdPais")),
                            IdEstado = reader.GetInt32(reader.GetOrdinal("IdEstado")),
                            Observaciones = reader.GetString(reader.GetOrdinal("Observaciones"))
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

        public async Task<SimpleResponse> ActualizarDesastre(DesastresRequest desastre)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_Desastres]";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };

                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "ActualizarDesastre");
                command.Parameters.AddWithValue("@IdDesastre", desastre.Id); // IMPORTANTE: Asegúrate que tu Request tenga la propiedad Id
                command.Parameters.AddWithValue("@IdTipoDesastre", desastre.IdTipoDesastre);
                command.Parameters.AddWithValue("@IdTipoGravedad", desastre.IdTipoGravedad);
                command.Parameters.AddWithValue("@IdPais", desastre.IdPais);
                command.Parameters.AddWithValue("@IdEstado", desastre.IdEstado);
                command.Parameters.AddWithValue("@Observaciones", desastre.Observaciones);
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

        public async Task<SimpleResponse> EliminarDesastre(Guid idDesastre)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_Desastres]";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };

                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "EliminarDesastre");
                command.Parameters.AddWithValue("@IdDesastre", idDesastre);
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

        public async Task<Apiresponse<DesastresResponse>> ObtenerDesastre(Guid idDesastre)
        {
            var response = new Apiresponse<DesastresResponse>();

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Desastres]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ObtenerDesastre");
                    command.Parameters.AddWithValue("@IdDesastre", idDesastre);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        response.data = new DesastresResponse()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            IdTipoDesastre = reader.GetInt32(reader.GetOrdinal("IdTipoDesastre")),
                            IdTipoGravedad = reader.GetInt32(reader.GetOrdinal("IdTipoGravedad")),
                            IdPais = reader.GetInt32(reader.GetOrdinal("IdPais")),
                            IdEstado = reader.GetInt32(reader.GetOrdinal("IdEstado")),
                            Observaciones = reader.GetString(reader.GetOrdinal("Observaciones")),
                            FechaOcurrido = reader.GetDateTime(reader.GetOrdinal("FechaOcurrido")),
                            Estatus = reader.GetBoolean(reader.GetOrdinal("Estatus")),
                            Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                            Gravedad = reader.GetString(reader.GetOrdinal("Gravedad")),
                            Pais = reader.GetString(reader.GetOrdinal("Pais")),
                            Estado = reader.GetString(reader.GetOrdinal("Estado"))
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


        // ── CORRECCIÓN: Ahora recibe el IdDesastre ──
        public async Task<Apiresponse<List<VictimaResponse>>> ListadoVictimas(Guid idDesastre)
        {
            var response = new Apiresponse<List<VictimaResponse>>
            {
                data = new List<VictimaResponse>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Desastres]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ListadoVictimas");

                    // ¡AQUÍ ESTÁ EL PARÁMETRO QUE FALTABA!
                    command.Parameters.AddWithValue("@IdDesastre", idDesastre);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new VictimaResponse()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            IdDesastre = reader.GetGuid(reader.GetOrdinal("IdDesastre")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                            Domicilio = reader.GetString(reader.GetOrdinal("Domicilio")),
                            Urgencia = reader.GetString(reader.GetOrdinal("Urgencia")),
                            Servicio = reader.GetString(reader.GetOrdinal("Servicio")),
                            IdServicio = reader.GetInt32(reader.GetOrdinal("IdServicio")),
                            IdTipoUrgencia = reader.GetInt32(reader.GetOrdinal("IdTipoUrgencia"))
                        });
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

        // ── NUEVO: Alta de Víctima ──
        public async Task<SimpleResponse> AltaVictima(VictimaRequest victima)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_Desastres]";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };
                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "AltaVictima");
                command.Parameters.AddWithValue("@IdDesastre", victima.IdDesastre);
                command.Parameters.AddWithValue("@NombreVictima", victima.Nombre);
                command.Parameters.AddWithValue("@DescripcionVictima", victima.Descripcion);
                command.Parameters.AddWithValue("@DomicilioVictima", victima.Domicilio);
                command.Parameters.AddWithValue("@IdTipoUrgencia", victima.IdTipoUrgencia);
                command.Parameters.AddWithValue("@IdServicio", victima.IdServicio);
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

        // ── NUEVO: Actualizar Víctima ──
        public async Task<SimpleResponse> ActualizarVictima(VictimaRequest victima)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_Desastres]";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };
                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "ActualizarVictima");
                command.Parameters.AddWithValue("@IdVictima", victima.Id);
                command.Parameters.AddWithValue("@NombreVictima", victima.Nombre);
                command.Parameters.AddWithValue("@DescripcionVictima", victima.Descripcion);
                command.Parameters.AddWithValue("@DomicilioVictima", victima.Domicilio);
                command.Parameters.AddWithValue("@IdTipoUrgencia", victima.IdTipoUrgencia);
                command.Parameters.AddWithValue("@IdServicio", victima.IdServicio);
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

        // ── NUEVO: Obtener Víctima (Para Mapear/Editar) ──
        public async Task<Apiresponse<VictimaResponse>> ObtenerVictima(Guid idVictima)
        {
            var response = new Apiresponse<VictimaResponse>();

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Desastres]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ObtenerVictima");
                    command.Parameters.AddWithValue("@IdVictima", idVictima);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        response.data = new VictimaResponse()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            IdDesastre = reader.GetGuid(reader.GetOrdinal("IdDesastre")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                            Domicilio = reader.GetString(reader.GetOrdinal("Domicilio")),
                            Urgencia = reader.GetString(reader.GetOrdinal("Urgencia")),
                            Servicio = reader.GetString(reader.GetOrdinal("Servicio")),
                            IdServicio = reader.GetInt32(reader.GetOrdinal("IdServicio")),
                            IdTipoUrgencia = reader.GetInt32(reader.GetOrdinal("IdTipoUrgencia"))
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