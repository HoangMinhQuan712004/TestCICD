# Misa.Web.API - Architecture Flow Guide

Tài liệu này mô tả nhanh kiến trúc và luồng xử lý của dự án để dễ onboard và dễ tra cứu khi làm việc.

## 1) Tổng quan kiến trúc

Solution hiện có 4 project theo mô hình phân tầng:

- `Misa.Web.API`: tầng API, nhận request/response HTTP.
- `MISA.Web06.BL`: tầng nghiệp vụ (Business Logic).
- `MISA.Web06.DL`: tầng truy cập dữ liệu (Data Layer).
- `MISA.Web06.Common`: tầng dùng chung (model base, resource, attribute).

Dependency hiện tại:

- `API -> BL -> DL -> Common`
- `API` cũng đang tham chiếu trực tiếp `DL` (trạng thái hiện tại của dự án).

## 2) Vai trò từng project

### `Misa.Web.API`

- Chứa điểm khởi động ứng dụng trong `Program.cs`.
- Chứa controller tại `Controllers/`.
- Định nghĩa HTTP pipeline: Swagger, HTTPS, Authorization, routing.

### `MISA.Web06.BL`

- Chứa interface và class xử lý nghiệp vụ:
  - `Interface/IBaseBL.cs`
  - `Base/BaseBL.cs`
- Mục tiêu: nhận dữ liệu từ API, xử lý rule nghiệp vụ, gọi DL.

### `MISA.Web06.DL`

- Chứa interface và class truy cập dữ liệu:
  - `Interface/IBaseDL.cs`
  - `Base/BaseDL.cs`
- Dùng `Dapper` và `MySqlConnector` để làm việc với MySQL.

### `MISA.Web06.Common`

- Chứa thành phần dùng chung toàn solution:
  - `Base/BaseModel.cs`
  - `Model/Employee.cs`
  - `Resource1.resx` (message/resource)
  - `Attribute/CheckDuplicateAttribute.cs`

## 3) Luồng request chuẩn (mục tiêu)

Đây là luồng mong muốn theo kiến trúc phân tầng:

1. Client gọi API endpoint.
2. Controller nhận request và gọi BL.
3. BL xử lý rule nghiệp vụ, kiểm tra dữ liệu.
4. BL gọi DL để truy vấn/lưu dữ liệu.
5. DL làm việc với DB (MySQL qua Dapper).
6. Kết quả trả ngược DL -> BL -> Controller -> Client.

Chuỗi ngắn:

`Controller -> BL -> DL -> Database -> DL -> BL -> Controller -> Response`

## 4) Luồng thực tế hiện tại

Ở trạng thái code hiện tại:

- `BaseController` đang có xử lý truy vấn DB trực tiếp bằng `MySqlConnection` + Dapper.
- Một số method trong BL/DL vẫn đang `NotImplementedException`.

Nghĩa là dự án đang ở giai đoạn dựng khung tầng, chưa tách hoàn toàn logic từ API xuống BL/DL.

## 5) Điểm cần chuẩn hóa tiếp theo

Checklist ngắn để đi đúng kiến trúc:

1. Đưa connection string về `appsettings.json` (không hard-code trong controller).
2. Đăng ký DI cho BL/DL trong `Program.cs` (`AddScoped`).
3. Chuyển truy vấn DB từ controller xuống DL, controller chỉ gọi BL.
4. BL triển khai đầy đủ nghiệp vụ (thay cho `NotImplementedException`).
5. Bổ sung chuẩn hóa lỗi toàn cục (exception middleware/filter).

### Hiện trạng kỹ thuật cần lưu ý

- Chưa thấy đăng ký DI rõ cho BL/DL trong `Program.cs`.
- Chuỗi kết nối DB đang hard-code trong controller (chưa đưa về `appsettings.json`).
- Error handling chủ yếu `try/catch` cục bộ trong controller, chưa có global exception middleware.

## 6) Quy ước đọc nhanh khi onboarding

Khi cần nắm nhanh hệ thống, đọc theo thứ tự:

