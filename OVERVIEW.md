# MISA QTSX — Tổng quan dự án

## Giới thiệu

Ứng dụng quản lý sản xuất (QTSX) của MISA, bao gồm frontend Vue 3 và backend .NET 8 Web API. Hiện đang trong giai đoạn phát triển với hai module chính được triển khai đầy đủ: **Ứng viên (tuyển dụng)** và **Ca làm việc**.

---

## Công nghệ sử dụng

### Frontend (`vuejs/`)
| Công nghệ | Phiên bản | Vai trò |
|-----------|-----------|---------|
| Vue 3 | ^3.3.4 | Framework UI |
| Pinia | ^2.1.3 | State management |
| Vue Router | ^4.2.2 | Điều hướng SPA |
| Vite | ^4.3.9 | Build tool / dev server |
| Sass | ^1.63.3 | CSS preprocessor |
| Font Awesome | — | Icon set |

### Backend (`Misa.Web.API/`)
| Công nghệ | Vai trò |
|-----------|---------|
| ASP.NET Core 8 | REST API |
| Dapper | ORM / query |
| Npgsql | PostgreSQL connector |
| EPPlus | Xuất Excel |
| Swagger (Swashbuckle) | API docs |

---

## Cấu trúc thư mục

```
Projectmisa/
├── vuejs/                          # Frontend Vue 3
│   ├── src/
│   │   ├── assets/                 # CSS, ảnh, icons
│   │   │   ├── css/                # main.css, common.css, layout.css, per-page CSS
│   │   │   └── images/
│   │   ├── components/
│   │   │   ├── base/               # Component tái dùng
│   │   │   │   ├── BaseGrid.vue    # Bảng dữ liệu đa năng
│   │   │   │   ├── BaseColumnMenu.vue  # Menu lọc/sắp xếp cột
│   │   │   │   ├── BaseDatePicker.vue
│   │   │   │   ├── MButton.vue
│   │   │   │   ├── MInput.vue
│   │   │   │   ├── MSelect.vue
│   │   │   │   ├── MModal.vue
│   │   │   │   └── MDialog.vue
│   │   │   └── common/
│   │   │       └── ToastContainer.vue
│   │   ├── composables/            # Composable hooks
│   │   │   ├── useSort.js          # Multi-column sort
│   │   │   ├── useColumnFilter.js
│   │   │   ├── useContextMenu.js
│   │   │   ├── useTimePicker.js
│   │   │   └── useDirtyForm.js     # Theo dõi thay đổi form
│   │   ├── layouts/
│   │   │   ├── DefaultLayout.vue
│   │   │   ├── TheHeader.vue
│   │   │   └── TheSidebar.vue
│   │   ├── locales/
│   │   │   ├── index.js            # useI18n() composable
│   │   │   └── vi.js               # Toàn bộ string tiếng Việt
│   │   ├── router/
│   │   │   └── index.js
│   │   ├── services/
│   │   │   ├── http.js             # Fetch wrapper dùng chung
│   │   │   ├── employees.js        # API calls cho Employee/Candidate
│   │   │   └── workShifts.js       # API calls cho WorkShift
│   │   ├── stores/
│   │   │   ├── candidate.js        # Pinia store Ứng viên
│   │   │   ├── workShift.js        # Pinia store Ca làm việc
│   │   │   └── toast.js            # Global toast notification
│   │   ├── utils/
│   │   │   └── validators.js
│   │   └── views/
│   │       ├── base/
│   │       │   └── BasePage.vue    # Placeholder cho route chưa triển khai
│   │       ├── candidate/
│   │       │   ├── CandidateList.vue
│   │       │   ├── CandidateForm.vue
│   │       │   └── base/BaseList.js
│   │       ├── workshift/
│   │       │   ├── WorkShiftList.vue
│   │       │   └── WorkShiftForm.vue
│   │       └── DI/InventoryItem/   # Kho vật tư (tạm thời comment trong router)
│   ├── index.html
│   └── package.json
│
└── Misa.Web.API/
    └── Misa.Web.API/
        ├── Controllers/
        │   ├── BaseController.cs       # Generic CRUD + GetPaged
        │   ├── WorkShiftsController.cs # Ca làm việc + Export Excel
        │   ├── Employeescontroller.cs
        │   └── CustomersController.cs
        ├── Middlewares/
        │   └── GlobalExceptionMiddleware.cs
        └── Program.cs                  # DI setup, CORS, Swagger
```

---

## Kiến trúc Frontend

### BaseGrid — Component bảng trung tâm
File: `vuejs/src/components/base/BaseGrid.vue`

Hỗ trợ đầy đủ:
- **Sắp xếp đa cột** (click header) — dùng `useSort` composable
- **Lọc theo cột** với nhiều toán tử (contains, equals, between, greaterThan, …)
- **Filter chips bar** hiển thị bộ lọc đang active, xóa từng cột hoặc xóa tất cả
- **Phân trang** client-side và server-side (`serverSide` prop)
- **Chọn hàng** (checkbox, select-all, indeterminate state)
- **Ghim cột** trái/phải (sticky CSS)
- **Ẩn cột** động
- **Slot** `cell-{field}`, `row-actions`, `empty` để tùy biến
- `defineExpose`: `selectedKeys`, `clearSelection`, `clearAllFilters`, `filterStates`, `sorts`, `goToPage`

