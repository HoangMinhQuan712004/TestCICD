# Hướng dẫn cấu hình VPS và GitHub Secrets cho CI/CD

Tài liệu này hướng dẫn cách cấu hình máy chủ VPS (Ubuntu 22.04 LTS) và tài khoản GitHub để vận hành quy trình tự động triển khai (CI/CD) của dự án MISA QTSX.

---

## 1. Cấu hình GitHub Secrets

Để quy trình GitHub Actions có thể SSH vào VPS của bạn một cách an toàn, bạn cần định cấu hình các biến bảo mật (Secrets) trong Repository trên GitHub:

1. Truy cập repo trên GitHub -> **Settings** -> **Secrets and variables** -> **Actions**.
2. Nhấn **New repository secret** và thêm các biến sau:
   - `VPS_HOST`: Địa chỉ IP công khai của VPS.
   - `VPS_USERNAME`: Tên người dùng SSH (thường là `ubuntu` hoặc `root`).
   - `VPS_SSH_KEY`: Nội dung khóa SSH Private Key của bạn (nội dung file `id_rsa` hoặc `id_ed25519` tương ứng với khóa Public Key đã cấu hình trên VPS).
   - `VPS_PORT`: Cổng kết nối SSH (mặc định là `22`).

---

## 2. Thiết lập trên máy chủ VPS (Một lần duy nhất)

Kết nối vào VPS của bạn qua SSH và thực hiện các bước chuẩn bị sau:

### Bước 2.1: Cập nhật hệ thống và cài đặt Docker
```bash
sudo apt update && sudo apt upgrade -y
sudo apt install -y curl git ufw

# Cài đặt Docker
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# Cấp quyền chạy Docker không cần sudo cho user hiện tại (nếu không dùng root)
sudo usermod -aG docker $USER
```

### Bước 2.2: Clone mã nguồn dự án về VPS
Tạo thư mục ứng dụng và thực hiện clone repo từ GitHub:
```bash
sudo mkdir -p /var/www/misa-qtsx
sudo chown -R $USER:$USER /var/www/misa-qtsx

# Clone repo
git clone <URL_REPOSITORY_GITHUB> /var/www/misa-qtsx
```

---

## 3. Cấu hình Reverse Proxy Nginx & SSL (Tùy chọn)

Nếu bạn muốn chạy tên miền của mình bằng HTTPS bảo mật, hãy cài đặt Nginx trên host VPS:

### Bước 3.1: Cài đặt Nginx và Certbot (SSL)
```bash
sudo apt install -y nginx certbot python3-certbot-nginx
```

### Bước 3.2: Cấu hình block Server Nginx trên host
Tạo tệp cấu hình mới `/etc/nginx/sites-available/misa` và ghi nội dung:
```nginx
server {
    listen 80;
    server_name yourdomain.com; # Thay bằng tên miền của bạn

    location / {
        proxy_pass http://localhost:8080; # Trỏ tới container frontend Vue 3
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```
Kích hoạt cấu hình và restart Nginx:
```bash
sudo ln -s /etc/nginx/sites-available/misa /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

### Bước 3.3: Lấy chứng chỉ SSL Let's Encrypt tự động
Chạy lệnh sau để tự động lấy chứng chỉ SSL và tự động cấu hình HTTPS:
```bash
sudo certbot --nginx -d yourdomain.com
```

---

## 4. Cách thức hoạt động của CI/CD

Sau khi hoàn thành các cấu hình trên:
1. Mỗi khi bạn đẩy code mới lên nhánh chính (`git push origin master`).
2. GitHub Actions sẽ tự động kích hoạt workflow **Deploy MISA QTSX to VPS**.
3. Nó sẽ SSH vào VPS của bạn, di chuyển vào thư mục `/var/www/misa-qtsx`, thực hiện lệnh `git pull` để cập nhật code mới, sau đó rebuild các container bằng lệnh `docker compose up --build -d`.
