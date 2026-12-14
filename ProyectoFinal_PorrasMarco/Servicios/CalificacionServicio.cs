using Microsoft.EntityFrameworkCore;
using ProyectoFinal_PorrasMarco.Data;
using ProyectoFinal_PorrasMarco.Models;
using ProyectoFinal_PorrasMarco.ViewModels;

namespace ProyectoFinal_PorrasMarco.Servicios;

public sealed record NotaCapturada(int MatriculaId, string? Valor);

public class CalificacionServicio
{
    private readonly ApplicationDbContext _db;

    public CalificacionServicio(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ResultadoOperacion> GuardarDocenteAsync(string usuarioDocenteId, int cursoId, IReadOnlyList<NotaCapturada> notas)
    {
        var curso = await _db.Cursos.Include(item => item.Docente)
            .FirstOrDefaultAsync(item => item.Id == cursoId && item.Activo && item.Docente != null && item.Docente.Activo && item.Docente.UsuarioId == usuarioDocenteId);
        if (curso is null)
        {
            return ResultadoOperacion.Fallo("Acceso no autorizado.");
        }

        var activas = await _db.Matriculas.Include(item => item.Calificacion)
            .Where(item => item.CursoId == curso.Id && item.Estado == EstadoMatricula.Activa)
            .ToListAsync();
        if (activas.Count == 0)
        {
            return ResultadoOperacion.Fallo("No hay estudiantes activos en el curso. No se guardó ninguna calificación.");
        }

        var porId = activas.ToDictionary(item => item.Id);
        var conValor = notas.Where(item => !string.IsNullOrWhiteSpace(item.Valor)).ToList();
        if (conValor.Count == 0)
        {
            return ResultadoOperacion.Fallo("Ingrese al menos una calificación. No se guardó ninguna.");
        }

        if (conValor.GroupBy(item => item.MatriculaId).Any(grupo => grupo.Count() > 1))
        {
            return ResultadoOperacion.Fallo("Hay calificaciones repetidas para el mismo estudiante. No se guardó ninguna calificación.");
        }

        var errores = new List<ErrorCampo>();
        var cambios = new List<(Matricula Matricula, decimal Valor)>();
        foreach (var nota in conValor)
        {
            if (!porId.ContainsKey(nota.MatriculaId))
            {
                errores.Add(new ErrorCampo(nameof(NotaCapturada.Valor), "El estudiante no pertenece al curso o no está activo. No se guardó ninguna calificación."));
                continue;
            }

            if (!EscalaNota.TryParse(nota.Valor, out var valor, out var error))
            {
                errores.Add(new ErrorCampo(nameof(NotaCapturada.Valor), error + " No se guardó ninguna calificación."));
                continue;
            }

            cambios.Add((porId[nota.MatriculaId], valor));
        }

        if (errores.Count > 0)
        {
            return ResultadoOperacion.Fallo(errores, errores[0].Mensaje);
        }

        await using var transaccion = await _db.Database.BeginTransactionAsync();
        var ahora = DateTime.Now;
        foreach (var (matricula, valor) in cambios)
        {
            var anterior = matricula.Calificacion?.Valor;
            if (anterior == valor)
            {
                continue;
            }

            if (matricula.Calificacion is null)
            {
                matricula.Calificacion = new Calificacion
                {
                    MatriculaId = matricula.Id,
                    EscalaReferencia = DatosDemostracion.Escala
                };
            }

            matricula.Calificacion.Valor = valor;
            matricula.Calificacion.EsDatoDemostracion = false;
            matricula.Calificacion.FechaRegistro = ahora;
            matricula.Calificacion.EscalaReferencia = DatosDemostracion.Escala;
            _db.HistorialCalificaciones.Add(new HistorialCalificacion
            {
                MatriculaId = matricula.Id,
                ValorAnterior = anterior,
                ValorNuevo = valor,
                Fecha = ahora,
                UsuarioResponsableId = usuarioDocenteId,
                Justificacion = anterior is null ? "Registro inicial del docente" : "Edición del docente",
                Origen = "Docente"
            });
        }

        await _db.SaveChangesAsync();
        await transaccion.CommitAsync();
        return ResultadoOperacion.Ok("Calificaciones guardadas", curso.Id);
    }

    public async Task<ResultadoOperacion> CorregirAdministradorAsync(string usuarioId, int matriculaId, string? valorTexto, string? justificacion)
    {
        var texto = justificacion?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(texto))
        {
            return ResultadoOperacion.Fallo("La justificación es obligatoria.", "Justificacion");
        }

        if (texto.Length > 500)
        {
            return ResultadoOperacion.Fallo("La justificación admite hasta 500 caracteres.", "Justificacion");
        }

        if (!EscalaNota.TryParse(valorTexto, out var valor, out var error))
        {
            return ResultadoOperacion.Fallo(error + " La calificación anterior se conserva.", "Valor");
        }

        var matricula = await _db.Matriculas.Include(item => item.Calificacion)
            .FirstOrDefaultAsync(item => item.Id == matriculaId);
        if (matricula is null)
        {
            return ResultadoOperacion.Fallo("La matrícula no existe. No se registró una actualización.");
        }

        var anterior = matricula.Calificacion?.Valor;
        if (anterior == valor)
        {
            return ResultadoOperacion.Fallo("La calificación no cambió. No se registró una actualización.", "Valor");
        }

        await using var transaccion = await _db.Database.BeginTransactionAsync();
        var ahora = DateTime.Now;
        if (matricula.Calificacion is null)
        {
            matricula.Calificacion = new Calificacion
            {
                MatriculaId = matricula.Id,
                EscalaReferencia = DatosDemostracion.Escala
            };
        }

        matricula.Calificacion.Valor = valor;
        matricula.Calificacion.EsDatoDemostracion = false;
        matricula.Calificacion.FechaRegistro = ahora;
        matricula.Calificacion.EscalaReferencia = DatosDemostracion.Escala;
        _db.HistorialCalificaciones.Add(new HistorialCalificacion
        {
            MatriculaId = matricula.Id,
            ValorAnterior = anterior,
            ValorNuevo = valor,
            Fecha = ahora,
            UsuarioResponsableId = usuarioId,
            Justificacion = texto,
            Origen = "Administrador"
        });
        await _db.SaveChangesAsync();
        await transaccion.CommitAsync();
        return ResultadoOperacion.Ok("Calificación actualizada", matricula.Id);
    }

