<template>
  <div id="content-ung-vien" class="content-section active" style="padding: 24px;">
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px;">
      <h2 style="font-size: 20px; font-weight: 700; color: #1F2937;">Ứng viên</h2>
      <div class="btn-group">
        <MButton type="secondary">
          <template #icon-left><i class="fas fa-user-minus"></i></template>
          Xóa dữ liệu ứng viên không trúng tuyển
        </MButton>
        <MButton split type="primary" @click="openModal">
          <template #icon-left><i class="fas fa-plus"></i></template>
          Thêm ứng viên
        </MButton>
      </div>
    </div>

    <div style="position: relative; z-index: 20;">
      <div class="table-toolbar" id="default-toolbar">
        <div class="toolbar-left" style="display: flex; align-items: center; gap: 16px;">
          <div class="ai-search-box">
            <i class="fas fa-sparkles ai-icon"></i>
            <input type="text" v-model="searchQuery" placeholder="Tìm kiếm hoặc nhờ AI trợ giúp">
          </div>

          <div v-if="selectedIds.length > 0" class="bulk-action-bar-inline">
            <span>Đã chọn <b>{{ selectedIds.length }}</b></span>
            <button class="btn-link-action" @click="unselectAll">Bỏ chọn</button>
            <button class="btn-link-action btn-bulk-delete-text" @click="handleBulkDelete">
              <i class="fas fa-trash-alt"></i> Xóa tất cả
            </button>
          </div>
        </div>
        <div class="toolbar-right">
          <BaseTooltip content="Lọc"><div class="icon-button"><i class="fas fa-filter"></i></div></BaseTooltip>
          <BaseTooltip content="Xuất khẩu"><div class="icon-button"><i class="fas fa-external-link-alt"></i></div></BaseTooltip>
          <BaseTooltip content="Phân tích"><div class="icon-button"><i class="fas fa-chart-line"></i></div></BaseTooltip>
          <BaseTooltip content="Thiết lập lọc cột"><div class="icon-button" @click.stop="toggleColumnFilterPanel"><i class="fas fa-cog"></i></div></BaseTooltip>
        </div>
      </div>
      <div v-if="showColumnFilterPanel" ref="filterPanelRef" class="column-filter-panel absolute-filter" @click.stop>
        <div class="filter-grid">
          <div class="filter-item">
            <label>Giới tính</label>
            <select v-model="columnFilterForm.gender">
              <option value="">Tất cả</option>
              <option value="Nam">Nam</option>
              <option value="Nữ">Nữ</option>
            </select>
          </div>
          <div class="filter-item">
            <label>Nguồn ứng viên</label>
            <select v-model="columnFilterForm.source">
              <option value="">Tất cả</option>
              <option value="Facebook">Facebook</option>
              <option value="LinkedIn">LinkedIn</option>
              <option value="TopCV">TopCV</option>
              <option value="VietnamWorks">VietnamWorks</option>
              <option value="Giới thiệu nội bộ">Giới thiệu nội bộ</option>
            </select>
          </div>
          <div class="filter-item">
            <label>Thành phố</label>
            <select v-model="columnFilterForm.city">
              <option value="">Tất cả</option>
              <option value="Hà Nội">Hà Nội</option>
              <option value="TP. Hồ Chí Minh">TP. Hồ Chí Minh</option>
              <option value="Đà Nẵng">Đà Nẵng</option>
            </select>
          </div>
          <div class="filter-item">
            <label>Trạng thái</label>
            <select v-model="columnFilterForm.status">
              <option value="">Tất cả</option>
              <option value="Ứng tuyển">Ứng tuyển</option>
              <option value="Đang phỏng vấn">Đang phỏng vấn</option>
              <option value="Đã trúng tuyển">Đã trúng tuyển</option>
            </select>
          </div>
          <div class="filter-item">
            <label>Đánh giá</label>
            <select v-model="columnFilterForm.rating">
              <option value="">Tất cả</option>
              <option value="1">1 Sao</option>
              <option value="2">2 Sao</option>
              <option value="3">3 Sao</option>
              <option value="4">4 Sao</option>
              <option value="5">5 Sao</option>
            </select>
          </div>
          <div class="filter-item">
            <label>Vị trí tuyển dụng</label>
            <input v-model="columnFilterForm.position" type="text" placeholder="Nhập vị trí" />
          </div>
          <div class="filter-item">
            <label>Cộng tác viên</label>
            <input v-model="columnFilterForm.collaborator" type="text" placeholder="Nhập tên CTV" />
          </div>
          <div class="filter-item">
            <label>Nhân sự khai thác</label>
            <input v-model="columnFilterForm.hrInCharge" type="text" placeholder="Nhập tên nhân sự" />
          </div>
        </div>
        <div class="filter-actions">
          <button class="page-btn" @click="clearColumnFilters">Bỏ lọc</button>
          <button class="page-btn filter-apply-btn" @click="applyColumnFilters">Áp dụng</button>
        </div>
      </div>
    </div>

    <div class="table-container">
      <div class="table-scroll-wrapper">
        <table id="candidate-table">
          <thead>
            <tr>
              <th style="width: 40px;">
                <input type="checkbox" :checked="isAllSelected" :indeterminate="isIndeterminate" @change="toggleSelectAll($event.target.checked)">
              </th>
              <th style="min-width: 120px;">Đánh giá</th>
              <th style="min-width: 200px;">Họ và tên</th>
              <th style="min-width: 150px;">Số điện thoại</th>
              <th style="min-width: 200px;">Email</th>
              <th style="min-width: 150px;">Người giới thiệu</th>
              <th style="min-width: 120px;">Ngày sinh</th>
              <th style="min-width: 100px;">Giới tính</th>
              <th style="min-width: 150px;">Nguồn ứng viên</th>
              <th style="min-width: 180px;">Nhân sự khai thác</th>
              <th style="min-width: 150px;">Cộng tác viên</th>
              <th style="min-width: 120px;">Quốc gia</th>
              <th style="min-width: 150px;">Thành phố</th>
              <th style="min-width: 150px;">Phường/Xã</th>
              <th style="min-width: 250px;">Địa chỉ</th>
              <th style="min-width: 150px;">Trình độ</th>
              <th style="min-width: 200px;">Nơi đào tạo</th>
              <th style="min-width: 180px;">Chuyên ngành</th>
              <th style="min-width: 200px;">Nơi làm việc gần đây</th>
              <th style="min-width: 180px;">Vị trí tuyển dụng</th>
              <th style="min-width: 150px;">Ngày ứng tuyển</th>
              <th style="min-width: 160px;">Trạng thái</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="c in paginatedCandidates" :key="c.id" :class="{ 'selected-row': selectedIds.includes(c.id) }" class="hover-row">
              <td><input type="checkbox" :checked="selectedIds.includes(c.id)" @change="toggleSelect(c.id)"></td>
              <td>
                <div class="rating-stars">
                  <i v-for="i in 5" :key="i" class="fa-star" :class="i <= (c.rating || 0) ? 'fas active' : 'far'"></i>
                </div>
              </td>
              <td>
                <div style="display: flex; align-items: center;">
                  <div class="avatar-badge" :style="{ background: c.avatarColor || '#ccc' }">{{ getInitials(c.fullName) }}</div>
                  <span>{{ c.fullName }}</span>
                </div>
              </td>
              <td>{{ c.phone }}</td>
              <td>{{ c.email }}</td>
              <td>{{ c.referrerName || '--' }}</td>
              <td>{{ c.birthday || '--' }}</td>
              <td>{{ c.gender || '--' }}</td>
              <td>{{ c.source || '--' }}</td>
              <td>{{ c.hrInCharge || '--' }}</td>
              <td>{{ c.collaborator || '--' }}</td>
              <td>{{ c.country || '--' }}</td>
              <td>{{ c.city || '--' }}</td>
              <td>{{ c.ward || '--' }}</td>
              <td>{{ c.address || '--' }}</td>
              <td>{{ c.educations?.[0]?.level || '--' }}</td>
              <td>{{ c.educations?.[0]?.place || '--' }}</td>
              <td>{{ c.educations?.[0]?.major || '--' }}</td>
              <td>{{ c.experiences?.[0]?.workplace || '--' }}</td>
              <td>{{ c.position || '--' }}</td>
              <td>{{ c.applyDate }}</td>
              <td class="status-column">
                <span class="status-badge">{{ c.status || 'Ứng tuyển' }}</span>
                <div class="row-actions">
                  <BaseTooltip content="Sửa"><i class="fas fa-edit edit-icon" @click="editCandidate(c)"></i></BaseTooltip>
                  <BaseTooltip content="Xóa"><i class="fas fa-trash-alt delete-icon" @click="confirmDelete(c.id)"></i></BaseTooltip>
                </div>
              </td>
            </tr>
            <tr v-if="paginatedCandidates.length === 0">
              <td colspan="22" style="text-align: center; padding: 40px; color: #999;">Không tìm thấy kết quả phù hợp</td>
            </tr>
          </tbody>
        </table>
      </div>
      
      <div class="pagination-container">
        <div>Tổng: <b>{{ filteredCandidates.length }}</b> bản ghi</div>
        <div class="pagination-controls">
          <span>Số bản ghi/trang</span>
          <select class="page-btn" v-model="pageSize">
            <option :value="10">10</option>
            <option :value="25">25</option>
            <option :value="50">50</option>
          </select>
          <span>{{ pageRange }}</span>
          <button class="page-btn" @click="prevPage" :disabled="currentPage === 1"><i class="fas fa-chevron-left"></i></button>
          <button class="page-btn" @click="nextPage" :disabled="currentPage >= totalPages"><i class="fas fa-chevron-right"></i></button>
        </div>
      </div>
    </div>
    <CandidateForm 
      v-model="isModalOpen" 
      :candidateData="editingCandidate"
      @save="handleSaveCandidate"
    />

    <MDialog
      v-model="showDeleteDialog"
      title="Xác nhận xóa"
      :message="isBulkDelete ? `Bạn có chắc chắn muốn xóa ${selectedIds.length} ứng viên đã chọn không?` : 'Bạn có chắc chắn muốn xóa ứng viên này không?'"
      type="danger"
      confirmText="Xóa"
      @confirm="handleConfirmDelete"
    />
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onBeforeUnmount, watch } from 'vue'
import { useCandidateStore } from '@/stores/candidate'
import { useToastStore } from '@/stores/toast'
import CandidateForm from './CandidateForm.vue'
import MDialog from '@/components/base/MDialog.vue'
import MButton from '@/components/base/MButton.vue'
import BaseTooltip from '@/components/base/BaseTooltip.vue'
import { useBaseList } from './base/BaseList'

