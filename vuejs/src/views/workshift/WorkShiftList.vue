<template>
  <div class="wsl-page">
    <!-- ===== PAGE HEADER ===== -->
    <BasePageHeader :title="t('workShift.title')">
      <template #actions>
        <MButton type="primary" @click="openAddModal">
          <template #icon-left><i class="fas fa-plus"></i></template>
          {{ t('common.add') }}
        </MButton>
      </template>
    </BasePageHeader>

    <!-- ===== GRID (toolbar đặt trong grid) ===== -->
    <BaseGrid
      ref="gridRef"
      :columns="columns"
      :data="workShiftsSorted"
      :loading="store.loading"
      :selectable="true"
      :server-side="true"
      :total="store.total"
      :page="currentPage"
      :page-size="currentPageSize"
      :page-size-options="[10, 20, 50, 100]"
      row-key="id"
      :highlight-row-key="recentlySavedId"
      @page-change="handlePageChange"
      @sort-change="handleSortChange"
      @filter-change="handleFilterChange"
      @selection-change="handleSelectionChange"
      @row-click="clearPin"
    >
      <!-- Toolbar slot — search + bulk + refresh + export -->
      <template #toolbar>
        <div class="wsl-toolbar-left">
          <BaseSearchBox
            v-model="searchQuery"
            :suggestions="searchSuggestions"
            recent-key="workshift_search_recent"
          />

          <BaseBulkActionBar :count="selectedIds.length" @deselect="clearSelection">
            <BaseBulkActionButton
              v-if="showBulkActiveBtn"
              icon="fas fa-check-circle"
              tone="success"
              @click="handleBulkStatus(WorkShiftStatus.ACTIVE)"
            >
              {{ t('workShift.actions.bulkActive') }}
            </BaseBulkActionButton>
            <BaseBulkActionButton
              v-if="showBulkInactiveBtn"
              icon="fas fa-ban"
              tone="warning"
              @click="handleBulkStatus(WorkShiftStatus.INACTIVE)"
            >
              {{ t('workShift.actions.bulkInactive') }}
            </BaseBulkActionButton>
            <BaseBulkActionButton
              icon="fas fa-trash-alt"
              tone="danger"
              @click="confirmDelete.confirmBulk(selectedIds)"
            >
              {{ t('workShift.actions.bulkDelete') }}
            </BaseBulkActionButton>
          </BaseBulkActionBar>
        </div>

        <div class="wsl-toolbar-right">
          <BaseIconButton icon="fas fa-sync-alt" :title="t('common.refresh')" @click="() => fetchData()" />
          <BaseIconButton icon="fas fa-file-export" :title="t('common.export')" @click="onExport" />
        </div>
      </template>

      <!-- Mã ca: link -->
      <template #cell-shiftCode="{ row }">
        <BaseTooltip :content="row.shiftCode">
          <a href="#" class="wsl-code-link" @click.prevent="openEditModal(row)">{{ row.shiftCode }}</a>
        </BaseTooltip>
      </template>

      <!-- Trạng thái: badge -->
      <template #cell-status="{ row }">
        <BaseStatusBadge
          :value="row.status"
          :active-value="WorkShiftStatus.ACTIVE"
          :active-text="t('workShift.status.active')"
          :inactive-text="t('workShift.status.inactive')"
        />
      </template>

      <!-- Row actions: edit + 3-dot menu -->
      <template #row-actions="{ row }">
        <BaseRowActions
          @edit="openEditModal(row)"
          @more="(e) => openCtxMenu(row, e)"
        />
      </template>
    </BaseGrid>

    <!-- ===== CONTEXT MENU (3-dot dropdown) ===== -->
    <BaseContextMenu
      v-model="ctxMenu.visible"
      :items="ctxMenuItems"
      :anchor-rect="ctxMenu.anchorRect"
    />

    <!-- ===== FORM MODAL ===== -->
    <WorkShiftForm
      ref="formRef"
      v-model="isModalOpen"
      :shift-data="editingShift"
      @save="handleSave"
      @save-and-add="handleSaveAndAdd"
    />

    <!-- ===== CONFIRM DELETE DIALOG ===== -->
    <MDialog
      v-model="confirmDelete.visible.value"
      :title="t('common.confirm')"
      :message="confirmDelete.message.value"
      type="danger"
      :confirm-text="t('common.delete')"
      @confirm="confirmDelete.handleConfirm"
    />
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useSort } from '@/composables/useSort'
import { useWorkShiftStore } from '@/stores/workShift'
import { useToastStore } from '@/stores/toast'
import { useI18n } from '@/locales/index.js'
import { useDebouncedRef } from '@/composables/useDebouncedRef'
import { useExport } from '@/composables/useExport'
import { useConfirmDelete } from '@/composables/useConfirmDelete'

