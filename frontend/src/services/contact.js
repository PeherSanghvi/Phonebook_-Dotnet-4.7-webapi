import apiClient from './api'

export const contactService = {
  getAll(params = {}) {
    return apiClient.get('/contacts', { params })
  },

  getById(id) {
    return apiClient.get(`/contacts/${id}`)
  },

  create(data) {
    return apiClient.post('/contacts', data)
  },

  update(id, data) {
    return apiClient.put(`/contacts/${id}`, data)
  },

  delete(id) {
    return apiClient.delete(`/contacts/${id}`)
  },

  getSuggestions(q) {
    return apiClient.get('/contacts/suggestions', { params: { q } })
  },
}

export default apiClient
