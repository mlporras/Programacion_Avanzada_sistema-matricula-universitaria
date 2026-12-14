using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_PorrasMarco.Data;
using ProyectoFinal_PorrasMarco.Models;
using ProyectoFinal_PorrasMarco.Servicios;
using ProyectoFinal_PorrasMarco.ViewModels;

namespace ProyectoFinal_PorrasMarco.Areas.Administrador.Controllers;

[Area("Administrador")]
[Authorize(Roles = RolesSistema.Administrador)]
public class CalificacionesController : ControladorAplicacion
{
    private readonly ApplicationDbContext _db;
    private readonly CalificacionServicio _calificaciones;

    public CalificacionesController(ApplicationDbContext db, CalificacionServicio calificaciones)
    {
        _db = db;
        _calificaciones = calificaciones;
    }

    [HttpGet("/administrador/calificaciones")]
    public async Task<IActionResult> Index(int? carreraId, int? cursoId, int? docenteId, int? estudianteId, string? periodo)
    {
        ViewData["Title"] = "Calificaciones";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Panel / Calificaciones";
        return View(await ConsultarAsync(carreraId, cursoId, docenteId, estudianteId, periodo));
    }

    [HttpGet("/administrador/calificaciones/{matriculaId:int}/corregir")]
    public async Task<IActionResult> Corregir(int matriculaId)
    {
        ViewData["Title"] = "Corregir calificación";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Calificaciones / Corregir";
        var modelo = await CargarCorreccionAsync(matriculaId);
        if (modelo is null)
        {
            return NotFound();
        }

        return View(modelo);
    }

