import { ref, computed } from 'vue'
import { defineStore } from 'pinia'
import { authService } from '@/services/auth'
import router from '@/router'

export const useAuthStore = defineStore('auth', () => {
  const user = ref(null)
  const token = ref(null)
  const isLoading = ref(false)
  const error = ref(null)

  const isAuthenticated = computed(() => !!token.value)
  const currentUser = computed(() => user.value)

  function setSession(tokenValue, userValue, rememberMe) {
    token.value = tokenValue
    user.value = userValue

    const storage = rememberMe ? localStorage : sessionStorage

    // Clear previous session
    localStorage.removeItem('auth_token')
    sessionStorage.removeItem('auth_token')
    localStorage.removeItem('auth_user')
    sessionStorage.removeItem('auth_user')

    if (tokenValue && userValue) {
      storage.setItem('auth_token', tokenValue)
      storage.setItem('auth_user', JSON.stringify(userValue))
    }
  }

  async function initAuth() {
    const storedToken =
      localStorage.getItem('auth_token') ||
      sessionStorage.getItem('auth_token')

    const storedUserStr =
      localStorage.getItem('auth_user') ||
      sessionStorage.getItem('auth_user')

    if (storedToken && storedUserStr) {
      token.value = storedToken

      try {
        user.value = JSON.parse(storedUserStr)
        await fetchMe()
      } catch (err) {
        logout()
      }
    }
  }

  async function register(data, rememberMe = false) {
    isLoading.value = true
    error.value = null

    try {
      const response = await authService.register(data)

      const responseData = response.data

      setSession(
        responseData.accessToken || responseData.access_token,
        responseData.user,
        rememberMe
      )

      return responseData
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.response?.data?.detail ||
        err.response?.data?.error ||
        err.message ||
        'Registration failed'

      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function login(data, rememberMe = false) {
    isLoading.value = true
    error.value = null

    try {
      const response = await authService.login(data)

      const responseData = response.data

      setSession(
        responseData.accessToken || responseData.access_token,
        responseData.user,
        rememberMe
      )

      return responseData
    } catch (err) {
      error.value =
        err.response?.data?.message ||
        err.response?.data?.detail ||
        err.response?.data?.error ||
        err.message ||
        'Login failed'

      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function fetchMe() {
    try {
      const response = await authService.getMe()

      user.value = response.data

      const rememberMe = !!localStorage.getItem('auth_token')
      const storage = rememberMe ? localStorage : sessionStorage

      storage.setItem('auth_user', JSON.stringify(response.data))

      return response.data
    } catch (err) {
      logout()
      throw err
    }
  }

  function logout() {
    token.value = null
    user.value = null

    localStorage.removeItem('auth_token')
    sessionStorage.removeItem('auth_token')
    localStorage.removeItem('auth_user')
    sessionStorage.removeItem('auth_user')

    if (router.currentRoute.value.path !== '/login') {
      router.push('/login')
    }
  }

  function clearError() {
    error.value = null
  }

  return {
    user,
    token,
    isLoading,
    error,
    isAuthenticated,
    currentUser,
    initAuth,
    register,
    login,
    logout,
    fetchMe,
    clearError
  }
})