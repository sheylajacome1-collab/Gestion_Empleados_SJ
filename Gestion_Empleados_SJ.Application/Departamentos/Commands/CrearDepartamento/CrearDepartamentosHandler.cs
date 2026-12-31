using Gestion_Empleados_SJ.Application.Interface;
using Gestion_Empleados_SJ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Application.Departamentos.Commands.CrearDepartamento
{
    public class CrearDepartamentosHandler
    {
        private readonly IApplicationDbContext _context;

        public CrearDepartamentosHandler(IApplicationDbContext context) 
        {
            _context = context;
        }
        public async Task<int> Handle(CrearDepartamentosCommand command) 
        {
            var departamento = new Departamento
            {
                Nombre = command.Nombre,
                Descripcion = command.Descripcion,
            };

            _context.Departamentos.Add(departamento);

            await _context.SaveChangesAsync(CancellationToken.None);

            return departamento.Id;
        }
    }
}