1. `Misa.Web.API/Program.cs`
2. `Misa.Web.API/Controllers/*`
3. `MISA.Web06.BL/Interface/*` và `MISA.Web06.BL/Base/*`
4. `MISA.Web06.DL/Interface/*` và `MISA.Web06.DL/Base/*`
5. `MISA.Web06.Common/*`

Mục tiêu của thứ tự này là nhìn rõ đường đi của một request trước, sau đó mới đi sâu vào business và data access.

## 7) Luồng theo từng endpoint (CRUD Employee)

Ghi chú:

- Các endpoint dưới đây mô tả theo nghiệp vụ chuẩn.
- Ở trạng thái code hiện tại, một phần logic vẫn đang nằm trong controller.

### 7.1 `GET /api/employees` - Lấy danh sách nhân viên

Luồng chuẩn:

1. Controller nhận request `GET /api/employees`.
2. Controller gọi `IBaseBL<Employee>.GetAll()`.
3. BL gọi `IBaseDL<Employee>.GetAll()`.
4. DL thực thi query danh sách nhân viên trong DB.
5. BL có thể xử lý mapping/filter/paging nếu có rule.
6. Controller trả `200 OK` với danh sách dữ liệu.

Trạng thái hiện tại:

- Đang có xử lý dữ liệu mẫu/truy vấn trực tiếp trong `BaseController`.

### 7.2 `GET /api/employees/{id}` - Lấy chi tiết nhân viên theo id

Luồng chuẩn:

1. Controller nhận request và validate `id`.
2. Controller gọi BL lấy nhân viên theo `id`.
3. BL kiểm tra tồn tại dữ liệu.
4. BL gọi DL truy vấn bản ghi theo khóa chính.
5. Nếu không tồn tại trả `404 Not Found`, nếu có trả `200 OK`.

Trạng thái hiện tại:

- Controller đang query trực tiếp bằng Dapper trong `BaseController`.

### 7.3 `POST /api/employees` - Tạo mới nhân viên

Luồng chuẩn:

1. Controller nhận payload tạo mới.
2. Controller chuyển dữ liệu sang BL để validate nghiệp vụ:
   - Bắt buộc trường dữ liệu.
   - Định dạng email/số điện thoại (nếu có).
   - Kiểm tra trùng mã nhân viên.
3. BL gọi DL thực hiện insert.
4. DL trả về số bản ghi ảnh hưởng hoặc id mới.
5. Controller trả `201 Created` (hoặc `200 OK` theo convention của dự án).

Trạng thái hiện tại:

- Chưa thấy implement đầy đủ luồng create ở BL/DL.

### 7.4 `PUT /api/employees/{id}` - Cập nhật nhân viên

Luồng chuẩn:

1. Controller nhận `id` và payload cập nhật.
2. BL kiểm tra dữ liệu đầu vào và tính hợp lệ nghiệp vụ.
3. BL kiểm tra bản ghi có tồn tại hay không.
4. BL gọi DL thực hiện update theo `id`.
5. Controller trả `200 OK` khi thành công, `404` nếu không tồn tại, `400` nếu dữ liệu không hợp lệ.

Trạng thái hiện tại:

- Chưa thấy implement đầy đủ luồng update ở BL/DL.

### 7.5 `DELETE /api/employees/{id}` - Xóa nhân viên

Luồng chuẩn:

1. Controller nhận `id`.
2. BL kiểm tra điều kiện được phép xóa (nếu có rule ràng buộc).
3. BL gọi DL xóa bản ghi theo `id`.
4. Controller trả `200 OK` hoặc `204 No Content`.
5. Nếu không tìm thấy bản ghi, trả `404 Not Found`.

Trạng thái hiện tại:

- Chưa thấy implement đầy đủ luồng delete ở BL/DL.

### 7.6 Mã trạng thái HTTP khuyến nghị

- `200 OK`: Lấy/cập nhật/xóa thành công.
- `201 Created`: Tạo mới thành công.
- `400 Bad Request`: Dữ liệu đầu vào không hợp lệ.
- `404 Not Found`: Không tìm thấy dữ liệu.
- `500 Internal Server Error`: Lỗi hệ thống.

