using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_PorrasMarco.Data;
using ProyectoFinal_PorrasMarco.Models;
using ProyectoFinal_PorrasMarco.Servicios;
using ProyectoFinal_PorrasMarco.ViewModels;

namespace ProyectoFinal_PorrasMarco.Areas.Docente.Controllers;

[Area("Docente")]
[Authorize(Roles = RolesSistema.Docente)]
public class CalificacionesController : ControladorAplicacion
{
    private readonly ApplicationDbContext _db;
    private readonly CalificacionServicio _calificaciones;

    public CalificacionesController(ApplicationDbContext db, CalificacionServicio calificaciones)
    {
        _db = db;
        _calificaciones = calificaciones;
    }

    [HttpGet("/docente/calificaciones")]
    public async Task<IActionResult> Index(int? cursoId)
    {
        ViewData["Title"] = "Calificaciones";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Mis cursos / Calificaciones";
        var cursos = await CursosPropiosAsync();
        if (cursos.Count == 0)
        {
            return View("SinCursos");
        }

        if (!cursoId.HasValue)
        {
            return View(new CalificacionesDocenteVm { Seleccion = true, Cursos = cursos });
        }

        if (cursos.All(curso => curso.Id != cursoId))
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("/Areas/Docente/Views/Cursos/Denegado.cshtml");
        }

        return View(await ArmarAsync(cursoId.Value, cursos));
    }

    [HttpPost("/docente/calificaciones")]
    public async Task<IActionResult> Guardar(int cursoId, List<NotaEntradaVm> notas)
    {
        ViewData["Title"] = "Calificaciones";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Mis cursos / Calificaciones";
        var cursos = await CursosPropiosAsync();
        if (cursos.Count == 0)
        {
            return View("SinCursos");
        }

        if (cursos.All(curso => curso.Id != cursoId))
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("/Areas/Docente/Views/Cursos/Denegado.cshtml");
        }

        var resultado = await _calificaciones.GuardarDocenteAsync(
            UsuarioId,
            cursoId,
            notas.Select(nota => new NotaCapturada(nota.MatriculaId, nota.Valor)).ToList());
        if (!resultado.Exito)
        {
            if (resultado.Mensaje.Contains("Acceso no autorizado", StringComparison.Ordinal))
            {
                Response.StatusCode = StatusCodes.Status403Forbidden;
                return View("/Areas/Docente/Views/Cursos/Denegado.cshtml");
            }

            CopiarErrores(resultado);
            return View("Index", await ArmarAsync(cursoId, cursos));
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Guardadas), new { cursoId });
    }

    [HttpGet("/docente/calificaciones/guardadas")]
    public async Task<IActionResult> Guardadas(int cursoId)
    {
        ViewData["Title"] = "Calificaciones guardadas";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Calificaciones / Confirmación";
        var cursos = await CursosPropiosAsync();
        if (cursos.All(curso => curso.Id != cursoId))
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("/Areas/Docente/Views/Cursos/Denegado.cshtml");
        }

        var modelo = await ArmarAsync(cursoId, cursos);
        ViewData["Mensaje"] = TempData["Mensaje"] as string ?? "Calificaciones guardadas";
        var ids = modelo.Filas.Select(fila => fila.MatriculaId).ToList();
        ViewData["Historial"] = await _calificaciones.HistorialRecienteAsync(ids);
        return View(modelo);
    }

    private async Task<List<CursoDocenteFilaVm>> CursosPropiosAsync() =>
        await _db.Cursos.AsNoTracking()
            .Where(curso => curso.Activo && curso.Docente != null && curso.Docente.UsuarioId == UsuarioId)
            .OrderBy(curso => curso.Codigo)
            .ThenBy(curso => curso.Id)
            .Select(curso => new CursoDocenteFilaVm
            {
                Id = curso.Id,
                Codigo = curso.Codigo,
                Nombre = curso.Nombre,
                Periodo = curso.Periodo,
                Estudiantes = curso.Matriculas.Count(matricula => matricula.Estado == EstadoMatricula.Activa)
            })
            .ToListAsync();

    private async Task<CalificacionesDocenteVm> ArmarAsync(int cursoId, List<CursoDocenteFilaVm> cursos)
    {
        var curso = cursos.Single(item => item.Id == cursoId);
        var filas = await _db.Matriculas.AsNoTracking()
            .Where(matricula => matricula.CursoId == cursoId && matricula.Estado == EstadoMatricula.Activa)
            .OrderBy(matricula => matricula.Estudiante.Nombre)
            .ThenBy(matricula => matricula.Id)
            .Select(matricula => new NotaFilaVm
            {
                MatriculaId = matricula.Id,
                Estudiante = matricula.Estudiante.Nombre,
                Correo = matricula.Estudiante.Usuario.Email ?? string.Empty,
                Valor = matricula.Calificacion != null ? matricula.Calificacion.Valor : null,
                EsDemostracion = matricula.Calificacion != null && matricula.Calificacion.EsDatoDemostracion
            })
            .ToListAsync();
        return new CalificacionesDocenteVm
        {
            CursoId = curso.Id,
            Curso = $"{curso.Codigo} · {curso.Nombre}",
            Periodo = curso.Periodo,
            Cursos = cursos,
            Filas = filas
        };
    }
}
