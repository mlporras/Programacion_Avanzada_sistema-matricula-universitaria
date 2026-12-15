using System.Globalization;

namespace ProyectoFinal_PorrasMarco.Servicios;

public static class EscalaNota
{
    public const decimal Minimo = 0m;
    public const decimal Maximo = 100m;

    public static bool TryParse(string? texto, out decimal valor, out string? error)
    {
        valor = 0;
        error = null;
        if (string.IsNullOrWhiteSpace(texto))
        {
            error = "La calificación es obligatoria.";
            return false;
        }

        var limpio = texto.Trim();
        if (limpio.Contains(',') && limpio.Contains('.'))
        {
            error = "La calificación no es un número válido.";
            return false;
        }

        limpio = limpio.Replace(',', '.');
        if (!decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var numero))
        {
            error = "La calificación no es un número válido.";
            return false;
        }

        if (numero < Minimo || numero > Maximo)
        {
            error = "La calificación debe estar entre 0 y 100.";
            return false;
        }

        valor = decimal.Round(numero, 2, MidpointRounding.AwayFromZero);
        return true;
    }

    public static string Texto(decimal? valor) =>
        valor is null ? "Pendiente" : valor.Value.ToString("0.##", CultureInfo.InvariantCulture);
}
