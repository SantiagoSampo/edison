using System.Globalization;

namespace Edison.Comun;

public static class Consola
{
    public const string ErrorOpcionInvalida = "La opción seleccionada no es válida. Intente nuevamente.";
    public const string MensajeSeleccionarOpcion = "Seleccione una opción";

    private const int LargoEncabezado = 50;
    private const char CaracterLinea = '═';
    private const char CaracterBorde = '║';

    private static readonly string BordeHorizontalEncabezado = new(CaracterLinea, LargoEncabezado - 2);
    private static readonly string BordeSuperiorEncabezado = $"╔{BordeHorizontalEncabezado}╗";
    private static readonly string BordeInferiorEncabezado = $"╚{BordeHorizontalEncabezado}╝";

    private static readonly string LineaSeparadora = new(CaracterLinea, LargoEncabezado);

    public static void Imprimir(string texto)
    {
        Console.WriteLine(texto);
    }

    public static void ImprimirEncabezado(string titulo)
    {
        int anchoInterior = LargoEncabezado - 2;
        string tituloCentrado = Centrar(titulo, anchoInterior);

        Imprimir(BordeSuperiorEncabezado);
        Imprimir($"{CaracterBorde}{tituloCentrado}{CaracterBorde}");
        Imprimir(BordeInferiorEncabezado);
    }

    public static void ImprimirSubencabezado(string titulo)
    {
        char caracterLineaSubencabezado = '─';
        Imprimir($"─ {titulo} ".PadRight(LargoEncabezado, caracterLineaSubencabezado));
    }

    public static void ImprimirSeparador()
    {
        Console.WriteLine(LineaSeparadora);
        Console.ResetColor();
    }

    /// <summary>
    /// Imprime una tabla por consola.
    /// La primera fila se interpreta como encabezado.
    /// </summary>
    /// <param name="tabla">Tabla en formato lista de columnas.</param>
    public static void ImprimirTabla(string[][] tabla)
    {
        if (tabla.Length == 0)
        {
            return;
        }

        int cantidadFilas = tabla[0].Length;

        int[] anchosColumnas =
        [
            .. tabla
                .Select(columna =>
                    columna.Max(valor => valor.Length) + 2)
        ];

        Console.WriteLine(Borde('┌', '┬', '┐'));

        for (int fila = 0; fila < cantidadFilas; fila++)
        {
            int i = fila;
            string contenido = string.Join(
                "│",
                tabla.Select((columna, columnaActual) =>
                {
                    string valor = columna[i];
                    return $" {valor}".PadRight(anchosColumnas[columnaActual]);
                }));

            Console.WriteLine($"│{contenido}│");

            // Separador entre el encabezado y el resto de la tabla.
            if (fila == 0 && cantidadFilas > 1)
            {
                Console.WriteLine(Borde('├', '┼', '┤'));
            }
        }

        Console.WriteLine(Borde('└', '┴', '┘'));
        return;

        string Borde(char izquierda, char interseccion, char derecha)
        {
            string segmentos = string.Join(
                interseccion,
                anchosColumnas.Select(ancho => new string('─', ancho)));

            return $"{izquierda}{segmentos}{derecha}";
        }
    }

    private static T? Pedir<T>(Func<T, string> aString,
        Func<string, T?> deString,
        string consulta,
        T? valorPorDefecto = default)
    {
        Console.Write(valorPorDefecto is null ? $"{consulta}: "
                                              : $"{consulta}: ({aString.Invoke(valorPorDefecto)}) ");
        string texto = Console.ReadLine() ?? string.Empty;
        return string.IsNullOrWhiteSpace(texto) ? valorPorDefecto : deString.Invoke(texto);
    }

    public static string PedirTexto(string consulta, string? valorPorDefecto = null)
    {
        return Pedir(s => s, s => s, consulta, valorPorDefecto) ?? string.Empty;
    }

    public static int? PedirEntero(string consulta, int? valorPorDefecto = null)
    {
        return Pedir(AString!, DeString, consulta, valorPorDefecto);

        int? DeString(string s) =>
            int.TryParse(s, out int resultado)
                ? resultado
                : null;

        string? AString(int? i) => i.ToString();
    }

    public static double? PedirReal(string consulta, double? valorPorDefecto = null)
    {
        CultureInfo cultura = new("es-UY");

        return Pedir(AString, DeString, consulta, valorPorDefecto);

        double? DeString(string s) =>
            double.TryParse(s, cultura, out double resultado)
                ? resultado
                : null;

        string AString(double? real) => ((double)real!).ToString(cultura);
    }

    public static DateTime? PedirFecha(string consulta, DateTime? valorPorDefecto = null)
    {
        CultureInfo cultura = new("es-UY");

        return Pedir(AString!, DeString, consulta, valorPorDefecto);

        DateTime? DeString(string s) =>
            DateTime.TryParse(s, cultura, out DateTime resultado)
                ? resultado
                : null;

        string? AString(DateTime? f) => ((DateTime)f!).ToString("d", cultura);
    }

    public static bool PreguntaSiNo(string consulta, bool valorPorDefecto = false)
    {
        bool? respuesta;
        do
        {
            respuesta = Pedir(AString, DeString, consulta, valorPorDefecto);
        } while (respuesta is null);
        return respuesta.Value;

        bool? DeString(string s)
        {
            if (string.Equals(s, "S", StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }
            if (string.Equals(s, "N", StringComparison.InvariantCultureIgnoreCase))
            {
                return false;
            }

            return null;
        }

        string AString(bool? b) => (bool)b! ? "S/n" : "s/N";
    }

    public static string PedirPrivado(string consulta)
    {
        Console.Write($"{consulta}: ");

        string contra = "";
        ConsoleKeyInfo tecla;

        do
        {
            tecla = Console.ReadKey(true);

            if (tecla.Key != ConsoleKey.Backspace && tecla.Key != ConsoleKey.Enter)
            {
                contra += tecla.KeyChar;
                Console.Write("*");
            }
            else if (tecla.Key == ConsoleKey.Backspace && contra.Length > 0)
            {
                contra = contra.Substring(0, (contra.Length - 1));
                Console.Write("\b \b");
            }
        }
        while (tecla.Key != ConsoleKey.Enter);

        Console.WriteLine();
        return contra;
    }

    public static void Pausa(string mensaje = "")
    {
        Console.Write(mensaje);
        Console.ReadKey();
        Console.WriteLine();
    }

    private static string Centrar(string texto, int ancho, char pad = ' ')
    {
        if (texto.Length >= ancho)
        {
            return texto;
        }

        int espacios = ancho - texto.Length;
        int izquierda = espacios / 2;

        return texto
            .PadLeft(texto.Length + izquierda, pad)
            .PadRight(ancho, pad);
    }

    private static void ImprimirEtiqueta(string etiqueta, ConsoleColor colorFondo,
        ConsoleColor colorTexto = ConsoleColor.Black)
    {
        Console.BackgroundColor = colorFondo;
        Console.ForegroundColor = colorTexto;
        Console.Write($" {etiqueta} ");
        Console.ResetColor();
        Console.Write(' ');
    }

    public static void Info(string mensaje)
    {
        ImprimirEtiqueta("INFO", ConsoleColor.Blue);
        Console.WriteLine(mensaje);
    }

    public static void Exito(string mensaje)
    {
        ImprimirEtiqueta("EXITO", ConsoleColor.Green);
        Console.WriteLine(mensaje);
    }

    public static void Error(string error)
    {
        ImprimirEtiqueta("ERROR", ConsoleColor.Red);
        Console.WriteLine(error);
    }

}
