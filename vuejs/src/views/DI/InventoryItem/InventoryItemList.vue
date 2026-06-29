<template>
  <BasePage title="Xuất nhập kho" :showAddBtn="true" @add="openModal">
    <!-- Toolbar -->
    <div style="display:flex; gap:12px; align-items:center; margin-bottom:16px;">
      <div class="ai-search-box" style="flex:1; max-width:320px;">
        <i class="fas fa-search ai-icon"></i>
        <input v-model="searchQuery" placeholder="Tìm kiếm mã phiếu, kho..." />
      </div>
      <select class="page-btn" v-model="filterType">
        <option value="">Tất cả loại</option>
        <option value="Nhập">Nhập kho</option>
        <option value="Xuất">Xuất kho</option>
      </select>
    </div>

    <!-- Table -->
    <div class="table-container">
      <div class="table-scroll-wrapper">
        <table id="inventory-table">
          <thead>
            <tr>
              <th style="width:40px;">
                <input type="checkbox" :checked="isAllSelected" :indeterminate="isIndeterminate"
                  @change="toggleSelectAll($event.target.checked)" />
              </th>
              <th>Mã phiếu</th>
              <th>Loại</th>
              <th>Ngày lập</th>
              <th>Kho</th>
              <th>Mã hàng</th>
              <th>Tên hàng</th>
              <th style="text-align:right;">Số lượng</th>
              <th style="text-align:right;">Đơn giá</th>
              <th style="text-align:right;">Thành tiền</th>
              <th>Ghi chú</th>
              <th class="th-actions"></th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="row in paginatedItems" :key="row.id"
              class="hover-row"
              :class="{ 'selected-row': selectedIds.includes(row.id) }"
            >
              <td><input type="checkbox" :checked="selectedIds.includes(row.id)"
                @change="toggleSelect(row.id)" /></td>
              <td>
                <a href="#" class="shift-code-link" @click.prevent="openEditModal(row)">{{ row.code }}</a>
              </td>
              <td>
                <span :class="row.type === 'Nhập' ? 'badge-import' : 'badge-export'">{{ row.type }}</span>
              </td>
              <td>{{ row.date }}</td>
              <td>{{ row.warehouse }}</td>
              <td>{{ row.itemCode }}</td>
              <td>{{ row.itemName }}</td>
              <td style="text-align:right;">{{ row.qty.toLocaleString() }}</td>
              <td style="text-align:right;">{{ row.price.toLocaleString() }}</td>
              <td style="text-align:right; font-weight:600;">{{ (row.qty * row.price).toLocaleString() }}</td>
              <td>{{ row.note || '-' }}</td>
              <!-- Actions -->
              <td class="td-actions">
                <div class="row-actions-wrap">
                  <BaseTooltip content="Sửa">
                    <button class="action-btn btn-edit" @click="openEditModal(row)">
                      <i class="fas fa-pencil-alt"></i>
                    </button>
                  </BaseTooltip>
                  <BaseTooltip content="Xem thêm">
                    <button class="action-btn btn-more" @click.stop="openCtx(row, $event)">
                      <i class="fas fa-ellipsis-h"></i>
                    </button>
                  </BaseTooltip>
                </div>
              </td>
            </tr>
            <tr v-if="paginatedItems.length === 0">
              <td colspan="12" style="text-align:center; padding:40px; color:#999;">Không có dữ liệu</td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Pagination -->
      <div class="pagination-container">
        <div>Tổng số: <b>{{ filteredItems.length }}</b></div>
        <div class="pagination-controls">
          <span>Số dòng/trang</span>
          <select class="page-btn" v-model="pageSize">
            <option :value="10">10</option>
            <option :value="20">20</option>
            <option :value="50">50</option>
          </select>
          <span>{{ pageRange }}</span>
          <button class="page-btn" @click="prevPage" :disabled="currentPage === 1">
            <i class="fas fa-chevron-left"></i>
          </button>
          <button class="page-btn" @click="nextPage" :disabled="currentPage >= totalPages">
            <i class="fas fa-chevron-right"></i>
          </button>
        </div>
      </div>
    </div>

    <!-- Context menu -->
    <div v-if="ctx.visible" class="context-menu"
      :style="{ top: ctx.y + 'px', left: ctx.x + 'px' }"
      @click.stop>
      <div class="context-menu-item" @click="openEditModal(ctx.item); ctx.visible = false">
        <i class="fas fa-pencil-alt"></i> Sửa
      </div>
      <div class="context-menu-item danger" @click="deleteRow(ctx.item?.id); ctx.visible = false">
        <i class="fas fa-trash-alt"></i> Xóa
      </div>
    </div>

    <!-- Form modal -->
    <InventoryItemForm v-model="isModalOpen" :data="editing" @save="handleSave" />
  </BasePage>
