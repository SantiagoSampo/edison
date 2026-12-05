export default interface CambioModelo {
  tipo: string
  nombre: string
  descripcion?: string | undefined
  precio?: number | undefined
  unidadesDisponibles?: number | undefined
  fechaEntrega?: string | undefined
}
