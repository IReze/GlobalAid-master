using Microsoft.Data.SqlClient;
using System.Data;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Helpers;
using System.Text.Json;
using System.Threading.Tasks;
using System;

namespace GlobalAid.Shared.Data
{
    public class SyncService
    {
        // ── PASO 1: EXTRAER DATOS PENDIENTES ──
        public async Task<Apiresponse<SyncResponse>> ObtenerPendientes()
        {
            var response = new Apiresponse<SyncResponse> { data = new SyncResponse() };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Sincronizacion]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "ObtenerPendientes");
                    command.Parameters.AddWithValue("@IdUsuario", SharedValues.IdUsuario);

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    // 1. LEER USUARIOS
                    while (await reader.ReadAsync())
                    {
                        response.data.Usuarios.Add(new UsuarioSync
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                            Materno = reader.IsDBNull(reader.GetOrdinal("Materno")) ? "" : reader.GetString(reader.GetOrdinal("Materno")),
                            Usuario = reader.GetString(reader.GetOrdinal("Usuario")),
                            Contrasena = reader.GetString(reader.GetOrdinal("Contrasena")),
                            FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
                            FechaUltAcceso = reader.GetDateTime(reader.GetOrdinal("FechaUltAcceso")),
                            Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                            IdUsuarioCreacion = reader.IsDBNull(reader.GetOrdinal("IdUsuarioCreacion")) ? null : reader.GetGuid(reader.GetOrdinal("IdUsuarioCreacion")),
                            FechaModificacion = reader.IsDBNull(reader.GetOrdinal("FechaModificacion")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaModificacion")),
                            IdUsuarioModificacion = reader.IsDBNull(reader.GetOrdinal("IdUsuarioModificacion")) ? null : reader.GetGuid(reader.GetOrdinal("IdUsuarioModificacion")),
                            IntentosFallidos = reader.GetInt32(reader.GetOrdinal("IntentosFallidos"))
                        });
                    }

