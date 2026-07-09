import { createRouter, createWebHistory, createWebHashHistory } from 'vue-router'
import ContactList from '@/views/ContactList.vue'
import ContactAdd from '@/views/ContactAdd.vue'
import ContactEdit from '@/views/ContactEdit.vue'
import Login from '@/views/Login.vue'
import Register from '@/views/Register.vue'
import NotFound from '@/views/NotFound.vue'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: Login,
    meta: {
      title: 'Sign In - Phonebook',
    },
  },
  {
    path: '/register',
    name: 'Register',
    component: Register,
    meta: {
      title: 'Sign Up - Phonebook',
    },
  },
  {
    path: '/',
    name: 'ContactList',
    component: ContactList,
    meta: {
      title: 'Contacts - Phonebook',
    },
  },
  {
    path: '/add',
    name: 'ContactAdd',
    component: ContactAdd,
    meta: {
      title: 'Add Contact - Phonebook',
    },
  },
  {
    path: '/edit/:id',
    name: 'ContactEdit',
    component: ContactEdit,
    meta: {
      title: 'Edit Contact - Phonebook',
    },
    props: true,
  },
  {
    path: '/:pathMatch(.*)*',
    name: 'NotFound',
    component: NotFound,
    meta: {
      title: 'Page Not Found - Phonebook',
    },
  },
]

const router = createRouter({
  history: createWebHashHistory(),
  routes,
  scrollBehavior() {
    return { top: 0 }
  },
})

import { useAuthStore } from '@/stores/auth'

router.beforeEach((to, from, next) => {
  const title = to.meta?.title || 'Phonebook'
  document.title = title

  const authStore = useAuthStore()

  // Public routes that don't require authentication
  const publicRoutes = ['/login', '/register']
  const isPublicRoute = publicRoutes.includes(to.path)

  if (!authStore.isAuthenticated && !isPublicRoute) {
    // Not logged in and trying to access a protected route
    next('/login')
  } else if (authStore.isAuthenticated && isPublicRoute) {
    // Logged in and trying to access login/register
    next('/')
  } else {
    // Proceed normally
    next()
  }
})

export default router