using System;
using System.Collections.Generic;
using System.Text;

namespace Empresa.Entity
{
    public class EmpleadoRepository
    {
        private List<Empleado> _list;
        private List<Area> _listAreas;

        public EmpleadoRepository()
        {
            _listAreas = new List<Area>()
            {
                new Area()
                {
                    AreaId = 1,
                    Nombre = "Contabilidad",
                    Descripcion = "N/A",
                    SalarioBase = 600

                },

                new Area()
                {
                    AreaId = 2,
                    Nombre = "Mantenimiento",
                    Descripcion = "N/A",
                    SalarioBase =500
                },

                new Area()
                {
                    AreaId = 3,
                    Nombre = "Operativo",
                    Descripcion = "N/A",
                    SalarioBase = 800

                }
            };

            _list = new List<Empleado>()
            {
                new Empleado()
                {
                    EmpleadoId = 1,
                    Nombre = "Fernando",
                    Apellido = "Cea",
                    Telefono = "7890-6789",
                    DUI = "024567895",
                    AreaId = 1,
                    Jefatura = true
                },

                new Empleado()
                {
                    EmpleadoId = 2,
                    Nombre = "Anderson",
                    Apellido = "Perez",
                    Telefono = "7890-0089",
                    DUI = "027767878",
                    AreaId = 1,
                    Jefatura = false
                },

                 new Empleado()
                {
                    EmpleadoId = 3,
                    Nombre = "Danilo",
                    Apellido = "Linares",
                    Telefono = "7654-6789",
                    DUI = "074567895",
                    AreaId = 1,
                    Jefatura = false
                },

                  new Empleado()
                {
                    EmpleadoId = 4,
                    Nombre = "Alexander",
                    Apellido = "Mauricio",
                    Telefono = "7790-6789",
                    DUI = "024887895",
                    AreaId = 1,
                    Jefatura = false
                },

                   new Empleado()
                {
                    EmpleadoId = 5,
                    Nombre = "Ever",
                    Apellido = "Arevalo",
                    Telefono = "7890-0000",
                    DUI = "024567894",
                    AreaId = 1,
                    Jefatura = false
                },

                    new Empleado()
                {
                    EmpleadoId = 6,
                    Nombre = "Fernando",
                    Apellido = "Escalante",
                    Telefono = "7980-6789",
                    DUI = "024907895",
                    AreaId = 1,
                    Jefatura = false
                },
            };
        }

        public List<Empleado> EmpleadoSelectAll
        {
                get { return _list; }
        }

        public List<Area> AreaSelectAll
        {
           get {  return _listAreas; }
        }
    }
}