import BaseGrid             from '@/components/base/BaseGrid.vue'
import BaseTooltip          from '@/components/base/BaseTooltip.vue'
import BasePageHeader       from '@/components/base/BasePageHeader.vue'
import BaseSearchBox        from '@/components/base/BaseSearchBox.vue'
import BaseIconButton       from '@/components/base/BaseIconButton.vue'
import BaseStatusBadge      from '@/components/base/BaseStatusBadge.vue'
import BaseContextMenu      from '@/components/base/BaseContextMenu.vue'
import BaseRowActions       from '@/components/base/BaseRowActions.vue'
import BaseBulkActionBar    from '@/components/base/BaseBulkActionBar.vue'
import BaseBulkActionButton from '@/components/base/BaseBulkActionButton.vue'
import MDialog              from '@/components/base/MDialog.vue'
import MButton              from '@/components/base/MButton.vue'

import WorkShiftForm from './WorkShiftForm.vue'
import { buildWorkShiftColumns } from './workShift.columns.js'
import { WorkShiftStatus } from '@/constants/workShiftStatus'
import { removeAccents } from '@/utils/string'

const { t } = useI18n()
const store = useWorkShiftStore()
const toast = useToastStore()
const { sorts, setSort, clearSort, sortData } = useSort()

// ===== Columns =====
// Khởi tạo 1 lần, truyền t để column title dùng i18n
const columns = buildWorkShiftColumns(t)

// Label trạng thái đã normalize dùng để detect khi user gõ vào ô search.
// Pre-compute 1 lần thay vì gọi removeAccents mỗi lần fetchData chạy.
const ACTIVE_NORM   = removeAccents('đang sử dụng')  // → 'dang su dung'
const INACTIVE_NORM = removeAccents('ngừng sử dụng') // → 'ngung su dung'

// ===== Suggestions cho search box =====
// Gợi ý gồm: tên ca + mã ca lấy từ store (data hiện tại) + 2 label trạng thái cố định.
// Khi user chưa gõ gì: chỉ hiện recent searches (BaseSearchBox tự xử lý).
// Khi gõ: BaseSearchBox filter suggestions theo query rồi hiển thị dropdown.
const searchSuggestions = computed(() => {
  const names = store.workShifts.map(s => s.shiftName).filter(Boolean)
  const codes = store.workShifts.map(s => s.shiftCode).filter(Boolean)
  // Set loại trùng; status label thêm cố định để user có thể tìm theo trạng thái từ gợi ý
  return [...new Set([...names, ...codes, 'Đang sử dụng', 'Ngừng sử dụng'])]
})

// ===== Sort =====
// Sau khi save/edit, ghim item vừa lưu lên đầu mãi cho đến khi user nhấn refresh
// (hoặc search/filter/đổi trang) → fetchData() xóa pin → list sort về A→Z.
const recentlySavedId = ref(null)

const pinSaved = (id) => {
  recentlySavedId.value = id
  gridRef.value?.clearActiveRow()
}
const clearPin = () => { recentlySavedId.value = null }

const workShiftsSorted = computed(() => {
  // Nếu user chưa chọn sort nào thì giữ mặc định A→Z theo tên ca
  const base = sorts.value.length
    ? sortData(store.workShifts)
    : [...store.workShifts].sort((a, b) =>
        (a.shiftName || '').localeCompare(b.shiftName || '', 'vi', { sensitivity: 'base' })
      )

  if (!recentlySavedId.value) return base
  const idx = base.findIndex(r => r.id === recentlySavedId.value)
  if (idx <= 0) return base
  const copy = [...base]
  const [item] = copy.splice(idx, 1)
  return [item, ...copy]
})

// ===== State =====
const gridRef          = ref(null)
const formRef          = ref(null)
const currentPage      = ref(1)
const currentPageSize  = ref(20)
const selectedIds      = ref([])
const isModalOpen      = ref(false)
const editingShift     = ref(null)

// ===== Fetch =====
// columnFilters từ 2 nguồn:
//   1. buildSearchFilters(q) — khi user gõ "đang sử dụng"/"ngừng sử dụng" vào search box
//   2. activeColumnFilters   — khi user dùng bộ lọc cột trên header
// Column filter có ưu tiên cao hơn (override search filter nếu trùng field).
const activeColumnFilters = ref({})

