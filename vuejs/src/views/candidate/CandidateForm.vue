<template>
  <MModal 
    :modelValue="modelValue" 
    @update:modelValue="handleModalUpdate"
    :title="isEdit ? 'Chỉnh sửa thông tin ứng viên' : 'Thêm ứng viên'"
    @save="handleSave"
    width="500px"
  >
    <div class="form-body">
      <!-- Upload area -->
      <div 
        class="upload-cv-area" 
        :class="{ 'is-dragover': isDragOver }"
        @dragover.prevent="onDragOver"
        @dragleave.prevent="onDragLeave"
        @drop.prevent="onDrop"
        @click="triggerFileInput"
      >
        <input 
          type="file" 
          ref="fileInputRef" 
          style="display: none" 
          accept=".doc,.docx,.pdf,.jpg,.jpeg,.png"
          @change="onFileSelected"
        >
        <template v-if="!uploadedFileName">
          <p class="upload-text">Kéo thả hoặc bấm vào đây để tải CV lên</p>
          <p class="upload-sub">Chấp nhận file .doc, .docx, .pdf, .jpg, .jpeg, .png (Dung lượng < hơn 15 Mb)</p>
        </template>
        <template v-else>
          <p class="upload-text" style="color: #10B981;"><i class="fas fa-check-circle"></i> Đã tải lên thành công</p>
          <p class="upload-sub" style="font-weight: 500; color: #374151;">{{ uploadedFileName }}</p>
          <button @click.stop="removeFile" class="btn-link-action" style="color: #EF4444; margin: 8px auto 0 auto;">Xóa file</button>
        </template>
      </div>

      <div class="form-section-title">THÔNG TIN CHUNG</div>
      <div class="form-row-main" style="flex-direction: column; align-items: center; gap: 16px;">
        <div class="avatar-upload-col">
          <div class="avatar-placeholder">Ảnh</div>
        </div>
        
        <div class="main-info-col" style="width: 100%;">
          <div class="form-row">
            <MInput 
              v-model="formData.fullName" 
              label="Họ và tên" 
              required 
              :error="!!errors.fullName" 
              :errorMessage="errors.fullName" 
              placeholder="Nhập họ và tên" 
              style="flex: 1;" 
              @blur="validateField('fullName')"
            />
          </div>
          <div class="form-row">
            <MInput v-model="formData.birthday" label="Ngày sinh" type="date" placeholder="dd/mm/yyyy" style="flex: 1;" />
            <MSelect v-model="formData.gender" label="Giới tính" :options="['Nam', 'Nữ']" placeholder="Chọn giới tính" style="flex: 1;" />
          </div>

          <div class="form-row">
            <div class="form-group" style="flex: 1;">
              <label>Khu vực</label>
              <div style="display: flex; gap: 8px;">
                <MSelect v-model="formData.region" :options="['Miền Bắc', 'Miền Trung', 'Miền Nam', 'Hà Nội', 'Hồ Chí Minh', 'Đà Nẵng', 'Hải Phòng', 'Cần Thơ', 'Nước ngoài']" placeholder="Chọn giá trị" style="flex: 1; margin-bottom: 0;" />
                <button class="btn-more-dots"><i class="fas fa-ellipsis-h"></i></button>
              </div>
            </div>
          </div>

          <div class="form-row">
            <MInput
              v-model="formData.phone"
              label="Số điện thoại"
              required
              :error="!!errors.phone"
              :errorMessage="errors.phone"
              placeholder="Nhập số điện thoại"
              style="flex: 1;"
              @blur="validateField('phone')"
            />
            <MInput
              v-model="formData.email"
              label="Email"
              required
              :error="!!errors.email"
              :errorMessage="errors.email"
              placeholder="Nhập Email"
              style="flex: 1;"
              @blur="validateField('email')"
            />
          </div>

          <div class="form-row">
            <MSelect v-model="formData.country" label="Quốc gia" :options="['Việt Nam', 'Khác']" placeholder="Nhập Quốc gia" style="flex: 1;" />
          </div>
          <div class="form-row">
            <MSelect v-model="formData.city" label="Tỉnh/Thành phố" :options="['Hà Nội', 'Hồ Chí Minh', 'Đà Nẵng']" placeholder="Chọn Tỉnh/Thành phố" style="flex: 1;" />
          </div>
          <div class="form-row">
            <MSelect v-model="formData.ward" label="Phường/Xã" :options="['Phường Cầu Giấy ', 'Phường Đống Đa', 'Phường Ba Đình']" placeholder="Chọn Phường/Xã" style="flex: 1;" />
          </div>
          <div class="form-row">
            <MInput v-model="formData.address" label="Địa chỉ" placeholder="Nhập địa chỉ" style="flex: 1;" />
          </div>
        </div>
      </div>

      <div class="form-section-header">HỌC VẤN</div>
      <div v-for="(edu, index) in formData.educations" :key="index" class="education-group" style="padding: 16px; border: 1px solid #E5E7EB; border-radius: 4px; margin-bottom: 16px; margin-top: 16px;">
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
          <strong style="font-size: 13px; color: #4B5563;">Học vấn {{ index + 1 }}</strong>
          <BaseTooltip content="Xóa học vấn này">
            <button v-if="formData.educations.length > 1" class="btn-link-action" style="color: #EF4444;" @click="removeEducation(index)">
              <i class="fas fa-trash"></i> Xóa
            </button>
          </BaseTooltip>
        </div>
        <MSelect v-model="edu.level" label="Trình độ đào tạo" hasAction actionIcon="plus" :options="['Đại học', 'Cao đẳng', 'Trung cấp']" placeholder="Nhập trình độ đào tạo" />
        <MSelect v-model="edu.place" label="Nơi đào tạo" hasAction actionIcon="plus" :options="['Đại học Hà Nội', 'Đại học Hồ Chí Minh', 'Đại học Đà Nẵng']" placeholder="Nhập nơi đào tạo" />
        <MSelect v-model="edu.major" label="Chuyên ngành" hasAction actionIcon="plus" :options="['Công nghệ thông tin', 'Kế toán', 'Marketing']" placeholder="Nhập chuyên ngành" />
      </div>
      <button class="btn-link-action" @click="addEducation"><i class="fas fa-plus"></i> Thêm học vấn</button>

      <div class="form-row" style="margin-top: 20px;">
        <MInput 
          v-model="formData.applyDate" 
          label="Ngày ứng tuyển" 
          required 
          type="date" 
          style="flex: 1;" 
          :error="!!errors.applyDate"
          :errorMessage="errors.applyDate"
          @blur="validateField('applyDate')"
        />
        <MSelect v-model="formData.source" label="Nguồn ứng viên" :options="['Facebook', 'LinkedIn', 'VietnamWorks', 'TopCV', 'Giới thiệu nội bộ']" placeholder="Chọn nguồn ứng viên" style="flex: 1;" />
      </div>

      <div class="form-row">
        <MSelect v-model="formData.hrInCharge" label="Nhân sự khai thác" :options="['Đinh Nga QTHT']" style="flex: 1;" />
        <MSelect v-model="formData.collaborator" label="Cộng tác viên" placeholder="Chọn cộng tác viên" style="flex: 1;" />
      </div>

      <div class="checkbox-group" style="margin: 12px 0;">
        <input type="checkbox" id="add-ref-to-pool">
        <label for="add-ref-to-pool">Thêm nhanh người tham chiếu vào kho ứng viên</label>
      </div>

      <button class="btn-link-action" @click="toggleReferrer"><i class="fas fa-plus"></i> Thêm người giới thiệu</button>

      <div class="form-section-title" style="margin-top: 20px; font-weight: normal; text-transform: none; border: none; padding: 0;">Nơi làm việc gần đây</div>
      <MInput v-model="formData.latestWorkplace" placeholder="Nhập nơi làm việc gần đây" />

      <button class="btn-link-action" @click="addExperience" style="margin-top: 16px;"><i class="fas fa-plus"></i> Thêm kinh nghiệm làm việc</button>
      
      <div v-for="(exp, index) in formData.experiences" :key="index" class="experience-group" style="padding: 16px; border: 1px solid #E5E7EB; border-radius: 4px; margin-bottom: 16px;">
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
          <strong style="font-size: 13px; color: #4B5563;">Kinh nghiệm {{ index + 1 }}</strong>
          <BaseTooltip content="Xóa kinh nghiệm này">
            <button class="btn-link-action" style="color: #EF4444;" @click="removeExperience(index)">
              <i class="fas fa-trash"></i> Xóa
            </button>
          </BaseTooltip>
        </div>
        <MInput v-model="exp.workplace" label="Nơi làm việc" placeholder="Nhập nơi làm việc" />
        <div class="form-group" style="margin-bottom: 12px;">
          <label style="display: block; font-size: 13px; font-weight: 500; color: #374151; margin-bottom: 4px;">Thời gian</label>
          <div style="display: flex; gap: 8px; align-items: center;">
            <MInput v-model="exp.startTime" type="month" placeholder="MM/yyyy" style="flex: 1; margin: 0;" />
            <span>-</span>
            <MInput v-model="exp.endTime" type="month" placeholder="MM/yyyy" style="flex: 1; margin: 0;" />
          </div>
        </div>
        <MInput v-model="exp.position" label="Vị trí công việc" placeholder="Nhập vị trí công việc" />
        <MInput v-model="exp.description" label="Mô tả công việc" type="textarea" placeholder="Nhập mô tả công việc" />
      </div>
    </div>
    
    <template #footer>
      <div class="modal-footer-custom">
        <button class="btn-cancel-link" @click="handleClose">Hủy</button>
        <button class="btn-save-misa" @click="handleSave">Lưu</button>
      </div>
    </template>
  </MModal>

  <MDialog
    v-model="showConfirmClose"
    title="Xác nhận đóng"
    message="Dữ liệu đã bị thay đổi, bạn có chắc chắn muốn đóng form không?"
    type="warning"
    confirmText="Đóng"
    cancelText="Không"
    @confirm="confirmClose"
  />
