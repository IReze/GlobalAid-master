using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalAid.Shared.Models.Response
{
    public class CtgGuid
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
    }

    public class CtgInt
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class  CtgRoles : CtgGuid
    {
        
    }

    public class CtgGravedad : CtgInt
    {

    }
    public class CtgTiposDesastres : CtgInt
    {

    }
    public class CtgPais : CtgInt
    {

    }
    public class CtgEstados : CtgInt
    {

    }
    public class CtgUrgencia : CtgInt
    {

    }
    public class CtgServicios : CtgInt
    {

    }
}