const buildSearchFilters = (q) => {
  const n = removeAccents(q)
  const matchActive   = n && ACTIVE_NORM.includes(n)   && !INACTIVE_NORM.includes(n)
  const matchInactive = n && INACTIVE_NORM.includes(n) && !ACTIVE_NORM.includes(n)
  return matchActive   ? { Status: 'true'  }
       : matchInactive ? { Status: 'false' }
       : {}
}

// Chuyển filterStates từ BaseGrid → format BE (PascalCase key, giá trị string)
const gridFiltersToBE = (filterStates) => {
  const result = {}
  for (const [field, f] of Object.entries(filterStates)) {
    if (!f || f.operator === 'other') continue
    const key = field.charAt(0).toUpperCase() + field.slice(1)
    if (f.operator === 'in' && f.values?.length) {
      result[key] = f.values[0]
    } else if (f.value !== '' && f.value != null) {
      result[key] = String(f.value)
    }
  }
  return result
}

const handleSortChange = (newSorts) => {
  sorts.value = newSorts
}

const handleFilterChange = (filterStates) => {
  activeColumnFilters.value = gridFiltersToBE(filterStates)
  currentPage.value = 1
  fetchData(1, currentPageSize.value)
}

const fetchData = async (page = currentPage.value, pageSize = currentPageSize.value) => {
  recentlySavedId.value = null  // xóa pin khi reload — list về sort tự nhiên
  const q = searchQuery.value?.trim() ?? ''
  const filters = { ...buildSearchFilters(q), ...activeColumnFilters.value }
  try {
    await store.fetchWorkShifts({ searchText: q, columnFilters: filters, page, pageSize })
  } catch (err) {
    toast.show(err?.message || t('workShift.loadError'), 'error')
  }
}

const handlePageChange = ({ page, pageSize }) => {
  currentPage.value     = page
  currentPageSize.value = pageSize
  fetchData(page, pageSize)
}

// Search thay đổi → reset về trang 1
const searchQuery = useDebouncedRef('', () => {
  currentPage.value = 1
  fetchData(1, currentPageSize.value)
})

// ===== Bulk buttons visibility =====
// Chỉ hiện nút "Đang sử dụng" khi có ít nhất 1 dòng đang Ngừng sử dụng trong selection
const showBulkActiveBtn = computed(() =>
  selectedIds.value.some((id) => {
    const item = store.workShifts.find((x) => x.id === id)
    return item ? item.status === WorkShiftStatus.INACTIVE : true
  }),
)
// Chỉ hiện nút "Ngừng sử dụng" khi có ít nhất 1 dòng đang Đang sử dụng trong selection
const showBulkInactiveBtn = computed(() =>
  selectedIds.value.some((id) => {
    const item = store.workShifts.find((x) => x.id === id)
    return item ? item.status === WorkShiftStatus.ACTIVE : true
  }),
)

// ===== Selection =====
const handleSelectionChange = (keys) => { selectedIds.value = keys; clearPin() }
const clearSelection = () => { gridRef.value?.clearSelection() }

// ===== Modal =====
// editingShift=null → form tạo mới; editingShift=object → form chỉnh sửa
const openAddModal  = () => { editingShift.value = null; isModalOpen.value = true }
const openEditModal = (s) => { editingShift.value = s;   isModalOpen.value = true }

// Nhân bản: copy data, xóa id + shiftCode để tránh trùng khi lưu
const duplicateShift = (s) => {
  editingShift.value = { ...s, id: null, shiftCode: '' }
  isModalOpen.value = true
}

// ===== Toggle status đơn lẻ =====
// Dùng bulkUpdateStatus với 1 phần tử thay vì viết API riêng
const toggleStatus = async (row) => {
  try {
    await store.bulkUpdateStatus([row.id], !row.status)
    toast.show(t('workShift.statusUpdateSuccess'))
    await fetchData()
  } catch (err) {
    toast.show(err?.message || t('workShift.statusError'), 'error')
  }
}

// ===== Save =====
// Không reload toàn bộ danh sách — store tự cập nhật optimistic,
// rồi ghim item vừa lưu lên đầu cho đến khi user nhấn refresh.
// 409 từ server = trùng ShiftCode → highlight ô Mã ca thay vì toast.
const handleSave = async (data) => {
  try {
    const savedId = await store.saveWorkShift({ ...data, id: editingShift.value?.id })
    toast.show(editingShift.value?.id ? t('workShift.updateSuccess') : t('workShift.saveSuccess'))
    isModalOpen.value = false
    pinSaved(savedId ?? editingShift.value?.id)
  } catch (err) {
    if (err?.status === 409) {
      formRef.value?.setFieldError('shiftCode', err.message || t('workShift.duplicateError'))
    } else {
      toast.show(err?.message || t('workShift.saveError'), 'error')
    }
  }
}

