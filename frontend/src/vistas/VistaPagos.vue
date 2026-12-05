<script setup lang="ts">
import TextoExpansible from '@/componentes/TextoExpansible.vue'
import { usarApi } from '@/composables/usarApi'
import type { Pago } from '@/modelos/pago'
import { obtenerMensajeError } from '@/utils/error-fetch'
import { formatoFechaHora, formatoPrecio } from '@/utils/formato'
import { onClickOutside } from '@vueuse/core'
import { ref, shallowRef, watch } from 'vue'

const idExpandida = shallowRef<string | null>(null)
const tabla = ref<HTMLElement | null>(null)

const alternarIdExpandida = (id: string) => {
  idExpandida.value = idExpandida.value === id ? null : id
}

onClickOutside(tabla, () => {
  idExpandida.value = null
})

const { data, isFetching, statusCode, onFetchError, execute } = usarApi('pagos')
  .get()
  .json<Pago[]>()

watch(data, () => {
  if (data.value === null || !Array.isArray(data.value)) {
    errorDeCarga.value = 'El servidor no envió una respuesta adecuada.'
    return
  }
  console.log(data.value)
  errorDeCarga.value = null
})

const errorDeCarga = shallowRef<string | null>(null)

onFetchError(() => (errorDeCarga.value = obtenerMensajeError(statusCode.value)))
</script>

<template>
  <header class="cabecera-seccion">
    <h2>Mis pagos</h2>
    <button
      class="secondary outline"
      type="button"
      :disabled="isFetching"
      :aria-busy="isFetching"
      @click="() => execute()"
    >
      Recargar
    </button>
  </header>
  <article v-if="errorDeCarga" class="aviso-error" role="alert">{{ errorDeCarga }}</article>
  <article v-else-if="isFetching" aria-busy="true"></article>
  <article v-else-if="data && data.length === 0">Aún no has realizado ningún pago.</article>
  <table ref="tabla" v-else-if="data" class="striped overflow-auto">
    <thead>
      <tr>
        <th scope="col">Id</th>
        <th scope="col">Reserva</th>
        <th scope="col">Importe</th>
        <th scope="col">Estado</th>
        <th scope="col">Fecha de creación</th>
        <th scope="col">Fecha de procesado</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="pago in data" :key="pago.id">
        <td>
          <TextoExpansible
            :texto="pago.id"
            :limite="10"
            :expandido="idExpandida === pago.id"
            @toggle="alternarIdExpandida(pago.id)"
          />
        </td>
        <td>
          <TextoExpansible
            :texto="pago.idReserva"
            :limite="10"
            :expandido="idExpandida === pago.id + 'R'"
            @toggle="alternarIdExpandida(pago.id + 'R')"
          />
        </td>
        <td class="celda-numerica">{{ formatoPrecio(pago.importe) }}</td>
        <td>
          <span
            class="estado-pago"
            :class="{
              'estado-pago-acreditado': pago.estado === 'Acreditado',
              'estado-pago-rechazado': pago.estado === 'Rechazado',
              'estado-pago-pendiente': pago.estado === 'Pendiente',
            }"
          >
            {{ pago.estado }}
          </span>
        </td>
        <!-- FIXME: Las fechas vienen del servidor sin ninguna especificacion de zona horaria, por eso + 'Z' para asumir UTC -->
        <td class="celda-numerica">{{ formatoFechaHora(new Date(pago.fechaCreacion + 'Z')) }}</td>
        <td class="celda-numerica" v-if="pago.fechaProcesado">
          {{ formatoFechaHora(new Date(pago.fechaProcesado + 'Z')) }}
        </td>
        <td v-else></td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
.estado-pago {
  display: inline-block;
  border: 1px solid;
  border-radius: 9999px;
  padding: 0.25rem 0.75rem;
  font-size: 0.875rem;
  white-space: nowrap;
  text-align: center;
}

.estado-pago-acreditado {
  border-color: oklch(0.792 0.209 151.711 / 0.35);
  background: oklch(0.792 0.209 151.711 / 0.12);
  color: oklch(0.792 0.209 151.711);
}

.estado-pago-rechazado {
  border-color: oklch(0.704 0.191 22.216 / 0.35);
  background: oklch(0.704 0.191 22.216 / 0.12);
  color: oklch(0.704 0.191 22.216);
}

.estado-pago-pendiente {
  border-color: oklch(0.269 0 0);
  background: oklch(0.205 0 0);
  color: oklch(0.708 0 0);
}
</style>
