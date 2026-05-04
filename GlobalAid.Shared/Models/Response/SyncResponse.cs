using System;
using System.Collections.Generic;

namespace GlobalAid.Shared.Models.Response
{
    public class SyncResponse
    {
        public List<UsuarioSync> Usuarios { get; set; } = new List<UsuarioSync>();
        public List<RolUsuarioSync> RolesUsuarios { get; set; } = new List<RolUsuarioSync>();
        public List<DesastreSync> Desastres { get; set; } = new List<DesastreSync>();
        public List<VictimaSync> Victimas { get; set; } = new List<VictimaSync>();
        public List<BitacoraSync> Bitacoras { get; set; } = new List<BitacoraSync>();
    }

    public class UsuarioSync
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Paterno { get; set; }
        public string Materno { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaUltAcceso { get; set; }
        public bool Activo { get; set; }
        public Guid? IdUsuarioCreacion { get; set; } // Puede ser Null
        public DateTime? FechaModificacion { get; set; } // Puede ser Null
        public Guid? IdUsuarioModificacion { get; set; } // Puede ser Null
        public int IntentosFallidos { get; set; }
    }

    public class RolUsuarioSync
    {
        public Guid Id { get; set; }
        public Guid IdUsuario { get; set; }
        public Guid IdRol { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public Guid IdUsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; } // Puede ser Null
        public Guid? IdUsuarioModificacion { get; set; } // Puede ser Null
    }

    public class DesastreSync
    {
        public Guid Id { get; set; }
        public int IdTipoDesastre { get; set; }
        public int IdTipoGravedad { get; set; }
        public int IdPais { get; set; }
        public int IdEstado { get; set; }
        public DateTime FechaOcurrido { get; set; }
        public string Observaciones { get; set; }
        public Guid IdUsuarioCreacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public Guid? IdUsuarioModificacion { get; set; } // Puede ser Null
        public DateTime? FechaModificacion { get; set; } // Puede ser Null
        public bool Estatus { get; set; }
    }

    public class VictimaSync
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Domicilio { get; set; }
        public int IdTipoUrgencia { get; set; }
        public int IdServicio { get; set; }
        public DateTime FechaCreacion { get; set; }
        public Guid IdUsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; } // Puede ser Null
        public Guid? IdUsuarioModificacion { get; set; } // Puede ser Null
        public Guid IdDesastre { get; set; }
    }

    public class BitacoraSync
    {
        public Guid Id { get; set; }
        public Guid IdUsuarioRealizo { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoOperacion { get; set; }
        public string TablaAfectada { get; set; }
        public string Descripcion { get; set; }
    }

    public class SyncEstadisticasResponse
    {
        public DateTime? FechaUltimaSync { get; set; }
        public string RealizadaPor { get; set; } = "Zabdi Fidel Perez Lopez";
        public bool EstadoUltimaSync { get; set; }
        public List<HistorialSyncItem> Historial { get; set; } = new();
    }

    public class HistorialSyncItem
    {
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public bool Exitosa { get; set; }
    }
}