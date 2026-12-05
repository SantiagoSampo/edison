using System.Text;
using Edison.Protocolo.Datos;
using Edison.Protocolo.Interfaces;

namespace Edison.Protocolo;

public abstract class Mensaje(Cuerpo? cuerpo = null)
{
    protected const int MaxCantidadEncabezados = byte.MaxValue;
    protected const int MaxLargoComponenteEncabezado = byte.MaxValue;
    private const string EncabezadoMensajeEnPartes = "Partes";

    private readonly Dictionary<string, string> _encabezados = [];
    private uint _largoMaximoDelCuerpo = 32 * 1024;

    private uint _totalDePartes = 1;
    private int _largoPendiente;
    private bool _encabezadosConsumidos;
    private Cuerpo _cuerpo = cuerpo ?? new CuerpoBuffer();

    public bool CuerpoConsumido { get; private set; }

    public ILector? Lector { get; set; }

    public IReadOnlyDictionary<string, string> Encabezados => _encabezados.AsReadOnly();

    public uint LargoMaximoDelCuerpo
    {
        get => _largoMaximoDelCuerpo;
        set
        {
            ValidarLargoMaximoDelCuerpo(value);
            _largoMaximoDelCuerpo = value;
        }
    }

    public Cuerpo Cuerpo
    {
        get
        {
            return _cuerpo;
        }
        set
        {
            _cuerpo = value;
        }
    }

    public string CuerpoComoString
    {
        get
        {
            if (Lector != null && !CuerpoConsumido)
            {
                throw new InvalidOperationException(
                    "Debe leer el cuerpo antes de convertirlo a texto.");
            }

            return Cuerpo.ToString();
        }
        set
        {
            Cuerpo = new CuerpoBuffer(Encoding.UTF8.GetBytes(value));
        }
    }

    public string this[string clave]
    {
        get => _encabezados[clave];
        set
        {
            ValidarEncabezado(clave, value);
            _encabezados[clave] = value;
        }
    }

    public async Task LeerEncabezadosAsync(CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(Lector);

        if (_encabezadosConsumidos)
        {
            throw new InvalidOperationException("Los encabezados ya fueron leídos.");
        }

        // SRP: Delegamos la lectura física a un método único
        (int largo, uint parte, uint total,
                Dictionary<string, string> encabezados) =
            await LeerMetadatosBloqueAsync(ct);

        if (parte != 1)
        {
            throw new InvalidDataException("La primera parte del mensaje debe ser la número 1.");
        }

        _largoPendiente = largo;
        _totalDePartes = total;

        foreach (var (clave, valor) in encabezados)
        {
            _encabezados[clave] = valor;
        }

        _encabezadosConsumidos = true;
    }

    public async Task LeerCuerpoAsync(CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(Lector);
        ValidarEstadoParaCuerpo();
        await _cuerpo.VaciarAsync(ct);

        // 1. Leer el bloque de la primera parte
        byte[] primerBloque = await LeerBloqueDeRedAsync(Lector, _largoPendiente, ct);
        await _cuerpo.EscribirAsync(primerBloque, 0, ct);
        uint desde = (uint)_largoPendiente;

        // 2. Leer las partes restantes
        for (uint parteEsperada = 2; parteEsperada <= _totalDePartes; parteEsperada++)
        {
            (int largoBloque, uint parteLeida, uint totalLeido, _) = await LeerMetadatosBloqueAsync(ct);

            if (parteLeida != parteEsperada || totalLeido != _totalDePartes)
            {
                throw new InvalidDataException($"Se esperaba la parte {parteEsperada}/{_totalDePartes}.");
            }

            byte[] bloque = await LeerBloqueDeRedAsync(Lector, largoBloque, ct);
            await _cuerpo.EscribirAsync(bloque, desde, ct);
            desde = checked(desde + (uint)largoBloque);
        }

        CuerpoConsumido = true;
    }

