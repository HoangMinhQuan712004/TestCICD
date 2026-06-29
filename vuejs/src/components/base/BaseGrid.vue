<template>
  <div class="bg-wrapper">
    <!-- ===== TOOLBAR SLOT (search, refresh, export, …) ===== -->
    <div v-if="$slots.toolbar" class="bg-toolbar">
      <slot name="toolbar" />
    </div>

    <!-- ===== FILTER CHIPS BAR ===== -->
    <div v-if="activeChips.length > 0" class="bg-chips-bar">
      <div v-for="chip in activeChips" :key="chip.field" class="bg-chip">
        <span class="bg-chip-title">{{ chip.title }}</span>
        <span class="bg-chip-op">{{ chip.opLabel }}</span>
        <span class="bg-chip-value">{{ chip.displayValue }}</span>
        <button class="bg-chip-remove" @click="clearFilter(chip.field)">
          <i class="fas fa-times"></i>
        </button>
      </div>
      <button class="bg-chip-clear-all" @click="clearAllFilters">{{ t('common.clearAll') }}</button>
    </div>

    <!-- ===== TABLE CONTAINER ===== -->
    <div class="bg-table-container" ref="tableContainerEl">
      <table class="bg-table">
        <thead>
          <tr>
            <!-- Checkbox column -->
            <th v-if="selectable" class="bg-th bg-th-check">
              <input
                type="checkbox"
                :checked="isAllSelected"
                @change="toggleSelectAll($event.target.checked)"
              />
            </th>

            <!-- Data columns -->
            <th
              v-for="col in visibleColumns"
              :key="col.field"
              class="bg-th bg-th-clickable"
              :class="{
                'bg-th-filtered': hasActiveFilter(col.field),
                'bg-th-sorted':   !!getSortInfo(col.field),
                'bg-th-pinned-left':  getColState(col).pinned === 'left',
                'bg-th-pinned-right': getColState(col).pinned === 'right',
                'bg-th-active': colMenuState.visible && colMenuState.column?.field === col.field,
              }"
              :style="getThStyle(col)"
              :data-field="col.field"
              @click="handleHeaderClick(col, $event)"
            >
              <div class="bg-th-inner">
                <!-- Pin indicator -->
                <i
                  v-if="getColState(col).pinned === 'left' || getColState(col).pinned === 'right'"
                  class="fas fa-thumbtack bg-pin-indicator"
                ></i>

                <BaseTooltip :content="col.title" placement="top">
                  <span class="bg-th-title">{{ col.title }}</span>
                </BaseTooltip>

                <!-- Sort indicator -->
                <span class="bg-sort-indicator" :class="{ 'is-active': getSortInfo(col.field) }">
                  <i
                    v-if="getSortInfo(col.field)?.direction === 'asc'"
                    class="fas fa-arrow-up"
                  ></i>
                  <i
                    v-else-if="getSortInfo(col.field)?.direction === 'desc'"
                    class="fas fa-arrow-down"
                  ></i>
                </span>

                <!-- Filter icon -->
                <BaseTooltip v-if="col.filterable" :content="t('filter.label')">
                  <span
                    class="bg-filter-icon"
                    :class="{ 'is-active': hasActiveFilter(col.field) }"
                    @click.stop="openFilterModal(col, $event)"
                  >
                    <i class="fas fa-filter"></i>
                  </span>
                </BaseTooltip>
              </div>
            </th>

            <!-- Actions column -->
            <th v-if="hasRowActions" class="bg-th bg-th-actions"></th>
          </tr>
        </thead>

        <tbody>
          <!-- Loading row -->
          <tr v-if="loading" class="bg-row-loading">
            <td :colspan="totalColCount">
              <div class="bg-loading-inner">
                <i class="fas fa-spinner fa-spin"></i>
                <span>{{ t('common.loading') }}</span>
              </div>
            </td>
          </tr>

          <!-- Data rows -->
          <template v-else>
            <tr
              v-for="row in displayRows"
              :key="getRowKey(row)"
              class="bg-row"
              :class="{
                'bg-row-selected':   selectedKeys.includes(getRowKey(row)),
                'bg-row-active':     activeRowKey === getRowKey(row),
                'bg-row-highlight':  props.highlightRowKey === getRowKey(row),
              }"
              @click="handleRowClick(row)"
            >
              <td v-if="selectable" class="bg-td bg-td-check">
                <input
                  type="checkbox"
                  :checked="selectedKeys.includes(getRowKey(row))"
                  @click.stop
                  @change="toggleRow(getRowKey(row))"
                />
              </td>

              <td
                v-for="col in visibleColumns"
                :key="col.field"
                class="bg-td"
                :class="{
                  'bg-td-pinned-left':  getColState(col).pinned === 'left',
                  'bg-td-pinned-right': getColState(col).pinned === 'right',
                }"
                :style="getTdStyle(col)"
              >
                <slot :name="`cell-${col.field}`" :row="row" :value="getCellValue(row, col)" :col="col">
                  <BaseTooltip :content="getCellRawText(row, col)">
                    <span class="bg-cell-text" v-html="formatCell(row, col)"></span>
                  </BaseTooltip>
                </slot>
              </td>

              <td v-if="hasRowActions" class="bg-td bg-td-actions">
                <slot name="row-actions" :row="row" />
              </td>
            </tr>

            <!-- Empty state -->
            <tr v-if="displayRows.length === 0" class="bg-row-empty">
              <td :colspan="totalColCount">
                <slot name="empty">
                  <div class="bg-empty-inner">
                    <i class="fas fa-inbox bg-empty-icon"></i>
                    <span>{{ t('common.noData') }}</span>
                  </div>
                </slot>
              </td>
            </tr>
          </template>
        </tbody>
      </table>
    </div>

    <!-- ===== PAGINATION ===== -->
    <div class="bg-pagination">
      <div class="bg-paging-info">
        {{ t('common.total') }} <b>{{ computedTotal }}</b>
      </div>
      <div class="bg-paging-controls">
        <span>{{ t('common.rowsPerPage') }}</span>
        <select class="bg-page-size-select" :value="internalPageSize" @change="onPageSizeChange($event.target.value)">
          <option v-for="opt in pageSizeOptions" :key="opt" :value="opt">{{ opt }}</option>
        </select>
        <span class="bg-page-range">{{ pageRange }}</span>
        <BaseTooltip content="Trang đầu" placement="top">
          <button class="bg-page-btn" :disabled="internalPage <= 1" @click="goToPage(1)">
            <i class="fas fa-angle-double-left"></i>
          </button>
        </BaseTooltip>
        <BaseTooltip content="Trang trước" placement="top">
          <button class="bg-page-btn" :disabled="internalPage <= 1" @click="goToPage(internalPage - 1)">
            <i class="fas fa-chevron-left"></i>
          </button>
        </BaseTooltip>
        <BaseTooltip content="Trang sau" placement="top">
          <button class="bg-page-btn" :disabled="internalPage >= totalPages" @click="goToPage(internalPage + 1)">
            <i class="fas fa-chevron-right"></i>
          </button>
        </BaseTooltip>
        <BaseTooltip content="Trang cuối" placement="top">
          <button class="bg-page-btn" :disabled="internalPage >= totalPages" @click="goToPage(totalPages)">
            <i class="fas fa-angle-double-right"></i>
          </button>
        </BaseTooltip>
      </div>
    </div>
  </div>

  <!-- ===== COLUMN MENU (sort + pin) ===== -->
  <BaseColumnMenu
    v-model="colMenuState.visible"
    :column="colMenuState.column"
    :anchor-rect="colMenuState.anchorRect"
    :current-sort-dir="colMenuState.column ? (getSortInfo(colMenuState.column.field)?.direction ?? null) : null"
    @sort="handleColMenuSort"
    @pin="handleColMenuPin"
    @unpin="handleColMenuUnpin"
    @quick-filter="handleQuickFilter"
  />

  <!-- ===== FILTER MODAL ===== -->
  <BaseFilterModal
    v-model="filterModalState.visible"
    :column="filterModalState.column"
    :anchor-rect="filterModalState.anchorRect"
    :filter-value="filterModalState.column ? filterStates[filterModalState.column.field] : null"
    @filter="onMenuFilter"
    @clear-filter="clearFilter"
  />