    public async Task<List<HistorialFilaVm>> HistorialAsync(int matriculaId)
    {
        var filas = await _db.HistorialCalificaciones.AsNoTracking()
            .Where(item => item.MatriculaId == matriculaId)
            .OrderByDescending(item => item.Fecha)
            .ThenByDescending(item => item.Id)
            .ToListAsync();
        return await FormatearHistorialAsync(filas);
    }

    public async Task<List<HistorialFilaVm>> HistorialRecienteAsync(List<int> matriculas)
    {
        var filas = await _db.HistorialCalificaciones.AsNoTracking()
            .Where(item => matriculas.Contains(item.MatriculaId))
            .OrderByDescending(item => item.Fecha)
            .ThenByDescending(item => item.Id)
            .Take(8)
            .ToListAsync();
        return await FormatearHistorialAsync(filas);
    }

    private async Task<List<HistorialFilaVm>> FormatearHistorialAsync(List<HistorialCalificacion> filas)
    {
        var ids = filas.Select(item => item.UsuarioResponsableId).Distinct().ToList();
        var nombres = await _db.Users.AsNoTracking()
            .Where(usuario => ids.Contains(usuario.Id))
            .ToDictionaryAsync(usuario => usuario.Id, usuario => usuario.NombreCompleto);
        return filas.Select(item => new HistorialFilaVm
        {
            Fecha = item.Fecha,
            Anterior = EscalaNota.Texto(item.ValorAnterior),
            Nuevo = EscalaNota.Texto(item.ValorNuevo),
            Responsable = nombres.TryGetValue(item.UsuarioResponsableId, out var nombre) ? nombre : "Responsable",
            Justificacion = item.Justificacion,
            Origen = item.Origen
        }).ToList();
    }
}
