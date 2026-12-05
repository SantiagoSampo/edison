using System.Globalization;
using Edison.Dominio.Enums;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.TransferenciaDeDatos.Serializacion;

public static class SerializadorDto
{
    private const string SeparadorDeItems = "\n[[ ITEM ]]\n";

    public static string Serializar(UsuarioDto dto) =>
        SerializarObjeto("Usuario", ("Nombre", dto.Nombre));

    public static UsuarioDto DeserializarUsuario(string texto)
    {
        Dictionary<string, string> campos = LeerObjeto(texto, "Usuario");
        return new UsuarioDto(Requerir(campos, "Nombre"));
    }

    public static string Serializar(ModeloDto dto) =>
        SerializarObjeto(
            "Modelo",
            ("Nombre", dto.Nombre),
            ("Descripcion", dto.Descripcion),
            ("Precio", dto.Precio.ToString("R", CultureInfo.InvariantCulture)),
            ("FechaEntrega", FormatearFecha(dto.FechaEntrega)),
            ("Stock", dto.Stock.ToString(CultureInfo.InvariantCulture)),
            ("UnidadesDisponibles", dto.UnidadesDisponibles.ToString(CultureInfo.InvariantCulture)),
            ("IdImagen", dto.Imagen?.Id),
            ("ExtensionImagen", dto.Imagen?.Extension));

    public static ModeloDto DeserializarModelo(string texto)
    {
        Dictionary<string, string> campos = LeerObjeto(texto, "Modelo");

        string? idImagen = ObtenerOpcional(campos, "IdImagen");
        string? extensionImagen = ObtenerOpcional(campos, "ExtensionImagen");

        if ((idImagen is null) != (extensionImagen is null))
        {
            throw new InvalidDataException(
                "La imagen debe incluir identificador y extensión.");
        }

        ImagenDto? imagen = idImagen != null && extensionImagen != null
            ? new ImagenDto(idImagen, extensionImagen)
            : null;

        return new ModeloDto(
            Requerir(campos, "Nombre"),
            Requerir(campos, "Descripcion"),
            ParsearDouble(campos, "Precio"),
            ParsearFecha(campos, "FechaEntrega"),
            ParsearUInt(campos, "Stock"),
            ParsearUInt(campos, "UnidadesDisponibles"),
            imagen);
    }

    public static string Serializar(ReservaDto dto) =>
        SerializarObjeto(
            "Reserva",
            ("Id", dto.Id),
            ("ReservanteNombre", dto.ReservanteNombre),
            ("ModeloNombre", dto.ModeloNombre),
            ("FechaYHoraCreacion", FormatearFecha(dto.FechaYHoraCreacion)),
            ("FechaYHoraUltimaActualizacion", FormatearFecha(dto.FechaYHoraUltimaActualizacion)),
            ("Cantidad", dto.Cantidad.ToString(CultureInfo.InvariantCulture)),
            ("PrecioUnitario", dto.PrecioUnitario.ToString(CultureInfo.InvariantCulture)),
            ("ReservaEstado", dto.ReservaEstado.ToString()));

    public static ReservaDto DeserializarReserva(string texto)
    {
        Dictionary<string, string> campos = LeerObjeto(texto, "Reserva");
        return new ReservaDto(
            Requerir(campos, "Id"),
            Requerir(campos, "ReservanteNombre"),
            Requerir(campos, "ModeloNombre"),
            ParsearFecha(campos, "FechaYHoraCreacion"),
            ParsearFecha(campos, "FechaYHoraUltimaActualizacion"),
            ParsearUInt(campos, "Cantidad"),
            ParsearDecimal(campos, "PrecioUnitario"),
            ParsearEnum<ReservaEstado>(campos, "ReservaEstado"));
    }

    public static string Serializar(EntradaAuditoriaDto dto) =>
        SerializarObjeto(
            "EntradaAuditoria",
            ("ActorNombre", dto.ActorNombre),
            ("FechaYHora", FormatearFecha(dto.FechaYHora)),
            ("Accion", dto.Accion.ToString()),
            ("EntidadAfectada", dto.EntidadAfectada),
            ("Concepto", dto.Concepto),
            ("Detalles", dto.Detalles));

    public static EntradaAuditoriaDto DeserializarEntradaAuditoria(string texto)
    {
        Dictionary<string, string> campos = LeerObjeto(texto, "EntradaAuditoria");
        return new EntradaAuditoriaDto(
            Requerir(campos, "ActorNombre"),
            ParsearFecha(campos, "FechaYHora"),
            ParsearEnum<EntradaAuditoriaAccion>(campos, "Accion"),
            Requerir(campos, "EntidadAfectada"),
            Requerir(campos, "Concepto"),
            Requerir(campos, "Detalles"));
    }

    public static string SerializarLista<T>(IEnumerable<T> valores, Func<T, string> serializar)
    {
        ArgumentNullException.ThrowIfNull(valores);
        ArgumentNullException.ThrowIfNull(serializar);
        return string.Join(SeparadorDeItems, valores.Select(serializar));
    }

