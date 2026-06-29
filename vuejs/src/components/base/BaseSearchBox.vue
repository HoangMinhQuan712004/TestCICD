<template>
  <div ref="wrapRef" class="bsb-wrap">
    <!-- Input row -->
    <div class="bsb-box" :style="{ width: typeof width === 'number' ? width + 'px' : width }">
      <i class="fas fa-search bsb-icon"></i>
      <input
        ref="inputRef"
        :value="modelValue"
        type="text"
        :placeholder="placeholder || t('common.search')"
        class="bsb-input"
        autocomplete="off"
        @input="handleInput"
        @focus="handleFocus"
        @blur="handleBlur"
        @keydown="handleKeydown"
      />
      <i v-if="modelValue" class="fas fa-times bsb-clear" @mousedown.prevent="clearInput" />
    </div>

    <!-- Dropdown (Teleport tránh overflow) -->
    <Teleport to="body">
      <div
        v-if="isOpen && (recentItems.length || suggestionItems.length)"
        class="bsb-dropdown"
        :style="dropdownStyle"
        @mousedown.prevent
      >
        <!-- Tìm kiếm gần đây -->
        <template v-if="recentItems.length">
          <div class="bsb-section">
            <span>{{ t('search.recent') }}</span>
            <span class="bsb-section-clear" @click="clearAllRecent">{{ t('search.clearRecent') }}</span>
          </div>
          <div
            v-for="(item, i) in recentItems"
            :key="'r' + i"
            class="bsb-item"
            :class="{ 'bsb-item--active': activeIdx === i }"
            @click="selectItem(item)"
          >
            <i class="fas fa-history bsb-item-icon"></i>
            <span class="bsb-item-text">{{ item }}</span>
            <i class="fas fa-times bsb-item-del" @click.stop="removeRecent(item)" />
          </div>
        </template>

        <!-- Gợi ý -->
        <template v-if="suggestionItems.length">
          <div class="bsb-section">{{ t('search.suggestions') }}</div>
          <div
            v-for="(item, i) in suggestionItems"
            :key="'s' + i"
            class="bsb-item"
            :class="{ 'bsb-item--active': activeIdx === recentItems.length + i }"
            @click="selectItem(item)"
          >
            <i class="fas fa-search bsb-item-icon"></i>
            <!-- eslint-disable-next-line vue/no-v-html -->
            <span class="bsb-item-text" v-html="highlight(item)" />
          </div>
        </template>
      </div>
    </Teleport>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'
import { useI18n } from '@/locales/index.js'

const { t } = useI18n()

const props = defineProps({
  modelValue:     { type: String,  default: '' },
  placeholder:    { type: String,  default: '' },
  width:          { type: [String, Number], default: 240 },
  suggestions:    { type: Array,   default: () => [] }, // danh sách gợi ý từ parent
  recentKey:      { type: String,  default: '' },       // key localStorage; '' = tắt recent
  maxRecent:      { type: Number,  default: 5 },
  maxSuggestions: { type: Number,  default: 8 },
})

const emit = defineEmits(['update:modelValue', 'enter'])

const inputRef      = ref(null)
const wrapRef       = ref(null)
const isOpen        = ref(false)
const activeIdx     = ref(-1)
const dropdownStyle = ref({})

// ───── Recent searches ─────
const recentList = ref([])

const loadRecent = () => {
  if (!props.recentKey) return
  // JSON.parse ném lỗi nếu localStorage bị corrupt — fallback về []
  try { recentList.value = JSON.parse(localStorage.getItem(props.recentKey) || '[]') }
  catch { recentList.value = [] }
}

const saveRecent = (query) => {
  if (!props.recentKey || !query?.trim()) return
  // Xóa trùng trước (filter), rồi đẩy lên đầu (unshift) → recent nhất luôn ở trên
  const list = recentList.value.filter(x => x !== query)
  list.unshift(query)
  recentList.value = list.slice(0, props.maxRecent)
  localStorage.setItem(props.recentKey, JSON.stringify(recentList.value))
}

const removeRecent = (item) => {
  recentList.value = recentList.value.filter(x => x !== item)
  localStorage.setItem(props.recentKey, JSON.stringify(recentList.value))
}

const clearAllRecent = () => {
  recentList.value = []
  if (props.recentKey) localStorage.removeItem(props.recentKey)
}

onMounted(loadRecent)

// ───── Filtered lists ─────
const recentItems = computed(() => {
  const q = props.modelValue?.toLowerCase() ?? ''
  // Khi chưa gõ gì (focus): hiện toàn bộ recent. Khi gõ: lọc theo query.
  return q
    ? recentList.value.filter(x => x.toLowerCase().includes(q))
    : recentList.value
})

const suggestionItems = computed(() => {
  const q = props.modelValue?.toLowerCase() ?? ''
  // Khi chưa gõ: không hiện gợi ý (tránh lộ toàn bộ danh sách khi chỉ focus)
  if (!q) return []
  // Loại bỏ item đã có trong recent để hai khu vực không hiện trùng
  const recentSet = new Set(recentItems.value)
  return props.suggestions
    .filter(x => x.toLowerCase().includes(q) && !recentSet.has(x))
    .slice(0, props.maxSuggestions)
})

const allItems = computed(() => [...recentItems.value, ...suggestionItems.value])

// ───── Highlight matched text ─────
const escapeHtml = (s) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')

const highlight = (text) => {
  const q = props.modelValue?.trim()
  if (!q) return escapeHtml(text)
  // Escape HTML trước khi chèn <mark> — đảo thứ tự sẽ khiến ký tự như '<' trong text gây XSS
  // Escape regex đặc biệt trong query để khỏi lỗi khi user gõ '(' '.' '*' v.v.
  const safeQ = escapeHtml(q).replace(/[.*+?^${}()|[\]\\]/g, '\\$&')
  return escapeHtml(text).replace(new RegExp(`(${safeQ})`, 'gi'), '<mark>$1</mark>')
}

