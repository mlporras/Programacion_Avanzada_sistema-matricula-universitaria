using System.ComponentModel.DataAnnotations;
using ProyectoFinal_PorrasMarco.Models;

namespace ProyectoFinal_PorrasMarco.ViewModels;

public class UsuarioFilaVm
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class UsuarioCreadoVm
{
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? Mensaje { get; set; }
    public string? Detalle { get; set; }
}

public class PanelAdministradorVm
{
    public int Usuarios { get; set; }
    public int CursosActivos { get; set; }
    public int MatriculasActivas { get; set; }
}

public class CarreraFilaVm
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; }
    public bool EsDemostracion { get; set; }
}

public class CursoFilaVm
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public bool EsDemostracion { get; set; }
    public int? Creditos { get; set; }
}

public class OfertaAdministradorVm
{
    public int? CarreraId { get; set; }
    public string? Periodo { get; set; }
    public List<CarreraFilaVm> Carreras { get; set; } = [];
    public List<CursoFilaVm> Cursos { get; set; } = [];
    public List<string> Periodos { get; set; } = [];
    public string? Texto { get; set; }
    public string? Creditos { get; set; }
    public int PaginaCarreras { get; set; } = 1;
    public int TotalCarreras { get; set; }
    public int PaginaCursos { get; set; } = 1;
    public int TotalCursos { get; set; }
    public List<int> OpcionesCreditos { get; set; } = [];
    public List<CarreraFilaVm> CarrerasFiltro { get; set; } = [];
}

public class ConfirmacionCarreraVm
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? Mensaje { get; set; }
}

public class ConfirmacionCursoVm
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
    public string? Mensaje { get; set; }
    public string? Detalle { get; set; }
}

public class PanelEstudianteVm
{
    public string Carrera { get; set; } = "Sin carrera seleccionada";
    public int CursosActivos { get; set; }
}

public class CursoOfertaFilaVm
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Docente { get; set; } = "Sin docente asignado";
    public bool YaMatriculado { get; set; }
}

