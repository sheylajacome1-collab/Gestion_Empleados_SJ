using Gestion_Empleados_SJ.Application.Departamentos.Commands.CrearDepartamento;
using Gestion_Empleados_SJ.Application.Departamentos.Queries.ObtenerDepartamentos;
using Gestion_Empleados_SJ.Application.Interface;
using Gestion_Empleados_SJ.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Infraestructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraestructure(this IServiceCollection services,
                                                                      IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

            services.AddScoped<IApplicationDbContext>(
                provider => provider.GetRequiredService<ApplicationDbContext>());
            services.AddScoped<ObtenerDepartamentosHandler>();
            services.AddScoped<CrearDepartamentosHandler>();

            return services;

           }
     }
       
           
}