    public async Task DescartarCuerpoAsync(CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(Lector);

        if (!_encabezadosConsumidos || CuerpoConsumido)
        {
            return;
        }

        await Lector.DescartarAsync(_largoPendiente, ct);

        for (uint parteEsperada = 2; parteEsperada <= _totalDePartes; parteEsperada++)
        {
            (int largoBloque, _, _, _) = await LeerMetadatosBloqueAsync(ct);
            await Lector.DescartarAsync(largoBloque, ct);
        }

        CuerpoConsumido = true;
    }

    private async Task<(int largo, uint parte, uint total, Dictionary<string, string> encabezados)> LeerMetadatosBloqueAsync(CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(Lector);

        int cantEncabezados = await Lector.LeerByteAsync(ct);
        int largo = await Lector.LeerInt32Async(ct);

        if (largo < 0 || largo > LargoMaximoDelCuerpo)
        {
            throw new InvalidDataException(
                $"El largo del bloque debe estar entre 0 y {LargoMaximoDelCuerpo} bytes.");
        }

        Dictionary<string, string> encabezados = [];

        uint parte = 1;
        uint total = 1;

        for (int i = 0; i < cantEncabezados; i++)
        {
            (string clave, string valor) = await LeerEncabezadoFisicoAsync(Lector, ct);

            if (clave == EncabezadoMensajeEnPartes)
            {
                string[] componentes = valor.Split('/');
                bool sePudoParsear = componentes.Length == 2 &&
                                     uint.TryParse(componentes[0], out parte) &&
                                     uint.TryParse(componentes[1], out total);

                ValidarEncabezadoDePartes(sePudoParsear, (int)parte, (int)total);
            }
            else
            {
                encabezados[clave] = valor;
            }
        }

        return (largo, parte, total, encabezados);
    }

    private static async Task<(string clave, string valor)> LeerEncabezadoFisicoAsync(ILector lector, CancellationToken ct)
    {
        int largoClave = await lector.LeerByteAsync(ct);
        int largoValor = await lector.LeerByteAsync(ct);
        byte[] claveEnBytes = new byte[largoClave];
        byte[] valorEnBytes = new byte[largoValor];

        await lector.LeerAsync(claveEnBytes, ct);
        await lector.LeerAsync(valorEnBytes, ct);

        return (Encoding.UTF8.GetString(claveEnBytes), Encoding.UTF8.GetString(valorEnBytes));
    }

    private static async Task<byte[]> LeerBloqueDeRedAsync(ILector lector, int largo, CancellationToken ct)
    {
        byte[] bloque = new byte[largo];
        await lector.LeerAsync(bloque, ct);
        return bloque;
    }

    private void ValidarEstadoParaCuerpo()
    {
        if (!_encabezadosConsumidos)
        {
            throw new InvalidOperationException("Debe leer los encabezados antes de leer el cuerpo.");
        }

        if (CuerpoConsumido)
        {
            throw new InvalidOperationException("El cuerpo ya fue consumido o descartado.");
        }
    }

    protected async Task EscribirContenidoAsync(IEscritor escritor, CancellationToken ct = default)
    {
        uint largoCuerpo = _cuerpo.CantidadDeBytes();
        uint cantidadDePartes = CalcularCantidadDePartes(largoCuerpo);
        ValidarCantidadDeEncabezadosParaPartes(cantidadDePartes);

        uint desde = 0;
        for (uint parte = 1; parte <= cantidadDePartes; parte++)
        {
            desde += await EscribirParteAsync(escritor, parte, cantidadDePartes, desde, largoCuerpo, ct);
        }
    }

    private uint CalcularCantidadDePartes(uint largoCuerpo)
    {
        return largoCuerpo == 0 ? 1 : ((largoCuerpo - 1) / LargoMaximoDelCuerpo) + 1;
    }

