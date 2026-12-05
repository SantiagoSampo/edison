type EstadoPago = 'Pendiente' | 'Acreditado' | 'Rechazado'

export interface Pago {
  id: string
  idReserva: string
  usuario: string
  importe: number
  estado: EstadoPago
  fechaCreacion: string
  fechaProcesado?: string | undefined
  notificadoAlPrincipal: boolean
  errorNotificacion?: boolean | undefined
}
