namespace Sigca.Models;

public static class BloqueDisponibilidadRules
{
    public static bool EsRangoValido(TimeSpan horaInicio, TimeSpan horaFin) =>
        horaInicio >= TimeSpan.Zero &&
        horaFin <= TimeSpan.FromDays(1) &&
        horaInicio < horaFin;

    public static bool HayTraslape(
        IEnumerable<BloqueDisponibilidad> bloques,
        int profesionalId,
        DayOfWeek dia,
        TimeSpan horaInicio,
        TimeSpan horaFin,
        int? bloqueIdExcluir = null) =>
        bloques.Any(b =>
            b.Id != bloqueIdExcluir &&
            b.ProfesionalId == profesionalId &&
            b.Dia == dia &&
            horaInicio < b.HoraFin &&
            b.HoraInicio < horaFin);
}
