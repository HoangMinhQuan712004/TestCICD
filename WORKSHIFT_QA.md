# WorkShift — Tài liệu Q&A cho Mentor Review

---

## I. KIẾN TRÚC TỔNG QUAN

### Kiến trúc backend là gì?

4 tầng phân tách rõ ràng:

```
Misa.Web.API          → Tầng API: nhận request, trả response HTTP
MISA.Web06.BL         → Tầng nghiệp vụ: validate, xử lý rule
MISA.Web06.DL         → Tầng dữ liệu: query/write DB
MISA.Web06.Common     → Dùng chung: Model, BaseEntity, Attribute, Enum
```

Dependency: `API → BL → DL → Common`

### Luồng dữ liệu từ FE đến DB:

```
Browser (Vue 3)
  ↕ fetch (http.js wrapper)
Service (workShifts.js)
  ↕ HTTP request
ASP.NET Core Controller
  ↕ gọi interface
BL (WorkShiftBL / BaseBL)
  ↕ gọi interface
DL (BaseDL)
  ↕ Dapper + Npgsql
PostgreSQL Database
```

### Kiến trúc frontend là gì?

```
WorkShiftList.vue    → Trang danh sách: hiển thị bảng, search, filter, bulk action
WorkShiftForm.vue    → Form tạo/sửa: validate, submit
workShift.columns.js → Định nghĩa cột tách riêng
workShift.js (store) → Pinia store: state + async actions
workShifts.js (svc)  → Gọi API: fetch/post/put/delete
```

---

## II. LUỒNG CÁC CHỨC NĂNG CHÍNH (BE)

### 1. Lấy danh sách phân trang — GET /api/WorkShifts/paged

```
FE gửi: GET /api/WorkShifts/paged?searchText=ca&page=1&pageSize=20
  → BaseController.GetPaged()
  → BaseBL.GetPaged(searchText, columnFilters, page, pageSize)
  → BaseDL.GetPaged()
    → SearchColumnCache.Get<WorkShift>()  // đọc [Searchable] properties: ShiftCode, ShiftName
    → Build SQL:
        SELECT * FROM "WorkShifts"
        WHERE shift_code ILIKE '%ca%' OR shift_name ILIKE '%ca%'
        LIMIT @pageSize OFFSET @offset
    → Trả PagedResult { Data, TotalCount, Page, PageSize }
  → Controller trả 200 OK + JSON
```

### 2. Tạo mới — POST /api/WorkShifts

```
FE gửi: POST /api/WorkShifts + body WorkShift JSON
  → WorkShiftsController.Create()
  → WorkShiftBL.Create(entity)
    → PrepareData(entity, isUpdate: false)
      → CalculateHours()    // tính WorkingHours, BreakHours
      → SetAuditFields()    // gán CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    → base.Create(entity)   // BaseBL
      → BaseDL.HasDuplicate(entity)
        → SELECT COUNT(1) FROM "WorkShifts" WHERE shift_code = @ShiftCode
        → count > 0 → throw InvalidOperationException("Dữ liệu bị trùng")
                    → GlobalExceptionMiddleware bắt → trả 409 Conflict
        → count = 0 → tiếp tục
      → BaseDL.Create(entity)
        → Tự gán WorkShiftId = Guid.NewGuid() nếu là Guid.Empty
        → Build INSERT: lấy tất cả property kể cả khóa chính
        → INSERT INTO "WorkShifts" (work_shift_id, shift_code, ...) VALUES (@WorkShiftId, @ShiftCode, ...)
  → Controller trả 201 Created + { workShiftId: "..." }
```

### 3. Cập nhật — PUT /api/WorkShifts/{id}

```
FE gửi: PUT /api/WorkShifts/aaa-111 + body WorkShift JSON
  → WorkShiftsController.Update(id, workShift)
    → Validate: workShift.WorkShiftId != Guid.Empty && workShift.WorkShiftId != id → 400
  → WorkShiftBL.Update(id, entity)
    → PrepareData(entity, isUpdate: true)
      → CalculateHours()
      → SetAuditFields()    // chỉ gán ModifiedDate, ModifiedBy
    → base.Update(id, entity)   // BaseBL
      → BaseDL.HasDuplicate(entity, excludeId: id)
        → SELECT COUNT(1) FROM "WorkShifts"
          WHERE shift_code = @ShiftCode AND work_shift_id <> @ExcludeId
        → count > 0 → throw → 409
        → count = 0 → tiếp tục
      → BaseDL.Update(id, entity)
        → Gán id vào entity.WorkShiftId
        → Build SET: lấy tất cả property TRỪ khóa chính
        → UPDATE "WorkShifts" SET shift_code=@ShiftCode, ... WHERE work_shift_id=@id
        → affected = 0 → trả false → Controller trả 404
        → affected > 0 → trả true  → Controller trả 200 OK
```

