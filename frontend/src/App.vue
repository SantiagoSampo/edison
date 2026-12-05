<script setup lang="ts">
import { shallowRef, watch } from 'vue'
import { usarSesion } from './composables/usarSesion'
import { useRouter } from 'vue-router'

const router = useRouter()
const { esValida: esSesionValida, actualizar: actualizarSesion } = usarSesion()
const cerrandoSesion = shallowRef(false)

const cerrarSesion = () => {
  cerrandoSesion.value = true
  actualizarSesion(null)
  void router.replace({ name: 'iniciar-sesion' })
}

watch(esSesionValida, (valida) => {
  if (valida) return

  if (cerrandoSesion.value) {
    cerrandoSesion.value = false
    return
  }

  actualizarSesion(null)

  if (router.currentRoute.value.meta.requiereSesion) {
    void router.replace({
      name: 'iniciar-sesion',
      query: {
        redirect: router.currentRoute.value.fullPath,
        expirada: '1',
      },
    })
  }
})
</script>

<template>
  <header class="container">
    <nav>
      <ul>
        <li><h1 style="margin: 0">Edison</h1></li>
      </ul>
      <ul>
        <li><RouterLink to="/catalogo">Catálogo</RouterLink></li>
        <li v-if="esSesionValida"><RouterLink to="/reservas">Reservas</RouterLink></li>
        <li v-if="esSesionValida"><RouterLink to="/pagos">Pagos</RouterLink></li>
        <li v-if="esSesionValida">
          <button class="secondary outline" type="button" @click="cerrarSesion">
            Cerrar sesión
          </button>
        </li>
        <li v-else>
          <RouterLink to="/iniciar-sesion"> Iniciar sesión </RouterLink>
        </li>
      </ul>
    </nav>
  </header>
  <main class="container">
    <br />
    <RouterView />
  </main>
</template>

<style scoped>
header {
  border-bottom: 1px solid var(--pico-muted-border-color);
}

nav a {
  border-radius: var(--pico-border-radius);
  color: var(--pico-muted-color);
  padding: 0.5rem 0.75rem;
  margin-right: 0.25em;
  transition:
    color 150ms,
    background-color 150ms;
}

nav a:hover {
  background: oklch(0.269 0 0);
  color: oklch(0.985 0 0);
  text-decoration: none;
}

nav a[aria-current='page'] {
  background: oklch(0.685 0.169 237.111 / 0.15);
  color: oklch(0.746 0.16 232.661);
}
</style>
