using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sigca.Models;

namespace Sigca.Controllers;

// HU-03 (Bryan): registrar pacientes con datos mínimos; avisar si falta un dato obligatorio.
[Authorize(Roles = Roles.Recepcion)]
public class PacientesController : Controller
{
    // TODO: listado + formulario de alta con validaciones
    public IActionResult Index() => View();
}