### 4. Xóa — DELETE /api/WorkShifts/{id}

```
FE gửi: DELETE /api/WorkShifts/aaa-111
  → WorkShiftsController.Delete(id)
  → BaseBL.Delete(id) → BaseDL.Delete(id)
    → DELETE FROM "WorkShifts" WHERE work_shift_id = @id
    → affected = 0 → false → 404
    → affected > 0 → true  → 204 No Content
```

### 5. Xóa hàng loạt — POST /api/WorkShifts/bulk-delete

```
FE gửi: POST /api/WorkShifts/bulk-delete + body [id1, id2, id3]
  → WorkShiftsController.BulkDelete(ids)
    → ids null/empty → 400
  → BaseBL.BulkDelete(ids) → BaseDL.BulkDelete(ids)
    → DELETE FROM "WorkShifts" WHERE work_shift_id = ANY(@ids)
    → Trả số dòng bị xóa
  → Controller trả 200 OK + { deleted: 3 }
```

### 6. Cập nhật trạng thái hàng loạt — POST /api/WorkShifts/bulk-status

```
FE gửi: POST /api/WorkShifts/bulk-status + body { ids: [...], status: true/false }
  → WorkShiftsController.BulkStatus(request)
  → WorkShiftBL.BulkUpdateStatus(ids, status)
  → BaseDL.BulkUpdateStatus(ids, status)
    → UPDATE "WorkShifts" SET status = @status WHERE work_shift_id = ANY(@ids)
  → Controller trả 200 OK + { updated: 2 }
```

### 7. Xuất Excel — GET /api/WorkShifts/export

```
FE gọi: GET /api/WorkShifts/export
  → WorkShiftsController.ExportExcel()
  → BaseBL.GetPaged(searchText, columnFilters, 1, 100000)  // tối đa 100k dòng
  → EPPlus tạo file:
      Row 1: header in đậm, nền xám, viền
      Row 2+: dữ liệu từng ca, Status bool → "Đang sử dụng"/"Ngừng sử dụng"
      AutoFitColumns()
  → MemoryStream (KHÔNG dùng using) → File(stream, contentType, filename)
  → Browser tự download file .xlsx
```

> **Tại sao MemoryStream không dùng `using`?**
> ASP.NET Core đọc stream bất đồng bộ **sau khi** action method trả về. Nếu `using` dispose stream sớm thì framework sẽ đọc stream đã bị đóng → lỗi.

---

## III. CÁC THÀNH PHẦN BACKEND — Q&A

### `[Configtable]` dùng để làm gì?

Gắn vào class Model để khai báo tên bảng DB tương ứng.

```csharp
[Configtable("WorkShifts")]
public class WorkShift : BaseEntity { ... }
```

`BaseDL.GetTableName()` đọc attribute này trước, nếu không có thì fallback về convention `{TypeName}s`:

```csharp
private static string GetTableName()
{
    var attr = typeof(T).GetCustomAttribute<ConfigtableAttribute>();
    var name = attr?.TableName ?? $"{typeof(T).Name}s";
    return $"\"{name}\"";
}
```

### `[Searchable]` dùng để làm gì?

Đánh dấu property nào sẽ được tìm kiếm LIKE khi gọi `GetPaged`. Với `WorkShift`:

```csharp
[Searchable] public string ShiftCode { get; set; }   // tìm theo mã ca
[Searchable] public string ShiftName { get; set; }   // tìm theo tên ca
```

`SearchColumnCache.Get<WorkShift>()` dùng reflection đọc các property có `[Searchable]`, build SQL:

```sql
WHERE shift_code ILIKE '%ca sang%' OR shift_name ILIKE '%ca sang%'
```

### `[CheckDuplicate]` dùng để làm gì?

Đánh dấu property phải unique trong DB. Với `WorkShift` chỉ có `ShiftCode`:

```csharp
[CheckDuplicate] public string ShiftCode { get; set; }
```

Trước khi Create/Update, `BaseDL.HasDuplicate()` quét các property có `[CheckDuplicate]` và kiểm tra trong DB:

