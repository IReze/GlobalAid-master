using System;
using GlobalAid.Shared.MVVM;

namespace GlobalAid.Shared.Models.Custom
{
    public class UsuarioRequestDTO : ObservableObject
    {
        // Agregamos el Id para saber qué usuario tenemos seleccionado
        private Guid id;
        public Guid Id { get => id; set => Set(ref id, value); }

        private string usuario;
        public string Usuario { get => usuario; set => Set(ref usuario, value); }

        private string contrasena;
        public string Contrasena { get => contrasena; set => Set(ref contrasena, value); }

        private string nombre;
        public string Nombre { get => nombre; set => Set(ref nombre, value); }

        private string paterno;
        public string Paterno { get => paterno; set => Set(ref paterno, value); }

        private string materno;
        public string Materno { get => materno; set => Set(ref materno, value); }

        private Guid idRol;
        public Guid IdRol { get => idRol; set => Set(ref idRol, value); }
    }
}