    [HttpPost("/administrador/calificaciones/{matriculaId:int}/corregir")]
    public async Task<IActionResult> Corregir(int matriculaId, CorreccionNotaVm modelo)
    {
        ViewData["Title"] = "Corregir calificación";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Calificaciones / Corregir";
        var actual = await CargarCorreccionAsync(matriculaId);
        if (actual is null)
        {
            return NotFound();
        }

        actual.Valor = modelo.Valor;
        actual.Justificacion = modelo.Justificacion;
        if (!ModelState.IsValid)
        {
            return View(actual);
        }

        var resultado = await _calificaciones.CorregirAdministradorAsync(UsuarioId, matriculaId, modelo.Valor, modelo.Justificacion);
        if (!resultado.Exito)
        {
            CopiarErrores(resultado);
            actual.Historial = await _calificaciones.HistorialAsync(matriculaId);
            return View(actual);
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Actualizada), new { matriculaId });
    }

    [HttpGet("/administrador/calificaciones/{matriculaId:int}/actualizada")]
    public async Task<IActionResult> Actualizada(int matriculaId)
    {
        ViewData["Title"] = "Calificación actualizada";
        ViewData["Nav"] = "calificaciones";
        ViewData["Miga"] = "Calificaciones / Confirmación";
        var modelo = await CargarCorreccionAsync(matriculaId);
        if (modelo is null)
        {
            return NotFound();
        }

        ViewData["Mensaje"] = TempData["Mensaje"] as string ?? "Calificación actualizada";
        return View(modelo);
    }

    private async Task<CalificacionesAdminVm> ConsultarAsync(int? carreraId, int? cursoId, int? docenteId, int? estudianteId, string? periodo)
    {
        var consulta = _db.Calificaciones.AsNoTracking()
            .Include(item => item.Matricula).ThenInclude(matricula => matricula.Estudiante)
            .Include(item => item.Matricula).ThenInclude(matricula => matricula.Curso).ThenInclude(curso => curso.Carrera)
            .Include(item => item.Matricula).ThenInclude(matricula => matricula.Curso).ThenInclude(curso => curso.Docente)
            .AsQueryable();
        if (carreraId.HasValue)
        {
            consulta = consulta.Where(item => item.Matricula.Curso.CarreraId == carreraId);
        }

        if (cursoId.HasValue)
        {
            consulta = consulta.Where(item => item.Matricula.CursoId == cursoId);
        }

        if (docenteId.HasValue)
        {
            consulta = consulta.Where(item => item.Matricula.Curso.DocenteId == docenteId);
        }

        if (estudianteId.HasValue)
        {
            consulta = consulta.Where(item => item.Matricula.EstudianteId == estudianteId);
        }

        if (!string.IsNullOrWhiteSpace(periodo))
        {
            var texto = periodo.Trim();
            consulta = consulta.Where(item => item.Matricula.Periodo == texto || item.Matricula.Curso.Periodo == texto);
        }

        var filas = await consulta
            .OrderBy(item => item.Matricula.Curso.Codigo)
            .ThenBy(item => item.Matricula.Estudiante.Nombre)
            .ThenBy(item => item.Id)
            .ToListAsync();
        var periodos = await _db.Cursos.AsNoTracking().Select(curso => curso.Periodo).Distinct().OrderBy(item => item).ToListAsync();
        return new CalificacionesAdminVm
        {
            CarreraId = carreraId,
            CursoId = cursoId,
            DocenteId = docenteId,
            EstudianteId = estudianteId,
            Periodo = periodo,
            SinResultados = filas.Count == 0,
            Filas = filas.Select(item => new CalificacionInstitucionalFilaVm
            {
                MatriculaId = item.MatriculaId,
                Carrera = item.Matricula.Curso.Carrera.Nombre,
                Curso = $"{item.Matricula.Curso.Codigo} · {item.Matricula.Curso.Nombre}",
                Docente = item.Matricula.Curso.Docente?.Nombre ?? "Sin docente",
                Estudiante = item.Matricula.Estudiante.Nombre,
                Periodo = item.Matricula.Periodo,
                Valor = item.Valor,
                EsDemostracion = item.EsDatoDemostracion
            }).ToList(),
            Carreras = await _db.Carreras.AsNoTracking().OrderBy(carrera => carrera.Nombre).ThenBy(carrera => carrera.Id)
                .Select(carrera => new OpcionFiltroVm { Valor = carrera.Id.ToString(), Texto = carrera.Nombre }).ToListAsync(),
            Cursos = await _db.Cursos.AsNoTracking().OrderBy(curso => curso.Codigo).ThenBy(curso => curso.Id)
                .Select(curso => new OpcionFiltroVm { Valor = curso.Id.ToString(), Texto = curso.Codigo + " · " + curso.Nombre }).ToListAsync(),
            Docentes = await _db.Docentes.AsNoTracking().OrderBy(docente => docente.Nombre).ThenBy(docente => docente.Id)
                .Select(docente => new OpcionFiltroVm { Valor = docente.Id.ToString(), Texto = docente.Nombre }).ToListAsync(),
            Estudiantes = await _db.Estudiantes.AsNoTracking().OrderBy(estudiante => estudiante.Nombre).ThenBy(estudiante => estudiante.Id)
                .Select(estudiante => new OpcionFiltroVm { Valor = estudiante.Id.ToString(), Texto = estudiante.Nombre }).ToListAsync(),
            Periodos = periodos
        };
    }

    private async Task<CorreccionNotaVm?> CargarCorreccionAsync(int matriculaId)
    {
        var matricula = await _db.Matriculas.AsNoTracking()
            .Include(item => item.Estudiante)
            .Include(item => item.Curso)
            .Include(item => item.Calificacion)
            .FirstOrDefaultAsync(item => item.Id == matriculaId);
        if (matricula is null)
        {
            return null;
        }

        return new CorreccionNotaVm
        {
            MatriculaId = matricula.Id,
            Curso = $"{matricula.Curso.Codigo} · {matricula.Curso.Nombre}",
            Estudiante = matricula.Estudiante.Nombre,
            Periodo = matricula.Periodo,
            ValorActual = EscalaNota.Texto(matricula.Calificacion?.Valor),
            EsDemostracion = matricula.Calificacion?.EsDatoDemostracion == true,
            Historial = await _calificaciones.HistorialAsync(matricula.Id)
        };
    }
}
