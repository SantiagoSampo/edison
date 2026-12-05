export function obtenerMensajeError(statusCode: number | null, mensajePersonalizado?: string) {
  if (statusCode === null) return 'No se pudo conectar al servidor.'
  if (statusCode >= 500) return 'Error del servidor.'
  return mensajePersonalizado ?? 'Hubo un error inesperado.'
}
