using Sigca.Models;
using Xunit;

namespace Sigca.Tests;

public class BloqueDisponibilidadRulesTests
{
    [Fact]
    public void HayTraslape_detecta_interseccion_del_mismo_profesional_y_dia()
    {
        var bloques = new[]
        {
            CrearBloque(profesionalId: 1, DayOfWeek.Monday, "09:00", "12:00")
        };

        var resultado = BloqueDisponibilidadRules.HayTraslape(
            bloques, 1, DayOfWeek.Monday, TimeSpan.Parse("11:00"), TimeSpan.Parse("13:00"));

        Assert.True(resultado);
    }

    [Fact]
    public void HayTraslape_permite_bloques_contiguos()
    {
        var bloques = new[]
        {
            CrearBloque(profesionalId: 1, DayOfWeek.Monday, "09:00", "12:00")
        };

        var resultado = BloqueDisponibilidadRules.HayTraslape(
            bloques, 1, DayOfWeek.Monday, TimeSpan.Parse("12:00"), TimeSpan.Parse("13:00"));

        Assert.False(resultado);
    }

    [Fact]
    public void HayTraslape_ignora_otro_profesional_y_dia()
    {
        var bloques = new[]
        {
            CrearBloque(profesionalId: 2, DayOfWeek.Monday, "09:00", "12:00"),
            CrearBloque(profesionalId: 1, DayOfWeek.Tuesday, "09:00", "12:00")
        };

        var resultado = BloqueDisponibilidadRules.HayTraslape(
            bloques, 1, DayOfWeek.Monday, TimeSpan.Parse("10:00"), TimeSpan.Parse("11:00"));

        Assert.False(resultado);
    }

    [Fact]
    public void HayTraslape_al_editar_ignora_el_bloque_actual()
    {
        var bloques = new[]
        {
            new BloqueDisponibilidad
            {
                Id = 7,
                ProfesionalId = 1,
                Dia = DayOfWeek.Monday,
                HoraInicio = TimeSpan.Parse("09:00"),
                HoraFin = TimeSpan.Parse("12:00")
            }
        };

        var resultado = BloqueDisponibilidadRules.HayTraslape(
            bloques, 1, DayOfWeek.Monday, TimeSpan.Parse("10:00"), TimeSpan.Parse("13:00"), bloqueIdExcluir: 7);

        Assert.False(resultado);
    }

    [Theory]
    [InlineData("09:00", "09:00")]
    [InlineData("10:00", "09:00")]
    [InlineData("-01:00", "09:00")]
    [InlineData("09:00", "1.01:00:00")]
    public void EsRangoValido_rechaza_horas_invalidas(string inicio, string fin)
    {
        Assert.False(BloqueDisponibilidadRules.EsRangoValido(TimeSpan.Parse(inicio), TimeSpan.Parse(fin)));
    }

    private static BloqueDisponibilidad CrearBloque(int profesionalId, DayOfWeek dia, string inicio, string fin) =>
        new()
        {
            ProfesionalId = profesionalId,
            Dia = dia,
            HoraInicio = TimeSpan.Parse(inicio),
            HoraFin = TimeSpan.Parse(fin)
        };
}
