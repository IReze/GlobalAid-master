using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Models.Response
{
    public class DesastresResponse
    {
        // ── Campos compuestos para la Tabla (Listado) ──
        public Guid Id { get; set; }
        public string Evento { get; set; }
        public string Tipo { get; set; }
        public string Gravedad { get; set; }
        public string Ubicacion { get; set; }
        public DateTime FechaOcurrido { get; set; }
        public bool Estatus { get; set; }

        // ── Campos faltantes para Mapear (Editar) y Ver Detalle ──
        public int IdTipoDesastre { get; set; }
        public int IdTipoGravedad { get; set; }
        public int IdPais { get; set; }
        public int IdEstado { get; set; }
        public string Observaciones { get; set; }
        public string Pais { get; set; }
        public string Estado { get; set; }
    }

    public class VictimaResponse
    { 
        public Guid Id { get; set; }
        public Guid IdDesastre { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Domicilio { get; set; }
        public string Urgencia { get; set; }
        public string Servicio { get; set; }
        public int IdServicio { get; set; }
        public int IdTipoUrgencia { get; set; }
    }
}