const store = useCandidateStore()
const toast = useToastStore()

const searchQuery = ref('')
const pageSize = ref(25)
const isModalOpen = ref(false)
const editingCandidate = ref(null)

const showDeleteDialog = ref(false)
const candidateToDelete = ref(null)
const isBulkDelete = ref(false)
const showColumnFilterPanel = ref(false)
const filterPanelRef = ref(null)
const columnFilterForm = ref({
  gender: '',
  source: '',
  city: '',
  status: '',
  hrInCharge: '',
  rating: '',
  position: '',
  collaborator: ''
})
const FILTER_STORAGE_KEY = 'misa_candidate_filters_v1'

/**
 * Biên dịch thông tin từ form lọc sang bộ lọc (DTO) mà API mong muốn
 * @returns {Object} Đối tượng chứa các tham số lọc gửi đến API
 */
const mapColumnFiltersForApi = () => {
  const raw = columnFilterForm.value
  const filters = {}
  if (raw.gender) filters.Gender = raw.gender === 'Nam' ? '1' : '0'
  if (raw.source) filters.Source = raw.source
  if (raw.city) filters.City = raw.city
  if (raw.status) filters.Status = raw.status
  if (raw.hrInCharge?.trim()) filters.HrInCharge = raw.hrInCharge.trim()
  if (raw.rating) filters.Rating = raw.rating
  if (raw.position?.trim()) filters.Position = raw.position.trim()
  if (raw.collaborator?.trim()) filters.Collaborator = raw.collaborator.trim()
  return filters
}

