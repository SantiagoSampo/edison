<script setup lang="ts">
import { usarApi } from '@/composables/usarApi'
import { usarSesion } from '@/composables/usarSesion'
import type Sesion from '@/modelos/sesion'
import { obtenerMensajeError } from '@/utils/error-fetch'
import { computed, shallowRef, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const { actualizar: actualizarSesion } = usarSesion()
const route = useRoute()
const router = useRouter()

const usuario = shallowRef('')
const contra = shallowRef('')
const errorInicioSesion = shallowRef(
  route.query.expirada === '1' ? 'Tu sesión expiró. Vuelve a iniciar sesión.' : '',
)

const mensaje = computed(() => ({ nombre: usuario.value, contra: contra.value }))

const { execute, data, statusCode, isFetching, onFetchError } = usarApi('sesiones', {
  autorizacion: false,
  inmediato: false,
})
  .post(mensaje)
  .json<Sesion>()

onFetchError(
  () =>
    (errorInicioSesion.value = obtenerMensajeError(
      statusCode.value,
      'Usuario o contraseña incorrectos.',
    )),
)

watch(data, () => {
  if (data.value === null && errorInicioSesion.value === '') {
    errorInicioSesion.value = 'El servidor no envió una respuesta adecuada.'
    return
  }

  actualizarSesion(data.value)

  const ruta = route.query.redirect
  if (typeof ruta === 'string') {
    void router.replace(ruta)
  } else {
    void router.replace({ name: 'catalogo' })
  }
})

const iniciarSesion = () => {
  errorInicioSesion.value = ''
  execute()
}
</script>

<template>
  <h2>Iniciar sesión</h2>

  <form @submit.prevent="iniciarSesion" :aria-busy="isFetching">
    <article v-if="errorInicioSesion" class="aviso-error" role="alert">
      {{ errorInicioSesion }}
    </article>
    <label for="entrada-usuario">Usuario</label>
    <input
      id="entrada-usuario"
      v-model.trim="usuario"
      type="text"
      autocomplete="username"
      required
    />

    <label for="entrada-contra">Contraseña</label>
    <input
      id="entrada-contra"
      v-model="contra"
      type="password"
      autocomplete="current-password"
      required
    />
    <br />
    <button :disabled="isFetching" :aria-busy="isFetching" type="submit">
      {{ isFetching ? 'Iniciando sesión...' : 'Iniciar sesión' }}
    </button>
  </form>
</template>
