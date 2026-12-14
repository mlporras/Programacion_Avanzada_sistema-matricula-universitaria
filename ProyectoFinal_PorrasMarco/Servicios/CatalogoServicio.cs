using Microsoft.EntityFrameworkCore;
using ProyectoFinal_PorrasMarco.Data;
using ProyectoFinal_PorrasMarco.ViewModels;

namespace ProyectoFinal_PorrasMarco.Servicios;

public class CatalogoServicio
{
    public const int TamanoPagina = 10;

    private readonly ApplicationDbContext _db;

    public CatalogoServicio(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<OfertaAdministradorVm> ConsultarAsync(
        int? carreraId,
        string? periodo,
        string? texto,
        string? creditos,
        int paginaCarreras,
        int paginaCursos)
    {
        var busqueda = texto?.Trim();
        var carreras = _db.Carreras.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(busqueda))
        {
            carreras = carreras.Where(carrera => carrera.Codigo.Contains(busqueda) || carrera.Nombre.Contains(busqueda));
        }

        var totalCarreras = await carreras.CountAsync();
        var paginaCarrerasValida = PaginaValida(paginaCarreras, totalCarreras);
        var filasCarreras = await carreras
            .OrderBy(carrera => carrera.Nombre)
            .ThenBy(carrera => carrera.Id)
            .Skip((paginaCarrerasValida - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .ToListAsync();

        var cursos = _db.Cursos.AsNoTracking().Include(curso => curso.Carrera).Include(curso => curso.Docente).AsQueryable();
        if (carreraId.HasValue)
        {
            cursos = cursos.Where(curso => curso.CarreraId == carreraId);
        }

        if (!string.IsNullOrWhiteSpace(periodo))
        {
            cursos = cursos.Where(curso => curso.Periodo == periodo);
        }

        if (!string.IsNullOrEmpty(busqueda))
        {
            cursos = cursos.Where(curso => curso.Codigo.Contains(busqueda) || curso.Nombre.Contains(busqueda));
        }

        var creditosNormalizados = creditos?.Trim();
        if (string.Equals(creditosNormalizados, "sin", StringComparison.OrdinalIgnoreCase))
        {
            cursos = cursos.Where(curso => curso.Creditos == null);
        }
        else if (int.TryParse(creditosNormalizados, out var numeroCreditos))
        {
            cursos = cursos.Where(curso => curso.Creditos == numeroCreditos);
        }

        var totalCursos = await cursos.CountAsync();
        var paginaCursosValida = PaginaValida(paginaCursos, totalCursos);
        var filasCursos = await cursos
            .OrderBy(curso => curso.Codigo)
            .ThenBy(curso => curso.Id)
            .Skip((paginaCursosValida - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .ToListAsync();

        var periodos = await _db.Cursos.AsNoTracking().Select(curso => curso.Periodo).Distinct().OrderBy(item => item).ToListAsync();
        var opcionesCreditos = await _db.Cursos.AsNoTracking()
            .Where(curso => curso.Creditos != null)
            .Select(curso => curso.Creditos!.Value)
            .Distinct()
            .OrderBy(item => item)
            .ToListAsync();
        var carrerasFiltro = await _db.Carreras.AsNoTracking()
            .OrderBy(carrera => carrera.Nombre)
            .ThenBy(carrera => carrera.Id)
            .Select(carrera => new CarreraFilaVm
            {
                Id = carrera.Id,
                Codigo = carrera.Codigo,
                Nombre = carrera.Nombre,
                Activa = carrera.Activa,
                EsDemostracion = carrera.EsDatoDemostracion
            })
            .ToListAsync();

        return new OfertaAdministradorVm
        {
            CarreraId = carreraId,
            Periodo = periodo,
            Texto = busqueda,
            Creditos = string.IsNullOrEmpty(creditosNormalizados) ? null : creditosNormalizados,
            Periodos = periodos,
            PaginaCarreras = paginaCarrerasValida,
            TotalCarreras = totalCarreras,
            PaginaCursos = paginaCursosValida,
            TotalCursos = totalCursos,
            OpcionesCreditos = opcionesCreditos,
            CarrerasFiltro = carrerasFiltro,
            Carreras = filasCarreras.Select(carrera => new CarreraFilaVm
            {
                Id = carrera.Id,
                Codigo = carrera.Codigo,
                Nombre = carrera.Nombre,
                Activa = carrera.Activa,
                EsDemostracion = carrera.EsDatoDemostracion
            }).ToList(),
            Cursos = filasCursos.Select(curso => new CursoFilaVm
            {
                Id = curso.Id,
                Codigo = curso.Codigo,
                Nombre = curso.Nombre,
                Carrera = curso.Carrera.Nombre,
                Periodo = curso.Periodo,
                Docente = curso.Docente?.Nombre ?? "Sin docente",
                Activo = curso.Activo,
                EsDemostracion = curso.EsDatoDemostracion,
                Creditos = curso.Creditos
            }).ToList()
        };
    }

    public static int PaginaValida(int solicitada, int total)
    {
        var paginas = total <= 0 ? 1 : (int)Math.Ceiling(total / (double)TamanoPagina);
        if (solicitada < 1)
        {
            return 1;
        }

        return solicitada > paginas ? paginas : solicitada;
    }
}
