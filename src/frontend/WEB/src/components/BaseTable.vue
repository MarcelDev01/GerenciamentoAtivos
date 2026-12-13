<template>
  <div
    class="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-xs overflow-hidden transition-colors"
  >
    <DataTable
      :value="items"
      stripedRows
      responsiveLayout="scroll"
      class="p-datatable-sm text-sm"
      :loading="loading"
      :rows="rows"
      :paginator="items.length > rows"
      paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink CurrentPageReport"
      currentPageReportTemplate="Exibindo {first} a {last} de {totalRecords}"
      :pt="{
        thead: {
          class: 'bg-slate-50 dark:bg-slate-950 border-b border-slate-200 dark:border-slate-800',
        },
        headerRow: { class: 'bg-slate-50 dark:bg-slate-950' },
      }"
    >
      <template #empty>
        <div class="p-8 text-center text-slate-500 dark:text-slate-400 bg-white dark:bg-slate-900">
          <i
            class="mdi mdi-database-outline text-3xl block mb-2 text-slate-300 dark:text-slate-600"
          ></i>
          {{ emptyMessage }}
        </div>
      </template>

      <Column
        v-for="col in columns"
        :key="col.field"
        :field="col.field"
        :header="col.header.toUpperCase()"
        :sortable="col.sortable"
        :pt="{
          headerCell: {
            class:
              'bg-slate-50 dark:bg-slate-950 border-b border-slate-200 dark:border-slate-800 text-slate-700 dark:text-slate-200 py-3.5 font-semibold',
          },
          columnHeaderContent: { class: 'justify-center text-center' },
          bodyCell: {
            class:
              'text-center! justify-center text-slate-700 dark:text-slate-200 py-3.5 bg-white dark:bg-slate-900 border-b border-slate-100 dark:border-slate-800',
          },
        }"
      >
        <template #body="slotProps">
          <slot :name="`col-${col.field}`" :row="slotProps.data">
            {{ slotProps.data[col.field] }}
          </slot>
        </template>
      </Column>

      <Column
        v-if="hasActions"
        header="AÇÕES"
        class="w-32"
        :pt="{
          headerCell: {
            class:
              'bg-slate-50 dark:bg-slate-950 border-b border-slate-200 dark:border-slate-800 text-slate-700 dark:text-slate-200 py-3.5 font-semibold',
          },
          columnHeaderContent: { class: 'justify-center text-center' },
          bodyCell: {
            class:
              'text-center! justify-center py-3.5 bg-white dark:bg-slate-900 border-b border-slate-100 dark:border-slate-800',
          },
        }"
      >
        <template #body="slotProps">
          <div class="flex items-center justify-center gap-1">
            <slot name="actions" :row="slotProps.data">
              <BaseButton
                icon-only
                size="small"
                severity="primary"
                icon="mdi mdi-pencil"
                @click="$emit('edit', slotProps.data)"
              />
              <BaseButton
                icon-only
                size="small"
                severity="danger"
                icon="mdi mdi-delete"
                @click="openDialogConfirmation(slotProps.data)"
              />
            </slot>
          </div>
        </template>
      </Column>
    </DataTable>

    <ConfirmDeleteDialog v-model:visible="openModal" @save="$emit('delete', data)" />
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import BaseButton from '../components/BaseButton.vue'
import ConfirmDeleteDialog from '../components/Dialog/ConfirmDeleteDialog.vue'

interface TableColumn {
  field: string
  header: string
  sortable?: boolean
}

interface Props {
  items: any[]
  columns: TableColumn[]
  loading?: boolean
  hasActions?: boolean
  rows?: number
  emptyMessage?: string
}

withDefaults(defineProps<Props>(), {
  items: () => [],
  columns: () => [],
  loading: false,
  hasActions: true,
  rows: 10,
  emptyMessage: 'Nenhum registro encontrado.',
})

defineEmits<{
  (e: 'edit', item: any): void
  (e: 'delete', item: string): void
}>()

const openModal = ref(false)
const data = ref('')

const openDialogConfirmation = (item: any) => {
  data.value = item.id
  openModal.value = true
}
</script>