</template>

<script setup>
import { ref, reactive, computed, watch, useSlots, nextTick } from 'vue'
import BaseColumnMenu  from './BaseColumnMenu.vue'
import BaseFilterModal from './BaseFilterModal.vue'
import BaseTooltip     from './BaseTooltip.vue'
import { useSort } from '@/composables/useSort.js'
import { useI18n } from '@/locales/index.js'

const { t } = useI18n()
const slots  = useSlots()

// ===== Props =====
const props = defineProps({
  columns:        { type: Array,   default: () => [] },
  data:           { type: Array,   default: () => [] },
  loading:        { type: Boolean, default: false },
  selectable:     { type: Boolean, default: false },
  serverSide:     { type: Boolean, default: false },
  total:          { type: Number,  default: null },
  page:           { type: Number,  default: 1 },
  pageSize:       { type: Number,  default: 20 },
  pageSizeOptions:{ type: Array,   default: () => [10, 20, 50, 100] },
  rowKey:         { type: String,  default: 'id' },
  defaultSort:    { type: Array,   default: () => [] },
  highlightRowKey:{ type: [String, Number], default: null },
})

const emit = defineEmits([
  'sort-change',
  'filter-change',
  'page-change',
  'selection-change',
  'row-click',
  'update:page',
  'update:pageSize',
])

