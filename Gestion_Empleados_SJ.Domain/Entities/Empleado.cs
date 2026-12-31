using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Domain.Entities
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Salario { get; set; }
        public int DepartamentoId { get; set; }

        public Departamento? Departamento { get; set; }

    }
}
