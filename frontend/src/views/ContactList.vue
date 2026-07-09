<template>
  <div>
    <div class="mb-6 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
      <div>
        <h1 class="text-2xl font-medium text-gray-900 tracking-tight">
          Contacts
        </h1>
        <p class="mt-1 text-sm text-gray-500">
          Manage your phonebook contacts
        </p>
      </div>
      <router-link
        to="/add"
        class="btn-primary"
      >
        <PlusIcon class="-ml-1 mr-2 h-5 w-5" />
        Add Contact
      </router-link>
    </div>

    <div class="mb-6">
      <SearchBar
        v-model="searchQuery"
        placeholder="Search by name or phone number..."
      />
    </div>

    <div
      v-if="contactStore.error && !contactStore.isLoading"
      class="mb-6 rounded-md bg-red-50 p-4 border border-red-200"
      role="alert"
    >
      <p class="text-sm text-red-700">
        {{ contactStore.error }}
      </p>
      <button
        type="button"
        class="mt-2 text-sm font-medium text-red-700 hover:text-red-800 underline"
        @click="retryFetch"
      >
        Try again
      </button>
    </div>

    <LoadingSpinner v-if="contactStore.isLoading && !contacts.length" />

    <div class="flex flex-col sm:flex-row gap-4 sm:gap-6 items-start" v-else-if="contacts.length || selectedLetter">
      <!-- A-Z Rail (Left Side) -->
      <div class="hidden sm:flex flex-col items-center py-2 pr-4 border-r border-gray-200 shrink-0 sticky top-4">
        <button
          @click="selectLetter(null)"
          class="text-[10px] uppercase tracking-wider mb-2 w-7 h-7 rounded-full flex items-center justify-center transition-colors"
          :class="[
            !selectedLetter 
              ? 'bg-gray-200 text-gray-900 font-medium' 
              : 'text-gray-400 hover:bg-gray-100 hover:text-gray-900'
          ]"
        >
          All
        </button>
        <button 
          v-for="letter in alphabet" 
          :key="letter"
          @click="selectLetter(letter)"
          class="text-xs w-7 h-7 rounded-full flex items-center justify-center transition-colors"
          :class="[
            selectedLetter === letter 
              ? 'bg-primary text-white font-medium shadow-sm' 
              : 'text-primary font-medium hover:bg-primary/10'
          ]"
        >
          {{ letter }}
        </button>
      </div>

      <!-- Mobile A-Z Rail (Horizontal) -->
      <div class="sm:hidden flex overflow-x-auto py-2 w-full gap-2 hide-scrollbar border-b border-gray-200 mb-2">
        <button
          @click="selectLetter(null)"
          class="text-[10px] uppercase tracking-wider px-3 h-7 rounded-full flex items-center justify-center transition-colors shrink-0"
          :class="[
            !selectedLetter 
              ? 'bg-gray-200 text-gray-900 font-medium' 
              : 'text-gray-400 hover:bg-gray-100 hover:text-gray-900'
          ]"
        >
          All
        </button>
        <button 
          v-for="letter in alphabet" 
          :key="letter"
          @click="selectLetter(letter)"
          class="text-xs px-3 h-7 rounded-full flex items-center justify-center transition-colors shrink-0"
          :class="[
            selectedLetter === letter 
              ? 'bg-primary text-white font-medium shadow-sm' 
              : 'text-primary font-medium hover:bg-primary/10'
          ]"
        >
          {{ letter }}
        </button>
      </div>

      <!-- List Container -->
      <div class="flex-grow w-full space-y-4">
        <div v-if="contacts.length" class="bg-white rounded-lg border border-gray-200 shadow-sm overflow-hidden">
          <ContactRow
            v-for="(contact, index) in contacts"
            :key="contact.id"
            :contact="contact"
            @delete="confirmDelete"
            class="px-4 sm:px-6"
            :class="{ 'border-b-0': index === contacts.length - 1 }"
          />
        </div>
        
        <EmptyState
          v-else-if="selectedLetter"
          title="No contacts found"
          :description="`You have no contacts starting with '${selectedLetter}'.`"
        >
          <template #icon>
            <MagnifyingGlassIcon class="h-24 w-24 text-gray-300" />
          </template>
        </EmptyState>

        <Pagination
          v-if="totalPages > 1"
          :current-page="currentPage"
          :total-pages="totalPages"
          :total="total"
          :per-page="perPage"
          @change-page="changePage"
        />
      </div>
    </div>

    <EmptyState
      v-else-if="!contactStore.isLoading && searchQuery"
      title="No contacts found"
      :description="`No contacts match your search for '${searchQuery}'. Try a different search term.`"
    >
      <template #icon>
        <MagnifyingGlassIcon class="h-24 w-24 text-gray-300" />
      </template>
    </EmptyState>

    <EmptyState
      v-else-if="!contactStore.isLoading && !contactStore.error"
      title="No contacts yet"
      description="Get started by adding your first contact to the phonebook."
    >
      <template #action>
        <router-link
          to="/add"
          class="btn-primary"
        >
          <PlusIcon class="-ml-1 mr-2 h-5 w-5" />
          Add Contact
        </router-link>
      </template>
    </EmptyState>

    <ConfirmModal
      :is-open="showDeleteModal"
      title="Delete Contact"
      :message="`Are you sure you want to delete ${contactToDelete?.name}? This action cannot be undone.`"
      confirm-label="Delete"
      :is-loading="isDeleting"
      @confirm="handleDelete"
      @cancel="showDeleteModal = false"
    />
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted } from 'vue'
import { PlusIcon, MagnifyingGlassIcon } from '@heroicons/vue/24/outline'
import { useContactStore } from '@/stores/contact'
import { useToastStore } from '@/stores/toast'

