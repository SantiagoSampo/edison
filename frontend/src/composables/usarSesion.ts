import type Sesion from '@/modelos/sesion'
import { createGlobalState, useNow, useStorage } from '@vueuse/core'
import { computed } from 'vue'

const usarObjetoSesion = createGlobalState(() =>
  useStorage<Sesion | null>('edison-sesion', null, undefined, {
    serializer: {
      read: (valor) => (valor ? (JSON.parse(valor) as Sesion) : null),
      write: (valor) => JSON.stringify(valor),
    },
  }),
)

export function usarSesion() {
  const sesion = usarObjetoSesion()
  const now = useNow()

  const fechaExpiracion = computed(() => {
    if (!sesion.value) return null
    const fechaExpiracion = new Date(sesion.value.expira)
    if (Number.isNaN(fechaExpiracion.getTime())) return null
    return fechaExpiracion
  })

  const estaExpirada = computed(() => {
    if (!fechaExpiracion.value) return true
    return now.value >= fechaExpiracion.value
  })

  const usuario = computed(() => (sesion.value ? sesion.value.usuario : null))
  const token = computed(() => (sesion.value ? sesion.value.token : null))

  const esValida = computed(() => (sesion.value ? !estaExpirada.value : false))

  const actualizar = (nuevaSesion: Sesion | null) => {
    sesion.value = nuevaSesion
  }

  return {
    usuario,
    token,
    esValida,
    estaExpirada,
    actualizar,
  }
}
