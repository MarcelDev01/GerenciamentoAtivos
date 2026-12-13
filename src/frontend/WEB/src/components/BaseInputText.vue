<template>
  <div class="flex flex-col gap-1.5 w-full">
    <!-- Label opcional -->
    <label v-if="label" :for="id" class="text-sm font-semibold text-slate-700 dark:text-slate-200">
      {{ label }}
      <span v-if="required" class="text-red-500 dark:text-red-400">*</span>
    </label>

    <!-- InputText do PrimeVue -->
    <InputText
      :id="id"
      v-model="modelValue"
      :placeholder="placeholder"
      :autofocus="autofocus"
      :disabled="disabled"
      class="w-full p-2 border rounded-lg bg-white dark:bg-slate-900 text-slate-800 dark:text-slate-100 placeholder:text-slate-400 dark:placeholder:text-slate-500 focus:ring-2 focus:ring-blue-500/20 focus:border-blue-500 dark:focus:border-blue-400 transition-colors duration-150 outline-hidden"
      :class="[
        error
          ? 'border-red-500! bg-red-50/20 dark:bg-red-950/20 focus:ring-red-500/20 focus:border-red-500!'
          : 'border-slate-200 dark:border-slate-700 hover:border-slate-300 dark:hover:border-slate-600 focus:border-blue-500 dark:focus:border-blue-400',
      ]"
    />

    <!-- Mensagem de erro opcional -->
    <small v-if="error && errorMessage" class="text-red-500 dark:text-red-400 text-xs font-medium">
      {{ errorMessage }}
    </small>
  </div>
</template>

<script setup lang="ts">
import InputText from 'primevue/inputtext'

interface Props {
  id?: string
  label?: string
  placeholder?: string
  required?: boolean
  autofocus?: boolean
  disabled?: boolean
  error?: boolean
  errorMessage?: string
}

withDefaults(defineProps<Props>(), {
  id: () => `input-${Math.random().toString(36).substring(2, 9)}`,
  label: '',
  placeholder: '',
  required: false,
  autofocus: false,
  disabled: false,
  error: false,
  errorMessage: '',
})

// Define o v-model de forma nativa no Vue 3
const modelValue = defineModel<any>()
</script>
