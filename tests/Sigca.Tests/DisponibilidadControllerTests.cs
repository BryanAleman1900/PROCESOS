using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Sigca.Controllers;
using Sigca.Data;
using Sigca.Models;
using Xunit;

namespace Sigca.Tests;

public class DisponibilidadControllerTests
{
    [Fact]
    public async Task CrearBloque_rechaza_traslape_y_no_guarda_el_bloque()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = await CrearBaseAsync(connection);
        var profesional = await CrearProfesionalAsync(db);
        db.Bloques.Add(new BloqueDisponibilidad
        {
            ProfesionalId = profesional.Id,
            Dia = DayOfWeek.Monday,
            HoraInicio = TimeSpan.Parse("09:00"),
            HoraFin = TimeSpan.Parse("12:00")
        });
        await db.SaveChangesAsync();

        var controller = new DisponibilidadController(db);
        var resultado = await controller.CrearBloque(new BloqueDisponibilidadFormModel
        {
            ProfesionalId = profesional.Id,
            Dia = DayOfWeek.Monday,
            HoraInicio = TimeSpan.Parse("11:00"),
            HoraFin = TimeSpan.Parse("13:00")
        });

        Assert.IsType<ViewResult>(resultado);
        Assert.Equal(1, await db.Bloques.CountAsync());
        Assert.Contains(
            controller.ModelState.Values.SelectMany(v => v.Errors),
            error => error.ErrorMessage.Contains("traslapa", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CrearBloque_acepta_horarios_contiguos()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = await CrearBaseAsync(connection);
        var profesional = await CrearProfesionalAsync(db);
        db.Bloques.Add(new BloqueDisponibilidad
        {
            ProfesionalId = profesional.Id,
            Dia = DayOfWeek.Monday,
            HoraInicio = TimeSpan.Parse("09:00"),
            HoraFin = TimeSpan.Parse("12:00")
        });
        await db.SaveChangesAsync();

        var controller = new DisponibilidadController(db);
        var resultado = await controller.CrearBloque(new BloqueDisponibilidadFormModel
        {
            ProfesionalId = profesional.Id,
            Dia = DayOfWeek.Monday,
            HoraInicio = TimeSpan.Parse("12:00"),
            HoraFin = TimeSpan.Parse("13:00")
        });

        Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(2, await db.Bloques.CountAsync());
    }

    private static async Task<AppDbContext> CrearBaseAsync(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return db;
    }

    private static async Task<Profesional> CrearProfesionalAsync(AppDbContext db)
    {
        var especialidad = new Especialidad { Nombre = "Medicina general" };
        db.Especialidades.Add(especialidad);
        await db.SaveChangesAsync();

        var profesional = new Profesional
        {
            Nombre = "Profesional de prueba",
            EspecialidadId = especialidad.Id
        };
        db.Profesionales.Add(profesional);
        await db.SaveChangesAsync();
        return profesional;
    }
}
