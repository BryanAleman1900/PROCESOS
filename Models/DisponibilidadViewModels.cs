using System.ComponentModel.DataAnnotations;

namespace Sigca.Models;

public class DisponibilidadIndexViewModel
{
    public List<Profesional> Profesionales { get; set; } = new();
    public List<Especialidad> Especialidades { get; set; } = new();
}

public class ProfesionalFormModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
    public string Nombre { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una especialidad.")]
    public int EspecialidadId { get; set; }
}

public class BloqueDisponibilidadFormModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un profesional.")]
    public int ProfesionalId { get; set; }

    [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Seleccione un día válido.")]
    public DayOfWeek Dia { get; set; }

    [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
    public TimeSpan? HoraInicio { get; set; }

    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    public TimeSpan? HoraFin { get; set; }
}