### Luồng dữ liệu
```
View (List/Form)
  ↕ dispatch/state
Pinia Store
  ↕ async calls
Service (http.js wrapper)
  ↕ fetch
.NET API (localhost:5016)
  ↕ Dapper
PostgreSQL
```

### i18n
Custom composable tại `src/locales/index.js` — gọi `useI18n()` lấy hàm `t('key')`. Toàn bộ string tiếng Việt trong `vi.js`.

### Filter persistence
`CandidateList` lưu bộ lọc vào `localStorage` và URL query params (`?gender=Nam&status=Ứng+tuyển`). Khi reload trang, URL được ưu tiên, fallback về localStorage.

---

## Kiến trúc Backend

### Layered architecture
```
Controllers → BL (Business Logic) → DL (Data Layer/Dapper) → PostgreSQL
```

### DI registration (Program.cs)
- Generic: `IBaseBL<T>` → `BaseBL<T>`, `IBaseDL<T>` → `BaseDL<T>`
- Override cụ thể: `IBaseBL<Customer>` → `BLCustomer`, `IWorkShiftBL` → `WorkShiftBL`

### API Endpoints đã triển khai

**WorkShifts** (`/api/WorkShifts`)
| Method | Path | Mô tả |
|--------|------|-------|
| GET | `/` | Lấy danh sách phân trang |
| GET | `/{id}` | Lấy theo ID |
| POST | `/` | Tạo mới |
| PUT | `/{id}` | Cập nhật |
| DELETE | `/{id}` | Xóa |
| POST | `/bulk-delete` | Xóa nhiều |
| POST | `/bulk-status` | Cập nhật trạng thái hàng loạt |
| GET | `/export` | Xuất Excel (EPPlus, tối đa 100k dòng) |

---

## Module đã triển khai

### 1. Ứng viên (Candidate/Employee)
- Danh sách với bảng custom (không dùng BaseGrid)
- Lọc nâng cao: giới tính, nguồn, thành phố, trạng thái, đánh giá sao, vị trí, CTV, nhân sự khai thác
- Tìm kiếm debounce 350ms
- Avatar màu ngẫu nhiên + initials
- CRUD đầy đủ qua `useCandidateStore`
- Backend tái dùng bảng Employee (mapping hai chiều Employee ↔ Candidate trong store)

### 2. Ca làm việc (WorkShift)
- Danh sách dùng `BaseGrid`
- Quản lý ca: mã ca, tên, giờ vào/ra, nghỉ giữa ca, trạng thái
- Xuất Excel qua API endpoint
- Bulk delete, bulk status update
- Validate thời gian nghỉ phải nằm trong khoảng ca

---

## Các route trong sidebar (placeholder)

| Path | Tên |
|------|-----|
| `/tong-quan` | Tổng quan |
| `/don-dat-hang` | Đơn đặt hàng |
| `/ke-hoach/lenh-san-xuat` | Lệnh sản xuất |
| `/ke-hoach/ke-hoach-nvl` | Kế hoạch NVL |
| `/dieu-phoi/phan-cong` | Phân công công việc |
| `/kiem-tra/phieu-kiem-tra` | Phiếu kiểm tra |
| `/kho/xuat-nhap` | Xuất nhập kho |
| `/kho/ton-kho` | Tồn kho |
| `/giao-viec` | Giao việc |
| `/gia-thanh` | Giá thành kế hoạch |
| `/thue-gia-cong` | Thuê gia công |
| `/truy-xuat` | Truy xuất nguồn gốc |
| `/bao-cao` | Báo cáo |
| `/san-pham` | Sản phẩm, NVL |
| `/quy-trinh` | Quy trình sản xuất |
| `/nang-luc` | Năng lực sản xuất |
| `/thiet-lap` | Thiết lập |

---

## Chạy dự án

```bash
# Frontend
cd vuejs
npm install
npm run dev          # http://localhost:5173

# Backend
# Mở Misa.Web.API.sln trong Visual Studio
# Chạy với profile IIS Express hoặc Kestrel → http://localhost:5016
# Swagger UI: http://localhost:5016/swagger
```

### Biến môi trường
- `VITE_API_BASE_URL` — URL backend (mặc định `''`, proxy qua Vite hoặc CORS dev)

---

## Ghi chú kỹ thuật

- Dapper dùng `DefaultTypeMap.MatchNamesWithUnderscores = true` để map `snake_case` DB ↔ `PascalCase` C#
- `TimeOnly` cần custom `TypeHandler` để Npgsql/Dapper xử lý đúng
- CORS chỉ mở cho `localhost:5173` (môi trường dev)
- `MemoryStream` trong `ExportExcel` không được đặt trong `using` block vì ASP.NET Core đọc stream bất đồng bộ sau khi action trả về