// ===== Sort =====
const { sorts, setSort, clearSort, getSortInfo, sortData } = useSort(props.defaultSort)

// ===== Filter =====
const filterStates = reactive({})

const hasActiveFilter = (field) => {
  const f = filterStates[field]
  if (!f) return false
  if (f.operator === 'other') return false
  if (f.values?.length > 0) return true
  return f.value !== undefined && f.value !== null && f.value !== ''
}

const activeChips = computed(() => {
  return props.columns
    .filter((col) => hasActiveFilter(col.field))
    .map((col) => {
      const f = filterStates[col.field]
      const opLabels = {
        contains:           t('filter.contains'),
        notContains:        t('filter.notContains'),
        equals:             t('filter.equals'),
        notEquals:          t('filter.notEquals'),
        startsWith:         t('filter.startsWith'),
        endsWith:           t('filter.endsWith'),
        greaterThan:        t('filter.greaterThan'),
        lessThan:           t('filter.lessThan'),
        greaterThanOrEqual: t('filter.greaterThanOrEqual'),
        lessThanOrEqual:    t('filter.lessThanOrEqual'),
        between:            t('filter.between'),
        before:             t('filter.before'),
        after:              t('filter.after'),
        inRange:            t('filter.inRange'),
        in:                 t('filter.other'),
      }
      const displayValue =
        f.values?.length > 0
          ? f.values.map((v) => col.filterOptions?.find((o) => String(o.value) === String(v))?.label ?? v).join(', ')
          : f.operator === 'between'
            ? `${f.value} – ${f.value2}`
            : String(f.value ?? '')
      return {
        field:        col.field,
        title:        col.title,
        opLabel:      opLabels[f.operator] ?? f.operator,
        displayValue,
      }
    })
})

// ===== Column visibility & pin =====
const columnStates = reactive({})

const visibleColumns = computed(() => {
  const pinOf = (col) => columnStates[col.field]?.pinned ?? col.pinned ?? null
  const cols  = props.columns.filter((col) => !(columnStates[col.field]?.hidden ?? col.hidden ?? false))
  return [
    ...cols.filter((c) => pinOf(c) === 'left'),
    ...cols.filter((c) => !pinOf(c)),
    ...cols.filter((c) => pinOf(c) === 'right'),
  ]
})

