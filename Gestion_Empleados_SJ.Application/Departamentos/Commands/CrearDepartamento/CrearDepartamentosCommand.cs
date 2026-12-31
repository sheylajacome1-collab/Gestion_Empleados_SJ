using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Application.Departamentos.Commands.CrearDepartamento
{
    public class CrearDepartamentosCommand
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
