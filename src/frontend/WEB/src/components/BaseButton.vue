<template>
  <Button
    :class="[
      'font-medium !border-none !outline-hidden shrink-0 flex items-center justify-center gap-2 transition-colors duration-200 cursor-pointer',
      !iconOnly ? 'shadow-xs' : '!bg-transparent shadow-none!',
      !iconOnly && props.severity === 'primary'
        ? '!bg-blue-600 hover:!bg-blue-700 !text-white'
        : '',
      !iconOnly && props.severity === 'secondary'
        ? '!bg-slate-100 hover:!bg-slate-200 !text-slate-700 dark:!bg-slate-800 dark:hover:!bg-slate-700 dark:!text-slate-200'
        : '',
      !iconOnly && props.severity === 'danger' ? '!bg-red-600 hover:!bg-red-700 !text-white' : '',
      !iconOnly && props.severity === 'warning'
        ? '!bg-amber-500 hover:!bg-amber-600 !text-white'
        : '',
      !iconOnly && props.severity === 'success'
        ? '!bg-green-500 hover:!bg-green-600 !text-white'
        : '',

      iconOnly && props.severity === 'primary'
        ? '!text-blue-600 hover:!bg-blue-50 dark:!text-blue-400 dark:hover:!bg-blue-950/50'
        : '',
      iconOnly && props.severity === 'secondary'
        ? '!text-slate-600 hover:!bg-slate-100 dark:!text-slate-400 dark:hover:!bg-slate-800'
        : '',
      iconOnly && props.severity === 'danger'
        ? '!text-red-600 hover:!bg-red-50 dark:!text-red-400 dark:hover:!bg-red-950/50'
        : '',
      iconOnly && props.severity === 'warning'
        ? '!text-amber-600 hover:!bg-amber-50 dark:!text-amber-400 dark:hover:!bg-amber-950/50'
        : '',
      iconOnly && props.severity === 'success'
        ? '!text-green-600 hover:!bg-green-50 dark:!text-green-400 dark:hover:!bg-green-950/50'
        : '',
      customClass,
      getSizeClass,
    ]"
    :disabled="loading || disabled"
    v-bind="$attrs"
  >
    <i v-if="loading" :class="['mdi mdi-loading mdi-spin', getIconSizeClass]"></i>

    <i v-if="icon && iconPosition === 'left' && !loading" :class="[icon, getIconSizeClass]"></i>

    <span v-if="label">{{ label }}</span>

    <i v-if="icon && iconPosition === 'right' && !loading" :class="[icon, getIconSizeClass]"></i>
  </Button>
</template>

<script setup lang="ts">
import Button from 'primevue/button'
import { computed } from 'vue'

interface Props {
  label?: string
  icon?: string
  iconPosition?: 'left' | 'right'
  severity?: 'primary' | 'secondary' | 'danger' | 'warning' | 'success'
  size?: 'x-small' | 'small' | 'default' | 'large' | 'x-large'
  loading?: boolean
  disabled?: boolean
  customClass?: string
  rounded?: boolean
  iconOnly?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  label: '',
  icon: '',
  iconPosition: 'left',
  severity: 'primary',
  size: 'default',
  loading: false,
  disabled: false,
  customClass: '',
  rounded: false,
  iconOnly: false,
})

const getSizeClass = computed(() => {
  if (props.iconOnly) {
    const iconOnlySizes = {
      'x-small': 'p-1.5 rounded-lg text-xs',
      small: 'p-2 rounded-lg text-sm',
      default: 'p-2.5 rounded-lg text-sm',
      large: 'p-3 rounded-lg text-base',
      'x-large': 'p-3.5 rounded-xl text-lg',
    }
    return iconOnlySizes[props.size] || iconOnlySizes.default
  }

  const borderRounding = props.rounded ? '!rounded-full' : ''

  const sizes = {
    'x-small': `px-2.5 py-1 text-xs ${borderRounding || 'rounded-md'}`,
    small: `px-3 py-1.5 text-sm ${borderRounding || 'rounded-md'}`,
    default: `px-4 py-2.5 text-sm ${borderRounding || 'rounded-lg'}`,
    large: `px-5 py-3 text-base ${borderRounding || 'rounded-lg'}`,
    'x-large': `px-6 py-4 text-lg ${borderRounding || 'rounded-xl'}`,
  }

  return sizes[props.size] || sizes.default
})

const getIconSizeClass = computed(() => {
  const iconSizes = {
    'x-small': 'text-base',
    small: 'text-lg',
    default: 'text-lg',
    large: 'text-xl',
    'x-large': 'text-2xl',
  }
  return iconSizes[props.size] || iconSizes.default
})
</script>
