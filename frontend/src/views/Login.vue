<template>
  <div class="flex items-center justify-center min-h-[calc(100vh-8rem)]">
    <div class="card w-full max-w-md backdrop-blur-sm bg-white/90 shadow-xl border border-gray-100/50">
      <div class="p-8">
        <div class="text-center mb-8">
          <h1 class="text-3xl font-bold text-gray-900 tracking-tight">Welcome back</h1>
          <p class="text-sm text-gray-500 mt-2">Please enter your details to sign in.</p>
        </div>

        <form @submit.prevent="handleSubmit" class="space-y-5">
          <!-- Server Error -->
          <div v-if="serverError" class="p-3 bg-red-50 text-red-700 text-sm rounded-md border border-red-100 mb-4">
            {{ serverError }}
          </div>

          <div>
            <label for="username_or_email" class="block text-sm font-medium text-gray-700 mb-1">Username or Email</label>
            <input
              id="username_or_email"
              v-model="form.username_or_email"
              type="text"
              required
              class="input-field w-full px-4 py-2"
              placeholder="Enter your username or email"
              :disabled="authStore.isLoading"
            />
          </div>

          <div>
            <label for="password" class="block text-sm font-medium text-gray-700 mb-1">Password</label>
            <div class="relative">
              <input
                id="password"
                v-model="form.password"
                :type="showPassword ? 'text' : 'password'"
                required
                class="input-field w-full px-4 py-2 pr-10"
                placeholder="••••••••"
                :disabled="authStore.isLoading"
              />
              <button
                type="button"
                @click="showPassword = !showPassword"
                class="absolute inset-y-0 right-0 pr-3 flex items-center text-gray-400 hover:text-gray-600 focus:outline-none"
                tabindex="-1"
              >
                <EyeIcon v-if="!showPassword" class="h-5 w-5" />
                <EyeSlashIcon v-else class="h-5 w-5" />
              </button>
            </div>
          </div>

          <div class="flex items-center justify-between">
            <div class="flex items-center">
              <input
                id="remember_me"
                v-model="form.remember_me"
                type="checkbox"
                class="h-4 w-4 text-primary focus:ring-primary border-gray-300 rounded cursor-pointer transition-colors"
                :disabled="authStore.isLoading"
              />
              <label for="remember_me" class="ml-2 block text-sm text-gray-700 cursor-pointer">
                Remember me
              </label>
            </div>
          </div>

          <button
            type="submit"
            class="btn-primary w-full py-2.5 text-base relative overflow-hidden transition-all duration-300 ease-out hover:shadow-lg hover:shadow-primary/30"
            :disabled="authStore.isLoading || !isFormValid"
          >
            <span :class="{ 'opacity-0': authStore.isLoading }">Sign in</span>
            <div v-if="authStore.isLoading" class="absolute inset-0 flex items-center justify-center">
              <SpinnerIcon class="h-5 w-5 text-white animate-spin" />
            </div>
          </button>
        </form>

        <p class="mt-8 text-center text-sm text-gray-600">
          Don't have an account?
          <router-link to="/register" class="font-medium text-primary hover:text-primary-dark transition-colors">
            Sign up
          </router-link>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import { EyeIcon, EyeSlashIcon } from '@heroicons/vue/24/outline'
import SpinnerIcon from '@/components/SpinnerIcon.vue'

const router = useRouter()
const authStore = useAuthStore()
const toastStore = useToastStore()

const showPassword = ref(false)
const serverError = ref('')

const form = reactive({
  username_or_email: '',
  password: '',
  remember_me: false
})

const isFormValid = computed(() => {
  return form.username_or_email.trim() !== '' && form.password.trim() !== ''
})

onMounted(() => {
  authStore.clearError()
})

async function handleSubmit() {
  if (!isFormValid.value) return
  
  serverError.value = ''
  
  try {
    await authStore.login({
      username_or_email: form.username_or_email,
      password: form.password
    }, form.remember_me)
    
    toastStore.success('Welcome back!', 'You have successfully signed in.')
    router.push('/')
  } catch (error) {
    if (typeof error.response?.data?.detail === 'string') {
      serverError.value = error.response.data.detail
    } else {
      serverError.value = authStore.error || 'Failed to sign in. Please try again.'
    }
  }
}
</script>
