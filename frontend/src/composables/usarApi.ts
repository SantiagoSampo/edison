import { useFetch } from '@vueuse/core'
import { toValue, type MaybeRefOrGetter } from 'vue'
import { usarSesion } from './usarSesion'
import { useRouter } from 'vue-router'

export function usarApi(
  recurso: MaybeRefOrGetter<string>,
  opciones: { autorizacion?: boolean; inmediato?: boolean } = {},
) {
  const { autorizacion = true, inmediato = true } = opciones
  const { token, actualizar: actualizarSesion } = usarSesion()
  const router = useRouter()

  return useFetch(() => `${import.meta.env.VITE_API_URL}/api/${toValue(recurso)}`, {
    immediate: inmediato,
    beforeFetch({ options }) {
      if (autorizacion) {
        options.headers = {
          ...options.headers,
          Authorization: `Bearer ${token.value}`,
        }
      }
      return { options }
    },
    async onFetchError({ response }) {
      if (response?.status === 401) {
        actualizarSesion(null)
        await router.replace({
          name: 'iniciar-sesion',
          query: { redirect: router.currentRoute.value.fullPath, expirada: '1' },
        })
      }
      return {}
    },
  })
}