</template>

<script setup>
import { ref, watch } from 'vue'
import MModal from '@/components/base/MModal.vue'
import MInput from '@/components/base/MInput.vue'
import MSelect from '@/components/base/MSelect.vue'
import MDialog from '@/components/base/MDialog.vue'
import BaseTooltip from '@/components/base/BaseTooltip.vue'

const props = defineProps({
  modelValue: Boolean,
  candidateData: Object
})

const emit = defineEmits(['update:modelValue', 'save'])

const fileInputRef = ref(null)
const isDragOver = ref(false)
const uploadedFileName = ref('')
const uploadedFile = ref(null)

const isEdit = ref(false)
const formData = ref({
  fullName: '',
  birthday: '',
  gender: '',
  region: '',
  phone: '',
  email: '',
  country: 'Việt Nam',
  city: '',
  ward: '',
  address: '',
  educations: [{ level: '', place: '', major: '' }],
  applyDate: new Date().toISOString().split('T')[0],
  source: '',
  hrInCharge: 'Đinh Nga QTHT',
  collaborator: '',
  latestWorkplace: '',
  experiences: [],
  status: 'Ứng tuyển'
})

const errors = ref({
  fullName: '',
  phone: '',
  email: '',
  applyDate: ''
})

const initialData = ref(null)
const showConfirmClose = ref(false)