const hideColumn = (field) => {
  if (!columnStates[field]) columnStates[field] = {}
  columnStates[field].hidden = true
}

const pinColumn = ({ field, side }) => {
  if (!columnStates[field]) columnStates[field] = {}
  columnStates[field].pinned = side
}

const getColState = (col) => ({
  hidden: columnStates[col.field]?.hidden ?? col.hidden ?? false,
  pinned: columnStates[col.field]?.pinned ?? col.pinned ?? null,
})

// ===== Pagination =====
const internalPage     = ref(props.page)
const internalPageSize = ref(props.pageSize)

watch(() => props.page,     (v) => { internalPage.value     = v })
watch(() => props.pageSize, (v) => { internalPageSize.value = v })

const filteredData = computed(() => {
  if (props.serverSide) return props.data
  let rows = [...props.data]
  for (const [field, filter] of Object.entries(filterStates)) {
    if (!hasActiveFilter(field)) continue
    rows = applyClientFilter(rows, field, filter)
  }
  return rows
})

const sortedData = computed(() => {
  if (props.serverSide) return filteredData.value
  return sortData(filteredData.value)
})

const computedTotal = computed(() => {
  if (props.serverSide) return props.total ?? props.data.length
  return sortedData.value.length
})

const totalPages = computed(() =>
  Math.max(1, Math.ceil(computedTotal.value / internalPageSize.value))
)

const pageRange = computed(() => {
  const total = computedTotal.value
  if (!total) return '0 - 0'
  const page  = Math.min(internalPage.value, totalPages.value)
  const start = (page - 1) * internalPageSize.value + 1
  const end   = Math.min(page * internalPageSize.value, total)
  return `${start} - ${end}`
})

const displayRows = computed(() => {
  if (props.serverSide) return sortedData.value
  const start = (internalPage.value - 1) * internalPageSize.value
  return sortedData.value.slice(start, start + internalPageSize.value)
})

const goToPage = (page) => {
  const p = Math.max(1, Math.min(page, totalPages.value))
  internalPage.value = p
  emit('update:page', p)
  emit('page-change', { page: p, pageSize: internalPageSize.value })
}

const onPageSizeChange = (val) => {
  internalPageSize.value = Number(val)
  internalPage.value = 1
  emit('update:pageSize', Number(val))
  emit('page-change', { page: 1, pageSize: Number(val) })
}

watch(filterStates, () => {
  if (props.serverSide) {
    internalPage.value = 1
    emit('update:page', 1)
  }
})

// ===== Active row (single-row highlight on click) =====
const activeRowKey = ref(null)

const handleRowClick = (row) => {
  activeRowKey.value = getRowKey(row)
  emit('row-click', row)
}

// ===== Selection =====
const selectedKeys = ref([])

const getRowKey = (row) => row?.[props.rowKey]

const isAllSelected = computed(() => {
  const keys = displayRows.value.map(getRowKey)
  return keys.length > 0 && keys.every((k) => selectedKeys.value.includes(k))
})

const isIndeterminate = computed(() => {
  const keys  = displayRows.value.map(getRowKey)
  const count = keys.filter((k) => selectedKeys.value.includes(k)).length
  return count > 0 && count < keys.length
})

const toggleSelectAll = (checked) => {
  const keys = displayRows.value.map(getRowKey)
  if (checked) {
    keys.forEach((k) => { if (!selectedKeys.value.includes(k)) selectedKeys.value.push(k) })
  } else {
    selectedKeys.value = selectedKeys.value.filter((k) => !keys.includes(k))
  }
  emit('selection-change', [...selectedKeys.value])
}

const toggleRow = (key) => {
  const idx = selectedKeys.value.indexOf(key)
  if (idx === -1) {
    selectedKeys.value.push(key)
    activeRowKey.value = key
  } else {
    selectedKeys.value.splice(idx, 1)
  }
  emit('selection-change', [...selectedKeys.value])
}

