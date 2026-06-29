# Hướng dẫn & Nhật ký cấu hình Docker - MISA QTSX

Tài liệu này ghi lại chi tiết các file cấu hình Docker đã được khởi tạo để phục vụ quá trình đóng gói và chạy thử nghiệm dự án MISA QTSX ở môi trường local.

---

## 1. Danh sách các file đã tạo

| Đường dẫn file | Dạng file | Vai trò nhiệm vụ |
|---|---|---|
| `e:\Projectmisa\Misa.Web.API\Dockerfile` | Dockerfile (Backend) | Đóng gói mã nguồn .NET 8 Web API |
| `e:\Projectmisa\vuejs\Dockerfile` | Dockerfile (Frontend) | Đóng gói mã nguồn Vue 3 và khởi chạy Nginx |
| `e:\Projectmisa\vuejs\nginx.conf` | Cấu hình Nginx (FE) | Định cấu hình máy chủ Nginx chạy trong container Frontend |
| `e:\Projectmisa\db-init\init.sql` | Cấu hình SQL | Khởi tạo bảng dữ liệu và nạp dữ liệu mẫu trên PostgreSQL |
| `e:\Projectmisa\docker-compose.yml` | Docker Compose | Điều phối việc khởi chạy đồng thời Database, API và Web |

---

## 2. Chi tiết và lý do thiết kế

### 2.1. Dockerfile Backend (.NET 8)
* **Phương pháp**: Sử dụng **Multi-stage build** (xây dựng đa tầng). Tầng đầu tiên dùng `.NET 8 SDK` để restore dependency và publish mã nguồn. Tầng thứ hai chỉ dùng môi trường runtime `.NET 8 ASP.NET` gọn nhẹ để chạy ứng dụng.
* **Lý do**: Giúp kích thước image production đạt mức tối thiểu (chỉ chứa file build chạy, không chứa compiler/SDK thừa), tăng tốc độ kéo/đẩy và chạy image.

### 2.2. Dockerfile & Nginx.conf Frontend (Vue 3)
* **Phương pháp**: Tầng 1 sử dụng `Node.js` để build mã nguồn Vue ra thư mục `/dist` (tệp tĩnh). Tầng 2 dùng `Nginx Alpine` phục vụ tệp tĩnh đó.
* **Cấu hình Nginx đặc thù**:
  - Thêm dòng `try_files $uri $uri/ /index.html;` để tránh lỗi **404 Not Found** khi người dùng reload trang web (do Vue sử dụng Vue Router ở chế độ HTML5 History Mode).
  - Tích hợp proxy ngược `/api` trỏ trực tiếp đến `http://backend:5016` (container backend).
* **Lý do**: Triển khai proxy trên Nginx giúp loại bỏ hoàn toàn lỗi **CORS** (Cross-Origin Resource Sharing) khi trình duyệt gọi API từ giao diện, vì cả Frontend và Backend lúc này đều chạy trên cùng một cổng gốc (cổng 8080).

### 2.3. Script khởi tạo Database (init.sql)
* **Phương pháp**: Kết hợp việc tạo bảng `"WorkShifts"` và `"employeea"` (bảng tương ứng với model Employee.cs) kèm theo nạp dữ liệu mẫu. Mount file này vào đường dẫn đặc biệt `/docker-entrypoint-initdb.d/init.sql` trong container PostgreSQL.
* **Lý do**: Image PostgreSQL chính thức sẽ tự động thực thi các file `.sql` đặt trong thư mục này vào lần khởi chạy đầu tiên. Giúp cơ sở dữ liệu luôn sẵn sàng hoạt động ngay sau khi khởi động container mà không cần chạy migration thủ công.

### 2.4. File điều phối Docker Compose (docker-compose.yml)
* **Phương pháp**:
  - Khai báo biến môi trường `ConnectionStrings__DefaultConnection` cho Backend sử dụng tên host của db container (`Host=db`).
  - Sử dụng Docker network nội bộ để các container tự phân giải tên miền của nhau (`db`, `backend`).
  - Map cổng `8080:80` của container Frontend ra máy host.
* **Lý do**: Giúp lập trình viên chỉ cần chạy một lệnh duy nhất để khởi động toàn bộ hệ thống, tự động ghi đè connection string từ localhost sang container DB mà không cần sửa đổi mã nguồn.
