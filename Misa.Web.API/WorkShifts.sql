-- =============================================
-- SQL Script: Tạo bảng WorkShifts
-- Database: MySQL
-- Convention: Table = WorkShifts, PK = WorkShiftId
-- =============================================

CREATE TABLE IF NOT EXISTS WorkShifts (
    WorkShiftId     CHAR(36)        NOT NULL PRIMARY KEY COMMENT 'Khóa chính (GUID)',
    ShiftCode       VARCHAR(20)     NOT NULL             COMMENT 'Mã ca — unique, bắt buộc',
    ShiftName       VARCHAR(50)     NOT NULL             COMMENT 'Tên ca — bắt buộc',
    StartTime       TIME            NOT NULL             COMMENT 'Giờ vào ca',
    EndTime         TIME            NOT NULL             COMMENT 'Giờ hết ca',
    BreakStartTime  TIME            NULL                 COMMENT 'Bắt đầu nghỉ giữa ca',
    BreakEndTime    TIME            NULL                 COMMENT 'Kết thúc nghỉ giữa ca',
    WorkingHours    DOUBLE          NULL                 COMMENT 'Thời gian làm việc (giờ) — tự tính',
    BreakHours      DOUBLE          NULL                 COMMENT 'Thời gian nghỉ (giờ) — tự tính',
    Description     VARCHAR(255)    NULL                 COMMENT 'Mô tả',
    Status          INT             NOT NULL DEFAULT 1   COMMENT '1 = Đang áp dụng, 0 = Ngừng áp dụng',
    CreatedDate     DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CreatedBy       VARCHAR(100)    NULL                 COMMENT 'Người tạo',
    ModifiedDate    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    ModifiedBy      VARCHAR(100)    NULL                 COMMENT 'Người sửa gần nhất',

    UNIQUE KEY uq_WorkShifts_ShiftCode (ShiftCode)
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci
  COMMENT='Danh mục ca làm việc';

-- =============================================
-- Dữ liệu mẫu (tương tự screenshot)
-- =============================================
INSERT INTO WorkShifts
    (WorkShiftId, ShiftCode, ShiftName, StartTime, EndTime, BreakStartTime, BreakEndTime,
     WorkingHours, BreakHours, Description, Status)
VALUES
    (UUID(), 'CA111',   'Ca chiều',          '22:00', '18:00', '06:00', '07:30', 19.5,  1.5,  NULL, 1),
    (UUID(), 'ca112',   'Test 01 QN',         '08:20', '17:20', '12:00', '13:00', 8.0,   1.0,  NULL, 1),
    (UUID(), 'CA123',   'Ca 1234',            '14:22', '11:21', '14:30', '11:20', 0.95,  20.8, NULL, 1),
    (UUID(), 'CA222',   'Ca sáng',            '06:00', '14:00', '06:00', '07:00', 7.0,   1.0,  NULL, 1),
    (UUID(), 'CA3',     'Ca đêm 1',           '22:00', '06:00', '02:00', '02:30', 7.5,   0.5,  NULL, 1),
    (UUID(), 'CA4',     'Ca 4',               '00:00', '03:00', NULL,    NULL,    3.0,   0.0,  NULL, 1),
    (UUID(), 'CA 456',  'Ca 456',             '11:30', '15:30', NULL,    NULL,    4.0,   0.0,  NULL, 1),
    (UUID(), 'Ca5',     'Ca 5',               '08:00', '10:00', '09:15', '09:30', 1.75,  0.25, NULL, 1),
    (UUID(), 'CA 686',  'CA 686',             '12:40', '14:20', NULL,    NULL,    1.67,  0.0,  NULL, 1),
    (UUID(), 'CA 777',  'Ca 7',               '08:09', '08:50', NULL,    NULL,    0.68,  0.0,  NULL, 1),
    (UUID(), 'Ca 9',    'Ca sáng 9',          '05:00', '09:00', NULL,    NULL,    4.0,   0.0,  NULL, 1),
    (UUID(), 'CAHC',    'Ca hành chính',      '08:00', '17:00', '12:00', '13:00', 8.0,   1.0,  NULL, 1),
    (UUID(), 'ca Tối muộn', 'ca tối',         '00:00', '01:30', NULL,    NULL,    1.5,   0.0,  NULL, 1),
    (UUID(), 'CS 8:00-', 'Ca sáng 8:00-17:00','08:00', '17:00', '12:00', '13:00', 8.0,   1.0,  NULL, 1),
    (UUID(), 'SHIFT-1', 'Ca test 11',         '08:00', '17:00', '11:00', '12:00', 8.0,   1.0,  NULL, 1);
