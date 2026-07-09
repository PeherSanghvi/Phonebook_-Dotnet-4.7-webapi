<template>
  <div class="relative" ref="searchContainer">
    <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none z-10">
      <MagnifyingGlassIcon class="h-5 w-5 text-gray-400" />
    </div>
    <input
      :value="modelValue"
      type="text"
      class="input-field pl-10 pr-10"
      :placeholder="placeholder"
      @input="handleInput"
      @keydown.down.prevent="navigateDown"
      @keydown.up.prevent="navigateUp"
      @keydown.enter.prevent="selectItem"
      @focus="showSuggestions = true"
    >
    <button
      v-if="modelValue"
      class="absolute inset-y-0 right-0 pr-3 flex items-center text-gray-400 hover:text-gray-600 z-10"
      @click="clearInput"
    >
      <XMarkIcon class="h-5 w-5" />
    </button>
    
    <!-- Suggestions Dropdown -->
    <div
      v-if="showSuggestions && (suggestions.length > 0 || isLoading)"
      class="absolute z-20 w-full mt-1 bg-white rounded-md shadow-lg border border-gray-200 overflow-hidden"
    >
      <div v-if="isLoading" class="p-3 text-sm text-gray-500 text-center flex items-center justify-center gap-2">
        <SpinnerIcon class="w-4 h-4 text-primary animate-spin" />
        Searching...
      </div>
      <ul v-else class="max-h-60 overflow-auto py-1">
        <li
          v-for="(name, index) in suggestions"
          :key="name"
          class="px-4 py-2 cursor-pointer text-sm hover:bg-gray-100"
          :class="{ 'bg-primary/10': index === selectedIndex }"
          @click="selectSuggestion(name)"
          @mouseenter="selectedIndex = index"
        >
          <span class="font-medium text-gray-900" v-html="highlightMatch(name, modelValue)"></span>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { MagnifyingGlassIcon, XMarkIcon } from '@heroicons/vue/24/outline'
import SpinnerIcon from '@/components/SpinnerIcon.vue'
import { contactService } from '@/services/contact'

const props = defineProps({
  modelValue: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: 'Search...',
  },
})

const emit = defineEmits(['update:modelValue', 'search'])

const searchContainer = ref(null)
const suggestions = ref([])
const showSuggestions = ref(false)
const isLoading = ref(false)
const selectedIndex = ref(-1)

let debounceTimeout = null

// Fetch suggestions when input changes
const handleInput = (event) => {
  const value = event.target.value
  emit('update:modelValue', value)
  
  if (!value.trim()) {
    suggestions.value = []
    showSuggestions.value = false
    return
  }
  
  showSuggestions.value = true
  isLoading.value = true
  clearTimeout(debounceTimeout)
  
  debounceTimeout = setTimeout(async () => {
    try {
      const response = await contactService.getSuggestions(value)
      suggestions.value = response.data.data || []
      selectedIndex.value = -1
    } catch (error) {
      console.error('Failed to fetch suggestions', error)
      suggestions.value = []
    } finally {
      isLoading.value = false
    }
  }, 300)
}

const clearInput = () => {
  emit('update:modelValue', '')
  suggestions.value = []
  showSuggestions.value = false
  emit('search')
}

// Keyboard Navigation
const navigateDown = () => {
  if (showSuggestions.value && suggestions.value.length > 0) {
    if (selectedIndex.value < suggestions.value.length - 1) {
      selectedIndex.value++
    } else {
      selectedIndex.value = 0 // loop to top
    }
  }
}

const navigateUp = () => {
  if (showSuggestions.value && suggestions.value.length > 0) {
    if (selectedIndex.value > 0) {
      selectedIndex.value--
    } else {
      selectedIndex.value = suggestions.value.length - 1 // loop to bottom
    }
  }
}

const selectItem = () => {
  if (showSuggestions.value && selectedIndex.value >= 0 && selectedIndex.value < suggestions.value.length) {
    selectSuggestion(suggestions.value[selectedIndex.value])
  } else {
    // If nothing selected, just trigger search or close dropdown
    showSuggestions.value = false
    emit('search')
  }
}

const selectSuggestion = (name) => {
  emit('update:modelValue', name)
  suggestions.value = []
  showSuggestions.value = false
  emit('search')
}

// Text highlighting helper
const highlightMatch = (text, query) => {
  if (!query || !text) return text
  const escapedQuery = query.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')
  const regex = new RegExp(`(${escapedQuery})`, 'gi')
  return text.toString().replace(regex, '<strong class="font-medium text-primary">$1</strong>')
}

// Click outside to close
const handleClickOutside = (event) => {
  if (searchContainer.value && !searchContainer.value.contains(event.target)) {
    showSuggestions.value = false
  }
}

onMounted(() => {
  document.addEventListener('click', handleClickOutside)
})

onUnmounted(() => {
  clearTimeout(debounceTimeout)
  document.removeEventListener('click', handleClickOutside)
})
</script>