// Lưu xong không đóng form — reset để nhập ca tiếp theo
const handleSaveAndAdd = async (data) => {
  try {
    const savedId = await store.saveWorkShift({ ...data, id: null })
    toast.show(t('workShift.saveSuccess'))
    pinSaved(savedId)
  } catch (err) {
    if (err?.status === 409) {
      formRef.value?.setFieldError('shiftCode', err.message || t('workShift.duplicateError'))
    } else {
      toast.show(err?.message || t('workShift.saveError'), 'error')
    }
  }
}

// ===== Confirm Delete =====
// useConfirmDelete quản lý cả single lẫn bulk — tránh lặp logic confirm dialog
const confirmDelete = useConfirmDelete({
  singleMsgKey: 'workShift.deleteConfirm',
  bulkMsgKey:   'workShift.bulkDeleteConfirm',
  onConfirm: async (target, isBulk) => {
    try {
      if (isBulk) {
        await store.bulkRemove(target)
        clearSelection()
        toast.show(t('workShift.bulkDeleteSuccess'))
      } else {
        await store.removeWorkShift(target)
        toast.show(t('workShift.deleteSuccess'))
      }
      await fetchData()
    } catch (err) {
      toast.show(err?.message || t('workShift.deleteError'), 'error')
    }
  },
})

// ===== Bulk status =====
const handleBulkStatus = async (status) => {
  try {
    await store.bulkUpdateStatus([...selectedIds.value], status)
    const msg =
      status === WorkShiftStatus.ACTIVE
        ? t('workShift.bulkStatusApplied', { count: selectedIds.value.length })
        : t('workShift.bulkStatusStopped', { count: selectedIds.value.length })
    toast.show(msg)
    clearSelection()
    await fetchData()
  } catch (err) {
    toast.show(err?.message || t('workShift.statusError'), 'error')
  }
}

// ===== Export =====
// Fetch blob từ server rồi trigger download — không mở tab mới
const { exportFile } = useExport({
  endpoint: '/api/WorkShifts/export',
  filename: 'Danh_sach_ca_lam_viec.xlsx',
  startMsgKey:   'workShift.exportStart',
  successMsgKey: 'workShift.exportSuccess',
  failMsgKey:    'workShift.exportFail',
})
const onExport = () => exportFile()

// ===== Context menu (3-dot) =====
const ctxMenu = ref({ visible: false, row: null, anchorRect: null })

// Lưu anchorRect để BaseContextMenu định vị đúng vị trí nút được click
const openCtxMenu = (row, event) => {
  const rect = event.currentTarget.getBoundingClientRect()
  ctxMenu.value = { visible: true, row, anchorRect: rect }
}

// Tính lại mỗi lần row thay đổi để label toggle đúng Đang/Ngừng sử dụng
const ctxMenuItems = computed(() => {
  const row = ctxMenu.value.row
  if (!row) return []
  return [
    {
      icon:  'far fa-clone',
      label: t('common.duplicate'),
      action: () => duplicateShift(row),
    },
    {
      icon:  row.status === WorkShiftStatus.ACTIVE ? 'fas fa-ban' : 'fas fa-check-circle',
      label: row.status === WorkShiftStatus.ACTIVE
        ? t('workShift.actions.setInactive')
        : t('workShift.actions.setActive'),
      action: () => toggleStatus(row),
    },
    {
      icon:  'fas fa-trash-alt',
      label: t('common.delete'),
      danger: true,
      action: () => confirmDelete.confirmSingle(row.id),
    },
  ]
})

// ===== Lifecycle =====
onMounted(fetchData)
</script>

<style scoped>
.wsl-page {
  padding: 12px 16px;
  display: flex;
  flex-direction: column;
  height: calc(100vh - var(--header-height, 48px));
  box-sizing: border-box;
  overflow: hidden;
  gap: 10px;
}

/* Toolbar slot layout */
.wsl-toolbar-left {
  display: flex;
  align-items: center;
  gap: 10px;
  flex: 1;
  overflow: hidden;
}
.wsl-toolbar-right {
  display: flex;
  align-items: center;
  gap: 6px;
  flex-shrink: 0;
}

/* Code link */
.wsl-code-link {
  color: #1f2937;
  text-decoration: none;
  font-weight: 500;
}
.wsl-code-link:hover {
  color: #1d8cf8;
  text-decoration: underline;
}
</style>