public class PeriodoOpcionVm
{
    public string Codigo { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
}

public class OfertaEstudianteVm
{
    public bool SinCarrera { get; set; }
    public string Carrera { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string PeriodoEtiqueta { get; set; } = string.Empty;
    public List<PeriodoOpcionVm> Periodos { get; set; } = [];
    public List<CursoOfertaFilaVm> Cursos { get; set; } = [];
}

public class DetalleCursoDisponibleVm
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
    public string? Creditos { get; set; }
    public bool YaMatriculado { get; set; }
    public string? Error { get; set; }
    public string PeriodoConsulta { get; set; } = string.Empty;
}

public class CursoMatriculadoFilaVm
{
    public int MatriculaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}

public class MisCursosVm
{
    public List<CursoMatriculadoFilaVm> Activos { get; set; } = [];
    public List<CursoMatriculadoFilaVm> Retiros { get; set; } = [];
}

public class DetalleMatriculaVm
{
    public int MatriculaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? Creditos { get; set; }
    public string? Mensaje { get; set; }
    public string? Detalle { get; set; }
}

public class FilaReporteVm
{
    public string Curso { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
    public bool EsDemostracion { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class ReportePersonalVm
{
    public string Periodo { get; set; } = string.Empty;
    public List<string> Periodos { get; set; } = [];
    public bool Vacio { get; set; }
    public string Escala { get; set; } = string.Empty;
    public List<FilaReporteVm> Filas { get; set; } = [];
}

public class CursoDocenteFilaVm
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public int Estudiantes { get; set; }
}

public class ConfirmacionListaVm
{
    public int CursoId { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string Estudiante { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
}

public class EstudianteListaVm
{
    public int MatriculaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}

public class EstudianteOpcionVm
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class ListaEstudiantesVm
{
    public int CursoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public List<EstudianteListaVm> Estudiantes { get; set; } = [];
}

public class JustificacionEstudianteVm
{
    public int CursoId { get; set; }
    public string Curso { get; set; } = string.Empty;
    public int? EstudianteId { get; set; }
    [Required(ErrorMessage = "La justificación es obligatoria.")]
    public string Justificacion { get; set; } = string.Empty;
    public List<EstudianteOpcionVm> Opciones { get; set; } = [];
}

public class RemoverEstudianteVm
{
    public int CursoId { get; set; }
    public int MatriculaId { get; set; }
    public string Curso { get; set; } = string.Empty;
    public string Estudiante { get; set; } = string.Empty;
    [Required(ErrorMessage = "La justificación es obligatoria.")]
    public string Justificacion { get; set; } = string.Empty;
}

public class MovimientoFilaVm
{
    public DateTime Fecha { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
    public string Estudiante { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public string Justificacion { get; set; } = string.Empty;
    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
}

public class DetalleCursoDocenteVm
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public int Estudiantes { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class PaginadorVm
{
    public int Pagina { get; set; } = 1;
    public int Total { get; set; }
    public int Tamano { get; set; } = 10;
    public string Ruta { get; set; } = string.Empty;
    public string Parametro { get; set; } = "pagina";
    public string Etiqueta { get; set; } = "resultados";
    public Dictionary<string, string?> Consulta { get; set; } = [];
}

public class OpcionFiltroVm
{
    public string Valor { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
}

public class CampoFiltroVm
{
    public string Nombre { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
    public string? Valor { get; set; }
    public string Vacio { get; set; } = "Todos";
    public bool Texto { get; set; }
    public List<OpcionFiltroVm> Opciones { get; set; } = [];
}

public class BarraFiltrosVm
{
    public string Accion { get; set; } = string.Empty;
    public string? AjaxLista { get; set; }
    public string Id { get; set; } = "filtros";
    public string? Limpiar { get; set; }
    public List<CampoFiltroVm> Campos { get; set; } = [];
    public List<CampoFiltroVm> Ocultos { get; set; } = [];
}

public class NotaFilaVm
{
    public int MatriculaId { get; set; }
    public string Estudiante { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
    public bool EsDemostracion { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class CalificacionesDocenteVm
{
    public int CursoId { get; set; }
    public string Curso { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string Escala { get; set; } = DatosDemostracion.Escala;
    public bool Seleccion { get; set; }
    public List<NotaFilaVm> Filas { get; set; } = [];
    public List<CursoDocenteFilaVm> Cursos { get; set; } = [];
}

public class NotaEntradaVm
{
    public int MatriculaId { get; set; }
    public string? Valor { get; set; }
}

public class HistorialFilaVm
{
    public DateTime Fecha { get; set; }
    public string Anterior { get; set; } = string.Empty;
    public string Nuevo { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public string Justificacion { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
}

public class ReporteDocenteVm
{
    public int? CursoId { get; set; }
    public string? Periodo { get; set; }
    public string Curso { get; set; } = string.Empty;
    public bool Vacio { get; set; } = true;
    public List<CursoDocenteFilaVm> Cursos { get; set; } = [];
    public List<string> Periodos { get; set; } = [];
    public List<NotaFilaVm> Filas { get; set; } = [];
}

public class CalificacionInstitucionalFilaVm
{
    public int MatriculaId { get; set; }
    public string Carrera { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
    public string Estudiante { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
    public bool EsDemostracion { get; set; }
}

public class CalificacionesAdminVm
{
    public int? CarreraId { get; set; }
    public int? CursoId { get; set; }
    public int? DocenteId { get; set; }
    public int? EstudianteId { get; set; }
    public string? Periodo { get; set; }
    public bool SinResultados { get; set; }
    public List<CalificacionInstitucionalFilaVm> Filas { get; set; } = [];
    public List<OpcionFiltroVm> Carreras { get; set; } = [];
    public List<OpcionFiltroVm> Cursos { get; set; } = [];
    public List<OpcionFiltroVm> Docentes { get; set; } = [];
    public List<OpcionFiltroVm> Estudiantes { get; set; } = [];
    public List<string> Periodos { get; set; } = [];
}

public class CorreccionNotaVm
{
    public int MatriculaId { get; set; }
    public string Curso { get; set; } = string.Empty;
    public string Estudiante { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public string ValorActual { get; set; } = string.Empty;
    public bool EsDemostracion { get; set; }

    [Required(ErrorMessage = "La calificación es obligatoria.")]
    public string? Valor { get; set; }

    [Required(ErrorMessage = "La justificación es obligatoria.")]
    [MaxLength(500, ErrorMessage = "La justificación admite hasta 500 caracteres.")]
    public string Justificacion { get; set; } = string.Empty;

    public List<HistorialFilaVm> Historial { get; set; } = [];
}

public class MatriculasAdminVm
{
    public int? CursoId { get; set; }
    public string Curso { get; set; } = string.Empty;
    public List<OpcionFiltroVm> Cursos { get; set; } = [];
    public List<EstudianteListaVm> Activos { get; set; } = [];
    public List<EstudianteOpcionVm> Disponibles { get; set; } = [];
}

public class AgregarMatriculaAdminVm
{
    public int CursoId { get; set; }

    [Required(ErrorMessage = "Seleccione un estudiante.")]
    public int? EstudianteId { get; set; }

    [Required(ErrorMessage = "La justificación es obligatoria.")]
    [MaxLength(500, ErrorMessage = "La justificación admite hasta 500 caracteres.")]
    public string Justificacion { get; set; } = string.Empty;
}
