using System;

namespace GlobalAid.Shared.Models.Response
{
    public class UsuarioResponse
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }
        public int IntentosFallidos { get; set; }
    }

    public class ListaUsuarios
    {
        // ── Campos para la Tabla ──
        public Guid Id { get; set; }
        public string Nombre { get; set; } // Nombre concatenado
        public string Usuario { get; set; }
        public string Rol { get; set; }
        public string Estado { get; set; }
        public DateTime FechaUltAcceso { get; set; }

        // ── Campos para Mapear en el Editar ──
        public string Paterno { get; set; }
        public string Materno { get; set; }
        public Guid IdRol { get; set; }
    }
}