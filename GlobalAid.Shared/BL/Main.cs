using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Data;
using GlobalAid.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GlobalAid.Shared.BL
{
    public class MainBL
    {
        MainService mainDAL = new MainService();

        // ── FORENSE: Validación de entradas en backend (Control de Integridad) ──
        // Referencia: Requisito "Validación de entradas en backend" e "Integridad".
        // Justificación: Evita el ingreso de datos anómalos o inyecciones que comprometan la DB.

        public async Task<SimpleResponse> AltaDesastre(DesastresRequest data)
        {
            try
            {
                if (data == null) return new SimpleResponse { Exito = false, Mensaje = "Petición rechazada: Objeto de datos nulo." };
                if (data.IdTipoDesastre <= 0 || data.IdTipoGravedad <= 0 || data.IdPais <= 0 || data.IdEstado <= 0)
                {
                    return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Faltan catálogos obligatorios en la solicitud." };
                }

                return await mainDAL.AltaDesastre(data);
            }
            catch (Exception ex)
            {
                // Manejo adecuado de errores sin exponer trazas sensibles al usuario
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico en la capa de negocio: " + ex.Message };
            }
        }

        public async Task<SimpleResponse> ActualizarDesastre(DesastresRequest data)
        {
            try
            {
                if (data == null || data.Id == Guid.Empty) return new SimpleResponse { Exito = false, Mensaje = "Petición rechazada: Identificador de desastre inválido." };
                if (data.IdTipoDesastre <= 0 || data.IdTipoGravedad <= 0 || data.IdPais <= 0 || data.IdEstado <= 0)
                {
                    return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Faltan catálogos obligatorios en la solicitud." };
                }

                return await mainDAL.ActualizarDesastre(data);
            }
            catch (Exception ex)
            {
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico al actualizar: " + ex.Message };
            }
        }

        public async Task<SimpleResponse> EliminarDesastre(Guid idDesastre)
        {
            try
            {
                if (idDesastre == Guid.Empty) return new SimpleResponse { Exito = false, Mensaje = "Identificador de desastre inválido." };
                return await mainDAL.EliminarDesastre(idDesastre);
            }
            catch (Exception ex)
            {
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico al eliminar: " + ex.Message };
            }
        }

        public async Task<Apiresponse<DesastresResponse>> ObtenerDesastre(Guid idDesastre)
        {
            try
            {
                return await mainDAL.ObtenerDesastre(idDesastre);
            }
            catch (Exception ex)
            {
                return new Apiresponse<DesastresResponse> { Exito = false, Mensaje = "Error crítico al obtener el desastre.", data = new DesastresResponse() };
            }
        }

        public async Task<Apiresponse<List<DesastresResponse>>> ListadoDesastres()
        {
            try
            {
                return await mainDAL.ListadoDesastres();
            }
            catch (Exception ex)
            {
                return new Apiresponse<List<DesastresResponse>> { Exito = false, Mensaje = "Error al listar desastres.", data = new List<DesastresResponse>() };
            }
        }

        public async Task<Apiresponse<List<VictimaResponse>>> ListadoVictimas(Guid idDesastre)
        {
            try
            {
                if (idDesastre == Guid.Empty) return new Apiresponse<List<VictimaResponse>> { Exito = false, Mensaje = "Identificador de desastre no válido.", data = new List<VictimaResponse>() };
                return await mainDAL.ListadoVictimas(idDesastre);
            }
            catch (Exception ex)
            {
                return new Apiresponse<List<VictimaResponse>> { Exito = false, Mensaje = "Error al listar las víctimas.", data = new List<VictimaResponse>() };
            }
        }

        // ── MÉTODOS PARA VÍCTIMAS CON VALIDACIÓN ──
        public async Task<SimpleResponse> AltaVictima(VictimaRequest data)
        {
            try
            {
                if (data == null || data.IdDesastre == Guid.Empty) return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Víctima sin desastre asociado." };
                if (string.IsNullOrWhiteSpace(data.Nombre) || string.IsNullOrWhiteSpace(data.Descripcion) || string.IsNullOrWhiteSpace(data.Domicilio))
                {
                    return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Campos de texto incompletos." };
                }
                if (data.IdTipoUrgencia <= 0 || data.IdServicio <= 0) return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Debe seleccionar Urgencia y Servicio." };

                return await mainDAL.AltaVictima(data);
            }
            catch (Exception ex)
            {
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico al registrar la víctima: " + ex.Message };
            }
        }

        public async Task<SimpleResponse> ActualizarVictima(VictimaRequest data)
        {
            try
            {
                if (data == null || data.Id == Guid.Empty) return new SimpleResponse { Exito = false, Mensaje = "Identificador de víctima inválido." };
                if (string.IsNullOrWhiteSpace(data.Nombre) || string.IsNullOrWhiteSpace(data.Descripcion) || string.IsNullOrWhiteSpace(data.Domicilio))
                {
                    return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Campos de texto incompletos." };
                }
                if (data.IdTipoUrgencia <= 0 || data.IdServicio <= 0) return new SimpleResponse { Exito = false, Mensaje = "Alerta de Integridad: Debe seleccionar Urgencia y Servicio." };

                return await mainDAL.ActualizarVictima(data);
            }
            catch (Exception ex)
            {
                return new SimpleResponse { Exito = false, Mensaje = "Error crítico al actualizar la víctima: " + ex.Message };
            }
        }

        public async Task<Apiresponse<VictimaResponse>> ObtenerVictima(Guid idVictima)
        {
            try
            {
                return await mainDAL.ObtenerVictima(idVictima);
            }
            catch (Exception ex)
            {
                return new Apiresponse<VictimaResponse> { Exito = false, Mensaje = "Error crítico al obtener la víctima.", data = new VictimaResponse() };
            }
        }
    }
}