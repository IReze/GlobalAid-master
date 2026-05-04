using GlobalAid.Shared.BL;
using GlobalAid.Shared.Data;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.MVVM;
using GlobalAid.Shared.Pages;
using System;
using System.Threading.Tasks;

namespace GlobalAid.Shared.ViewModels
{
    public class SyncVModel : ViewModelBase
    {
        #region Constructor
        readonly SyncBL syncBL;
        readonly SyncApiService syncApi; // Nuestro nuevo cliente HTTP

        public SyncVModel()
        {
            this.syncBL = new SyncBL();
            this.syncApi = new SyncApiService();
        }
        #endregion

        #region Propiedades
        public Action<string, bool>? ShowMessage { get; set; }

        // Propiedad extra para irle diciendo al usuario en qué paso va (buena práctica UX)
        private string statusText = "Sistema listo para sincronizar.";
        public string StatusText { get => statusText; set => Set(ref statusText, value); }


        // Añade esta propiedad
        public SyncEstadisticasResponse Estadisticas { get; set; } = new SyncEstadisticasResponse();

        // Añade este método
        public async Task CargarEstadisticasAsync()
        {
        
            var resultado = await syncBL.ObtenerEstadisticas();

            if (resultado.Exito && resultado.data != null)
            {
                Estadisticas = resultado.data;
            }
            else
            {
                StatusText = "No se pudieron cargar las estadísticas recientes.";
            }
        }

        #endregion

        #region Comandos
        private RelayCommand? iniciarSincronizacionCommand;
        public RelayCommand IniciarSincronizacionCommand
        {
            get
            {
                return iniciarSincronizacionCommand ??= new RelayCommand(async () =>
                {
                    this.Procesando = true;
                    this.ExisteError = false;

                    try
                    {
                        // ── FASE 1: EXTRAER DE LA DB LOCAL ──
                        StatusText = "Paso 1/3: Extrayendo registros locales pendientes...";
                        var pendientesRes = await syncBL.ObtenerPendientes();

                        if (!pendientesRes.Exito || pendientesRes.data == null)
                        {
                            ShowMessage?.Invoke(pendientesRes.Mensaje ?? "Error en extracción.", false);
                            StatusText = "Error en extracción.";
                            return;
                        }

                        int totalRegistros = pendientesRes.data.Usuarios.Count +
                                             pendientesRes.data.RolesUsuarios.Count +
                                             pendientesRes.data.Desastres.Count +
                                             pendientesRes.data.Victimas.Count +
                                             pendientesRes.data.Bitacoras.Count;

                        if (totalRegistros == 0)
                        {
                            ShowMessage?.Invoke("Todo está al día. No hay registros pendientes de envío.", true);
                            StatusText = "Sincronizado (Sin cambios).";
                            return;
                        }

                        // ── FASE 2: ENVIAR A LA NUBE (Llamada API HTTP) ──
                        StatusText = $"Paso 2/3: Enviando paquete con {totalRegistros} registros a la nube...";
                        var apiRes = await syncApi.EnviarDatosNube(pendientesRes.data);

                        if (!apiRes.Exito || apiRes.data == null)
                        {
                            ShowMessage?.Invoke(apiRes.Mensaje ?? "La nube rechazó la conexión o no hay internet.", false);
                            StatusText = "Fallo en conexión HTTP con la nube.";
                            return;
                        }

                        // ── FASE 3: CONFIRMAR EN DB LOCAL (Marcar Sync = 1) ──
                        StatusText = "Paso 3/3: Confirmando recepción y actualizando base de datos local...";
                        var confirmRes = await syncBL.ConfirmarSincronizacion(apiRes.data);

                        if (confirmRes.Exito)
                        {
                            ShowMessage?.Invoke($"¡Sincronización completa! {totalRegistros} registros subidos exitosamente.", true);
                            StatusText = "Sincronización finalizada con éxito.";
                        }
                        else
                        {
                            ShowMessage?.Invoke(confirmRes.Mensaje ?? "Error al marcar los registros localmente.", false);
                            StatusText = "Error en la actualización local.";
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejo controlado de excepciones forense
                        ShowMessage?.Invoke("Error crítico en el proceso de sincronización.", false);
                        StatusText = "Error crítico.";
                        LoggerForense.RegistrarEvento(SharedValues.Usuario ?? "SYSTEM", "SYNC_VM_ERROR", ex.Message);
                    }
                    finally
                    {
                        this.Procesando = false;
                    }
                });
            }
        }
        #endregion
    }
}