/**
 * Đồng bộ các tham số lọc vào LocalStorage và URL
 * Giúp người dùng giữ nguyên bộ lọc khi tải lại trang
 */
const syncStateToBrowser = () => {
  const state = {
    searchText: searchQuery.value || '',
    columnFilterForm: columnFilterForm.value,
  }
  localStorage.setItem(FILTER_STORAGE_KEY, JSON.stringify(state))

  const params = new URLSearchParams()
  if (searchQuery.value?.trim()) params.set('search', searchQuery.value.trim())
  if (columnFilterForm.value.gender) params.set('gender', columnFilterForm.value.gender)
  if (columnFilterForm.value.source) params.set('source', columnFilterForm.value.source)
  if (columnFilterForm.value.city) params.set('city', columnFilterForm.value.city)
  if (columnFilterForm.value.status) params.set('status', columnFilterForm.value.status)
  if (columnFilterForm.value.hrInCharge?.trim()) params.set('hrInCharge', columnFilterForm.value.hrInCharge.trim())
  if (columnFilterForm.value.rating) params.set('rating', columnFilterForm.value.rating)
  if (columnFilterForm.value.position?.trim()) params.set('position', columnFilterForm.value.position.trim())
  if (columnFilterForm.value.collaborator?.trim()) params.set('collaborator', columnFilterForm.value.collaborator.trim())
  const query = params.toString()
  const url = query ? `${window.location.pathname}?${query}` : window.location.pathname
  window.history.replaceState({}, '', url)
}

