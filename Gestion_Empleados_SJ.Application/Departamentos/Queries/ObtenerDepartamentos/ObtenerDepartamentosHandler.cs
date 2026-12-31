using Gestion_Empleados_SJ.Application.Departamentos.DTOs;
using Gestion_Empleados_SJ.Application.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Application.Departamentos.Queries.ObtenerDepartamentos
{
    public class ObtenerDepartamentosHandler
    {
        public readonly IApplicationDbContext _context;

        public ObtenerDepartamentosHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartamentoDTo>> Handle()
        {
            return await _context.Departamentos.AsNoTracking()
                .Select(
                d => new DepartamentoDTo
                {
                    Id = d.Id,
                    Nombre = d.Nombre,
                    Descripcion = d.Descripcion
                }).ToListAsync();

        }
    }
}
