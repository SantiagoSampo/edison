<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    texto: string
    limite?: number
    expandido?: boolean
  }>(),
  {
    limite: 120,
    expandido: false,
  },
)

const emit = defineEmits<{
  toggle: []
}>()

const texto = computed(() => {
  if (props.expandido || props.texto.length <= props.limite) {
    return props.texto
  }

  return `${props.texto.slice(0, props.limite - 3)}...`
})
</script>

<template>
  <span :data-tooltip="props.expandido ? undefined : props.texto" @click="emit('toggle')">
    {{ texto }}
  </span>
</template>

<style scoped>
span {
  cursor: pointer;
}
</style>
