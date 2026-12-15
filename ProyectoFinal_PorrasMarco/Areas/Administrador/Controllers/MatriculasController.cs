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
public class MatriculasController : ControladorAplicacion
{
    private readonly ApplicationDbContext _db;
    private readonly ListaCursoServicio _listas;

    public MatriculasController(ApplicationDbContext db, ListaCursoServicio listas)
    {
        _db = db;
        _listas = listas;
    }

    [HttpGet("/administrador/matriculas")]
    public async Task<IActionResult> Index(int? cursoId)
    {
        ViewData["Title"] = "Matrículas";
        ViewData["Nav"] = "matriculas";
        ViewData["Miga"] = "Panel / Matrículas";
        return View(await ArmarAsync(cursoId, new AgregarMatriculaAdminVm()));
    }

    [HttpPost("/administrador/matriculas/{cursoId:int}/agregar")]
    public async Task<IActionResult> Agregar(int cursoId, AgregarMatriculaAdminVm modelo)
    {
        ViewData["Title"] = "Matrículas";
        ViewData["Nav"] = "matriculas";
        ViewData["Miga"] = "Panel / Matrículas";
        modelo.CursoId = cursoId;
        if (!ModelState.IsValid || modelo.EstudianteId is null)
        {
            return View("Index", await ArmarAsync(cursoId, modelo));
        }

        var resultado = await _listas.AgregarAdministradorAsync(UsuarioId, cursoId, modelo.EstudianteId.Value, modelo.Justificacion);
        if (!resultado.Exito)
        {
            CopiarErrores(resultado);
            return View("Index", await ArmarAsync(cursoId, modelo));
        }

        TempData["Mensaje"] = resultado.Mensaje;
        TempData["Detalle"] = resultado.Detalle;
        return RedirectToAction(nameof(Confirmacion), new { cursoId });
    }

    [HttpGet("/administrador/matriculas/{cursoId:int}/remover/{matriculaId:int}")]
    public async Task<IActionResult> Remover(int cursoId, int matriculaId)
    {
        ViewData["Title"] = "Remover matrícula";
        ViewData["Nav"] = "matriculas";
        ViewData["Miga"] = "Matrículas / Remover";
        var curso = await _db.Cursos.AsNoTracking().FirstOrDefaultAsync(item => item.Id == cursoId && item.Activo);
        var matricula = curso is null
            ? null
            : await _db.Matriculas.AsNoTracking().Include(item => item.Estudiante)
                .FirstOrDefaultAsync(item => item.Id == matriculaId && item.CursoId == curso.Id && item.Estado == EstadoMatricula.Activa);
        if (curso is null || matricula is null)
        {
            TempData["Mensaje"] = "El estudiante no tiene una matrícula activa en el curso. La lista no cambió.";
            return RedirectToAction(nameof(Index), new { cursoId });
        }

        return View(new RemoverEstudianteVm
        {
            CursoId = curso.Id,
            MatriculaId = matricula.Id,
            Curso = $"{curso.Codigo} · {curso.Nombre}",
            Estudiante = matricula.Estudiante.Nombre
        });
    }

    [HttpPost("/administrador/matriculas/{cursoId:int}/remover/{matriculaId:int}")]
    public async Task<IActionResult> Remover(int cursoId, int matriculaId, RemoverEstudianteVm modelo)
    {
        ViewData["Title"] = "Remover matrícula";
        ViewData["Nav"] = "matriculas";
        ViewData["Miga"] = "Matrículas / Remover";
        modelo.CursoId = cursoId;
        modelo.MatriculaId = matriculaId;
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var resultado = await _listas.RetirarAdministradorAsync(UsuarioId, cursoId, matriculaId, modelo.Justificacion);
        if (!resultado.Exito)
        {
            CopiarErrores(resultado);
            return View(modelo);
        }

        TempData["Mensaje"] = resultado.Mensaje;
        TempData["Detalle"] = resultado.Detalle;
        return RedirectToAction(nameof(Confirmacion), new { cursoId });
    }

    [HttpGet("/administrador/matriculas/confirmacion")]
    public async Task<IActionResult> Confirmacion(int cursoId)
    {
        ViewData["Title"] = "Matrícula actualizada";
        ViewData["Nav"] = "matriculas";
        ViewData["Miga"] = "Matrículas / Confirmación";
        var curso = await _db.Cursos.AsNoTracking().FirstOrDefaultAsync(item => item.Id == cursoId);
        var detalle = TempData["Detalle"] as string ?? string.Empty;
        var nombre = detalle.Split('|')[0];
        return View(new ConfirmacionListaVm
        {
            CursoId = cursoId,
            Mensaje = TempData["Mensaje"] as string ?? "Matrícula actualizada",
            Estudiante = nombre,
            Curso = curso is null ? string.Empty : $"{curso.Codigo} · {curso.Nombre}"
        });
    }

    private async Task<MatriculasAdminVm> ArmarAsync(int? cursoId, AgregarMatriculaAdminVm formulario)
    {
        var cursos = await _db.Cursos.AsNoTracking()
            .Where(curso => curso.Activo)
            .OrderBy(curso => curso.Codigo)
            .ThenBy(curso => curso.Id)
            .Select(curso => new OpcionFiltroVm { Valor = curso.Id.ToString(), Texto = curso.Codigo + " · " + curso.Nombre })
            .ToListAsync();
        var modelo = new MatriculasAdminVm { CursoId = cursoId, Cursos = cursos };
        if (!cursoId.HasValue)
        {
            return modelo;
        }

        var curso = await _db.Cursos.AsNoTracking().FirstOrDefaultAsync(item => item.Id == cursoId && item.Activo);
        if (curso is null)
        {
            modelo.CursoId = null;
            return modelo;
        }

        modelo.Curso = $"{curso.Codigo} · {curso.Nombre}";
        modelo.Activos = await _db.Matriculas.AsNoTracking()
            .Where(matricula => matricula.CursoId == curso.Id && matricula.Estado == EstadoMatricula.Activa)
            .OrderBy(matricula => matricula.Estudiante.Nombre)
            .Select(matricula => new EstudianteListaVm
            {
                MatriculaId = matricula.Id,
                Nombre = matricula.Estudiante.Nombre,
                Correo = matricula.Estudiante.Usuario.Email ?? string.Empty
            })
            .ToListAsync();
        var idsActivos = await _db.Matriculas.AsNoTracking()
            .Where(matricula => matricula.CursoId == curso.Id && matricula.Estado == EstadoMatricula.Activa)
            .Select(matricula => matricula.EstudianteId)
            .ToListAsync();
        modelo.Disponibles = await _db.Estudiantes.AsNoTracking()
            .Where(estudiante => estudiante.Activo && !idsActivos.Contains(estudiante.Id))
            .OrderBy(estudiante => estudiante.Nombre)
            .Select(estudiante => new EstudianteOpcionVm { Id = estudiante.Id, Nombre = estudiante.Nombre })
            .ToListAsync();
        formulario.CursoId = curso.Id;
        ViewData["Formulario"] = formulario;
        return modelo;
    }
}
