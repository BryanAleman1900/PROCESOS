using Sigca.Models;

namespace Sigca.Data;

// Datos ficticios (restricción del caso: no usar datos reales ni clínicos)
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Usuarios.Any()) return;

        var pass = BCrypt.Net.BCrypt.HashPassword("Sigca2026!");
        db.Usuarios.AddRange(
            new Usuario { Email = "recepcion@horizonte.test", NombreCompleto = "Recepción Demo", Rol = Roles.Recepcion, PasswordHash = pass },
            new Usuario { Email = "profesional@horizonte.test", NombreCompleto = "Profesional Demo", Rol = Roles.Profesional, PasswordHash = pass },
            new Usuario { Email = "coordinacion@horizonte.test", NombreCompleto = "Coordinación Demo", Rol = Roles.Coordinacion, PasswordHash = pass });

        var esp = new[]
        {
            new Especialidad { Nombre = "Medicina general" },
            new Especialidad { Nombre = "Nutrición" },
            new Especialidad { Nombre = "Psicología" },
            new Especialidad { Nombre = "Fisioterapia" },
        };
        db.Especialidades.AddRange(esp);
        db.SaveChanges();

        var profs = new[]
        {
            new Profesional { Nombre = "Dra. Ana Rojas", EspecialidadId = esp[0].Id },
            new Profesional { Nombre = "Lic. Mario Vargas", EspecialidadId = esp[1].Id },
            new Profesional { Nombre = "Lic. Sofía Mora", EspecialidadId = esp[2].Id },
        };
        db.Profesionales.AddRange(profs);
        db.SaveChanges();

        foreach (var p in profs)
            foreach (var d in new[] { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday })
                db.Bloques.Add(new BloqueDisponibilidad
                {
                    ProfesionalId = p.Id, Dia = d,
                    HoraInicio = TimeSpan.FromHours(8), HoraFin = TimeSpan.FromHours(12)
                });

        db.Pacientes.Add(new Paciente { Nombre = "Paciente Ficticio Uno", Telefono = "8888-0001", Email = "paciente1@ejemplo.test" });
        db.SaveChanges();
    }
}
