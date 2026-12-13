<template>
  <div class="p-6 max-w-7xl mx-auto space-y-6">
    <!-- Cabeçalho da Página -->
    <div
      class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 bg-white p-6 rounded-xl border border-slate-200 shadow-xs dark:bg-slate-900 dark:border-slate-800"
    >
      <div>
        <h1
          class="text-2xl font-bold text-slate-900 tracking-tight text-slate-800 dark:text-slate-100"
        >
          Gerenciamento de Administradoras
        </h1>
        <p
          class="text-sm text-slate-500 mt-1 text-slate-800 dark:text-slate-100 dark:text-slate-400"
        >
          Tela de controle das administradoras de fundos.
        </p>
      </div>

      <BaseButton
        label="Nova Administradora"
        icon="mdi mdi-plus"
        size="x-small"
        @click="openNewAdministradora"
      />
    </div>

    <!-- Tabela de Dados (PrimeVue DataTable) -->
    <BaseTable
      :items="lstAdministradoras"
      :columns="colunasAdministradoras"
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

    <AdministradoraDialog
      v-model:visible="modalAberto"
      :administradora-data="administradoraSelecionada"
      :loading="salvandoDados"
      @save="saveAdministradora"
    />
  </div>
</template>

<script setup lang="ts">
import { useToast } from 'primevue/usetoast'
import { ref, onMounted } from 'vue'
import { administradoraService } from '@/services/AdministradoraService.ts'
import BaseButton from '../components/BaseButton.vue'
import BaseTable from '../components/BaseTable.vue'
import Badge from 'primevue/badge'
import AdministradoraDialog from '../components/Dialog/AdministradoraDialog.vue'

import {
  type AdministradoraForm,
  type AdministradoraDto,
} from '../services/AdministradoraService.ts'

const lstAdministradoras = ref<AdministradoraDto[]>([])
const loading = ref(false)
const modalAberto = ref(false)
const administradoraSelecionada = ref<AdministradoraDto | null>(null)
const salvandoDados = ref(false)

const toast = useToast()

const getAdministradoras = async () => {
  loading.value = true
  try {
    const result = await administradoraService.getAll()
    lstAdministradoras.value = result
  } catch (error) {
    console.error('Erro ao buscar administradoras:', error)
  } finally {
    loading.value = false
  }
}

// Defina quais colunas essa tela precisa mostrar
const colunasAdministradoras = [
  { field: 'nomeFantasia', header: 'Nome Fantasia' },
  { field: 'cnpjEmpresa', header: 'CNPJ Empresa' },
  { field: 'cnpjFundo', header: 'CNPJ Dono' },
  { field: 'ativo', header: 'Status' },
]

const openNewAdministradora = () => {
  administradoraSelecionada.value = null
  modalAberto.value = true
}

const editar = async (item: AdministradoraDto) => {
  administradoraSelecionada.value = await administradoraService.getById(item.id)
  modalAberto.value = true
}

const excluir = async (id: string) => {
  salvandoDados.value = true
  try {
    await administradoraService.delete(id)
    toast.add({
      severity: 'success',
      summary: 'Sucesso',
      detail: `Adminsitradora excluída com sucesso!`,
      life: 3000,
    })
    await getAdministradoras()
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

const saveAdministradora = async (dados: AdministradoraForm) => {
  salvandoDados.value = true
  let textMessage = ''
  try {
    if (dados.id) {
      await administradoraService.update({
        id: dados.id,
        nomeFantasia: dados.nomeFantasia,
        cnpjEmpresa: dados.cnpjEmpresa,
        cnpjFundo: dados.cnpjFundo,
        ativo: dados.ativo,
      })
      textMessage = 'atualizada'
    } else {
      await administradoraService.create({
        nomeFantasia: dados.nomeFantasia,
        cnpjEmpresa: dados.cnpjEmpresa,
        cnpjFundo: dados.cnpjFundo,
      })
      textMessage = 'cadastrada'
    }

    toast.add({
      severity: 'success',
      summary: 'Sucesso',
      detail: `Administradora ${textMessage} com sucesso!`,
      life: 3000,
    })

    modalAberto.value = false
    await getAdministradoras()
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
  getAdministradoras()
})
</script>
