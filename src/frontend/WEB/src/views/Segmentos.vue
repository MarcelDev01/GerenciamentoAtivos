<template>
  <div class="p-6 max-w-7xl mx-auto space-y-6">
    <div
      class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 bg-white p-6 rounded-xl border border-slate-200 shadow-xs dark:bg-slate-900 dark:border-slate-800"
    >
      <div>
        <h1
          class="text-2xl font-bold text-slate-900 tracking-tight text-slate-800 dark:text-slate-100"
        >
          Gerenciamento de Segmentos
        </h1>
        <p class="text-sm text-slate-500 mt-1 text-slate-500 dark:text-slate-400">
          Visualize, crie e gerencie os segmentos cadastrados no sistema.
        </p>
      </div>

      <BaseButton
        label="Novo Segmento"
        icon="mdi mdi-plus"
        size="x-small"
        @click="openNewSegmento"
      />
    </div>

    <BaseTable
      :items="lstSegmentos"
      :columns="colunasSegmentos"
      @edit="editar"
      @delete="excluir"
      :hasActions="true"
    >
      <template #col-ativo="{ row }">
        <Badge
          :value="row.ativo ? 'Ativo' : 'Inativo'"
          :severity="row.ativo ? 'success' : 'danger'"
          class="font-semibold px-3 py-1"
        />
      </template>
    </BaseTable>

    <SegmentoDialog
      v-model:visible="modalAberto"
      :segmento-data="segmentoSelecionado"
      :loading="salvandoDados"
      @save="saveSegmento"
    />
  </div>
</template>

<script setup lang="ts">
import { useToast } from 'primevue/usetoast'
import { ref, onMounted } from 'vue'
import BaseButton from '../components/BaseButton.vue'
import BaseTable from '../components/BaseTable.vue'
import { segmentoService } from '@/services/SegmentoService.ts'
import Badge from 'primevue/badge'
import SegmentoDialog from '../components/Dialog/SegmentoDialog.vue'

import type { SegmentoDto, SegmentoForm } from '@/services/SegmentoService.ts'

const lstSegmentos = ref<SegmentoDto[]>([])
const loading = ref(false)
const modalAberto = ref(false)
const segmentoSelecionado = ref<SegmentoDto | null>(null)
const salvandoDados = ref(false)

const toast = useToast()

const getSegmentos = async () => {
  loading.value = true
  try {
    const result = await segmentoService.getAll()
    lstSegmentos.value = result
  } catch (error) {
    console.error('Erro ao buscar segmentos:', error)
  } finally {
    loading.value = false
  }
}

// Defina quais colunas essa tela precisa mostrar
const colunasSegmentos = [
  { field: 'nome', header: 'Nome' },
  { field: 'ativo', header: 'Status' },
]

const openNewSegmento = () => {
  segmentoSelecionado.value = null
  modalAberto.value = true
}

const editar = async (item: SegmentoDto) => {
  segmentoSelecionado.value = await segmentoService.getById(item.id)
  modalAberto.value = true
}

const excluir = async (id: string) => {
  salvandoDados.value = true
  try {
    await segmentoService.delete(id)
    toast.add({
      severity: 'success',
      summary: 'Sucesso',
      detail: `Segmento excluído com sucesso!`,
      life: 3000,
    })
    await getSegmentos()
  } catch (error) {
    const msgErro = error instanceof Error ? error.message : 'Tente novamente.'
    toast.add({
      severity: 'error',
      summary: 'Erro',
      detail: msgErro,
      life: 3000,
    })
  } finally {
    salvandoDados.value = false
  }
}

const saveSegmento = async (dados: SegmentoForm) => {
  salvandoDados.value = true
  let textMessage = ''
  try {
    if (dados.id) {
      await segmentoService.update({
        id: dados.id,
        nome: dados.nome,
        ativo: dados.ativo,
      })
      textMessage = 'atualizado'
    } else {
      await segmentoService.create({
        nome: dados.nome,
      })
      textMessage = 'cadastrado'
    }

    toast.add({
      severity: 'success',
      summary: 'Sucesso',
      detail: `Segmento ${textMessage} com sucesso!`,
      life: 3000,
    })

    modalAberto.value = false
    await getSegmentos()
  } catch (error) {
    const msgErro = error instanceof Error ? error.message : 'Tente novamente.'
    toast.add({
      severity: 'error',
      summary: 'Erro',
      detail: msgErro,
      life: 3000,
    })
  } finally {
    salvandoDados.value = false
  }
}

onMounted(() => {
  getSegmentos()
})
</script>
