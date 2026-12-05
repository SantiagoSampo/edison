<script setup lang="ts">
import { usarCatalogo } from '@/composables/usarCatalogo'
import { formatoFecha, formatoPrecio } from '@/utils/formato'

const { catalogo, estaCargando, estadoDelWs, error: errorDeCarga } = usarCatalogo()
</script>

<template>
  <header class="cabecera-seccion">
    <h2>Catálogo</h2>
    <span v-if="estadoDelWs === 'CONNECTING'" class="estado estado-conectando" aria-busy="true">
      Conectando...
    </span>
    <span v-else-if="estadoDelWs === 'OPEN'" class="estado estado-conectado"> En vivo </span>
    <span v-else-if="estadoDelWs === 'CLOSED'" class="estado estado-desconectado">
      Sin conexión
    </span>
  </header>
  <article v-if="estaCargando" aria-busy="true"></article>
  <article v-else-if="errorDeCarga" class="aviso-error" role="alert">
    {{ errorDeCarga }}
  </article>
  <article v-else-if="catalogo.size === 0">No hay modelos para mostrar.</article>
  <table v-else class="striped overflow-auto">
    <thead>
      <tr>
        <th scope="col">Nombre</th>
        <th scope="col">Descripción</th>
        <th scope="col">Precio</th>
        <th scope="col">Unidades Disponibles</th>
        <th scope="col">Fecha de entrega</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="[clave, modelo] in catalogo" :key="clave">
        <td>{{ modelo.nombre }}</td>
        <td>{{ modelo.descripcion }}</td>
        <td class="celda-numerica">{{ formatoPrecio(modelo.precio) }}</td>
        <td class="celda-numerica">{{ modelo.unidadesDisponibles }}</td>
        <td class="celda-numerica">{{ formatoFecha(new Date(modelo.fechaEntrega)) }}</td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
.estado {
  display: inline-flex;
  align-items: center;
  border: 1px solid;
  border-radius: 9999px;
  padding: 0.25rem 0.75rem;
  font-weight: 600;
  white-space: nowrap;
}

.estado-conectado::before,
.estado-desconectado::before {
  content: '';
  width: 0.5rem;
  height: 0.5rem;
  border-radius: 50%;
  margin-right: 0.5rem;
  background: currentColor;
}

.estado-conectando {
  border-color: oklch(0.269 0 0);
  background: oklch(0.205 0 0);
  color: oklch(0.708 0 0);
}

.estado-conectado {
  border-color: oklch(0.685 0.169 237.111 / 0.35);
  background: oklch(0.685 0.169 237.111 / 0.12);
  color: oklch(0.746 0.16 232.661);
}

.estado-desconectado {
  border-color: oklch(0.704 0.191 22.216 / 0.35);
  background: oklch(0.704 0.191 22.216 / 0.12);
  color: oklch(0.704 0.191 22.216);
}
</style>
