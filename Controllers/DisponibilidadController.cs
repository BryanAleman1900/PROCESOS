using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sigca.Models;

namespace Sigca.Controllers;

// HU-02 (Jimmy): profesionales, especialidades y bloques; rechazar traslapes.
// Solo Coordinación modifica; el resto de roles solo consulta.
[Authorize(Roles = Roles.Coordinacion)]
public class DisponibilidadController : Controller
{
    // TODO: listar profesionales/bloques, crear, editar, eliminar y validar traslapes
    public IActionResult Index() => View();
}
