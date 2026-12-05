using System.Globalization;
using System.Net;
using System.Net.Sockets;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;
using Edison.TransferenciaDeDatos.Serializacion;
using Edison.Dominio.Enums;
using Edison.Protocolo.Datos;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;

namespace Edison.Cliente;

public sealed class ClienteEdison : IDisposable
{
    private readonly Socket _socket;
    private readonly ProtocoloHelper _protocolo;
    private readonly EndPoint _remoto;
    public string Usuario { get; private set; } = string.Empty;
    private string Contra { get; set; } = string.Empty;

    public bool SesionIniciada => !string.IsNullOrWhiteSpace(Usuario);

    public ClienteEdison(
        EndPoint local,
        EndPoint remoto)
    {
        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        _remoto = remoto;

        try
        {
            _socket.Bind(local);
            _protocolo = new ProtocoloHelper(_socket);
        }
        catch
        {
            _socket.Dispose();
            throw;
        }
    }

    public async Task ConectarAsync()
    {
        try
        {
            await _socket.ConnectAsync(_remoto);
        }
        catch
        {
            _socket.Dispose();
            throw;
        }
    }

    public async Task RegistrarUsuarioAsync(string usuario, string contra)
    {
        Solicitud solicitud = new(SolicitudAccion.Agregar, "usuarios");
        solicitud["Usuario"] = usuario;
        solicitud["Contra"] = contra;

        await EjecutarSinRespuestaAsync(solicitud, autenticar: false);
    }

    public async Task IniciarSesionAsync(string usuario, string contra)
    {
        Solicitud solicitud = new(SolicitudAccion.Agregar, "sesion");
        solicitud["Usuario"] = usuario;
        solicitud["Contra"] = contra;

        await EjecutarSinRespuestaAsync(solicitud, autenticar: false);

        Usuario = usuario;
        Contra = contra;
    }

    public void CerrarSesion()
    {
        Usuario = string.Empty;
        Contra = string.Empty;
    }

    public async Task<List<ModeloDto>> ObtenerModelosAsync(
        string? creador = null,
        string? nombre = null,
        double? precioMaximo = null,
        uint? unidadesDisponiblesMinimas = null)
    {
        Solicitud solicitud = new(SolicitudAccion.Obtener, "modelos");

        if (!string.IsNullOrWhiteSpace(creador))
        {
            solicitud["Creador"] = creador;
        }

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            solicitud["Nombre"] = nombre;
        }

        if (precioMaximo.HasValue)
        {
            solicitud["Precio-Maximo"] = precioMaximo.Value.ToString("R", CultureInfo.InvariantCulture);
        }

        if (unidadesDisponiblesMinimas.HasValue)
        {
            solicitud["Unidades-Disponibles-Minimo"] =
                unidadesDisponiblesMinimas.Value.ToString();
        }

        string cuerpo = await EjecutarComoTextoAsync(solicitud);

