using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Models.Request
{
    public class DesastresRequest
    {
        public Guid Id { get; set; }
    
        public int IdTipoDesastre { get; set; }
        public int IdTipoGravedad { get; set; }
        public int IdPais { get; set; }
        public int IdEstado { get; set; }
        public string Observaciones { get; set; }
       
    }
}
