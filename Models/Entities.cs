namespace Sigca.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Rol { get; set; } = Roles.Recepcion;
}

public class Especialidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

public class Profesional
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int EspecialidadId { get; set; }
    public Especialidad? Especialidad { get; set; }
    public List<BloqueDisponibilidad> Bloques { get; set; } = new();
}

// HU-02: bloques semanales de disponibilidad (no deben traslaparse por profesional)
public class BloqueDisponibilidad
{
    public int Id { get; set; }
    public int ProfesionalId { get; set; }
    public Profesional? Profesional { get; set; }
    public DayOfWeek Dia { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}

// HU-03
public class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Email { get; set; } = "";
}

// HU-04 / HU-05
public class Cita
{
    public int Id { get; set; }
    public int ProfesionalId { get; set; }
    public Profesional? Profesional { get; set; }
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Estado { get; set; } = "Programada"; // Programada | Cancelada
    public int CreadaPorId { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public int? ModificadaPorId { get; set; }
    public DateTime? FechaModificacion { get; set; }
}

public class LoginViewModel
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El correo es obligatorio")]
    public string Email { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "La contraseña es obligatoria")]
    public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