/**
 * Khôi phục trạng thái bộ lọc từ thanh URL (ưu tiên) hoặc LocalStorage
 */
const restoreStateFromBrowser = () => {
  const params = new URLSearchParams(window.location.search)
  if (params.toString()) {
    searchQuery.value = params.get('search') || ''
    columnFilterForm.value = {
      gender: params.get('gender') || '',
      source: params.get('source') || '',
      city: params.get('city') || '',
      status: params.get('status') || '',
      hrInCharge: params.get('hrInCharge') || '',
      rating: params.get('rating') || '',
      position: params.get('position') || '',
      collaborator: params.get('collaborator') || ''
    }
    return
  }

  try {
    const raw = localStorage.getItem(FILTER_STORAGE_KEY)
    if (!raw) return
    const saved = JSON.parse(raw)
    searchQuery.value = saved?.searchText || ''
    columnFilterForm.value = {
      gender: saved?.columnFilterForm?.gender || '',
      source: saved?.columnFilterForm?.source || '',
      city: saved?.columnFilterForm?.city || '',
      status: saved?.columnFilterForm?.status || '',
      hrInCharge: saved?.columnFilterForm?.hrInCharge || '',
      rating: saved?.columnFilterForm?.rating || '',
      position: saved?.columnFilterForm?.position || '',
      collaborator: saved?.columnFilterForm?.collaborator || ''
    }
  } catch {
    // ignore invalid saved state
  }
}

/**
 * Tải danh sách ứng viên từ API Backend qua Store, truyền theo bộ lọc đang có
 */
const fetchCandidatesFromServer = async () => {
  try {
    await store.fetchCandidates({
      searchText: searchQuery.value?.trim() || '',
      columnFilters: mapColumnFiltersForApi(),
      page: 1,
      pageSize: 100,
    })
  } catch (err) {
    toast.show(err?.message || 'Không thể tải dữ liệu', 'error')
  }
}

/**
 * Xử lý tự động đóng popup Lọc khi người dùng click ra ngoài vùng panel
 */
const onClickOutsideFilterPanel = (event) => {
  if (!showColumnFilterPanel.value) return
  const panel = filterPanelRef.value
  if (!panel) return
  const clickedElement = event.target
  if (!(clickedElement instanceof Node)) return
  if (!panel.contains(clickedElement)) {
    showColumnFilterPanel.value = false
  }
}

onMounted(async () => {
  restoreStateFromBrowser()
  await fetchCandidatesFromServer()
  document.addEventListener('click', onClickOutsideFilterPanel)
})

onBeforeUnmount(() => {
  document.removeEventListener('click', onClickOutsideFilterPanel)
  if (searchTimer) clearTimeout(searchTimer)
})

let searchTimer = null
watch(searchQuery, () => {
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(async () => {
    syncStateToBrowser()
    await fetchCandidatesFromServer()
  }, 350)
})

const {
  currentPage,
  selectedIds,
  filteredItems: filteredCandidates,
  paginatedItems: paginatedCandidates,
  totalPages,
  pageRange,
  isAllSelected,
  isIndeterminate,
  toggleSelectAll,
  toggleSelect,
  unselectAll,
  prevPage,
  nextPage,
} = useBaseList({
  source: computed(() => store.candidates),
  pageSize,
  getSearchText: () => '',
  searchFields: [],
  getRowId: (row) => row?.id,
})

/**
 * Lấy chữ cái đầu của Tên (hoặc từ đầu/cuối) để hiển thị trong ảnh đại diện (avatar)
 * @param {string} name - Họ tắt hoặc tên đầy đủ
 * @returns {string} Từ ngữ viết tắt (2 ký tự)
 */
const getInitials = (name) => {
  if (!name) return ''
  const parts = name.trim().split(' ')
  if (parts.length === 1) return parts[0].substring(0, 2).toUpperCase()
  return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase()
}

