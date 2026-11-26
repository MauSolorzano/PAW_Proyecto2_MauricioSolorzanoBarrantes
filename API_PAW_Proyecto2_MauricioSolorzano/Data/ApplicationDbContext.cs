/*
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }

        public DbSet<Estado> Estados { get; set; }

        public DbSet<Prioridad> Prioridades { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Proyecto> Proyectos { get; set; }

        public DbSet<Tarea> Tareas { get; set; }

        public DbSet<ProyectoUsuario> ProyectoUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuracion de la tabla Roles
            modelBuilder.Entity<Rol>(entity =>
            {
                entity.ToTable("Roles");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Descripcion)
                    .HasMaxLength(200);
            });

            // Configuracion de la tabla Estados
            modelBuilder.Entity<Estado>(entity =>
            {
                entity.ToTable("Estados");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.EntidadAplicacion)
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // Configuracion de la tabla Prioridades
            modelBuilder.Entity<Prioridad>(entity =>
            {
                entity.ToTable("Prioridades");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // Configuracion de la tabla Usuarios
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.ContrasenaHash)
                    .HasColumnName("ContraseñaHash")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.FechaRegistro)
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

                entity.HasOne(e => e.Rol)
                    .WithMany(e => e.Usuarios)
                    .HasForeignKey(e => e.IdRol);
            });

            // Configuracion de la tabla Proyectos
            modelBuilder.Entity<Proyecto>(entity =>
            {
                entity.ToTable("Proyectos");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Descripcion)
                    .HasMaxLength(500);

                entity.HasOne(e => e.Estado)
                    .WithMany(e => e.Proyectos)
                    .HasForeignKey(e => e.IdEstado);

                entity.HasOne(e => e.Responsable)
                    .WithMany(e => e.ProyectosResponsable)
                    .HasForeignKey(e => e.IdResponsable)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuracion de la tabla Tareas
            modelBuilder.Entity<Tarea>(entity =>
            {
                entity.ToTable("Tareas");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.Descripcion)
                    .HasMaxLength(500);

                entity.HasOne(e => e.Proyecto)
                    .WithMany(e => e.Tareas)
                    .HasForeignKey(e => e.IdProyecto);

                entity.HasOne(e => e.Asignado)
                    .WithMany(e => e.TareasAsignadas)
                    .HasForeignKey(e => e.IdAsignado)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Estado)
                    .WithMany(e => e.Tareas)
                    .HasForeignKey(e => e.IdEstado);

                entity.HasOne(e => e.Prioridad)
                    .WithMany(e => e.Tareas)
                    .HasForeignKey(e => e.IdPrioridad);
            });

            // Configuracion de la tabla ProyectoUsuarios
            modelBuilder.Entity<ProyectoUsuario>(entity =>
            {
                entity.ToTable("ProyectoUsuarios");

                entity.HasKey(e => new { e.IdProyecto, e.IdUsuario });

                entity.HasOne(e => e.Proyecto)
                    .WithMany(e => e.ProyectosUsuarios)
                    .HasForeignKey(e => e.IdProyecto);

                entity.HasOne(e => e.Usuario)
                    .WithMany(e => e.ProyectosUsuarios)
                    .HasForeignKey(e => e.IdUsuario);
            });
        }
    }
}
*/