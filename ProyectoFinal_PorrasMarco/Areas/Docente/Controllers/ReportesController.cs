using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_PorrasMarco.Data;
using ProyectoFinal_PorrasMarco.Models;
using ProyectoFinal_PorrasMarco.ViewModels;

namespace ProyectoFinal_PorrasMarco.Areas.Docente.Controllers;

[Area("Docente")]
[Authorize(Roles = RolesSistema.Docente)]
public class ReportesController : ControladorAplicacion
{
    private readonly ApplicationDbContext _db;

    public ReportesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("/docente/reportes")]
    public async Task<IActionResult> Index(int? cursoId, string? periodo)
    {
        ViewData["Title"] = "Reporte de calificaciones";
        ViewData["Nav"] = "reportes";
        ViewData["Miga"] = "Mis cursos / Reportes";
        var cursos = await _db.Cursos.AsNoTracking()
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
        if (cursos.Count == 0)
        {
            return View("SinCursos");
        }

        if (cursoId.HasValue && cursos.All(curso => curso.Id != cursoId))
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("/Areas/Docente/Views/Cursos/Denegado.cshtml");
        }

        var periodos = await _db.Cursos.AsNoTracking().Select(curso => curso.Periodo).Distinct().OrderBy(item => item).ToListAsync();
        var modelo = new ReporteDocenteVm
        {
            CursoId = cursoId,
            Periodo = periodo,
            Cursos = cursos,
            Periodos = periodos,
            Vacio = true
        };
        if (!cursoId.HasValue)
        {
            return View(modelo);
        }

        var curso = cursos.Single(item => item.Id == cursoId);
        var periodoConsulta = string.IsNullOrWhiteSpace(periodo) ? curso.Periodo : periodo.Trim();
        modelo.Periodo = periodoConsulta;
        modelo.Curso = $"{curso.Codigo} · {curso.Nombre}";
        var filas = await _db.Matriculas.AsNoTracking()
            .Where(matricula => matricula.CursoId == curso.Id && matricula.Periodo == periodoConsulta && matricula.Calificacion != null && matricula.Calificacion.Valor != null)
            .OrderBy(matricula => matricula.Estudiante.Nombre)
            .ThenBy(matricula => matricula.Id)
            .Select(matricula => new NotaFilaVm
            {
                MatriculaId = matricula.Id,
                Estudiante = matricula.Estudiante.Nombre,
                Correo = matricula.Estudiante.Usuario.Email ?? string.Empty,
                Valor = matricula.Calificacion!.Valor,
                EsDemostracion = matricula.Calificacion.EsDatoDemostracion,
                Estado = matricula.Estado == EstadoMatricula.Activa ? "Activa" : "Retirada"
            })
            .ToListAsync();
        modelo.Filas = filas;
        modelo.Vacio = filas.Count == 0;
        return View(modelo);
    }
}