/**
 * Kích hoạt trạng thái mở cửa sổ popup để nhập mới 1 nhân viên
 */
const openModal = () => {
  editingCandidate.value = null
  isModalOpen.value = true
}

/**
 * Ẩn/Hiện thẻ bộ lọc Filter nhanh
 */
const toggleColumnFilterPanel = () => {
  showColumnFilterPanel.value = !showColumnFilterPanel.value
}

/**
 * Lắng nghe sự kiện Bấm nút 'Áp dụng'. Tiến hành ghi nhận state và gửi Request tải danh sách mới
 */
const applyColumnFilters = async () => {
  syncStateToBrowser()
  await fetchCandidatesFromServer()
  showColumnFilterPanel.value = false
  toast.show('Đã áp dụng lọc theo cột')
}

/**
 * Làm mới (reset) tất cả bộ lọc nâng cao trên Form và báo List để load danh sách gốc
 */
const clearColumnFilters = async () => {
  columnFilterForm.value = { gender: '', source: '', city: '', status: '', hrInCharge: '', rating: '', position: '', collaborator: '' }
  syncStateToBrowser()
  await fetchCandidatesFromServer()
}

/**
 * Lắng nghe sự kiện Edit ứng viên (từ inline Actions)
 * @param {Object} candidate - Đối tượng model ứng viên được trỏ
 */
const editCandidate = (candidate) => {
  editingCandidate.value = candidate
  isModalOpen.value = true
}

/**
 * Quản lý cập nhật/lưu (từ CandidateForm emit qua). Nạp màu Avatar và báo lên Store
 * @param {Object} data - Dữ liệu ứng viên chuẩn bị gửi đi
 */
const handleSaveCandidate = async (data) => {
  try {
    const payload = {
      ...data,
      id: editingCandidate.value?.id,
      avatarColor: editingCandidate.value?.avatarColor || getRandomColor(),
    }
    await store.saveCandidate(payload)
    toast.show(editingCandidate.value ? 'Cập nhật ứng viên thành công!' : 'Thêm ứng viên thành công!')
    isModalOpen.value = false
  } catch (err) {
    toast.show(err?.message || 'Có lỗi khi lưu dữ liệu', 'error')
  }
}

/**
 * Gọi hộp thoại xóa cấu hình đối với cá thể lẻ tẻ
 * @param {number|string} id - Định danh ứng viên cần gỡ
 */
const confirmDelete = (id) => {
  candidateToDelete.value = id
  isBulkDelete.value = false
  showDeleteDialog.value = true
}

/**
 * Gọi hộp thoại nhắc nhở xóa hàng loạt đối với danh sách tick checkbox
 */
const handleBulkDelete = () => {
  isBulkDelete.value = true
  showDeleteDialog.value = true
}

/**
 * Bắt đầu quá trình loại bỏ (Xóa 1 phần tử hoặc gỡ bỏ một loạt)
 */
const handleConfirmDelete = () => {
  if (isBulkDelete.value) {
    Promise.all(selectedIds.value.map(id => store.removeCandidate(id)))
      .then(() => {
        selectedIds.value = []
        toast.show('Đã xóa các ứng viên thành công!')
      })
      .catch((err) => toast.show(err?.message || 'Có lỗi khi xóa dữ liệu', 'error'))
      .finally(() => (showDeleteDialog.value = false))
    return
  }

  if (candidateToDelete.value) {
    store.removeCandidate(candidateToDelete.value)
      .then(() => {
        const index = selectedIds.value.indexOf(candidateToDelete.value)
        if (index > -1) selectedIds.value.splice(index, 1)
        toast.show('Đã xóa ứng viên thành công!')
      })
      .catch((err) => toast.show(err?.message || 'Có lỗi khi xóa dữ liệu', 'error'))
      .finally(() => (showDeleteDialog.value = false))
  } else {
    showDeleteDialog.value = false
  }
}

/**
 * Tiện ích lấy màu nền ngẫu nhiên phục vụ cho vòng Color-Avatar (Icon đại diện)
 */
const getRandomColor = () => {
  const colors = ['#A78BFA', '#F87171', '#EC4899', '#10B981', '#3B82F6', '#F59E0B']
  return colors[Math.floor(Math.random() * colors.length)]
}
</script>

<style scoped>
@import '@/assets/css/CandidateList.css';
</style>
