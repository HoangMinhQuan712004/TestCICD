-- =============================================
-- SQL Script: Khởi tạo database PostgreSQL cho MISA QTSX
-- =============================================

-- 1. Tạo bảng WorkShifts
DROP TABLE IF EXISTS public."WorkShifts" CASCADE;

CREATE TABLE IF NOT EXISTS public."WorkShifts"
(
    work_shift_id     UUID             NOT NULL,
    shift_code        VARCHAR(20)      NOT NULL,
    shift_name        VARCHAR(50)      NOT NULL,
    start_time        TIME             NOT NULL,
    end_time          TIME             NOT NULL,
    break_start_time  TIME             NULL,
    break_end_time    TIME             NULL,
    working_hours     DOUBLE PRECISION NULL,
    break_hours       DOUBLE PRECISION NULL,
    description       VARCHAR(255)     NULL,
    status            BOOLEAN          NOT NULL DEFAULT true,
    created_date      TIMESTAMP        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by        VARCHAR(100)     NULL,
    modified_date     TIMESTAMP        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    modified_by       VARCHAR(100)     NULL,
    CONSTRAINT "WorkShifts_pkey"           PRIMARY KEY (work_shift_id),
    CONSTRAINT "WorkShifts_shift_code_key" UNIQUE      (shift_code)
);

-- Dữ liệu mẫu cho WorkShifts
INSERT INTO public."WorkShifts"
    (work_shift_id, shift_code, shift_name, start_time, end_time, break_start_time, break_end_time, working_hours, break_hours, description, status)
VALUES
    ('a0e2a222-2222-2222-2222-222222222222', 'CAHC',         'Ca hành chính',        '08:00', '17:00', '12:00', '13:00', 8.0,  1.0, 'Ca làm việc văn phòng chính thức', true),
    ('b0e2a222-2222-2222-2222-222222222222', 'CA222',        'Ca sáng',              '06:00', '14:00', '06:00', '07:00', 7.0,  1.0, 'Ca sáng sản xuất', true),
    ('c0e2a222-2222-2222-2222-222222222222', 'CA111',        'Ca chiều',             '14:00', '22:00', '18:00', '19:00', 7.0,  1.0, 'Ca chiều sản xuất', true),
    ('d0e2a222-2222-2222-2222-222222222222', 'CA3',          'Ca đêm 1',             '22:00', '06:00', '02:00', '02:30', 7.5,  0.5, 'Ca đêm sản xuất', true);


-- 2. Tạo bảng employeea (tương ứng với Model Employee.cs [Configtable("employeea")])
DROP TABLE IF EXISTS public.employeea CASCADE;

CREATE TABLE IF NOT EXISTS public.employeea
(
    employee_id      UUID             NOT NULL,
    employee_code    VARCHAR(20)      NOT NULL,
    employee_name    VARCHAR(100)     NOT NULL,
    gender           INTEGER          NOT NULL,
    age              INTEGER          NOT NULL,
    email            VARCHAR(255)     NOT NULL,
    phone            VARCHAR(20)      NULL,
    birthday         TIMESTAMP        NULL,
    source           VARCHAR(100)     NULL,
    hr_in_charge     VARCHAR(100)     NULL,
    collaborator     VARCHAR(100)     NULL,
    country          VARCHAR(100)     NULL,
    city             VARCHAR(100)     NULL,
    ward             VARCHAR(100)     NULL,
    address          VARCHAR(255)     NULL,
    educations       TEXT             NULL, -- JSON string
    apply_date       TIMESTAMP        NULL,
    latest_workplace VARCHAR(255)     NULL,
    experiences      TEXT             NULL, -- JSON string
    status           VARCHAR(100)     NULL,
    referrer_name    VARCHAR(100)     NULL,
    avatar_color     VARCHAR(20)      NULL,
    rating           INTEGER          NULL,
    created_date     TIMESTAMP        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by       VARCHAR(100)     NULL,
    modified_date    TIMESTAMP        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    modified_by      VARCHAR(100)     NULL,
    CONSTRAINT "employeea_pkey"           PRIMARY KEY (employee_id),
    CONSTRAINT "employeea_employee_code_key" UNIQUE      (employee_code)
);

-- Dữ liệu mẫu cho employeea (Ứng viên)
INSERT INTO public.employeea
    (employee_id, employee_code, employee_name, gender, age, email, phone, source, status, avatar_color, rating)
VALUES
    ('11111111-1111-1111-1111-111111111111', 'NV001', 'Nguyễn Văn A', 1, 25, 'nguyenvana@example.com', '0987654321', 'LinkedIn', 'Đang tuyển dụng', '#3498db', 5),
    ('22222222-2222-2222-2222-222222222222', 'NV002', 'Trần Thị B',   2, 28, 'tranthib@example.com',   '0912345678', 'Facebook', 'Đang thử việc',  '#e74c3c', 4),
    ('33333333-3333-3333-3333-333333333333', 'NV003', 'Lê Văn C',      1, 30, 'levanc@example.com',     '0909090909', 'Website',  'Đã tuyển',       '#2ecc71', 3);