const clearSelection = () => {
  selectedKeys.value = []
  emit('selection-change', [])
}

// ===== Column menu state (sort + pin) =====
const colMenuState = reactive({ visible: false, column: null, anchorRect: null })

// ===== Filter modal state =====
const filterModalState = reactive({ visible: false, column: null, anchorRect: null })

// ===== Header click → open column menu =====
const handleHeaderClick = (col, event) => {
  const thEl = event.currentTarget
  const rect = thEl.getBoundingClientRect()
  colMenuState.column    = { ...col }
  colMenuState.anchorRect = rect
  colMenuState.visible   = true
}

// ===== Filter icon click → open filter modal =====
const openFilterModal = (col, event) => {
  const thEl = event.currentTarget.closest('th') || event.currentTarget
  const rect = thEl.getBoundingClientRect()
  filterModalState.column    = { ...col }
  filterModalState.anchorRect = rect
  filterModalState.visible   = true
}

// ===== Column menu event handlers =====
const handleColMenuSort = ({ field, direction }) => {
  setSort(field, direction)
  emit('sort-change', [...sorts.value])
}

const handleColMenuPin = ({ field }) => {
  pinColumn({ field, side: 'left' })
}

const handleColMenuUnpin = ({ field }) => {
  pinColumn({ field, side: null })
}

const handleQuickFilter = ({ field, value }) => {
  if (!filterStates[field]) filterStates[field] = {}
  filterStates[field].operator = 'contains'
  filterStates[field].value    = value
  filterStates[field].value2   = ''
  filterStates[field].values   = []
  emitFilterChange()
}

// ===== Filter modal event handlers =====
const onMenuFilter = ({ field, operator, value, value2, values }) => {
  if (!filterStates[field]) filterStates[field] = {}
  filterStates[field].operator = operator
  filterStates[field].value    = value  ?? ''
  filterStates[field].value2   = value2 ?? ''
  filterStates[field].values   = values ?? []
  emitFilterChange()
}

const clearFilter = (field) => {
  delete filterStates[field]
  emitFilterChange()
}

const clearAllFilters = () => {
  Object.keys(filterStates).forEach((k) => delete filterStates[k])
  emitFilterChange()
}

const emitFilterChange = () => {
  emit('filter-change', JSON.parse(JSON.stringify(filterStates)))
}

// ===== Client-side filter logic =====
const applyClientFilter = (rows, field, filter) => {
  const { operator, value, value2, values } = filter
  if (operator === 'in' && values?.length) {
    return rows.filter((r) => values.includes(String(r[field] ?? '')))
  }
  const val = String(value ?? '').toLowerCase()
  return rows.filter((r) => {
    const cell = String(r[field] ?? '').toLowerCase()
    switch (operator) {
      case 'contains':           return cell.includes(val)
      case 'notContains':        return !cell.includes(val)
      case 'equals':             return cell === val
      case 'notEquals':          return cell !== val
      case 'startsWith':         return cell.startsWith(val)
      case 'endsWith':           return cell.endsWith(val)
      case 'greaterThan':        return Number(r[field]) > Number(value)
      case 'lessThan':           return Number(r[field]) < Number(value)
      case 'greaterThanOrEqual': return Number(r[field]) >= Number(value)
      case 'lessThanOrEqual':    return Number(r[field]) <= Number(value)
      case 'between':            return Number(r[field]) >= Number(value) && Number(r[field]) <= Number(value2)
      case 'before':        return new Date(r[field]) <  new Date(value)
      case 'beforeOrEqual': return new Date(r[field]) <= new Date(value)
      case 'after':         return new Date(r[field]) >  new Date(value)
      case 'afterOrEqual':  return new Date(r[field]) >= new Date(value)
      default:                   return true
    }
  })
}

