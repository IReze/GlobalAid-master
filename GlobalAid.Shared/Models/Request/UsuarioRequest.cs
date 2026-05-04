using System;

namespace GlobalAid.Shared.Models.Request
{
    public class UsuarioRequest
    {
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
    }

    public class AltaUsuarioRequest
    {
        // Agregamos el Id para poder reusar esta clase al Actualizar o Desactivar
        public Guid Id { get; set; }

        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public string Nombre { get; set; }
        public string Paterno { get; set; }
        public string Materno { get; set; }
        public Guid IdRol { get; set; }
    }

    public class VictimaRequest
    {
        public Guid Id { get; set; } // Para cuando actualices
        public Guid IdDesastre { get; set; } // Para saber a qué desastre pertenece
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Domicilio { get; set; }
        public int IdTipoUrgencia { get; set; }
        public int IdServicio { get; set; }
    }
}