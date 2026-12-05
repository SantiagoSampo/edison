import VistaIniciarSesion from '@/vistas/VistaIniciarSesion.vue'
import VistaCatalogo from '@/vistas/VistaCatalogo.vue'
import VistaReservas from '@/vistas/VistaReservas.vue'
import { usarSesion } from '@/composables/usarSesion'
import { createRouter, createWebHistory } from 'vue-router'
import VistaPagos from '@/vistas/VistaPagos.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/iniciar-sesion',
      name: 'iniciar-sesion',
      component: VistaIniciarSesion,
      meta: { soloAnonimos: true },
    },
    {
      path: '/catalogo',
      name: 'catalogo',
      component: VistaCatalogo,
    },
    {
      path: '/reservas',
      name: 'reservas',
      component: VistaReservas,
      meta: { requiereSesion: true },
    },
    {
      path: '/pagos',
      name: 'pagos',
      component: VistaPagos,
      meta: { requiereSesion: true },
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/catalogo',
    },
  ],
})

router.beforeEach((to) => {
  const { esValida } = usarSesion()

  if (to.meta.requiereSesion && !esValida.value) {
    return {
      name: 'iniciar-sesion',
      query: { redirect: to.fullPath },
    }
  }

  if (to.meta.soloAnonimos && esValida.value) {
    return { name: 'catalogo' }
  }
})

export default router