// ===== Cell helpers =====
const getCellValue = (row, col) => {
  const keys = col.field.split('.')
  return keys.reduce((v, k) => (v != null ? v[k] : null), row)
}

const formatCell = (row, col) => {
  const value = getCellValue(row, col)
  if (col.formatter) return col.formatter(value, row)
  return value != null ? String(value) : ''
}

const getCellRawText = (row, col) => {
  return formatCell(row, col).replace(/<[^>]*>/g, '')
}

// Tính offset left cho cột ghim trái — cộng dồn các cột ghim trước nó + checkbox
const getPinnedLeftOffset = (col) => {
  const pinned = visibleColumns.value.filter((c) => getColState(c).pinned === 'left')
  const idx    = pinned.findIndex((c) => c.field === col.field)
  let offset   = props.selectable ? 40 : 0
  for (let i = 0; i < idx; i++) {
    offset += pinned[i].width || pinned[i].minWidth || 80
  }
  return offset
}

const getThStyle = (col) => {
  const state = getColState(col)
  return {
    width:    `${col.width || col.minWidth || 80}px`,
    minWidth: `${col.minWidth || col.width || 80}px`,
    textAlign: col.align || 'left',
    ...(state.pinned === 'left'  && { left:  `${getPinnedLeftOffset(col)}px` }),
    ...(state.pinned === 'right' && { right: '0px' }),
  }
}

const getTdStyle = (col) => {
  const state = getColState(col)
  return {
    width:    `${col.width || col.minWidth || 80}px`,
    minWidth: `${col.minWidth || col.width || 80}px`,
    textAlign: col.align || 'left',
    ...(state.pinned === 'left'  && { left:  `${getPinnedLeftOffset(col)}px` }),
    ...(state.pinned === 'right' && { right: '0px' }),
  }
}

const hasRowActions  = computed(() => !!slots['row-actions'])
const totalColCount  = computed(() => {
  let count = visibleColumns.value.length
  if (props.selectable) count++
  if (hasRowActions.value) count++
  return count
})

// ===== Expose for parent =====
defineExpose({
  selectedKeys,
  clearSelection,
  clearAllFilters,
  clearFilter,
  filterStates,
  sorts,
  goToPage,
  clearActiveRow: () => { activeRowKey.value = null },
})
</script>

<style scoped>
.bg-wrapper {
  display: flex;
  flex-direction: column;
  flex: 1;
  min-height: 0;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  background: #fff;
  overflow: hidden;
  font-family: 'Inter', sans-serif;
}

/* Toolbar slot (search, refresh, export, …) */
.bg-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 8px 12px;
  border-bottom: 1px solid #e2e8f0;
  background: #fff;
  flex-shrink: 0;
}