- **Create**: `SELECT COUNT(1) WHERE shift_code = @ShiftCode`
- **Update**: `SELECT COUNT(1) WHERE shift_code = @ShiftCode AND work_shift_id <> @ExcludeId`

`excludeId` khi Update là để loại trừ chính bản ghi đang sửa — tránh báo lỗi trùng với chính nó.

### `ToSnakeCase` làm gì?

Convert tên property C# (`PascalCase`) sang tên cột DB (`snake_case`):

```
ShiftCode      → shift_code
WorkShiftId    → work_shift_id
BreakStartTime → break_start_time
ModifiedDate   → modified_date
```

Điều kiện thêm `_`: ký tự hiện tại là HOA **và** ký tự trước là thường. Điều kiện `!char.IsUpper(name[i-1])` để không tách từ viết tắt (`ID` → `id`, không phải `i_d`).

### `DynamicParameters(entity)` là gì?

Class của Dapper. Khi truyền object vào, Dapper dùng reflection tự map toàn bộ property thành parameter:

```csharp
new DynamicParameters(workShift)
// tương đương:
// params.Add("ShiftCode",    workShift.ShiftCode)
// params.Add("ShiftName",    workShift.ShiftName)
// params.Add("StartTime",    workShift.StartTime)
// ... tất cả property
```

`.AddDynamicParamsWithId(id)` thêm thủ công `@id` vì `id` không phải property của entity mà là tham số riêng dùng cho mệnh đề `WHERE`.

### `GetWritablePropertiesExcludingKey` vs `IncludingKey`?

| Method | Dùng cho | Lý do |
|---|---|---|
| `IncludingKey` | `Create` (INSERT) | INSERT cần cả WorkShiftId |
| `ExcludingKey` | `Update` (UPDATE) | Không được SET khóa chính, chỉ dùng ở WHERE |

### `BaseEntity` là gì?

Class cha của mọi entity, chứa 4 audit fields tự động:

```csharp
public DateTime CreatedDate { get; set; }
public string?  CreatedBy   { get; set; }
public DateTime ModifiedDate { get; set; }
public string?  ModifiedBy   { get; set; }
```

`SetAuditFields()` trong BaseBL gán các trường này trước khi lưu — Create gán cả 4, Update chỉ gán `ModifiedDate`/`ModifiedBy`.

### `GlobalExceptionMiddleware` bắt gì, trả về gì?

```
InvalidOperationException  → 409 Conflict  (trùng dữ liệu, lỗi nghiệp vụ)
Exception (mọi lỗi khác)   → 500 Internal Server Error
```

Response JSON luôn có cấu trúc: `{ devMsg, userMsg, traceId }`

### `WorkShiftStatus` enum dùng để làm gì?

DB lưu `boolean` nhưng code C# dùng enum để rõ nghĩa:

```csharp
WorkShiftStatus.Active.ToBool()   // → true
WorkShiftStatus.Inactive.ToBool() // → false
true.ToEnum()                      // → WorkShiftStatus.Active
```

### DI được đăng ký như thế nào trong `Program.cs`?

```csharp
// Generic — dùng cho mọi entity không có BL riêng
builder.Services.AddScoped(typeof(IBaseBL<>), typeof(BaseBL<>));
builder.Services.AddScoped(typeof(IBaseDL<>), typeof(BaseDL<>));

// Override riêng cho WorkShift — dùng WorkShiftBL thay BaseBL
builder.Services.AddScoped<IWorkShiftBL, WorkShiftBL>();
builder.Services.AddScoped<IBaseBL<WorkShift>, WorkShiftBL>();
```

Đăng ký override sau generic để khi resolve `IBaseBL<WorkShift>` thì nhận được `WorkShiftBL` chứ không phải `BaseBL<WorkShift>`.

### `DefaultTypeMap.MatchNamesWithUnderscores = true` là gì?

Dapper tự map cột DB `snake_case` sang property C# `PascalCase`:

```
shift_code   → ShiftCode
start_time   → StartTime
created_date → CreatedDate
```

Không có dòng này, Dapper sẽ không map được và toàn bộ property trả về null.

### `TimeOnlyTypeHandler` dùng để làm gì?

`TimeOnly` là kiểu của .NET 6+, Npgsql/Dapper không tự biết map. Handler này chỉ Dapper cách:
- **Ghi xuống DB**: convert `TimeOnly` → `DbType.Time`
- **Đọc từ DB lên**: parse `TimeSpan`/`string` → `TimeOnly`

