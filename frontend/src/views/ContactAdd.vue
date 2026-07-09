<template>
  <div class="max-w-2xl mx-auto">
    <div class="mb-6">
      <router-link
        to="/"
        class="text-sm text-primary hover:brightness-90 flex items-center gap-1"
      >
        <ArrowLeftIcon class="h-4 w-4" />
        Back to contacts
      </router-link>
    </div>

    <div class="card">
      <div class="card-header">
        <h1 class="text-lg font-semibold text-gray-900">
          Add Contact
        </h1>
        <p class="text-sm text-gray-500 mt-1">
          Fill in the details below to create a new contact.
        </p>
      </div>
      <div class="card-body">
        <ContactForm
          :is-submitting="isSubmitting"
          submit-label="Create Contact"
          :server-errors="serverErrors"
          @submit="handleSubmit"
        />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowLeftIcon } from '@heroicons/vue/24/outline'
import { useContactStore } from '@/stores/contact'
import { useToastStore } from '@/stores/toast'

import ContactForm from '@/components/ContactForm.vue'

const router = useRouter()
const contactStore = useContactStore()
const toastStore = useToastStore()

const isSubmitting = ref(false)
const serverErrors = ref({})

async function handleSubmit(formData) {
  isSubmitting.value = true
  serverErrors.value = {}

  try {
    await contactStore.createContact(formData)
    toastStore.success('Contact created', `${formData.name} has been added to your phonebook.`)
    router.push('/')
  } catch (error) {
    // .NET backend returns { success, message } — not FastAPI's { detail }
    const msg = error.response?.data?.message || error.response?.data?.detail || ''

    if (error.response?.status === 409) {
      if (msg.toLowerCase().includes('phone')) {
        serverErrors.value.phone_number = 'A contact with this phone number already exists.'
      } else if (msg.toLowerCase().includes('email')) {
        serverErrors.value.email = 'A contact with this email already exists.'
      } else {
        toastStore.error('Error', msg || 'A contact with this information already exists.')
      }
    } else if (error.response?.status === 400) {
      // ModelState validation errors: { success, message, errors: { field: [msgs] } }
      const fieldErrors = error.response?.data?.errors || {}
      let handled = false
      for (const [field, messages] of Object.entries(fieldErrors)) {
        const key = field.toLowerCase()
        // Map C# PascalCase field names back to the snake_case keys the form uses
        const formKey = key === 'phonenumber' ? 'phone_number' : key
        serverErrors.value[formKey] = Array.isArray(messages) ? messages[0] : messages
        handled = true
      }
      if (!handled) {
        toastStore.error('Validation Error', msg || 'Please check the form and try again.')
      } else {
        toastStore.error('Validation Error', 'Please check the highlighted fields.')
      }
    } else {
      toastStore.error('Error', msg || error.message || 'Failed to create contact. Please try again.')
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>