/**
 * Theo dõi trạng thái đóng/mở form
 * Nếu mở form: thiết lập dữ liệu là thêm mới hoặc cập nhật tùy vào `candidateData`
 * Nếu đóng form: reset trạng thái cảnh báo đóng và xóa hết lỗi
 */
watch(() => props.modelValue, (isOpen) => {
  if (isOpen) {
    if (props.candidateData) {
      isEdit.value = true
      formData.value = JSON.parse(JSON.stringify(props.candidateData))
    } else {
      isEdit.value = false
      resetForm()
    }
    initialData.value = JSON.parse(JSON.stringify(formData.value))
  } else {
    showConfirmClose.value = false
    resetErrors()
  }
})

/**
 * Xử lý sự kiện cập nhật trạng thái chung của modal
 * @param {boolean} val - Trạng thái mong muốn (true: đóng, false: mở)
 */
const handleModalUpdate = (val) => {
  if (!val) {
    handleClose()
  } else {
    emit('update:modelValue', val)
  }
}

/**
 * Xử lý sự kiện khi ấn nút "Hủy" hoặc "X" để đóng form
 * So sánh trạng thái dữ liệu hiện tại với ban đầu, nếu có sửa đổi -> hiện cảnh báo
 */
const handleClose = () => {
  if (JSON.stringify(formData.value) !== JSON.stringify(initialData.value)) {
    showConfirmClose.value = true
  } else {
    emit('update:modelValue', false)
  }
}