---

## IV. LUỒNG FRONTEND — Q&A

### Luồng dữ liệu FE khi mở trang WorkShift:

```
WorkShiftList.vue mounted()
  → fetchData()
  → store.fetchWorkShifts({ page: 1, pageSize: 1000 })
  → service.listWorkShiftsPaged()
  → GET /api/WorkShifts/paged
  → store.workShifts = items.map(_fromApi)
  → workShiftsSorted computed tự sort A→Z theo shiftName
  → BaseGrid render bảng
```

### `_fromApi` và `_toPayload` làm gì?

**`_fromApi`**: map response API → dạng store/UI dùng.

```js
_fromApi(s) {
  return {
    id: s.workShiftId,           // đổi tên cho ngắn
    shiftCode: s.shiftCode,
    startTime: s.startTime?.substring(0, 5),  // "07:00:00" → "07:00"
    status: toWorkShiftStatusBool(s.status),   // đảm bảo là bool
    ...
  }
}
```

**`_toPayload`**: map store/UI → body gửi lên API.

```js
_toPayload(s) {
  return {
    workShiftId: s.id || '00000000-...',
    startTime: s.startTime + ':00',  // "07:00" → "07:00:00" (C# TimeOnly cần HH:mm:ss)
    status: toWorkShiftStatusBool(s.status),
    ...
  }
}
```

### Cột được định nghĩa như thế nào?

Trong `workShift.columns.js`, mỗi cột là 1 object:

```js
{
  field: 'shiftCode',                    // tên property trong store data
  title: t('workShift.fields.shiftCode'), // tiêu đề hiển thị (i18n)
  width: 120,                            // độ rộng cố định (px)
  sortable: true,                        // có thể sắp xếp
  filterable: true,                      // có icon lọc
  filterType: 'text',                    // loại filter: text/number/date/select
}
```

### Thêm 1 cột mới như thế nào?

Ví dụ thêm cột "Số nhân sự":

**Bước 1**: Thêm vào `workShift.columns.js`:
```js
{
  field: 'staffCount',
  title: t('workShift.fields.staffCount'),
  width: 120,
  align: 'right',
  sortable: true,
  filterable: true,
  filterType: 'number',
  formatter: (v) => v ?? '-',
}
```

**Bước 2**: Thêm key i18n vào `vi.js`:
```js
workShift: {
  fields: {
    staffCount: 'Số nhân sự',
  }
}
```

**Bước 3**: Thêm property vào model C# `WorkShift.cs`:
```csharp
public int? StaffCount { get; set; }
```

**Bước 4**: Thêm cột vào bảng DB:
```sql
ALTER TABLE "WorkShifts" ADD COLUMN staff_count INTEGER NULL;
```

`_fromApi` và `_toPayload` trong store tự xử lý vì `DynamicParameters` map theo tên property.

### Sort hoạt động như thế nào?

```
workShiftsSorted computed
  → [...store.workShifts].sort() theo shiftName A→Z (mặc định, không hiện mũi tên)

Khi user click header cột:
  → BaseGrid.handleHeaderClick()
  → mở BaseColumnMenu
  → chọn Tăng dần/Giảm dần
  → useSort.setSort(field, direction)
  → sorts ref cập nhật
  → BaseGrid.sortedData computed (sortData(filteredData))
    → dùng localeCompare('vi') cho chuỗi
    → null/rỗng luôn xếp cuối
    → click 3 lần: Tăng → Giảm → bỏ sort
    → Shift + click: multi-sort
```

### Filter hoạt động như thế nào?

```
User click icon phễu trên header
  → BaseGrid.openFilterModal()
  → BaseFilterModal hiện ra với column.filterType:
      text   → operators: Chứa/Không chứa/Bắt đầu với/Kết thúc với
      number → operators: Bằng/Lớn hơn/Lớn hơn hoặc bằng/Nhỏ hơn/Nhỏ hơn hoặc bằng/Trong khoảng
      date   → operators: Bằng/Trước ngày/Trước hoặc bằng ngày/Sau ngày/Sau hoặc bằng ngày/Trong khoảng
      select → checkbox list (Đang sử dụng/Ngừng sử dụng)
  → User nhập giá trị → Áp dụng
  → BaseGrid.onMenuFilter() → filterStates[field] = { operator, value, value2 }
  → filteredData computed → applyClientFilter() lọc client-side
  → Filter chip bar hiện chip, click X để xóa từng bộ lọc
```

