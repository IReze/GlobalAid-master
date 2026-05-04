using GlobalAid.Shared.Data;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace GlobalAid.Shared.BL
{
    public class SyncBL
    {
        SyncService syncDAL = new SyncService();

        public async Task<Apiresponse<SyncResponse>> ObtenerPendientes()
        {
            string currentUser = string.IsNullOrWhiteSpace(SharedValues.Usuario) ? "SYSTEM_SYNC" : SharedValues.Usuario;

            try
            {
                // ── LOG FORENSE: Inicio de operación
                LoggerForense.RegistrarEvento(currentUser, "SYNC_EXTRACT_START", "Iniciando extracción de registros pendientes para la nube.");

                var response = await syncDAL.ObtenerPendientes();

                // ── VALIDACIÓN Y MONITOREO
                if (response.Exito && response.data != null)
                {
                    int totalRegistros = response.data.Usuarios.Count +
                                         response.data.RolesUsuarios.Count +
                                         response.data.Desastres.Count +
                                         response.data.Victimas.Count +
                                         response.data.Bitacoras.Count;

                    LoggerForense.RegistrarEvento(currentUser, "SYNC_EXTRACT_SUCCESS", $"Extracción completada. Total de registros empaquetados: {totalRegistros}");
                }
                else
                {
                    LoggerForense.RegistrarEvento(currentUser, "SYNC_EXTRACT_FAILED", response.Mensaje ?? "Fallo en la extracción de datos.");
                }

                return response;
            }
            catch (Exception ex)
            {
                // Manejo de errores controlado: Se registra el error técnico en el log inmutable, pero no se expone al front
                LoggerForense.RegistrarEvento(currentUser, "SYNC_EXTRACT_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new Apiresponse<SyncResponse>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio al extraer datos de sincronización.",
                    data = new SyncResponse()
                };
            }
        }

        public async Task<SimpleResponse> ConfirmarSincronizacion(SyncIdsRequest requestIds)
        {
            string currentUser = string.IsNullOrWhiteSpace(SharedValues.Usuario) ? "SYSTEM_SYNC" : SharedValues.Usuario;

            try
            {
                // ── VALIDACIÓN DE INTEGRIDAD BACKEND ──
                if (requestIds == null)
                {
                    LoggerForense.RegistrarEvento(currentUser, "SYNC_CONFIRM_REJECTED", "Payload de confirmación nulo.");
                    return new SimpleResponse { Exito = false, Mensaje = "Petición rechazada: Datos nulos." };
                }

                // Prevención: Verificar si realmente hay IDs que actualizar para no hacer un viaje en vano a la DB
                bool hayDatos = requestIds.IdsUsuarios.Any() ||
                                requestIds.IdsRolesUsuarios.Any() ||
                                requestIds.IdsDesastres.Any() ||
                                requestIds.IdsVictimas.Any() ||
                                requestIds.IdsBitacora.Any();

                if (!hayDatos)
                {
                    LoggerForense.RegistrarEvento(currentUser, "SYNC_CONFIRM_WARNING", "Se recibió una solicitud de confirmación vacía (sin IDs).");
                    return new SimpleResponse { Exito = true, Mensaje = "No hay registros nuevos para marcar como sincronizados." };
                }

                LoggerForense.RegistrarEvento(currentUser, "SYNC_CONFIRM_START", "Iniciando marcado de registros sincronizados en base de datos local.");

                var response = await syncDAL.ConfirmarSincronizacion(requestIds);

                // ── LOG FORENSE: Resultado de confirmación
                if (response.Exito)
                {
                    LoggerForense.RegistrarEvento(currentUser, "SYNC_CONFIRM_SUCCESS", "Registros locales marcados como sincronizados exitosamente.");
                }
                else
                {
                    LoggerForense.RegistrarEvento(currentUser, "SYNC_CONFIRM_FAILED", response.Mensaje ?? "Fallo al confirmar sincronización en BD.");
                }

                return response;
            }
            catch (Exception ex)
            {
                // Protegemos la evidencia de la traza de la excepción
                LoggerForense.RegistrarEvento(currentUser, "SYNC_CONFIRM_ERROR", $"SYSTEM ERROR - {ex.Message}");
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico en la capa de negocio al confirmar la sincronización." };
            }
        }

     

        public async Task<Apiresponse<SyncEstadisticasResponse>> ObtenerEstadisticas()
        {
            try
            {
                return await syncDAL.ObtenerEstadisticas();
            }
            catch (Exception ex)
            {
                return new Apiresponse<SyncEstadisticasResponse>
                {
                    Exito = false,
                    Mensaje = "Excepción en capa de negocio: " + ex.Message
                };
            }
        }
    }
}