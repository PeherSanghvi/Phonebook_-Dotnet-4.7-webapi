<template>
  <div class="min-h-screen bg-background flex flex-col">
    <nav class="bg-white shadow-sm border-b border-gray-100 shrink-0">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between h-16">
          <div class="flex items-center">
            <router-link
              to="/"
              class="flex items-center gap-2"
            >
              <PhoneIcon class="h-8 w-8 text-primary" />
              <div class="flex flex-col justify-center">
                <span class="text-xl font-medium text-gray-900 tracking-tight leading-tight">Phonebook</span>
                <span class="text-xs text-gray-500 font-normal leading-tight" v-if="contactStore.total > 0">
                  {{ contactStore.total }} contacts
                </span>
              </div>
            </router-link>
          </div>
          <div class="flex items-center gap-4">
            <template v-if="authStore.isAuthenticated">
              <router-link
                to="/"
                class="text-gray-500 hover:text-primary px-3 py-2 rounded-md text-sm font-medium transition-colors"
                :class="{ 'text-primary bg-primary/10': $route.path === '/' }"
              >
                Contacts
              </router-link>
              <router-link
                to="/add"
                class="btn-primary py-1.5 px-3 text-sm"
              >
                Add Contact
              </router-link>
              
              <div class="h-6 w-px bg-gray-200 mx-2"></div>
              
              <div class="flex items-center gap-3">
                <span class="text-sm font-medium text-gray-700">{{ authStore.currentUser?.full_name || authStore.currentUser?.username }}</span>
                <button 
                  @click="handleLogout" 
                  class="text-sm text-gray-500 hover:text-red-600 font-medium transition-colors"
                >
                  Logout
                </button>
              </div>
            </template>
            
            <template v-else>
              <router-link
                to="/login"
                class="text-gray-600 hover:text-primary px-3 py-2 rounded-md text-sm font-medium transition-colors"
              >
                Sign In
              </router-link>
              <router-link
                to="/register"
                class="btn-primary py-1.5 px-4 text-sm"
              >
                Sign Up
              </router-link>
            </template>
          </div>
        </div>
      </div>
    </nav>

    <main class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 flex-grow w-full">
      <router-view v-slot="{ Component }">
        <transition
          name="fade"
          mode="out-in"
        >
          <component :is="Component" />
        </transition>
      </router-view>
    </main>

    <ToastNotification />

    <footer class="bg-white border-t border-gray-100 mt-auto shrink-0">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4">
        <p class="text-center text-sm text-gray-400">
          Phonebook v{{ version }} — Built with Vue 3 & FastAPI
        </p>
      </div>
    </footer>
  </div>
</template>

<script setup>
import { PhoneIcon } from '@heroicons/vue/24/outline'
import ToastNotification from '@/components/ToastNotification.vue'
import { useContactStore } from '@/stores/contact'
import { useAuthStore } from '@/stores/auth'
import { useRouter } from 'vue-router'

const contactStore = useContactStore()
const authStore = useAuthStore()
const router = useRouter()
const version = import.meta.env.VITE_APP_VERSION || '1.0.0'

function handleLogout() {
  authStore.logout()
}
</script>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>