    private async Task<uint> EscribirParteAsync(
        IEscritor escritor,
        uint parte,
        uint totalDePartes,
        uint desde,
        uint largoCuerpo,
        CancellationToken ct)
    {
        int largoBloque = checked((int)Math.Min(LargoMaximoDelCuerpo, largoCuerpo - desde));
        byte[] bloque = new byte[largoBloque];
        await _cuerpo.LeerAsync(bloque, desde, ct);

        Dictionary<string, string> encabezados = CrearEncabezadosDeParte(parte, totalDePartes);
        await escritor.EscribirByteAsync((byte)encabezados.Count, ct);
        await escritor.EscribirInt32Async(bloque.Length, ct);
        await EscribirEncabezadosAsync(escritor, encabezados, ct);
        await escritor.EscribirAsync(bloque, ct);

        return (uint)largoBloque;
    }

    private Dictionary<string, string> CrearEncabezadosDeParte(uint parte, uint totalDePartes)
    {
        Dictionary<string, string> encabezados = new(_encabezados);

        if (totalDePartes > 1)
        {
            encabezados[EncabezadoMensajeEnPartes] = $"{parte}/{totalDePartes}";
        }

        return encabezados;
    }

    // Escribe [Largo Clave][Largo Valor][Clave][Valor]
    private static async Task EscribirEncabezadosAsync(
        IEscritor escritor,
        IReadOnlyDictionary<string, string> encabezados,
        CancellationToken ct)
    {
        foreach ((string clave, string valor) in encabezados)
        {
            byte[] claveEnBytes = Encoding.UTF8.GetBytes(clave);
            byte[] valorEnBytes = Encoding.UTF8.GetBytes(valor);
            await escritor.EscribirByteAsync((byte)claveEnBytes.Length, ct);
            await escritor.EscribirByteAsync((byte)valorEnBytes.Length, ct);
            await escritor.EscribirAsync(claveEnBytes, ct);
            await escritor.EscribirAsync(valorEnBytes, ct);
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new();
        sb.Append(CabeceraTexto());
        sb.Append($" ({_encabezados.Count}) ({Cuerpo.CantidadDeBytes()})\n");
        foreach ((string clave, string valor) in _encabezados)
        {
            sb.Append($"{clave}: {valor}\n");
        }
        sb.Append('\n');
        sb.Append(Cuerpo);
        return sb.ToString();
    }

    protected abstract string CabeceraTexto();

    private void ValidarEncabezado(string clave, string valor)
    {
        if (clave == EncabezadoMensajeEnPartes)
        {
            throw new ArgumentException($"El encabezado '{clave}' está reservado para el protocolo.");
        }

        if (!_encabezados.ContainsKey(clave) && _encabezados.Count + 1 > MaxCantidadEncabezados)
        {
            throw new ArgumentOutOfRangeException($"La cantidad de encabezados debe ser menor o igual a {MaxCantidadEncabezados}.");
        }

        if (Encoding.UTF8.GetByteCount(clave) > MaxLargoComponenteEncabezado)
        {
            throw new ArgumentException($"El largo de la clave (UTF-8) debe ser menor o igual a {MaxLargoComponenteEncabezado}.");
        }

        if (Encoding.UTF8.GetByteCount(valor) > MaxLargoComponenteEncabezado)
        {
            throw new ArgumentException($"El largo del valor (UTF-8) debe ser menor o igual a {MaxLargoComponenteEncabezado}.");
        }
    }

    private static void ValidarEncabezadoDePartes(bool sePudoParsear, int parte, int total)
    {
        if (!sePudoParsear || parte < 1 || total < 2 || parte > total)
        {
            throw new InvalidDataException($"El encabezado '{EncabezadoMensajeEnPartes}' no es válido.");
        }
    }

    private static void ValidarLargoMaximoDelCuerpo(uint largoMaximoDelCuerpo)
    {
        if (largoMaximoDelCuerpo == 0 || largoMaximoDelCuerpo > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(LargoMaximoDelCuerpo));
        }
    }

    private void ValidarCantidadDeEncabezadosParaPartes(uint cantidadDePartes)
    {
        if (cantidadDePartes > 1 && _encabezados.Count + 1 > MaxCantidadEncabezados)
        {
            throw new InvalidOperationException("No hay lugar para el encabezado de las partes.");
        }
    }
}
