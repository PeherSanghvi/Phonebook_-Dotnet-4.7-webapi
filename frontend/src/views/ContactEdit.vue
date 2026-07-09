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

    <div
      v-if="contactStore.isLoading"
      class="card"
    >
      <div class="card-body">
        <LoadingSpinner message="Loading contact..." />
      </div>
    </div>

    <div
      v-else-if="!contact"
      class="card"
    >
      <div class="card-body text-center py-12">
        <ExclamationTriangleIcon class="h-12 w-12 text-yellow-400 mx-auto mb-4" />
        <h3 class="text-lg font-medium text-gray-900">
          Contact not found
        </h3>
        <p class="text-sm text-gray-500 mt-2">
          The contact you're looking for doesn't exist or has been deleted.
        </p>
        <router-link
          to="/"
          class="btn-primary mt-6 inline-flex"
        >
          Back to Contacts
        </router-link>
      </div>
    </div>

    <div
      v-else
      class="card"
    >
      <div class="card-header">
        <h1 class="text-lg font-semibold text-gray-900">
          Edit Contact
        </h1>
        <p class="text-sm text-gray-500 mt-1">
          Update the contact information below.
        </p>
      </div>
      <div class="card-body">
        <ContactForm
          :initial-data="contact"
          :is-submitting="isSubmitting"
          submit-label="Update Contact"
          :server-errors="serverErrors"
          @submit="handleSubmit"
        />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ArrowLeftIcon, ExclamationTriangleIcon } from '@heroicons/vue/24/outline'
import { useContactStore } from '@/stores/contact'
import { useToastStore } from '@/stores/toast'

import ContactForm from '@/components/ContactForm.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'

const props = defineProps({
  id: {
    type: [String, Number],
    required: true,
  },
})

const router = useRouter()
const route = useRoute()
const contactStore = useContactStore()
const toastStore = useToastStore()

const isSubmitting = ref(false)
const serverErrors = ref({})

const contactId = computed(() => parseInt(props.id || route.params.id))
const contact = computed(() => contactStore.currentContact)

onMounted(async () => {
  try {
    await contactStore.fetchContact(contactId.value)
  } catch (error) {
    if (error.response?.status === 404) {
      toastStore.error('Not Found', 'The contact you are trying to edit does not exist.')
    } else {
      toastStore.error('Error', 'Failed to load contact. Please try again.')
    }
  }
})

async function handleSubmit(formData) {
  isSubmitting.value = true
  serverErrors.value = {}

  try {
    await contactStore.updateContact(contactId.value, formData)
    toastStore.success('Contact updated', `${formData.name} has been updated successfully.`)
    router.push('/')
  } catch (error) {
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
      const fieldErrors = error.response?.data?.errors || {}
      let handled = false
      for (const [field, messages] of Object.entries(fieldErrors)) {
        const key = field.toLowerCase()
        const formKey = key === 'phonenumber' ? 'phone_number' : key
        serverErrors.value[formKey] = Array.isArray(messages) ? messages[0] : messages
        handled = true
      }
      if (!handled) {
        toastStore.error('Validation Error', msg || 'Please check the form and try again.')
      } else {
        toastStore.error('Validation Error', 'Please check the highlighted fields.')
      }
    } else if (error.response?.status === 404) {
      toastStore.error('Not Found', 'The contact you are trying to update no longer exists.')
    } else {
      toastStore.error('Error', msg || 'Failed to update contact. Please try again.')
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>