        return SerializadorDto.DeserializarLista(
            cuerpo,
            SerializadorDto.DeserializarModelo);
    }

    public async Task<ModeloDto> ObtenerModeloAsync(string nombre)
    {
        Solicitud solicitud = new(SolicitudAccion.Obtener, "modelos");
        solicitud["Id"] = nombre;

        string cuerpo = await EjecutarComoTextoAsync(solicitud);
        return SerializadorDto.DeserializarModelo(cuerpo);
    }

    public async Task CrearModeloAsync(ModeloDto modelo, string? rutaImagen)
    {
        Solicitud solicitud = new(
            SolicitudAccion.Agregar,
            "modelos",
            new CuerpoBuffer(
                System.Text.Encoding.UTF8.GetBytes(
                    SerializadorDto.Serializar(modelo))));

        await EjecutarSinRespuestaAsync(solicitud);

        if (!string.IsNullOrWhiteSpace(rutaImagen))
        {
            await AgregarImagenAsync(modelo.Nombre, rutaImagen);
        }
    }

    public async Task ModificarModeloAsync(ModeloDto modelo, string? nuevaImagen)
    {
        Solicitud solicitud = new(
            SolicitudAccion.Modificar,
            "modelos",
            new CuerpoBuffer(
                System.Text.Encoding.UTF8.GetBytes(
                    SerializadorDto.Serializar(modelo))));

        solicitud["Id"] = modelo.Nombre;

        await EjecutarSinRespuestaAsync(solicitud);

        if (!string.IsNullOrWhiteSpace(nuevaImagen))
        {
            await AgregarImagenAsync(modelo.Nombre, nuevaImagen);
        }
    }

    public async Task EliminarModeloAsync(string nombre)
    {
        Solicitud solicitud = new(SolicitudAccion.Eliminar, "modelos");
        solicitud["Id"] = nombre;

        await EjecutarSinRespuestaAsync(solicitud);
    }

    public async Task AgregarImagenAsync(string nombreModelo, string rutaImagen)
    {
        string extension = Path.GetExtension(rutaImagen).TrimStart('.');

        if (string.IsNullOrWhiteSpace(extension))
        {
            throw new ArgumentException(
                "La imagen debe tener una extensión válida.");
        }

        Solicitud solicitud = new(
            SolicitudAccion.Agregar,
            "modelos/imagen",
            await CuerpoArchivo.AbrirAsync(rutaImagen));

        solicitud["Id"] = nombreModelo;
        solicitud["Extension"] = extension;

        await EjecutarSinRespuestaAsync(solicitud);
    }

    public async Task DescargarImagenAsync(string nombreModelo, string rutaDestino)
    {
        Solicitud solicitud = new(SolicitudAccion.Obtener, "modelos/imagen");

        solicitud["Id"] = nombreModelo;

        await EjecutarEnArchivoAsync(solicitud, rutaDestino);
    }

    public async Task EliminarImagenAsync(string nombreModelo)
    {
        Solicitud solicitud = new(SolicitudAccion.Eliminar, "modelos/imagen");

        solicitud["Id"] = nombreModelo;

        await EjecutarSinRespuestaAsync(solicitud);
    }

    public async Task CrearReservaAsync(string nombreModelo, uint cantidad)
    {
        DateTime ahora = DateTime.UtcNow;

        ReservaDto reserva = new(
            string.Empty,
            Usuario,
            nombreModelo,
            ahora,
            ahora,
            cantidad,
            0m,
            ReservaEstado.Pendiente);

        Solicitud solicitud = new(
            SolicitudAccion.Agregar,
            "reservas",
            new CuerpoBuffer(
                System.Text.Encoding.UTF8.GetBytes(
                    SerializadorDto.Serializar(reserva))));

        await EjecutarSinRespuestaAsync(solicitud);
    }

    public async Task<List<ReservaDto>> ObtenerReservasAsync()
    {
        Solicitud solicitud = new(
            SolicitudAccion.Obtener,
            "reservas");

        string cuerpo = await EjecutarComoTextoAsync(solicitud);

        return SerializadorDto.DeserializarLista(
            cuerpo,
            SerializadorDto.DeserializarReserva);
    }

    public async Task DescargarComprobanteAsync(string idReserva, string rutaDestino)
    {
        Solicitud solicitud = new(SolicitudAccion.Obtener, "reservas/comprobante");

        solicitud["Id"] = idReserva;

        await EjecutarEnArchivoAsync(solicitud, rutaDestino);
    }

    public async Task CancelarReservaAsync(string id)
    {
        Solicitud solicitud = new(SolicitudAccion.Eliminar, "reservas");

        solicitud["Id"] = id;

        await EjecutarSinRespuestaAsync(solicitud);
    }

    public async Task<List<EntradaAuditoriaDto>> ObtenerHistorialAsync()
    {
        Solicitud solicitud = new(
            SolicitudAccion.Obtener,
            "historial");

        string cuerpo = await EjecutarComoTextoAsync(solicitud);

        return SerializadorDto.DeserializarLista(
            cuerpo,
            SerializadorDto.DeserializarEntradaAuditoria);
    }

    private async Task<string> EjecutarComoTextoAsync(
        Solicitud solicitud,
        bool autenticar = true)
    {
        if (autenticar)
        {
            AgregarAutorizacion(solicitud);
        }

        await solicitud.EnviarAsync(_protocolo);

        Respuesta respuesta = await Respuesta.RecibirAsync(_protocolo);
        await respuesta.LeerCuerpoAsync();
        string cuerpo = respuesta.CuerpoComoString;

        ValidarRespuesta(respuesta, cuerpo);
        return cuerpo;
    }

    private async Task EjecutarSinRespuestaAsync(
        Solicitud solicitud,
        bool autenticar = true)
    {
        await EjecutarComoTextoAsync(solicitud, autenticar);
    }

    private async Task EjecutarEnArchivoAsync(Solicitud solicitud, string rutaDestino)
    {
        AgregarAutorizacion(solicitud);

        string rutaCompleta = Path.GetFullPath(rutaDestino);
        string? directorio = Path.GetDirectoryName(rutaCompleta);
        if (directorio is not null)
        {
            Directory.CreateDirectory(directorio);
        }

        string rutaTemporal = Path.Combine(
            directorio ?? string.Empty,
            $".{Path.GetFileName(rutaCompleta)}.{Guid.NewGuid():N}.tmp");

        try
        {
            CuerpoArchivo cuerpo = await CuerpoArchivo.CrearVacioAsync(rutaTemporal);

            await solicitud.EnviarAsync(_protocolo);
            Respuesta respuesta = await Respuesta.RecibirAsync(_protocolo);

            if (!EsRespuestaExitosa(respuesta.Estado))
            {
                await respuesta.LeerCuerpoAsync();
                string mensaje = respuesta.CuerpoComoString;
                ValidarRespuesta(respuesta, mensaje);
                return;
            }

            respuesta.Cuerpo = cuerpo;
            await respuesta.LeerCuerpoAsync();
            File.Move(rutaTemporal, rutaCompleta, true);
        }
        finally
        {
            if (File.Exists(rutaTemporal))
            {
                File.Delete(rutaTemporal);
            }
        }
    }

    private void AgregarAutorizacion(Solicitud solicitud)
    {
        if (!SesionIniciada)
        {
            throw new InvalidOperationException(
                "Debe iniciar sesión para realizar esta operación.");
        }

        solicitud["Usuario"] = Usuario;
        solicitud["Contra"] = Contra;
    }

    private void ValidarRespuesta(
        Respuesta respuesta,
        string mensaje)
    {
        if (EsRespuestaExitosa(respuesta.Estado))
        {
            return;
        }

        if (respuesta.Estado == RespuestaEstado.NoAutorizado)
        {
            CerrarSesion();
        }

        string detalle = string.IsNullOrWhiteSpace(mensaje)
            ? ObtenerMensajePorEstado(respuesta.Estado)
            : mensaje;

        throw new ExcepcionRespuesta(
            respuesta.Estado,
            detalle);
    }

    private static bool EsRespuestaExitosa(
        RespuestaEstado estado)
    {
        return estado is RespuestaEstado.Ok
            or RespuestaEstado.Creado;
    }

    private static string ObtenerMensajePorEstado(
        RespuestaEstado estado)
    {
        return estado switch
        {
            RespuestaEstado.ErrorDelCliente =>
                "Los datos enviados no son válidos.",
            RespuestaEstado.ErrorDelServidor =>
                "El servidor no pudo procesar la solicitud.",
            RespuestaEstado.NoEncontrado =>
                "No se encontró el recurso solicitado.",
            RespuestaEstado.NoAutorizado =>
                "Usuario o contraseña incorrectos.",
            RespuestaEstado.SolicitudMala =>
                "La solicitud enviada no es válida.",
            RespuestaEstado.AccionNoPermitida =>
                "La acción solicitada no está permitida.",
            _ => "Ocurrió un error inesperado."
        };
    }

    public void Dispose()
    {
        try
        {
            if (_socket.Connected)
            {
                _socket.Shutdown(SocketShutdown.Both);
            }
        }
        catch (SocketException)
        {
        }
        finally
        {
            _socket.Dispose();
        }
    }
}

public sealed class ExcepcionRespuesta(
    RespuestaEstado estado,
    string mensaje) : Exception(mensaje)
{
    public RespuestaEstado Estado { get; } = estado;
}
