<script setup lang="ts">
import TextoExpansible from '@/componentes/TextoExpansible.vue'
import { usarApi } from '@/composables/usarApi'
import type { Pago } from '@/modelos/pago'
import type ReservaConfirmada from '@/modelos/reserva-confirmada'
import { obtenerMensajeError } from '@/utils/error-fetch'
import { formatoFecha, formatoPrecio } from '@/utils/formato'
import { onClickOutside } from '@vueuse/core'
import { ref, shallowRef, watch } from 'vue'
import { useRouter } from 'vue-router'

const idExpandida = shallowRef<string | null>(null)
const tabla = ref<HTMLElement | null>(null)

const alternarIdExpandida = (id: string) => {
  idExpandida.value = idExpandida.value === id ? null : id
}

onClickOutside(tabla, () => {
  idExpandida.value = null
})

const {
  data: reservas,
  isFetching: cargandoReservas,
  statusCode: codigoEstadoReservas,
  onFetchError: onReservaFetchError,
  execute: recargarReservas,
} = usarApi('reservas').get().json<ReservaConfirmada[]>()

watch(reservas, () => {
  if (reservas.value === null || !Array.isArray(reservas.value)) {
    errorDeCarga.value = 'El servidor no envió una respuesta adecuada.'
    return
  }
  errorDeCarga.value = null
})

const errorDeCarga = shallowRef<string | null>(null)

onReservaFetchError(() => (errorDeCarga.value = obtenerMensajeError(codigoEstadoReservas.value)))

const reserva = shallowRef<{ idReserva: string } | null>(null)

const {
  isFetching: cargandoPago,
  statusCode: codigoEstadoPagar,
  response: respuestaPago,
  onFetchError: onPagoFetchError,
  execute: enviarPago,
} = usarApi('pagos', { inmediato: false }).post(reserva).json<Pago>()

const errorDePago = shallowRef<string | null>(null)

onPagoFetchError(async () => {
  try {
    const detalle = (await respuestaPago.value?.clone().json()) as { detail?: string } | undefined
    errorDePago.value = detalle?.detail ?? obtenerMensajeError(codigoEstadoPagar.value)
  } catch {
    errorDePago.value = obtenerMensajeError(codigoEstadoPagar.value)
  }
})

const router = useRouter()

const pagar = async (idReserva: string) => {
  errorDePago.value = null
  reserva.value = { idReserva }
  await enviarPago()
  const codigo = codigoEstadoPagar.value ?? 0
  if (codigo >= 200 && codigo < 300) {
    await router.push({ name: 'pagos' })
  }
}
</script>

<template>
  <header class="cabecera-seccion">
    <h2>Mis reservas a pagar</h2>
    <button
      class="secondary outline"
      type="button"
      :disabled="cargandoReservas"
      :aria-busy="cargandoReservas"
      @click="() => recargarReservas()"
    >
      Recargar
    </button>
  </header>

  <article v-if="errorDePago" class="aviso-error" role="alert">{{ errorDePago }}</article>

  <article v-if="errorDeCarga" class="aviso-error" role="alert">{{ errorDeCarga }}</article>
  <article v-else-if="cargandoReservas" aria-busy="true"></article>
  <article v-else-if="reservas && reservas.length === 0">
    Aún no tienes ninguna reserva confirmada.
  </article>
  <table ref="tabla" v-else-if="reservas" class="striped overflow-auto">
    <thead>
      <tr>
        <th scope="col">Id</th>
        <th scope="col">Modelo</th>
        <th scope="col">Unidades</th>
        <th scope="col">Precio &times; Unidad</th>
        <th scope="col">Importe</th>
        <th scope="col">Fecha de creación</th>
        <th scope="col">Acción</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="reserva in reservas" :key="reserva.id">
        <td>
          <TextoExpansible
            :texto="reserva.id"
            :limite="10"
            :expandido="idExpandida === reserva.id"
            @toggle="alternarIdExpandida(reserva.id)"
          />
        </td>
        <td>{{ reserva.modelo }}</td>
        <td class="celda-numerica">{{ reserva.cantidad }}</td>
        <td class="celda-numerica">{{ formatoPrecio(reserva.precioUnitario) }}</td>
        <td class="celda-numerica">{{ formatoPrecio(reserva.importe) }}</td>
        <td class="celda-numerica">{{ formatoFecha(new Date(reserva.fechaCreacion)) }}</td>
        <td>
          <button
            :to="'/reservas/' + reserva.id"
            :disabled="cargandoPago"
            :aria-busy="cargandoPago"
            @click="() => pagar(reserva.id)"
          >
            Pagar
          </button>
        </td>
      </tr>
    </tbody>
  </table>
</template>
