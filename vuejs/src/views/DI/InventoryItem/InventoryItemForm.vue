<template>
  <div v-if="modelValue" class="modal-overlay" @click.self="handleClose">
    <div class="modal-dialog">
      <!-- Header -->
      <div class="modal-header">
        <h3>{{ isEdit ? 'Sửa phiếu' : 'Thêm phiếu xuất nhập kho' }}</h3>
        <button class="btn-close-modal" @click="handleClose"><i class="fas fa-times"></i></button>
      </div>

      <!-- Body -->
      <div class="modal-body">
        <div class="form-row">
          <div class="form-group">
            <label>Mã phiếu <span class="required">*</span></label>
            <input v-model="form.code" placeholder="VD: NK-0001" />
          </div>
          <div class="form-group">
            <label>Loại <span class="required">*</span></label>
            <select v-model="form.type">
              <option value="Nhập">Nhập kho</option>
              <option value="Xuất">Xuất kho</option>
            </select>
          </div>
        </div>
        <div class="form-row">
          <div class="form-group">
            <label>Ngày lập <span class="required">*</span></label>
            <input type="date" v-model="form.date" />
          </div>
          <div class="form-group">
            <label>Kho <span class="required">*</span></label>
            <select v-model="form.warehouse">
              <option>Kho A</option>
              <option>Kho B</option>
              <option>Kho C</option>
            </select>
          </div>
        </div>
        <div class="form-row">
          <div class="form-group">
            <label>Mã hàng <span class="required">*</span></label>
            <input v-model="form.itemCode" placeholder="VD: SP001" />
          </div>
          <div class="form-group">
            <label>Tên hàng <span class="required">*</span></label>
            <input v-model="form.itemName" placeholder="Tên sản phẩm / vật tư" />
          </div>
        </div>
        <div class="form-row">
          <div class="form-group">
            <label>Số lượng <span class="required">*</span></label>
            <input type="number" v-model.number="form.qty" min="1" />
          </div>
          <div class="form-group">
            <label>Đơn giá</label>
            <input type="number" v-model.number="form.price" min="0" />
          </div>
        </div>
        <div class="form-group" style="margin-top:4px;">
          <label>Ghi chú</label>
          <textarea v-model="form.note" rows="2" placeholder="Ghi chú thêm (nếu có)"></textarea>
        </div>

        <!-- Tự tính thành tiền -->
        <div class="summary-row" v-if="form.qty && form.price">
          <span>Thành tiền:</span>
          <strong>{{ (form.qty * form.price).toLocaleString('vi-VN') }} ₫</strong>
        </div>
      </div>

      <!-- Footer -->
      <div class="modal-footer">
        <button class="btn-cancel" @click="handleClose">Hủy</button>
        <button class="btn-save" @click="handleSave">
          <i class="fas fa-save"></i> {{ isEdit ? 'Cập nhật' : 'Lưu' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, computed } from 'vue'

const props = defineProps({
  modelValue: Boolean,
  data:       { type: Object, default: null }
})

const emit = defineEmits(['update:modelValue', 'save'])

const isEdit = computed(() => !!props.data?.id)

const defaultForm = () => ({
  id: null, code: '', type: 'Nhập', date: new Date().toISOString().slice(0, 10),
  warehouse: 'Kho A', itemCode: '', itemName: '', qty: 1, price: 0, note: ''
})

const form = ref(defaultForm())

watch(() => props.modelValue, (val) => {
  if (val) form.value = props.data ? { ...props.data } : defaultForm()
})

const handleSave = () => {
  if (!form.value.code || !form.value.itemCode || !form.value.itemName) {
    alert('Vui lòng điền đầy đủ thông tin bắt buộc.')
    return
  }
  emit('save', { ...form.value })
  emit('update:modelValue', false)
}

const handleClose = () => emit('update:modelValue', false)
</script>

<style scoped>
.modal-overlay {
  position: fixed; inset: 0;
  background: rgba(0,0,0,0.4);
  z-index: 2000;
  display: flex; align-items: center; justify-content: center;
}

.modal-dialog {
  background: #fff;
  border-radius: 12px;
  width: 560px;
  max-width: 96vw;
  box-shadow: 0 20px 60px rgba(0,0,0,0.2);
  display: flex; flex-direction: column;
  max-height: 92vh;
}

.modal-header {
  display: flex; align-items: center; justify-content: space-between;
  padding: 18px 24px 14px;
  border-bottom: 1px solid #f1f5f9;
}

.modal-header h3 { font-size: 16px; font-weight: 700; color: #1f2937; }

.btn-close-modal {
  width: 32px; height: 32px; border: none; border-radius: 8px;
  background: transparent; color: #9ca3af; cursor: pointer; font-size: 16px;
  display: flex; align-items: center; justify-content: center;
  transition: background 0.15s;
}
.btn-close-modal:hover { background: #f3f4f6; color: #374151; }

.modal-body { padding: 20px 24px; overflow-y: auto; flex: 1; }

.form-row { display: grid; grid-template-columns: 1fr 1fr; gap: 16px; margin-bottom: 14px; }
.form-group { display: flex; flex-direction: column; gap: 6px; }
.form-group label { font-size: 13px; font-weight: 500; color: #374151; }
.form-group input, .form-group select, .form-group textarea {
  border: 1px solid #d1d5db; border-radius: 8px; padding: 8px 12px;
  font-size: 13px; color: #1f2937; outline: none; transition: border 0.15s;
  font-family: inherit;
}
.form-group input:focus, .form-group select:focus, .form-group textarea:focus {
  border-color: #00b594; box-shadow: 0 0 0 3px rgba(0,181,148,0.1);
}
.form-group textarea { resize: vertical; }
.required { color: #ef4444; margin-left: 2px; }

.summary-row {
  display: flex; align-items: center; justify-content: flex-end;
  gap: 12px; margin-top: 12px; padding: 10px 14px;
  background: #f0fdf4; border-radius: 8px;
  font-size: 14px; color: #374151;
}
.summary-row strong { color: #00b594; font-size: 16px; }

.modal-footer {
  display: flex; justify-content: flex-end; gap: 10px;
  padding: 14px 24px;
  border-top: 1px solid #f1f5f9;
}

.btn-cancel {
  padding: 8px 20px; border: 1px solid #e5e7eb; border-radius: 8px;
  background: #fff; color: #6b7280; font-size: 13px; cursor: pointer;
  transition: all 0.15s; font-weight: 500;
}
.btn-cancel:hover { background: #f9fafb; border-color: #d1d5db; }

.btn-save {
  padding: 8px 20px; border: none; border-radius: 8px;
  background: #00b594; color: #fff; font-size: 13px; cursor: pointer;
  display: flex; align-items: center; gap: 8px;
  font-weight: 600; transition: all 0.15s;
}
.btn-save:hover { background: #009d80; }
</style>
