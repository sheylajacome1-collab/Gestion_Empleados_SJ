using Gestion_Empleados_SJ.Application.Interface;
using Gestion_Empleados_SJ.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados_SJ.Infraestructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
              : base (options)
        {

        }
        public DbSet<Departamento> Departamentos => Set <Departamento>();

        public DbSet<Empleado> Empleados => Set <Empleado>();
        protected  override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Departamento>(
                entity =>
                {
                    entity.ToTable("departamento");
                    entity.HasKey(e => e.Id);

                    entity.Property(
                         d => d.Id).HasColumnName("id_departamento").ValueGeneratedOnAdd();

                    entity.Property(
                        d => d.Nombre).HasColumnName("nombre_departamento").HasMaxLength(200);

                    entity.Property(
                        d => d.Descripcion).HasColumnName("descripcion_departamento").HasMaxLength(200);


                });

            modelBuilder.Entity<Empleado>(
                entity =>
                {
                    entity.ToTable("empleado");

                    entity.HasKey(e => e.Id);

                    entity.Property(
                        e => e.Id).HasColumnName("id_empleado").ValueGeneratedOnAdd();

                    entity.Property(
                        e => e.Nombres).HasColumnName("nombres_empleado").HasMaxLength(200);

                    entity.Property(
                        e => e.Apellidos).HasColumnName("apellidos_empleado").HasMaxLength(200);

                    entity.Property(
                        e => e.Correo).HasColumnName("correo_empleado").HasMaxLength(100);

                    entity.Property(
                        e => e.DepartamentoId).HasColumnName("id_departamento");

                    entity.HasOne(
                        e => e.Departamento)
                    .WithMany(d => d.Empleados)
                    .HasForeignKey(
                        e => e.DepartamentoId)
                    .OnDelete(DeleteBehavior.Cascade);

             });
              
           
        }
    }
}