                    // 2. LEER ROLES USUARIOS
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.data.RolesUsuarios.Add(new RolUsuarioSync
                            {
                                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                                IdUsuario = reader.GetGuid(reader.GetOrdinal("IdUsuario")),
                                IdRol = reader.GetGuid(reader.GetOrdinal("IdRol")),
                                Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
                                IdUsuarioCreacion = reader.GetGuid(reader.GetOrdinal("IdUsuarioCreacion")),
                                FechaModificacion = reader.IsDBNull(reader.GetOrdinal("FechaModificacion")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaModificacion")),
                                IdUsuarioModificacion = reader.IsDBNull(reader.GetOrdinal("IdUsuarioModificacion")) ? null : reader.GetGuid(reader.GetOrdinal("IdUsuarioModificacion"))
                            });
                        }
                    }

                    // 3. LEER DESASTRES
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.data.Desastres.Add(new DesastreSync
                            {
                                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                                IdTipoDesastre = reader.GetInt32(reader.GetOrdinal("IdTipoDesastre")),
                                IdTipoGravedad = reader.GetInt32(reader.GetOrdinal("IdTipoGravedad")),
                                IdPais = reader.GetInt32(reader.GetOrdinal("IdPais")),
                                IdEstado = reader.GetInt32(reader.GetOrdinal("IdEstado")),
                                FechaOcurrido = reader.GetDateTime(reader.GetOrdinal("FechaOcurrido")),
                                Observaciones = reader.IsDBNull(reader.GetOrdinal("Observaciones")) ? "" : reader.GetString(reader.GetOrdinal("Observaciones")),
                                IdUsuarioCreacion = reader.GetGuid(reader.GetOrdinal("IdUsuarioCreacion")),
                                FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
                                IdUsuarioModificacion = reader.IsDBNull(reader.GetOrdinal("IdUsuarioModificacion")) ? null : reader.GetGuid(reader.GetOrdinal("IdUsuarioModificacion")),
                                FechaModificacion = reader.IsDBNull(reader.GetOrdinal("FechaModificacion")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaModificacion")),
                                Estatus = reader.GetBoolean(reader.GetOrdinal("Estatus"))
                            });
                        }
                    }

                    // 4. LEER VÍCTIMAS
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.data.Victimas.Add(new VictimaSync
                            {
                                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                                Domicilio = reader.GetString(reader.GetOrdinal("Domicilio")),
                                IdTipoUrgencia = reader.GetInt32(reader.GetOrdinal("IdTipoUrgencia")),
                                IdServicio = reader.GetInt32(reader.GetOrdinal("IdServicio")),
                                FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
                                IdUsuarioCreacion = reader.GetGuid(reader.GetOrdinal("IdUsuarioCreacion")),
                                FechaModificacion = reader.IsDBNull(reader.GetOrdinal("FechaModificacion")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaModificacion")),
                                IdUsuarioModificacion = reader.IsDBNull(reader.GetOrdinal("IdUsuarioModificacion")) ? null : reader.GetGuid(reader.GetOrdinal("IdUsuarioModificacion")),
                                IdDesastre = reader.GetGuid(reader.GetOrdinal("IdDesastre"))
                            });
                        }
                    }

                    // 5. LEER BITÁCORA
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.data.Bitacoras.Add(new BitacoraSync
                            {
                                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                                IdUsuarioRealizo = reader.GetGuid(reader.GetOrdinal("IdUsuarioRealizo")),
                                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                                TipoOperacion = reader.GetString(reader.GetOrdinal("TipoOperacion")),
                                TablaAfectada = reader.GetString(reader.GetOrdinal("TablaAfectada")),
                                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion"))
                            });
                        }
                    }

                    await reader.CloseAsync();
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Extracción finalizada";
                }
            }
            catch (SqlException sqlex)
            {
                response.Exito = false;
                response.Mensaje = "Error de base de datos durante la extracción: " + sqlex.Message;
            }
            catch (Exception ex)
            {
                response.Exito = false;
                response.Mensaje = "Se ha producido un error inesperado al extraer datos: " + ex.Message;
            }

            return response;
        }

        // ── PASO 2: CONFIRMAR SINCRONIZACIÓN EXITOSA ──
        public async Task<SimpleResponse> ConfirmarSincronizacion(SyncIdsRequest requestIds)
        {
            SimpleResponse response = new();
            bool errors = false;

            using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
            {
                using var command = new SqlCommand();
                command.Connection = conexion;
                command.CommandText = "[dbo].[usp_Sincronizacion]";
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                SqlParameter exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                SqlParameter mensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, int.MaxValue) { Direction = ParameterDirection.Output };
                command.Parameters.Add(exito);
                command.Parameters.Add(mensaje);

                command.Parameters.AddWithValue("@OP", "ConfirmarSincronizacion");
                command.Parameters.AddWithValue("@IdUsuario", SharedValues.IdUsuario);

                // Serializamos las listas de C# a JSON puro para SQL Server
                command.Parameters.AddWithValue("@IdsUsuarios", JsonSerializer.Serialize(requestIds.IdsUsuarios));
                command.Parameters.AddWithValue("@IdsRolesUsuarios", JsonSerializer.Serialize(requestIds.IdsRolesUsuarios));
                command.Parameters.AddWithValue("@IdsDesastres", JsonSerializer.Serialize(requestIds.IdsDesastres));
                command.Parameters.AddWithValue("@IdsVictimas", JsonSerializer.Serialize(requestIds.IdsVictimas));
                command.Parameters.AddWithValue("@IdsBitacora", JsonSerializer.Serialize(requestIds.IdsBitacora));

                try
                {
                    await conexion.OpenAsync();
                    await command.ExecuteNonQueryAsync();
                }
                catch (SqlException ex)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = "Error en base de datos al confirmar sincronización: " + ex.Message;
                }
                catch (Exception e)
                {
                    errors = true;
                    response.Exito = false;
                    response.Mensaje = "Error inesperado al confirmar: " + e.Message;
                }

                if (!errors)
                {
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "Operación finalizada";
                }
            }
            return response;
        }

        public async Task<Apiresponse<SyncEstadisticasResponse>> ObtenerEstadisticas()
        {
            var response = new Apiresponse<SyncEstadisticasResponse> { data = new SyncEstadisticasResponse() };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[usp_Sincronizacion]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OP", "ObtenerEstadisticas");

                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    // LECTURA 1: Tarjeta principal
                    if (await reader.ReadAsync())
                    {
                        response.data.FechaUltimaSync = reader.GetDateTime(reader.GetOrdinal("Fecha"));
                        response.data.RealizadaPor = reader.GetString(reader.GetOrdinal("RealizadaPor"));
                        response.data.EstadoUltimaSync = reader.GetBoolean(reader.GetOrdinal("Exitosa"));
                    }

                    // LECTURA 2: Lista de historial
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.data.Historial.Add(new HistorialSyncItem
                            {
                                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                                Usuario = reader.GetString(reader.GetOrdinal("Usuario")),
                                Exitosa = reader.GetBoolean(reader.GetOrdinal("Exitosa"))
                            });
                        }
                    }

                    await reader.CloseAsync();
                    response.Exito = exito.Value != DBNull.Value && (bool)exito.Value;
                    response.Mensaje = mensaje.Value?.ToString() ?? "OK";
                }
            }
            catch (Exception ex)
            {
                response.Exito = false;
                response.Mensaje = "Error al obtener estadísticas: " + ex.Message;
            }

            return response;
        }
    }
}