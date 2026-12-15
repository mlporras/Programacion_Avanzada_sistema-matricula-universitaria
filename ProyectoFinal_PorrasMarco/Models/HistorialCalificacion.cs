using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_PorrasMarco.Models;

public class HistorialCalificacion
{
    public int Id { get; set; }

    public int MatriculaId { get; set; }

    public Matricula Matricula { get; set; } = null!;

    public decimal? ValorAnterior { get; set; }

    public decimal ValorNuevo { get; set; }

    public DateTime Fecha { get; set; }

    [MaxLength(450)]
    public string UsuarioResponsableId { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Justificacion { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Origen { get; set; } = string.Empty;
}