// ───── Dropdown position ─────
const updatePosition = () => {
  if (!inputRef.value) return
  const r = inputRef.value.getBoundingClientRect()
  // position: fixed + getBoundingClientRect để dropdown không bị cắt bởi overflow:hidden của cha.
  // Kết hợp với Teleport to="body" — dropdown render ngoài cây DOM của component.
  dropdownStyle.value = {
    position: 'fixed',
    top:  r.bottom + 4 + 'px',
    left: r.left + 'px',
    width: r.width + 'px',
    zIndex: 9999,
  }
}

// ───── Open / close ─────
const openDropdown = () => {
  updatePosition()
  isOpen.value = true
  activeIdx.value = -1
}

let closeTimer = null
// Delay 150ms để sự kiện click trên item dropdown kịp fire trước khi dropdown unmount.
// Đóng ngay (0ms) sẽ khiến @click của item không được xử lý vì element đã biến mất.
const scheduleClose = () => { closeTimer = setTimeout(() => { isOpen.value = false }, 150) }
onBeforeUnmount(() => clearTimeout(closeTimer))

const handleFocus = () => openDropdown()
const handleBlur  = () => scheduleClose()

// ───── Input ─────
const handleInput = (e) => {
  emit('update:modelValue', e.target.value)
  activeIdx.value = -1
  if (!isOpen.value) openDropdown()
}

const clearInput = () => {
  emit('update:modelValue', '')
  inputRef.value?.focus()
}

// ───── Select ─────
const selectItem = (item) => {
  emit('update:modelValue', item)
  saveRecent(item)  // lưu vào recent khi user chọn từ dropdown
  isOpen.value = false
  emit('enter')     // báo parent thực hiện tìm kiếm ngay (không chờ debounce)
}

// ───── Keyboard navigation ─────
const handleKeydown = (e) => {
  const total = allItems.value.length
  if (e.key === 'ArrowDown') {
    // Mở dropdown nếu chưa mở; nếu đã mở thì di chuyển xuống (wrap-around)
    if (!isOpen.value) { openDropdown(); return }
    e.preventDefault()
    activeIdx.value = (activeIdx.value + 1) % total
  } else if (e.key === 'ArrowUp') {
    e.preventDefault()
    activeIdx.value = (activeIdx.value - 1 + total) % total
  } else if (e.key === 'Enter') {
    if (isOpen.value && activeIdx.value >= 0) {
      // Đang navigate bằng phím mũi tên → chọn item đang active
      e.preventDefault()
      selectItem(allItems.value[activeIdx.value])
    } else {
      // Gõ tay + Enter: lưu vào recent, đóng dropdown, thông báo parent tìm kiếm
      saveRecent(props.modelValue)
      isOpen.value = false
      emit('enter')
    }
  } else if (e.key === 'Escape') {
    isOpen.value = false
    activeIdx.value = -1
  }
}

// useCapture=true để bắt scroll từ mọi container (kể cả overflow:hidden bên trong)
const onScroll = () => { if (isOpen.value) updatePosition() }
onMounted(() => window.addEventListener('scroll', onScroll, true))
onBeforeUnmount(() => window.removeEventListener('scroll', onScroll, true))
</script>

<style scoped>
.bsb-wrap { position: relative; display: inline-block; }

.bsb-box {
  position: relative;
  display: flex;
  align-items: center;
  flex-shrink: 0;
}
.bsb-icon {
  position: absolute;
  left: 10px;
  color: #9ca3af;
  font-size: 13px;
  pointer-events: none;
}
.bsb-input {
  width: 100%;
  padding: 7px 30px 7px 32px;
  border: 1px solid #e2e8f0;
  border-radius: 4px;
  font-size: 13px;
  color: #1f2937;
  outline: none;
  transition: border-color 0.15s;
  box-sizing: border-box;
  font-family: inherit;
}
.bsb-input:focus { border-color: #00b594; }
.bsb-clear {
  position: absolute;
  right: 10px;
  color: #9ca3af;
  font-size: 11px;
  cursor: pointer;
  transition: color 0.15s;
}
.bsb-clear:hover { color: #374151; }

/* Dropdown */
.bsb-dropdown {
  background: #fff;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  box-shadow: 0 4px 16px rgba(0,0,0,0.10);
  overflow: hidden;
  max-height: 320px;
  overflow-y: auto;
}

.bsb-section {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 6px 12px 4px;
  font-size: 11px;
  font-weight: 600;
  color: #9ca3af;
  text-transform: uppercase;
  letter-spacing: 0.04em;
  user-select: none;
}
.bsb-section-clear {
  font-weight: 400;
  font-size: 11px;
  color: #6b7280;
  cursor: pointer;
  text-transform: none;
  letter-spacing: 0;
}
.bsb-section-clear:hover { color: #ef4444; }

.bsb-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 7px 12px;
  cursor: pointer;
  font-size: 13px;
  color: #1f2937;
  transition: background 0.1s;
}
.bsb-item:hover,
.bsb-item--active { background: #f0fdf9; }

.bsb-item-icon { color: #9ca3af; font-size: 12px; flex-shrink: 0; }
.bsb-item-text  { flex: 1; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.bsb-item-del {
  color: #d1d5db;
  font-size: 11px;
  flex-shrink: 0;
  padding: 2px 4px;
  border-radius: 3px;
  transition: color 0.1s, background 0.1s;
}
.bsb-item-del:hover { color: #ef4444; background: #fee2e2; }

:deep(mark) {
  background: transparent;
  color: #00b594;
  font-weight: 600;
}
</style>
