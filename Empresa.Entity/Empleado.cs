using System;
using System.Collections.Generic;
using System.Text;

namespace Empresa.Entity
{
    public class Empleado
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string DUI { get; set; }
        public int AreaId { get; set; }
        public bool Jefatura { get; set; }


    }
}
