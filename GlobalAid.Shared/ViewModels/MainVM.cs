using GlobalAid.Shared.BL;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Custom;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.MVVM;
using GlobalAid.Shared.Pages;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GlobalAid.Shared.ViewModels
{
    public class MainVM : ViewModelBase
    {
        #region Constructor  
        readonly CatalogosBL ctgBL;
        readonly MainBL mainBL;
        NavViewModel Nav = new NavViewModel();

        public MainVM()
        {
            this.ctgBL = new CatalogosBL();
            this.mainBL = new MainBL();
        }
        #endregion

        #region Propiedades
        private DesastresRequestDTO desastreDatos = new DesastresRequestDTO();
        public DesastresRequestDTO DesastreDatos { get => desastreDatos; set => Set(ref desastreDatos, value); }

        private VictimaRequestDTO victimaDatos = new VictimaRequestDTO();
        public VictimaRequestDTO VictimaDatos { get => victimaDatos; set => Set(ref victimaDatos, value); }

        // Delegados para UI
        public Action<string, bool>? ShowMessage { get; set; }
        public Action? CloseAddModal { get; set; }
        public Action? CloseEditModal { get; set; }
        public Action? CloseDeleteModal { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        // Listas
        private List<DesastresResponse> listadoDesastres = new List<DesastresResponse>();
        public List<DesastresResponse> ListadoDesastres { get => listadoDesastres; set => Set(ref listadoDesastres, value); }

        private List<CtgGravedad> gravedades = new List<CtgGravedad>();
        public List<CtgGravedad> Gravedades { get => gravedades; set => Set(ref gravedades, value); }

        private List<CtgTiposDesastres> tiposDesastres = new List<CtgTiposDesastres>();
        public List<CtgTiposDesastres> TiposDesastres { get => tiposDesastres; set => Set(ref tiposDesastres, value); }

        private List<CtgPais> paises = new List<CtgPais>();
        public List<CtgPais> Paises { get => paises; set => Set(ref paises, value); }

        private List<CtgEstados> estados = new List<CtgEstados>();
        public List<CtgEstados> Estados { get => estados; set => Set(ref estados, value); }

        private List<CtgUrgencia> urgencias = new List<CtgUrgencia>();
        public List<CtgUrgencia> Urgencias { get => urgencias; set => Set(ref urgencias, value); }

        private List<CtgServicios> servicios = new List<CtgServicios>();
        public List<CtgServicios> Servicios { get => servicios; set => Set(ref servicios, value); }

        private List<VictimaResponse> listadoVictimas = new List<VictimaResponse>();
        public List<VictimaResponse> ListadoVictimas { get => listadoVictimas; set => Set(ref listadoVictimas, value); }

        #endregion

        #region Metodos

        // Mapea los datos del grid al DTO para editar

        // Mapea los datos del grid al DTO para editar víctimas
        public void MapearVictima(VictimaResponse item)
        {
            VictimaDatos = new VictimaRequestDTO
            {
                Id = item.Id,
                IdDesastre = item.IdDesastre,
                Nombre = item.Nombre,
                Descripcion = item.Descripcion,
                Domicilio = item.Domicilio,
                IdTipoUrgencia = item.IdTipoUrgencia,
                IdServicio = item.IdServicio
            };
            NotificaCambio(nameof(VictimaDatos));
        }
        public void MapearDesastre(DesastresResponse item)
        {
            DesastreDatos = new DesastresRequestDTO
            {
                Id = item.Id,
                IdTipoDesastre = item.IdTipoDesastre,
                IdTipoGravedad = item.IdTipoGravedad,
                IdPais = item.IdPais,
                IdEstado = item.IdEstado,
                Observaciones = item.Observaciones
            };
            NotificaCambio(nameof(DesastreDatos));
        }

        public async Task ConsultarGravedad()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgGravedades();
                if (response.Exito) Gravedades = response.data;
                else Gravedades = new List<CtgGravedad>();
            }
            catch (Exception) { Gravedades = new List<CtgGravedad>(); }
            finally { Procesando = false; }
        }

        public async Task ConsultarUrgencia()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgUrgencia();
                if (response.Exito) Urgencias = response.data;
                else Urgencias = new List<CtgUrgencia>();
            }
            catch (Exception) { Urgencias = new List<CtgUrgencia>(); }
            finally { Procesando = false; }
        }
        public async Task ConsultarServicios()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgServicios();
                if (response.Exito) Servicios = response.data;
                else Servicios = new List<CtgServicios>();
            }
            catch (Exception) { Servicios = new List<CtgServicios>(); }
            finally { Procesando = false; }
        }

        public async Task ListaDesastres()
        {
            Procesando = true;
            try
            {
                var response = await mainBL.ListadoDesastres();
                if (response.Exito) ListadoDesastres = response.data;
                else ListadoDesastres = new List<DesastresResponse>();
            }
            catch (Exception) { ListadoDesastres = new List<DesastresResponse>(); }
            finally { Procesando = false; }
        }
        public async Task ListarVictimas(Guid idDesastre)
        {
            Procesando = true;
            try
            {
                // Ahora sí le pasamos el ID al BL
                var response = await mainBL.ListadoVictimas(idDesastre);

                if (response.Exito) ListadoVictimas = response.data;
                else ListadoVictimas = new List<VictimaResponse>();
            }
            catch (Exception) { ListadoVictimas = new List<VictimaResponse>(); }
            finally { Procesando = false; }
        }
        public async Task ConsultarTiposDesastres()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgTiposDesastres();
                if (response.Exito) TiposDesastres = response.data;
                else TiposDesastres = new List<CtgTiposDesastres>();
            }
            catch (Exception) { TiposDesastres = new List<CtgTiposDesastres>(); }
            finally { Procesando = false; }
        }

        public async Task ConsultarPaises()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgPais();
                if (response.Exito) Paises = response.data;
                else Paises = new List<CtgPais>();
            }
            catch (Exception) { Paises = new List<CtgPais>(); }
            finally { Procesando = false; }
        }

        public async Task ConsultarEstados()
        {
            Procesando = true;
            try
            {
                var response = await ctgBL.CtgEstados();
                if (response.Exito) Estados = response.data;
                else Estados = new List<CtgEstados>();
            }
            catch (Exception) { Estados = new List<CtgEstados>(); }
            finally { Procesando = false; }
        }

        #endregion

      #region Comandos
        private RelayCommand? desastreCommand;
        public RelayCommand DesastreCommand
        {
            get
            {
                return desastreCommand ??= new RelayCommand(async () =>
                {
                    // ── VALIDACIÓN FRONTEND ──
                    if (DesastreDatos.IdTipoDesastre <= 0 || DesastreDatos.IdTipoGravedad <= 0 || 
                        DesastreDatos.IdPais <= 0 || DesastreDatos.IdEstado <= 0)
                    {
                        ShowMessage?.Invoke("Por favor, complete todos los campos obligatorios del desastre.", false);
                        return; // Abortamos la ejecución
                    }

                    this.Procesando = true;

                    var request = new DesastresRequest
                    {
                        IdTipoDesastre = DesastreDatos.IdTipoDesastre,
                        IdTipoGravedad = DesastreDatos.IdTipoGravedad,
                        IdPais = DesastreDatos.IdPais,
                        IdEstado = DesastreDatos.IdEstado,
                        Observaciones = string.IsNullOrWhiteSpace(DesastreDatos.Observaciones) ? "Sin observaciones" : DesastreDatos.Observaciones
                    };

                    var response = await mainBL.AltaDesastre(request);

                    if (response.Exito)
                    {
                        DesastreDatos = new DesastresRequestDTO();
                        CloseAddModal?.Invoke();
                        await ListaDesastres();
                        ShowMessage?.Invoke("Desastre registrado con éxito.", true);
                    }
                    else
                    {
                        this.ExisteError = true;
                        ShowMessage?.Invoke(response.Mensaje ?? "Error al registrar el desastre.", false);
                    }

                    this.Procesando = false;
                });
            }
        }

        private RelayCommand? editarDesastreCommand;
        public RelayCommand EditarDesastreCommand
        {
            get
            {
                return editarDesastreCommand ??= new RelayCommand(async () =>
                {
                    // ── VALIDACIÓN FRONTEND ──
                    if (DesastreDatos.Id == Guid.Empty || DesastreDatos.IdTipoGravedad <= 0 || 
                        DesastreDatos.IdPais <= 0 || DesastreDatos.IdEstado <= 0)
                    {
                        ShowMessage?.Invoke("Verifique que todos los campos desplegables estén seleccionados.", false);
                        return;
                    }

                    this.Procesando = true;

                    var request = new DesastresRequest
                    {
                        Id = DesastreDatos.Id,
                        IdTipoDesastre = DesastreDatos.IdTipoDesastre,
                        IdTipoGravedad = DesastreDatos.IdTipoGravedad,
                        IdPais = DesastreDatos.IdPais,
                        IdEstado = DesastreDatos.IdEstado,
                        Observaciones = string.IsNullOrWhiteSpace(DesastreDatos.Observaciones) ? "Sin observaciones" : DesastreDatos.Observaciones
                    };

                    var response = await mainBL.ActualizarDesastre(request);

                    if (response.Exito)
                    {
                        DesastreDatos = new DesastresRequestDTO();
                        CloseEditModal?.Invoke();
                        await ListaDesastres();
                        ShowMessage?.Invoke("Desastre actualizado con éxito.", true);
                    }
                    else
                    {
                        this.ExisteError = true;
                        ShowMessage?.Invoke(response.Mensaje ?? "Error al actualizar.", false);
                    }

                    this.Procesando = false;
                });
            }
        }

        private RelayCommand<object>? eliminarDesastreCommand;
        public RelayCommand<object> EliminarDesastreCommand
        {
            get
            {
                return eliminarDesastreCommand ??= new RelayCommand<object>(async (param) =>
                {
                    if (param is Guid idDesastre)
                    {
                        this.Procesando = true;
                        var response = await mainBL.EliminarDesastre(idDesastre);

                        if (response.Exito)
                        {
                            CloseDeleteModal?.Invoke();
                            await ListaDesastres();
                            ShowMessage?.Invoke("Desastre eliminado correctamente.", true);
                        }
                        else
                        {
                            this.ExisteError = true;
                            ShowMessage?.Invoke(response.Mensaje ?? "Error al eliminar.", false);
                        }
                        this.Procesando = false;
                    }
                });
            }
        }

        private RelayCommand? agregarVictimaCommand;
        public RelayCommand AgregarVictimaCommand
        {
            get
            {
                return agregarVictimaCommand ??= new RelayCommand(async () =>
                {
                    // ── VALIDACIÓN FRONTEND VÍCTIMAS ──
                    if (string.IsNullOrWhiteSpace(VictimaDatos.Nombre) || 
                        string.IsNullOrWhiteSpace(VictimaDatos.Descripcion) || 
                        string.IsNullOrWhiteSpace(VictimaDatos.Domicilio) ||
                        VictimaDatos.IdTipoUrgencia <= 0 || VictimaDatos.IdServicio <= 0)
                    {
                        ShowMessage?.Invoke("Por favor, complete todos los campos de texto y selecciones para la víctima.", false);
                        return;
                    }

                    this.Procesando = true;

                    var request = new VictimaRequest
                    {
                        IdDesastre = VictimaDatos.IdDesastre,
                        Nombre = VictimaDatos.Nombre.Trim(),
                        Descripcion = VictimaDatos.Descripcion.Trim(),
                        Domicilio = VictimaDatos.Domicilio.Trim(),
                        IdTipoUrgencia = VictimaDatos.IdTipoUrgencia,
                        IdServicio = VictimaDatos.IdServicio
                    };

                    var response = await mainBL.AltaVictima(request);

                    if (response.Exito)
                    {
                        var idDesastreActual = VictimaDatos.IdDesastre;
                        VictimaDatos = new VictimaRequestDTO { IdDesastre = idDesastreActual };
                        CloseAddModal?.Invoke();
                        await ListarVictimas(idDesastreActual);
                        ShowMessage?.Invoke("Víctima registrada con éxito.", true);
                    }
                    else
                    {
                        this.ExisteError = true;
                        ShowMessage?.Invoke(response.Mensaje ?? "Error al registrar la víctima.", false);
                    }
                    this.Procesando = false;
                });
            }
        }

        private RelayCommand? editarVictimaCommand;
        public RelayCommand EditarVictimaCommand
        {
            get
            {
                return editarVictimaCommand ??= new RelayCommand(async () =>
                {
                    // ── VALIDACIÓN FRONTEND VÍCTIMAS ──
                    if (string.IsNullOrWhiteSpace(VictimaDatos.Nombre) || 
                        string.IsNullOrWhiteSpace(VictimaDatos.Descripcion) || 
                        string.IsNullOrWhiteSpace(VictimaDatos.Domicilio) ||
                        VictimaDatos.IdTipoUrgencia <= 0 || VictimaDatos.IdServicio <= 0)
                    {
                        ShowMessage?.Invoke("Los campos de texto y catálogos no pueden ir vacíos.", false);
                        return;
                    }

                    this.Procesando = true;

                    var request = new VictimaRequest
                    {
                        Id = VictimaDatos.Id,
                        IdDesastre = VictimaDatos.IdDesastre,
                        Nombre = VictimaDatos.Nombre.Trim(),
                        Descripcion = VictimaDatos.Descripcion.Trim(),
                        Domicilio = VictimaDatos.Domicilio.Trim(),
                        IdTipoUrgencia = VictimaDatos.IdTipoUrgencia,
                        IdServicio = VictimaDatos.IdServicio
                    };

                    var response = await mainBL.ActualizarVictima(request);

                    if (response.Exito)
                    {
                        var idDesastreActual = VictimaDatos.IdDesastre;
                        VictimaDatos = new VictimaRequestDTO { IdDesastre = idDesastreActual };
                        CloseEditModal?.Invoke();
                        await ListarVictimas(idDesastreActual);
                        ShowMessage?.Invoke("Víctima actualizada con éxito.", true);
                    }
                    else
                    {
                        this.ExisteError = true;
                        ShowMessage?.Invoke(response.Mensaje ?? "Error al actualizar la víctima.", false);
                    }
                    this.Procesando = false;
                });
            }
        }
        #endregion
    }
}