</template>

<script setup>
import { ref, computed, onMounted, onBeforeUnmount, reactive } from 'vue'
import BasePage from '@/views/base/BasePage.vue'
import InventoryItemForm from './InventoryItemForm.vue'
import BaseTooltip from '@/components/base/BaseTooltip.vue'
import { useBaseList } from '@/views/candidate/base/BaseList'
import { useToastStore } from '@/stores/toast'

const toast = useToastStore()

// ===== Mock data (thay bằng API call sau) =====
const allItems = ref([
  { id: 1, code: 'NK-0001', type: 'Nhập', date: '2025-05-01', warehouse: 'Kho A', itemCode: 'SP001', itemName: 'Thép tấm 3mm', qty: 500, price: 25000, note: '' },
  { id: 2, code: 'XK-0001', type: 'Xuất', date: '2025-05-02', warehouse: 'Kho B', itemCode: 'SP002', itemName: 'Nhôm thanh 6m', qty: 120, price: 180000, note: 'Xuất cho sản xuất' },
  { id: 3, code: 'NK-0002', type: 'Nhập', date: '2025-05-03', warehouse: 'Kho A', itemCode: 'SP003', itemName: 'Bu lông M10', qty: 2000, price: 1200, note: '' },
  { id: 4, code: 'XK-0002', type: 'Xuất', date: '2025-05-04', warehouse: 'Kho C', itemCode: 'SP001', itemName: 'Thép tấm 3mm', qty: 200, price: 26000, note: '' },
  { id: 5, code: 'NK-0003', type: 'Nhập', date: '2025-05-05', warehouse: 'Kho B', itemCode: 'SP004', itemName: 'Dây điện 2.5mm', qty: 300, price: 8500, note: 'Nhập bổ sung' },
  { id: 6, code: 'XK-0003', type: 'Xuất', date: '2025-05-06', warehouse: 'Kho A', itemCode: 'SP002', itemName: 'Nhôm thanh 6m', qty: 50, price: 182000, note: '' },
  { id: 7, code: 'NK-0004', type: 'Nhập', date: '2025-05-07', warehouse: 'Kho C', itemCode: 'SP005', itemName: 'Ốc vít M6', qty: 5000, price: 500, note: '' },
  { id: 8, code: 'XK-0004', type: 'Xuất', date: '2025-05-08', warehouse: 'Kho B', itemCode: 'SP003', itemName: 'Bu lông M10', qty: 800, price: 1300, note: 'Xuất dây chuyền 2' },
])

const searchQuery = ref('')
const filterType  = ref('')
const pageSize    = ref(20)
const isModalOpen = ref(false)
const editing     = ref(null)

// Lọc theo search + loại
const source = computed(() => {
  let list = allItems.value
  if (filterType.value) list = list.filter(r => r.type === filterType.value)
  if (searchQuery.value) {
    const q = searchQuery.value.toLowerCase()
    list = list.filter(r =>
      r.code.toLowerCase().includes(q) ||
      r.itemCode.toLowerCase().includes(q) ||
      r.itemName.toLowerCase().includes(q)
    )
  }
  return list
})