/**
 * Chấp nhận đóng form (Bỏ qua những dữ liệu đã chỉnh sửa)
 */
const confirmClose = () => {
  showConfirmClose.value = false
  emit('update:modelValue', false)
}

/**
 * Xóa toàn bộ lỗi hiển thị trên form
 */
const resetErrors = () => {
  errors.value = { fullName: '', phone: '', email: '', applyDate: '' }
}

/**
 * Trả dữ liệu khởi tạo của Form về trạng thái trống (mặc định)
 */
const resetForm = () => {
  formData.value = {
    fullName: '',
    birthday: '',
    gender: '',
    region: '',
    phone: '',
    email: '',
    country: 'Việt Nam',
    city: '',
    ward: '',
    address: '',
    educations: [{ level: '', place: '', major: '' }],
    applyDate: new Date().toISOString().split('T')[0],
    source: '',
    hrInCharge: 'Đinh Nga QTHT',
    collaborator: '',
    latestWorkplace: '',
    experiences: [],
    status: 'Ứng tuyển'
  }
  uploadedFileName.value = ''
  uploadedFile.value = null
  if (fileInputRef.value) fileInputRef.value.value = ''
  resetErrors()
}

/**
 * Xử lý sự kiện kéo thả file
 */
const onDragOver = () => {
  isDragOver.value = true
}

const onDragLeave = () => {
  isDragOver.value = false
}

const onDrop = (e) => {
  isDragOver.value = false
  const files = e.dataTransfer.files
  if (files && files.length > 0) {
    handleFile(files[0])
  }
}

/**
 * Xử lý sự kiện bấm chọn file
 */
const triggerFileInput = () => {
  fileInputRef.value?.click()
}

const onFileSelected = (e) => {
  const files = e.target.files
  if (files && files.length > 0) {
    handleFile(files[0])
  }
}

const handleFile = (file) => {
  // Validate dung lượng (15MB)
  if (file.size > 15 * 1024 * 1024) {
    alert('Dung lượng file vượt quá 15MB.')
    return
  }
  
  uploadedFile.value = file
  uploadedFileName.value = file.name
}

const removeFile = () => {
  uploadedFile.value = null
  uploadedFileName.value = ''
  if (fileInputRef.value) fileInputRef.value.value = ''
}

/**
 * Bổ sung thêm một bản ghi "Học vấn" mới vào mảng
 */
const addEducation = () => {
  formData.value.educations.push({ level: '', place: '', major: '' })
}

/**
 * Gỡ bỏ một phần tử khỏi danh sách "Học vấn" dựa theo chỉ mục (index)
 * @param {number} index - Vị trí của bản ghi trong mảng
 */
const removeEducation = (index) => {
  formData.value.educations.splice(index, 1)
}

/**
 * Bổ sung thêm một bản ghi "Kinh nghiệm làm việc" mới vào mảng
 */
