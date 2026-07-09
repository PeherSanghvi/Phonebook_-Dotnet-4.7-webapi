<template>
  <div class="group flex items-center justify-between py-3 border-b border-gray-100 hover:bg-gray-50/50 transition-colors">
    <div class="flex items-center gap-4 min-w-0">
      <!-- Avatar -->
      <div
        class="h-10 w-10 rounded-full flex items-center justify-center flex-shrink-0 text-sm font-medium"
        :style="{ backgroundColor: avatarTheme.bg, color: avatarTheme.text }"
      >
        {{ initial }}
      </div>

      <!-- Contact Info -->
      <div class="min-w-0 flex flex-col justify-center">
        <h3 class="text-sm font-medium text-gray-900 truncate">
          {{ contact.name }}
        </h3>
        <p class="text-xs text-gray-500 mt-0.5 truncate">
          <span v-if="contact.email">{{ contact.email }}</span>
          <span v-else-if="contact.address">{{ contact.address }}</span>
          <span v-else class="text-gray-400 italic">No additional details</span>
        </p>
      </div>
    </div>

    <!-- Right Side: Phone & Actions -->
    <div class="flex items-center gap-4 flex-shrink-0">
      <div class="hidden sm:flex items-center gap-1.5 text-sm text-gray-600">
        <PhoneIcon class="h-4 w-4 text-gray-400" />
        <span>{{ contact.phone_number }}</span>
      </div>
      
      <!-- Actions (Visible on hover) -->
      <div class="flex items-center gap-1 opacity-0 group-hover:opacity-100 focus-within:opacity-100 transition-opacity">
        <router-link
          :to="`/edit/${contact.id}`"
          class="p-1.5 text-gray-400 hover:text-primary hover:bg-primary/10 rounded-md transition-colors focus:outline-none focus:ring-2 focus:ring-primary focus:ring-offset-1 focus:ring-offset-background"
          title="Edit"
        >
          <PencilIcon class="h-4 w-4" />
        </router-link>
        <button
          class="p-1.5 text-gray-400 hover:text-secondary hover:bg-secondary/10 rounded-md transition-colors focus:outline-none focus:ring-2 focus:ring-secondary focus:ring-offset-1 focus:ring-offset-background"
          title="Delete"
          @click="$emit('delete', contact.id)"
        >
          <TrashIcon class="h-4 w-4" />
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import {
  PhoneIcon,
  PencilIcon,
  TrashIcon,
} from '@heroicons/vue/24/outline'

const props = defineProps({
  contact: {
    type: Object,
    required: true,
  },
})

defineEmits(['delete'])

const initial = computed(() => {
  return props.contact.name ? props.contact.name.charAt(0).toUpperCase() : '?'
})

// Color-coded initials logic
const colorPairs = [
  { bg: '#E1F5EE', text: '#085041' }, // Teal
  { bg: '#FAECE7', text: '#712B13' }, // Coral
  { bg: '#FAEEDA', text: '#633806' }, // Amber
  { bg: '#E6F1FB', text: '#0C447C' }, // Blue
  { bg: '#FBEAF0', text: '#72243E' }, // Pink
]

const avatarTheme = computed(() => {
  const charCode = initial.value.charCodeAt(0) || 0
  const index = charCode % colorPairs.length
  return colorPairs[index]
})
</script>