// ===== Tái sử dụng useBaseList =====
const {
  currentPage, selectedIds, filteredItems, paginatedItems,
  totalPages, pageRange, isAllSelected, isIndeterminate,
  toggleSelectAll, toggleSelect, prevPage, nextPage,
} = useBaseList({
  source,
  pageSize,
  getRowId: r => r.id,
})

// ===== Modal =====
const openModal    = () => { editing.value = null;  isModalOpen.value = true }
const openEditModal = r => { editing.value = { ...r }; isModalOpen.value = true }

const handleSave = (data) => {
  if (data.id) {
    const idx = allItems.value.findIndex(r => r.id === data.id)
    if (idx !== -1) allItems.value[idx] = { ...data }
    toast.show('Cập nhật thành công!')
  } else {
    allItems.value.unshift({ ...data, id: Date.now() })
    toast.show('Thêm phiếu thành công!')
  }
}

const deleteRow = (id) => {
  allItems.value = allItems.value.filter(r => r.id !== id)
  toast.show('Đã xóa phiếu!', 'success')
}

// ===== Context menu =====
const ctx = reactive({ visible: false, x: 0, y: 0, item: null })
const openCtx = (item, e) => {
  const vw = window.innerWidth
  let x = e.clientX
  if (x + 180 > vw) x = vw - 186
  Object.assign(ctx, { visible: true, x, y: e.clientY, item })
}
const closeCtx = () => { ctx.visible = false }
onMounted(() => document.addEventListener('click', closeCtx))
onBeforeUnmount(() => document.removeEventListener('click', closeCtx))
</script>

<style scoped>
/* Tái sử dụng class từ WorkShiftList */
.shift-code-link { color: #1D8CF8; text-decoration: none; font-weight: 500; }
.shift-code-link:hover { text-decoration: underline; }

.badge-import {
  display: inline-block; padding: 2px 10px;
  background: #dcfce7; color: #15803d;
  border-radius: 20px; font-size: 12px; font-weight: 500;
}
.badge-export {
  display: inline-block; padding: 2px 10px;
  background: #fef3c7; color: #b45309;
  border-radius: 20px; font-size: 12px; font-weight: 500;
}

/* Import các class sticky, action-btn từ WorkShiftList */
.th-actions { position: sticky; right: 0; background: #f8fafc; width: 90px; border-left: 1px solid #e2e8f0; z-index: 3; }
.td-actions  { position: sticky; right: 0; background: #fff; border-left: 1px solid #e2e8f0; z-index: 2; padding: 0; }
.hover-row:hover .td-actions { background: #e8faf6; z-index: 10; }
.hover-row:hover td { background: #e8faf6; }
.selected-row .td-actions, .selected-row td { background: #d1fae5 !important; }

.row-actions-wrap { display: flex; align-items: center; justify-content: center; gap: 8px; padding: 8px; }
.action-btn { width: 32px; height: 32px; border-radius: 50%; border: none; background: transparent; color: #64748b; font-size: 14px; cursor: pointer; display: flex; align-items: center; justify-content: center; transition: all 0.2s; }
.action-btn.btn-edit  { color: #00b594; }
.action-btn.btn-more  { color: #64748b; }
.action-btn.btn-edit:hover { background: #00b594 !important; color: #fff !important; }
.action-btn.btn-more:hover { background: #374151 !important; color: #fff !important; }

/* Context menu */
.context-menu { position: fixed; background: #fff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 6px 0; min-width: 160px; box-shadow: 0 8px 24px rgba(0,0,0,0.14); z-index: 99999; }
.context-menu-item { display: flex; align-items: center; gap: 10px; padding: 9px 16px; font-size: 13px; color: #1f2937; cursor: pointer; transition: background 0.15s; }
.context-menu-item:hover { background: #f0fdf4; color: #00b594; }
.context-menu-item.danger { color: #ef4444; }
.context-menu-item.danger:hover { background: #fff1f2; }
</style>