const addExperience = () => {
  formData.value.experiences.push({ workplace: '', startTime: '', endTime: '', position: '', description: '' })
}

/**
 * Gỡ bỏ một phần tử khỏi danh sách "Kinh nghiệm làm việc" dựa theo chỉ mục
 * @param {number} index - Vị trí của bản ghi trong mảng
 */
const removeExperience = (index) => {
  formData.value.experiences.splice(index, 1)
}

/**
 * Kiểm tra tính hợp lệ của địa chỉ email (VD: abc@domain.com) bằng Regex
 * @param {string} email - Địa chỉ email truyền vào
 * @returns {boolean} Đúng/Sai
 */
const isValidEmail = (email) => {
  const value = String(email || '').trim()
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)
}

/**
 * Kiểm tra tính thống nhất của định dạng chữ số điện thoại
 * Cho phép loại bỏ khoảng trắng, dấu cộng, dấu nối để check logic gốc
 * @param {string} phone - Số điện thoại truyền vào
 * @returns {boolean} Đúng/Sai
 */
const isValidPhone = (phone) => {
  const value = String(phone || '').trim()
  if (!value) return false
  const normalized = value.replace(/[\s.-]/g, '')
  return /^(\+?\d{9,11})$/.test(normalized)
}

/**
 * Theo dõi & Validate realtime trường Họ tên
 */
watch(() => formData.value.fullName, (value) => {
  if (errors.value.fullName) validateField('fullName')
})

/**
 * Theo dõi & Validate realtime trường độ dài Số điện thoại trên UI
 */
watch(() => formData.value.phone, (value) => {
  if (errors.value.phone) validateField('phone')
})

/**
 * Theo dõi & Validate realtime cấu trúc Email trên UI
 */
watch(() => formData.value.email, (value) => {
  if (errors.value.email) validateField('email')
})

/**
 * Theo dõi trường Ngày ứng tuyển
 */
watch(() => formData.value.applyDate, (value) => {
  if (errors.value.applyDate) validateField('applyDate')
})

/**
 * Xử lý hàm kiểm tra rời rạc từng ô (khi blur hoặc watch gọi)
 */
const validateField = (field) => {
  if (field === 'fullName') {
    errors.value.fullName = !formData.value.fullName?.trim() ? 'Họ và tên không được để trống.' : ''
  }
  if (field === 'phone') {
    if (!formData.value.phone?.trim()) {
      errors.value.phone = 'Số điện thoại không được để trống.'
    } else if (!isValidPhone(formData.value.phone)) {
      errors.value.phone = 'Số điện thoại không hợp lệ (cần 9-11 số).'
    } else {
      errors.value.phone = ''
    }
  }
  if (field === 'email') {
    if (!formData.value.email?.trim()) {
      errors.value.email = 'Email không được để trống.'
    } else if (!isValidEmail(formData.value.email)) {
      errors.value.email = 'Email không đúng định dạng.'
    } else {
      errors.value.email = ''
    }
  }
  if (field === 'applyDate') {
    errors.value.applyDate = !formData.value.applyDate ? 'Ngày ứng tuyển không được để trống.' : ''
  }
}

/**
 * Kích hoạt xử lý lưu thông tin ứng viên
 * Kiểm tra tuần tự từng trường - chỉ hiện lỗi đầu tiên gặp phải.
 * Sau khi người dùng sửa đúng ô đó, lần ấn Lưu tiếp theo mới báo lỗi ô kế.
 */
const handleSave = () => {
  // Reset tất cả lỗi trước khi validate lại
  resetErrors()

  // Kiểm tra tuần tự - dừng ngay khi gặp lỗi đầu tiên
  const sequence = ['fullName', 'phone', 'email', 'applyDate']
  for (const field of sequence) {
    validateField(field)
    if (errors.value[field]) return
  }

  emit('save', { ...formData.value })
}
</script>

<style scoped>
@import '@/assets/css/CandidateForm.css';
</style>
