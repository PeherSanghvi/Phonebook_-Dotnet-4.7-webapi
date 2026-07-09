import apiClient from './api'

export const authService = {
  register(data) {
    return apiClient.post('/auth/register', data)
  },

  login(data) {
    return apiClient.post('/auth/login', data)
  },

  getMe() {
    return apiClient.get('/auth/me')
  }
}
