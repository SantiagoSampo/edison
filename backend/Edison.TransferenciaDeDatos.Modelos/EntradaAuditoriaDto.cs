using Edison.Dominio.Enums;

namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record EntradaAuditoriaDto(
    string ActorNombre,
    DateTime FechaYHora,
    EntradaAuditoriaAccion Accion,
    string EntidadAfectada,
    string Concepto,
    string Detalles);