### Search hoạt động như thế nào?

Search hoàn toàn **client-side** trên dữ liệu đã fetch về:

```
User nhập vào BaseSearchBox
  → searchQuery ref cập nhật ngay (không debounce)
  → workShiftsSorted computed chạy lại:
    - Tìm trong: shiftCode, shiftName, description, createdBy, modifiedBy
    - Tìm trạng thái: "đang sử dụng" → lọc status=true
                      "ngừng sử dụng" → lọc status=false
  → Grid tự động render lại
```

### Pin column hoạt động như thế nào?

```
User click header → BaseColumnMenu → chọn "Ghim cột"
  → BaseGrid.handleColMenuPin({ field })
  → columnStates[field].pinned = 'left'
  → visibleColumns computed tự sắp xếp lại:
      [pinned-left, normal, pinned-right]
  → getThStyle() / getTdStyle() tính left offset:
      first pinned column: left = 40px (width checkbox)
      second pinned column: left = 40px + width cột ghim trước
  → CSS: position sticky + left offset đúng
  → Icon ghim (fa-thumbtack) hiện trên header
```

### `WorkShiftStatus` constant FE dùng để làm gì?

```js
export const WorkShiftStatus = {
  ACTIVE:   true,
  INACTIVE: false,
}
```

Thay thế so sánh `=== true/false` thành `=== WorkShiftStatus.ACTIVE` để rõ nghĩa. `toWorkShiftStatusBool()` đảm bảo tương thích cả khi API cũ trả `int` (0/1).

### Bulk action hoạt động như thế nào?

```
User tick checkbox các dòng
  → BaseGrid emit selection-change([id1, id2, ...])
  → WorkShiftList.selectedIds cập nhật
  → BaseBulkActionBar hiện với count

Bulk delete:
  → click "Xóa" → useConfirmDelete.confirmBulk(selectedIds)
  → MDialog xác nhận → handleConfirm()
  → store.bulkRemove(ids) → DELETE /api/WorkShifts/bulk-delete
  → clearSelection() + fetchData()

Bulk status:
  → click "Đang sử dụng"/"Ngừng sử dụng"
  → store.bulkUpdateStatus(ids, status)
  → POST /api/WorkShifts/bulk-status
  → store tự cập nhật optimistic: map lại status trong workShifts array
```

### Context menu 3-dot hoạt động như thế nào?

```
User click nút ... ở cuối dòng
  → BaseRowActions emit more(event)
  → WorkShiftList.openCtxMenu(row, event)
  → ctxMenu = { visible: true, row, anchorRect: rect }
  → BaseContextMenu hiện với items:
      - Nhân bản    → duplicateShift(row): copy data, xóa id + shiftCode, mở form
      - Ngừng/Đang sử dụng (toggle) → toggleStatus(row)
      - Xóa         → confirmDelete.confirmSingle(row.id)
```

### Form validate hoạt động như thế nào?

```
WorkShiftForm.vue có:
  - validators.js: required(), maxLength(), runRules()
  - errors reactive object: { shiftCode: '', shiftName: '', ... }
  - validateField(field) gọi khi blur từng input
  - validateAll() gọi khi submit: kiểm tra tất cả trường
    → nếu có lỗi: hiện warnDialog popup
    → đóng popup: closeWarnAndFocus() → nextTick → focus input bị lỗi
  - validate thời gian: breakStart/breakEnd phải nằm trong khoảng startTime–endTime
```

### Export Excel FE hoạt động như thế nào?

```
User click nút export
  → useExport composable → exportFile()
  → fetch GET /api/WorkShifts/export → nhận Blob
  → downloadBlob(blob, filename): tạo thẻ <a> ẩn → click → browser download
  → Toast thông báo đang xuất / thành công / thất bại
```

### i18n custom hoạt động như thế nào?

Không dùng vue-i18n. Tự viết:

```js
// locales/vi.js — toàn bộ string tiếng Việt
export const vi = {
  workShift: {
    title: 'Ca làm việc',
    fields: { shiftCode: 'Mã ca', shiftName: 'Tên ca', ... }
  }
}

// locales/index.js
export function useI18n() {
  function t(key, params) {
    // traverse vi object theo "workShift.fields.shiftCode"
    // replace {param} nếu có params
  }
  return { t }
}
```

