using Microsoft.Data.SqlClient;
using System.Data;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Custom;

namespace GlobalAid.Shared.Data
{
    public class CatalogosService
    {

       

        public async Task<Apiresponse<List<CtgRoles>>> CtgRoles()
        {
            var response = new Apiresponse<List<CtgRoles>>
            {
                data = new List<CtgRoles>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgRoles");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgRoles()
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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

        public async Task<Apiresponse<List<CtgGravedad>>> CtgGravedades()
        {
            var response = new Apiresponse<List<CtgGravedad>>
            {
                data = new List<CtgGravedad>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgGravedades");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgGravedad()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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


        public async Task<Apiresponse<List<CtgTiposDesastres>>> CtgTiposDesastres()
        {
            var response = new Apiresponse<List<CtgTiposDesastres>>
            {
                data = new List<CtgTiposDesastres>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgTiposDesastres");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgTiposDesastres()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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

        public async Task<Apiresponse<List<CtgPais>>> CtgPais()
        {
            var response = new Apiresponse<List<CtgPais>>
            {
                data = new List<CtgPais>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgPais");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgPais()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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

        public async Task<Apiresponse<List<CtgEstados>>> CtgEstados()
        {
            var response = new Apiresponse<List<CtgEstados>>
            {
                data = new List<CtgEstados>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgEstados");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgEstados()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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

        public async Task<Apiresponse<List<CtgUrgencia>>> CtgUrgencia()
        {
            var response = new Apiresponse<List<CtgUrgencia>>
            {
                data = new List<CtgUrgencia>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgUrgencia");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgUrgencia()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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

        public async Task<Apiresponse<List<CtgServicios>>> CtgServicios()
        {
            var response = new Apiresponse<List<CtgServicios>>
            {
                data = new List<CtgServicios>()
            };

            try
            {
                using (var conexion = new SqlConnection(Contexto.GLOBALDBCONEXION))
                {
                    using var command = new SqlCommand("[dbo].[Catalogos]", conexion);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = Contexto.SEGUNDOS_ESPERA;

                    command.Parameters.AddWithValue("@OP", "CtgServicios");


                    var exito = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    var mensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, -1) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(exito);
                    command.Parameters.Add(mensaje);

                    await conexion.OpenAsync();
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        response.data.Add(new CtgServicios()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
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




    }
}