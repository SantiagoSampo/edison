import type CambioModelo from '@/modelos/cambio-modelo'
import type Modelo from '@/modelos/modelo'
import { useWebSocket } from '@vueuse/core'
import { readonly, ref, shallowRef, watch } from 'vue'
import { usarApi } from './usarApi'

export function usarCatalogo() {
  const catalogo = ref<Map<string, Modelo>>(new Map())
  const error = shallowRef<string | null>(null)

  const { data, isFetching, statusCode, onFetchError } = usarApi('modelos', { autorizacion: false })
    .get()
    .json<Modelo[]>()

  watch(data, (modelos) => {
    if (modelos === null) return

    catalogo.value = new Map(modelos.map((modelo) => [modelo.nombre, modelo]))
    error.value = null
  })

  onFetchError(() => {
    if (statusCode.value === null) {
      error.value = 'No se pudo conectar al servidor.'
    } else if (statusCode.value >= 500) {
      error.value = 'Error del servidor.'
    } else {
      error.value = 'Hubo un error inesperado.'
    }
  })

  function esTextoValido(valor: unknown): valor is string {
    return typeof valor === 'string' && valor.trim().length > 0
  }

  function esNumeroValido(valor: unknown): valor is number {
    return typeof valor === 'number' && Number.isFinite(valor)
  }

  function esFechaValida(valor: unknown): valor is string {
    return esTextoValido(valor) && !Number.isNaN(new Date(valor).getTime())
  }

  function estaCompleto(cambio: CambioModelo): cambio is Modelo & { tipo: string } {
    return (
      esTextoValido(cambio.nombre) &&
      esTextoValido(cambio.descripcion) &&
      esNumeroValido(cambio.precio) &&
      cambio.precio >= 0 &&
      esNumeroValido(cambio.unidadesDisponibles) &&
      Number.isInteger(cambio.unidadesDisponibles) &&
      cambio.unidadesDisponibles >= 0 &&
      esFechaValida(cambio.fechaEntrega)
    )
  }

  function cambiarModelo(modelo: Modelo, cambio: CambioModelo) {
    if (esTextoValido(cambio.descripcion)) modelo.descripcion = cambio.descripcion
    if (esNumeroValido(cambio.precio) && cambio.precio >= 0) modelo.precio = cambio.precio
    if (
      esNumeroValido(cambio.unidadesDisponibles) &&
      Number.isInteger(cambio.unidadesDisponibles) &&
      cambio.unidadesDisponibles >= 0
    ) {
      modelo.unidadesDisponibles = cambio.unidadesDisponibles
    }
    if (esFechaValida(cambio.fechaEntrega)) modelo.fechaEntrega = cambio.fechaEntrega
  }

  const { status } = useWebSocket(`${import.meta.env.VITE_WS_URL}/ws/modelos`, {
    onError(ws, evento) {
      console.error('Error websocket:', evento)
    },
    onMessage(ws, evento) {
      let mensaje: unknown
      try {
        mensaje = JSON.parse(evento.data)
      } catch (e) {
        console.error('Error websocket:', e)
        return
      }
      if (typeof mensaje !== 'object' || mensaje === null || !('nombre' in mensaje)) {
        console.error(
          'Error websocket:',
          'Mensaje malformado, no incluye nombre del modelo',
          evento,
        )
        return
      }
      const cambio = mensaje as CambioModelo
      if (estaCompleto(cambio)) {
        const { tipo: _tipo, ...modelo } = cambio
        catalogo.value.set(modelo.nombre, modelo)
      } else if (catalogo.value.has(cambio.nombre)) {
        const modelo = catalogo.value.get(cambio.nombre)!
        cambiarModelo(modelo, cambio)
      } else {
        console.error('Error websocket:', 'Actualizacion parcial de un modelo inexistente', evento)
      }
    },
  })

  return { catalogo, estaCargando: isFetching, estadoDelWs: status, error: readonly(error) }
}