Dùng: `const { t } = useI18n()` → `t('workShift.title')` → `'Ca làm việc'`

---

## V. CÁC CÂU HỎI HAY GẶP

### Tại sao `HasDuplicate` nằm ở DL chứ không phải BL?

Vì nó **bắt buộc phải query DB** để biết có trùng không. Không thể kiểm tra trùng mà không chạm đến DB. BL chỉ quyết định "có cần kiểm tra không" và "throw exception hay không" — DL lo phần thực thi SQL.

### Tại sao Update kiểm tra `WorkShiftId != id`?

Để đảm bảo nhất quán: id trên URL xác định bản ghi nào cần sửa, id trong body là metadata. Nếu hai giá trị khác nhau là mâu thuẫn — không biết nên sửa bản ghi nào. Cho phép body gửi `Guid.Empty` vì FE có thể không truyền id trong body.

### Tại sao `Update` loại trừ `excludeId` trong `HasDuplicate`?

Vì khi sửa mà giữ nguyên `ShiftCode`, nếu không loại trừ thì query sẽ tìm thấy chính bản ghi đang sửa → báo trùng sai. `excludeId` lọc bỏ bản ghi hiện tại, chỉ kiểm tra xem có **người khác** dùng mã đó không.

### Tại sao `ShiftName` không có `[CheckDuplicate]` nhưng `ShiftCode` có?

`ShiftCode` là mã định danh — phải unique để hệ thống phân biệt được các ca. `ShiftName` là tên hiển thị — 2 ca khác nhau được phép đặt tên giống nhau (ví dụ cùng tên "Ca sáng" nhưng mã `CA_SANG_1` và `CA_SANG_2`).

### Tại sao search FE là client-side thay vì server-side?

Vì grid đang dùng `server-side="false"` — đã fetch toàn bộ 1000 bản ghi về client. Nếu gửi search lên server, server chỉ tìm trong text fields và không biết "đang sử dụng" là gì (status lưu bool trong DB). Client-side search cho phép tìm theo trạng thái và không cần thêm round-trip mạng.

### Tại sao mặc định sắp xếp A→Z nhưng không hiện mũi tên trên header?

Dữ liệu được sort trong `workShiftsSorted` computed trước khi truyền vào grid — grid không biết có sort mặc định. Nếu dùng `default-sort` prop của grid thì mũi tên sẽ hiện và khi user xóa sort, dữ liệu sẽ về thứ tự random từ API. Cách hiện tại: dữ liệu luôn A→Z làm baseline, user có thể sort thêm bất kỳ cột nào lên trên.

### `CalculateHours` tính như thế nào với ca đêm?

```
Ca bình thường: EndTime > StartTime → rawDiff = EndTime - StartTime (dương)
Ca đêm:         EndTime < StartTime → rawDiff âm → cộng thêm 24h

Ví dụ ca đêm 22:00 → 06:00:
  rawDiff = 06:00 - 22:00 = -16h → + 24h = 8h
  WorkingHours = 8h - breakHours
```

### Thứ tự đăng ký DI có quan trọng không?

Có. Generic `BaseBL<WorkShift>` phải đăng ký **trước** override `WorkShiftBL`. DI container resolve theo thứ tự cuối cùng đăng ký — override sau sẽ thắng khi resolve `IBaseBL<WorkShift>`.

---

## VI. API ENDPOINTS ĐẦY ĐỦ

| Method | Path | Mô tả | Response |
|---|---|---|---|
| GET | `/api/WorkShifts` | Lấy tất cả (không phân trang) | 200 + array |
| GET | `/api/WorkShifts/paged` | Phân trang + tìm kiếm + lọc | 200 + PagedResult |
| GET | `/api/WorkShifts/{id}` | Lấy 1 bản ghi | 200 / 404 |
| POST | `/api/WorkShifts` | Tạo mới | 201 / 409 (trùng) |
| PUT | `/api/WorkShifts/{id}` | Cập nhật | 200 / 404 / 409 |
| DELETE | `/api/WorkShifts/{id}` | Xóa 1 | 204 / 404 |
| POST | `/api/WorkShifts/bulk-delete` | Xóa nhiều | 200 + { deleted: n } |
| POST | `/api/WorkShifts/bulk-status` | Đổi trạng thái nhiều | 200 + { updated: n } |
| GET | `/api/WorkShifts/export` | Xuất Excel | File .xlsx |