/* ===== Filter chips ===== */
.bg-chips-bar {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px;
  padding: 8px 12px;
  background: #fafafa;
  border-bottom: 1px solid #f1f5f9;
}
.bg-chip {
  display: flex;
  align-items: center;
  gap: 6px;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 4px;
  padding: 3px 10px;
  font-size: 13px;
  white-space: nowrap;
}
.bg-chip-title  { color: #374151; font-weight: 500; }
.bg-chip-op     { color: #00b594; font-weight: 500; }
.bg-chip-value  { color: #1f2937; }
.bg-chip-remove {
  background: none; border: none; cursor: pointer;
  color: #9ca3af; padding: 0 2px; font-size: 11px;
  transition: color 0.15s;
}
.bg-chip-remove:hover { color: #ef4444; }
.bg-chip-clear-all {
  background: none; border: none; cursor: pointer;
  color: #ef4444; font-size: 13px; font-weight: 500;
  padding: 3px 6px; transition: opacity 0.15s;
  font-family: inherit;
}
.bg-chip-clear-all:hover { text-decoration: underline; }

/* ===== Table container ===== */
.bg-table-container {
  flex: 1;
  overflow: auto;
  min-height: 0;
  scrollbar-width: thin;
  scrollbar-color: #e2e8f0 transparent;
}
.bg-table-container::-webkit-scrollbar        { width: 6px; height: 6px; }
.bg-table-container::-webkit-scrollbar-thumb  { background: #e2e8f0; border-radius: 3px; }

/* ===== Table ===== */
.bg-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
  font-size: 13px;
  color: #1f2937;
  font-family: 'Inter', sans-serif;
}

/* ===== Header ===== */
.bg-th {
  position: sticky;
  top: 0;
  z-index: 4;
  background: #F3F4F6;
  border-bottom: 1px solid #D1D5DB;
  padding: 0;
  font-weight: 500;
  font-size: 13px;
  color: #1f2937;
  user-select: none;
  white-space: nowrap;
}

/* Divider dọc giữa các cột — chỉ cao 16px, canh giữa, không full height */
.bg-th::after {
  content: '';
  position: absolute;
  right: 0;
  top: 50%;
  transform: translateY(-50%);
  width: 1px;
  height: 16px;
  background: #D1D5DB;
}
.bg-th:last-child::after { display: none; }
.bg-th-actions::after    { display: none; }

.bg-th-check {
  width: 36px; min-width: 36px;
  text-align: center; padding: 0 8px;
  position: sticky; left: 0; z-index: 6;
  background: #F3F4F6;
}
.bg-th-actions {
  width: 80px; min-width: 80px;
  position: sticky; right: 0;
  background: #F3F4F6;
  border-left: none;
  z-index: 5;
}
.bg-th-pinned-left {
  position: sticky; left: 0; z-index: 5;
  background: #F3F4F6;
  box-shadow: 2px 0 4px rgba(0,0,0,0.04);
}
.bg-th-pinned-right {
  position: sticky; right: 0; z-index: 5;
  background: #F3F4F6;
  box-shadow: -2px 0 4px rgba(0,0,0,0.04);
}
.bg-th-clickable { cursor: pointer; }
.bg-th-clickable:hover .bg-th-inner { background: #e9eaec; }
.bg-th-active .bg-th-inner           { background: #e9eaec; }
.bg-th-inner {
  display: flex; align-items: center; gap: 6px;
  padding: 9px 12px; height: 100%;
  box-sizing: border-box;
  transition: background 0.12s;
}
.bg-th-title {
  display: block;
  white-space: nowrap;
}

/* Sort indicator */
.bg-sort-indicator {
  display: inline-flex; align-items: center; justify-content: center;
  font-size: 11px; color: #00b594; gap: 1px;
  min-width: 12px; visibility: hidden; flex-shrink: 0;
}
.bg-sort-indicator.is-active { visibility: visible; }
.bg-sort-priority { font-size: 9px; line-height: 1; color: #00b594; margin-top: -3px; }

/* Pin indicator */
.bg-pin-indicator {
  font-size: 10px;
  color: #00b594;
  flex-shrink: 0;
  transform: rotate(45deg);
}

/* Filter icon */
.bg-filter-icon {
  font-size: 11px; color: #9ca3af; flex-shrink: 0;
  visibility: hidden; min-width: 18px; height: 18px;
  display: inline-flex; align-items: center; justify-content: center;
  border-radius: 3px;
  transition: color 0.12s, background 0.12s;
  cursor: pointer;
}
.bg-th-clickable:hover .bg-filter-icon { visibility: visible; }
.bg-th-active .bg-filter-icon          { visibility: visible; }
.bg-filter-icon.is-active {
  visibility: visible; color: #00b594;
}
.bg-filter-icon:hover {
  color: #00b594; background: rgba(0,181,148,0.12);
}

/* ===== Cells ===== */
.bg-td {
  padding: 8px 12px;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
  white-space: nowrap;
  overflow: hidden;
  color: #1f2937;
  font-size: 13px;
  background: #fff;
  transition: background 0.1s;
}

/* bt-wrap trong td — cần block để truncation hoạt động */
.bg-td :deep(.bt-wrap) {
  display: block;
}

/* bt-wrap trong th — flex:1 để chiếm không gian còn lại */
.bg-th :deep(.bt-wrap) {
  flex: 1;
}

.bg-cell-text {
  display: block;
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
}
.bg-td-check {
  width: 36px; min-width: 36px;
  text-align: center; padding: 0 8px;
  position: sticky; left: 0; z-index: 2;
  background: #fff;
}
.bg-td-actions {
  position: sticky; right: 0;
  background: #fff;
  border-left: none;
  z-index: 2; padding: 0 6px;
}
.bg-td-pinned-left  { position: sticky; left: 0; z-index: 1; box-shadow:  2px 0 4px rgba(0,0,0,0.04); }
.bg-td-pinned-right { position: sticky; right: 0; z-index: 1; box-shadow: -2px 0 4px rgba(0,0,0,0.04); }

/* Row hover */
.bg-row:hover .bg-td         { background: #f8fffe; }
.bg-row:hover .bg-td-actions { background: #f8fffe; z-index: 10; }

/* Row selected (checkbox) */
.bg-row-selected .bg-td         { background: #ecfdf5 !important; }
.bg-row-selected .bg-td-actions { background: #ecfdf5 !important; }

/* Row active (single-click highlight) */
.bg-row-active .bg-td         { background: #a4f6d3 !important; }
.bg-row-active .bg-td-check   { background: #a4f6d3 !important; }
.bg-row-active .bg-td-actions { background: #a4f6d3 !important; }

/* Row highlight — item vừa thêm/sửa, dùng cùng màu active */
.bg-row-highlight .bg-td         { background: #a4f6d3 !important; }
.bg-row-highlight .bg-td-check   { background: #a4f6d3 !important; }
.bg-row-highlight .bg-td-actions { background: #a4f6d3 !important; }

/* Loading */
.bg-row-loading .bg-td { padding: 32px; text-align: center; }
.bg-loading-inner {
  display: flex; align-items: center; justify-content: center;
  gap: 10px; color: #6b7280; font-size: 14px;
}

/* Empty */
.bg-row-empty td  { padding: 48px 16px; text-align: center; color: #9ca3af; }
.bg-empty-inner   { display: flex; flex-direction: column; align-items: center; gap: 8px; }
.bg-empty-icon    { font-size: 28px; color: #d1d5db; }

/* Checkboxes */
.bg-th-check input[type='checkbox'],
.bg-td-check input[type='checkbox'],
.bg-td input[type='checkbox'] {
  width: 15px; height: 15px;
  cursor: pointer; accent-color: #a4f6d3;
}

/* ===== Pagination ===== */
.bg-pagination {
  display: flex; align-items: center;
  justify-content: space-between;
  padding: 8px 16px;
  border-top: 1px solid #e2e8f0;
  background: #fff; flex-shrink: 0;
}
.bg-paging-info   { font-size: 13px; color: #6b7280; }
.bg-paging-info b { color: #1f2937; }
.bg-paging-controls {
  display: flex; align-items: center;
  gap: 8px; font-size: 13px; color: #6b7280;
}
.bg-page-size-select {
  padding: 4px 8px; border: 1px solid #e2e8f0;
  border-radius: 4px; font-size: 13px;
  color: #374151; background: #fff;
  cursor: pointer; outline: none;
}
.bg-page-size-select:focus { border-color: #00b594; }
.bg-page-range { color: #374151; }
.bg-page-btn {
  width: 28px; height: 28px;
  border: 1px solid #e2e8f0; border-radius: 4px;
  background: #fff; cursor: pointer;
  display: flex; align-items: center; justify-content: center;
  font-size: 11px; color: #374151;
  transition: all 0.15s;
}
.bg-page-btn:hover:not(:disabled) { border-color: #00b594; color: #00b594; }
.bg-page-btn:disabled { opacity: 0.4; cursor: not-allowed; }
</style>
