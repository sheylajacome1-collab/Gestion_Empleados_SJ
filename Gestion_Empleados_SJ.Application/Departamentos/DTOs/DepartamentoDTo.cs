using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Application.Departamentos.DTOs
{
    public class DepartamentoDTo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

    }
}
