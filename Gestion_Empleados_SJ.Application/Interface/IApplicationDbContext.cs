using Gestion_Empleados_SJ.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Application.Interface;

    public interface  IApplicationDbContext
    {
         DbSet<Departamento> Departamentos { get; }
         DbSet<Empleado> Empleados { get; }

    Task<int> SaveChangesAsync(CancellationToken cancallationToken);
   
}

