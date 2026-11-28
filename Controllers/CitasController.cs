using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sigca.Models;

namespace Sigca.Controllers;

// HU-04 (Bryan): agendar cita en franja libre; rechazar si ya está ocupada.
// Validar contra BloqueDisponibilidad y contra Citas existentes (estado != Cancelada).
[Authorize(Roles = Roles.Recepcion)]
public class CitasController : Controller
{
    // TODO: listado de citas, formulario de creación, regla de no doble reserva
    public IActionResult Index() => View();
}
