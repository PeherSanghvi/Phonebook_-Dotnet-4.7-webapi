<template>
  <div class="flex items-center justify-center min-h-[calc(100vh-8rem)] py-8">
    <div class="card w-full max-w-md backdrop-blur-sm bg-white/90 shadow-xl border border-gray-100/50">
      <div class="p-8">
        <div class="text-center mb-8">
          <h1 class="text-3xl font-bold text-gray-900 tracking-tight">Create an account</h1>
          <p class="text-sm text-gray-500 mt-2">Join Phonebook to manage your contacts.</p>
        </div>

        <form @submit.prevent="handleSubmit" class="space-y-5">
          <!-- Server Error -->
          <div v-if="serverError" class="p-3 bg-red-50 text-red-700 text-sm rounded-md border border-red-100 mb-4">
            {{ serverError }}
          </div>

          <div>
            <label for="fullName" class="block text-sm font-medium text-gray-700 mb-1">Full Name</label>
            <input
              id="fullName"
              v-model="form.fullName"
              type="text"
              required
              class="input-field w-full px-4 py-2"
              placeholder="Jane Doe"
              :disabled="authStore.isLoading"
              :class="{ 'border-red-300 focus:ring-red-500': validationErrors.fullName }"
            />
            <p v-if="validationErrors.fullName" class="mt-1 text-xs text-red-600">{{ validationErrors.fullName }}</p>
          </div>

          <div>
            <label for="username" class="block text-sm font-medium text-gray-700 mb-1">Username</label>
            <input
              id="username"
              v-model="form.username"
              type="text"
              required
              class="input-field w-full px-4 py-2"
              placeholder="jane_doe"
              :disabled="authStore.isLoading"
              :class="{ 'border-red-300 focus:ring-red-500': validationErrors.username }"
            />
            <p v-if="validationErrors.username" class="mt-1 text-xs text-red-600">{{ validationErrors.username }}</p>
          </div>

          <div>
            <label for="email" class="block text-sm font-medium text-gray-700 mb-1">Email</label>
            <input
              id="email"
              v-model="form.email"
              type="email"
              required
              class="input-field w-full px-4 py-2"
              placeholder="jane@example.com"
              :disabled="authStore.isLoading"
              :class="{ 'border-red-300 focus:ring-red-500': validationErrors.email }"
            />
            <p v-if="validationErrors.email" class="mt-1 text-xs text-red-600">{{ validationErrors.email }}</p>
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
                :class="{ 'border-red-300 focus:ring-red-500': validationErrors.password }"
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
            <p v-if="validationErrors.password" class="mt-1 text-xs text-red-600">{{ validationErrors.password }}</p>
            <p v-else class="mt-1 text-xs text-gray-500">Must be at least 8 characters.</p>
          </div>

          <div>
            <label for="confirmPassword" class="block text-sm font-medium text-gray-700 mb-1">Confirm Password</label>
            <div class="relative">
              <input
                id="confirmPassword"
                v-model="form.confirmPassword"
                :type="showConfirmPassword ? 'text' : 'password'"
                required
                class="input-field w-full px-4 py-2 pr-10"
                placeholder="••••••••"
                :disabled="authStore.isLoading"
                :class="{ 'border-red-300 focus:ring-red-500': validationErrors.confirmPassword }"
              />
              <button
                type="button"
                @click="showConfirmPassword = !showConfirmPassword"
                class="absolute inset-y-0 right-0 pr-3 flex items-center text-gray-400 hover:text-gray-600 focus:outline-none"
                tabindex="-1"
              >
                <EyeIcon v-if="!showConfirmPassword" class="h-5 w-5" />
                <EyeSlashIcon v-else class="h-5 w-5" />
              </button>
            </div>
            <p v-if="validationErrors.confirmPassword" class="mt-1 text-xs text-red-600">{{ validationErrors.confirmPassword }}</p>
          </div>

          <button
            type="submit"
            class="btn-primary w-full py-2.5 text-base relative overflow-hidden transition-all duration-300 ease-out hover:shadow-lg hover:shadow-primary/30 mt-6"
            :disabled="authStore.isLoading"
          >
            <span :class="{ 'opacity-0': authStore.isLoading }">Sign up</span>
            <div v-if="authStore.isLoading" class="absolute inset-0 flex items-center justify-center">
              <SpinnerIcon class="h-5 w-5 text-white animate-spin" />
            </div>
          </button>
        </form>

        <p class="mt-8 text-center text-sm text-gray-600">
          Already have an account?
          <router-link to="/login" class="font-medium text-primary hover:text-primary-dark transition-colors">
            Sign in
          </router-link>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import { EyeIcon, EyeSlashIcon } from '@heroicons/vue/24/outline'
import SpinnerIcon from '@/components/SpinnerIcon.vue'

const router = useRouter()
const authStore = useAuthStore()
const toastStore = useToastStore()

const showPassword = ref(false)
const showConfirmPassword = ref(false)
const serverError = ref('')
const validationErrors = ref({})

const form = reactive({
  fullName: '',
  username: '',
  email: '',
  password: '',
  confirmPassword: ''
})

onMounted(() => {
  authStore.clearError()
})

function validateForm() {
  validationErrors.value = {}
  let isValid = true
  
  if (form.password.length < 8) {
    validationErrors.value.password = 'Password must be at least 8 characters'
    isValid = false
  }
  
  if (form.password !== form.confirmPassword) {
    validationErrors.value.confirmPassword = 'Passwords do not match'
    isValid = false
  }
  
  if (!/^[a-zA-Z0-9_]+$/.test(form.username)) {
    validationErrors.value.username = 'Username can only contain letters, numbers, and underscores'
    isValid = false
  }
  
  return isValid
}

async function handleSubmit() {
  if (!validateForm()) return
  
  serverError.value = ''
  
  try {
    await authStore.register(form)
    
    toastStore.success('Account created!', 'Welcome to Phonebook.')
    router.push('/')
  } catch (error) {
    if (error.response?.status === 422) {
      // Handle Pydantic validation errors
      const errors = error.response.data?.detail || []
      if (Array.isArray(errors)) {
        errors.forEach(err => {
          const field = err.loc?.[1] || err.loc?.[0]
          if (field) {
            validationErrors.value[field] = err.msg
          }
        })
      }
    } else if (error.response?.status === 409) {
      // Handle conflict errors (username/email already exists)
      serverError.value = error.response.data?.detail || 'An account with this information already exists.'
    } else {
      serverError.value = authStore.error || 'Failed to create account. Please try again.'
    }
  }
}
</script>
