export const formatoPrecio = new Intl.NumberFormat('es-UY', {
  style: 'currency',
  currency: 'USD',
}).format

export const formatoFecha = new Intl.DateTimeFormat('es-UY', {
  dateStyle: 'medium',
}).format

export const formatoFechaHora = new Intl.DateTimeFormat('es-UY', {
  dateStyle: 'medium',
  timeStyle: 'medium',
  timeZone: 'America/Montevideo',
}).format
