-- =============================================
-- SQL Script: Tạo bảng WorkShifts
-- Database: PostgreSQL
-- Cột: snake_case, Status: boolean
-- =============================================

DROP TABLE IF EXISTS public."WorkShifts";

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
)
TABLESPACE pg_default;

ALTER TABLE IF EXISTS public."WorkShifts"
    OWNER TO postgres;

COMMENT ON COLUMN public."WorkShifts".work_shift_id IS 'Khóa chính (GUID)';
COMMENT ON COLUMN public."WorkShifts".shift_code    IS 'Mã ca — unique, bắt buộc';
COMMENT ON COLUMN public."WorkShifts".shift_name    IS 'Tên ca — bắt buộc';
COMMENT ON COLUMN public."WorkShifts".status        IS 'true = Đang áp dụng, false = Ngừng áp dụng';

-- =============================================
-- Dữ liệu mẫu
-- =============================================
INSERT INTO public."WorkShifts"
    (work_shift_id, shift_code, shift_name, start_time, end_time, break_start_time, break_end_time, working_hours, break_hours, description, status)
VALUES
    (gen_random_uuid(), 'CA111',        'Ca chiều',             '22:00', '18:00', '06:00', '07:30', 19.5, 1.5, NULL, true),
    (gen_random_uuid(), 'ca112',        'Test 01 QN',           '08:20', '17:20', '12:00', '13:00', 8.0,  1.0, NULL, true),
    (gen_random_uuid(), 'CA123',        'Ca 1234',              '14:22', '11:21', '14:30', '11:20', 0.95, 20.8,NULL, true),
    (gen_random_uuid(), 'CA222',        'Ca sáng',              '06:00', '14:00', '06:00', '07:00', 7.0,  1.0, NULL, true),
    (gen_random_uuid(), 'CA3',          'Ca đêm 1',             '22:00', '06:00', '02:00', '02:30', 7.5,  0.5, NULL, true),
    (gen_random_uuid(), 'CA4',          'Ca 4',                 '00:00', '03:00', NULL,    NULL,    3.0,  0.0, NULL, true),
    (gen_random_uuid(), 'CA 456',       'Ca 456',               '11:30', '15:30', NULL,    NULL,    4.0,  0.0, NULL, true),
    (gen_random_uuid(), 'Ca5',          'Ca 5',                 '08:00', '10:00', '09:15', '09:30', 1.75, 0.25,NULL, true),
    (gen_random_uuid(), 'CA 686',       'CA 686',               '12:40', '14:20', NULL,    NULL,    1.67, 0.0, NULL, true),
    (gen_random_uuid(), 'CA 777',       'Ca 7',                 '08:09', '08:50', NULL,    NULL,    0.68, 0.0, NULL, true),
    (gen_random_uuid(), 'Ca 9',         'Ca sáng 9',            '05:00', '09:00', NULL,    NULL,    4.0,  0.0, NULL, true),
    (gen_random_uuid(), 'CAHC',         'Ca hành chính',        '08:00', '17:00', '12:00', '13:00', 8.0,  1.0, NULL, true),
    (gen_random_uuid(), 'ca Tối muộn', 'ca tối',               '00:00', '01:30', NULL,    NULL,    1.5,  0.0, NULL, true),
    (gen_random_uuid(), 'CS 8:00-',    'Ca sáng 8:00-17:00',   '08:00', '17:00', '12:00', '13:00', 8.0,  1.0, NULL, true),
    (gen_random_uuid(), 'SHIFT-1',     'Ca test 11',            '08:00', '17:00', '11:00', '12:00', 8.0,  1.0, NULL, true);