    public static List<T> DeserializarLista<T>(string texto, Func<string, T> deserializar)
    {
        ArgumentNullException.ThrowIfNull(texto);
        ArgumentNullException.ThrowIfNull(deserializar);

        if (texto.Length == 0)
        {
            return [];
        }

        return
        [
            .. texto
                .Split(SeparadorDeItems)
                .Select(deserializar)
        ];
    }

    private static string SerializarObjeto(string tipo, params (string Nombre, string? Valor)[] campos)
    {
        IEnumerable<string> lineas = [$"Tipo={Escapar(tipo)}"];
        lineas = lineas.Concat(
            campos
                .Where(campo => campo.Valor is not null)
                .Select(campo => $"{campo.Nombre}={Escapar(campo.Valor!)}"));
        return string.Join('\n', lineas);
    }

    private static Dictionary<string, string> LeerObjeto(string texto, string tipoEsperado)
    {
        ArgumentNullException.ThrowIfNull(texto);

        Dictionary<string, string> campos = new(StringComparer.Ordinal);
        string[] lineas = texto.Split('\n');
        foreach (string linea in lineas)
        {
            if (linea.Length == 0)
            {
                continue;
            }

            int separador = linea.IndexOf('=');
            if (separador <= 0)
            {
                throw new InvalidDataException("Cada línea debe tener el formato Campo=Valor.");
            }

            string nombre = linea[..separador];
            string valor = Desescapar(linea[(separador + 1)..]);
            if (!campos.TryAdd(nombre, valor))
            {
                throw new InvalidDataException($"El campo '{nombre}' está repetido.");
            }
        }

        if (!campos.TryGetValue("Tipo", out string? tipo) || tipo != tipoEsperado)
        {
            throw new InvalidDataException($"Se esperaba un objeto de tipo '{tipoEsperado}'.");
        }

        campos.Remove("Tipo");
        return campos;
    }

    private static string Requerir(IReadOnlyDictionary<string, string> campos, string nombre)
    {
        if (!campos.TryGetValue(nombre, out string? valor))
        {
            throw new InvalidDataException($"Falta el campo '{nombre}'.");
        }

        return valor;
    }

    private static uint ParsearUInt(IReadOnlyDictionary<string, string> campos, string nombre)
    {
        string valor = Requerir(campos, nombre);
        return uint.TryParse(valor, NumberStyles.None, CultureInfo.InvariantCulture, out uint resultado)
            ? resultado
            : throw new InvalidDataException($"El campo '{nombre}' no es un entero sin signo válido.");
    }

    private static double ParsearDouble(IReadOnlyDictionary<string, string> campos, string nombre)
    {
        string valor = Requerir(campos, nombre);
        return double.TryParse(
                valor,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double resultado)
            && double.IsFinite(resultado)
            ? resultado
            : throw new InvalidDataException($"El campo '{nombre}' no es real válido.");
    }

    private static decimal ParsearDecimal(IReadOnlyDictionary<string, string> campos, string nombre)
    {
        string valor = Requerir(campos, nombre);
        return decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal resultado)
            ? resultado
            : throw new InvalidDataException($"El campo '{nombre}' no es un decimal válido.");
    }

    private static DateTime ParsearFecha(IReadOnlyDictionary<string, string> campos, string nombre)
    {
        string valor = Requerir(campos, nombre);
        return DateTime.TryParse(
                valor,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTime resultado)
            ? resultado
            : throw new InvalidDataException($"El campo '{nombre}' no es una fecha válida.");
    }

    private static TEnum ParsearEnum<TEnum>(IReadOnlyDictionary<string, string> campos, string nombre)
        where TEnum : struct, Enum
    {
        string valor = Requerir(campos, nombre);
        return Enum.TryParse(valor, false, out TEnum resultado) && Enum.IsDefined(resultado)
            ? resultado
            : throw new InvalidDataException($"El campo '{nombre}' no es un valor válido.");
    }

    private static string FormatearFecha(DateTime fecha) =>
        fecha.ToString("O", CultureInfo.InvariantCulture);

    private static string? ObtenerOpcional(IReadOnlyDictionary<string, string> campos, string nombre)
    {
        return campos.TryGetValue(nombre, out string? valor) ? valor : null;
    }

    private static string Escapar(string valor) =>
        valor
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("\t", "\\t", StringComparison.Ordinal)
            .Replace("=", "\\=", StringComparison.Ordinal)
            .Replace("~", "\\~", StringComparison.Ordinal);

    private static string Desescapar(string valor)
    {
        System.Text.StringBuilder resultado = new();
        bool escapado = false;

        foreach (char caracter in valor)
        {
            if (escapado)
            {
                resultado.Append(caracter switch
                {
                    '\\' => '\\',
                    'r' => '\r',
                    'n' => '\n',
                    't' => '\t',
                    '=' => '=',
                    '~' => '~',
                    _ => throw new InvalidDataException("La cadena contiene una secuencia de escape inválida.")
                });
                escapado = false;
            }
            else if (caracter == '\\')
            {
                escapado = true;
            }
            else
            {
                resultado.Append(caracter);
            }
        }

        if (escapado)
        {
            throw new InvalidDataException("La cadena termina con un escape incompleto.");
        }

        return resultado.ToString();
    }
}
