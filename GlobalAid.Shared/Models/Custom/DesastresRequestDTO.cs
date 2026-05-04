using GlobalAid.Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Models.Custom
{
    public class DesastresRequestDTO : ObservableObject
    {

        private int idTipoDesastre;
        public int IdTipoDesastre { get => idTipoDesastre; set => Set(ref idTipoDesastre, value); }

        private int idTipoGravedad;
        public int IdTipoGravedad { get => idTipoGravedad; set => Set(ref idTipoGravedad, value); }

        private int idPais;
        public int IdPais { get => idPais; set => Set(ref idPais, value); }

        private int idEstado;
        public int IdEstado { get => idEstado; set => Set(ref idEstado, value); }

        private string observaciones;
        public string Observaciones { get => observaciones; set => Set(ref observaciones, value); }

        private Guid id;
        public Guid Id { get => id; set => Set(ref id, value); }


    }

    public class VictimaRequestDTO : ObservableObject
    {
        private Guid id;
        public Guid Id { get => id; set => Set(ref id, value); }

        private Guid idDesastre;
        public Guid IdDesastre { get => idDesastre; set => Set(ref idDesastre, value); }

        private string nombre;
        public string Nombre { get => nombre; set => Set(ref nombre, value); }

        private string descripcion;
        public string Descripcion { get => descripcion; set => Set(ref descripcion, value); }

        private string domicilio;
        public string Domicilio { get => domicilio; set => Set(ref domicilio, value); }

        private int idTipoUrgencia;
        public int IdTipoUrgencia { get => idTipoUrgencia; set => Set(ref idTipoUrgencia, value); }

        private int idServicio;
        public int IdServicio { get => idServicio; set => Set(ref idServicio, value); }
    }
}