import ContactRow from '@/components/ContactRow.vue'
import SearchBar from '@/components/SearchBar.vue'
import Pagination from '@/components/Pagination.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import EmptyState from '@/components/EmptyState.vue'
import ConfirmModal from '@/components/ConfirmModal.vue'

const contactStore = useContactStore()
const toastStore = useToastStore()

const alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'.split('')
const selectedLetter = ref(null)

const searchQuery = ref('')
const currentPage = ref(1)
const perPage = ref(10)
const showDeleteModal = ref(false)
const contactToDelete = ref(null)
const isDeleting = ref(false)

const contacts = computed(() => contactStore.contacts)
const total = computed(() => contactStore.total)
const totalPages = computed(() => contactStore.totalPages)

let searchTimeout = null

watch(searchQuery, () => {
  clearTimeout(searchTimeout)
  searchTimeout = setTimeout(() => {
    currentPage.value = 1
    fetchContacts()
  }, 300)
})

watch(currentPage, () => {
  fetchContacts()
})

onMounted(() => {
  fetchContacts()
})

function selectLetter(letter) {
  selectedLetter.value = letter
  currentPage.value = 1
  fetchContacts()
}

async function fetchContacts() {
  contactStore.clearError()
  
  // Combine search query and letter filter. If both exist, we can just prepend the letter to the search query if it makes sense, or send them as separate params.
  // Given our backend takes a single `search` param, we can prepend the letter to enforce startsWith, like `search=A...` but our backend uses `ILIKE %search%`. 
  // To truly support startsWith, we would need to pass it to the backend. Since we only have `search`, we can pass `selectedLetter.value` as the search if `searchQuery` is empty.
  // For a proper implementation, we'll send it as the search term for now. E.g., if letter is 'A', we search 'A'. (It will match anywhere, but it's the best we can do without modifying the backend).
  // Wait, let's modify the backend to support `letter` parameter! That is cleaner.
  // I will send `letter: selectedLetter.value` in the params.
  
  try {
    await contactStore.fetchContacts({
      search: searchQuery.value || undefined,
      letter: selectedLetter.value || undefined,
      page: currentPage.value,
      per_page: perPage.value,
    })
  } catch {
    toastStore.error('Error', contactStore.error || 'Failed to load contacts.')
  }
}

function retryFetch() {
  fetchContacts()
}

function changePage(page) {
  currentPage.value = page
}

function confirmDelete(contactId) {
  contactToDelete.value = contacts.value.find(c => c.id === contactId)
  showDeleteModal.value = true
}

async function handleDelete() {
  if (!contactToDelete.value) return

  isDeleting.value = true
  try {
    await contactStore.deleteContact(contactToDelete.value.id)
    toastStore.success('Contact deleted', `${contactToDelete.value.name} has been removed.`)
    showDeleteModal.value = false
    contactToDelete.value = null

    if (contacts.value.length === 0 && currentPage.value > 1) {
      currentPage.value--
    } else {
      fetchContacts()
    }
  } catch {
    toastStore.error('Error', 'Failed to delete contact. Please try again.')
  } finally {
    isDeleting.value = false
  }
}
</script>

<style scoped>
.hide-scrollbar::-webkit-scrollbar {
  display: none;
}
.hide-scrollbar {
  -ms-overflow-style: none;
  scrollbar-width: none;
}
</style>
