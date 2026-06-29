-- Chay tren MySQL de dong bo bang Employees voi form frontend hien tai
CREATE DATABASE IF NOT EXISTS misa_database01
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE misa_database01;

-- Neu chua co bang thi tao moi day du cot
CREATE TABLE IF NOT EXISTS Employees (
    EmployeeId      CHAR(36)       NOT NULL,
    EmployeeCode    VARCHAR(20)    NOT NULL,
    EmployeeName    VARCHAR(100)   NOT NULL,
    Gender          INT            NOT NULL,
    Age             INT            NOT NULL,
    Email           VARCHAR(255)   NOT NULL,
    Phone           VARCHAR(20)    NULL,
    Birthday        DATETIME       NULL,
    Source          VARCHAR(100)   NULL,
    HrInCharge      VARCHAR(100)   NULL,
    Collaborator    VARCHAR(100)   NULL,
    Country         VARCHAR(100)   NULL,
    City            VARCHAR(100)   NULL,
    Ward            VARCHAR(100)   NULL,
    Address         VARCHAR(255)   NULL,
    Educations      LONGTEXT       NULL, -- JSON string
    ApplyDate       DATETIME       NULL,
    LatestWorkplace VARCHAR(255)   NULL,
    Experiences     LONGTEXT       NULL, -- JSON string
    Status          VARCHAR(100)   NULL,
    ReferrerName    VARCHAR(100)   NULL,
    AvatarColor     VARCHAR(20)    NULL,
    Rating          INT            NULL,
    CreatedBy       VARCHAR(100)   NULL,
    CreatedDate     DATETIME       NULL,
    ModifiedBy      INT            NULL,
    ModifiedDate    DATETIME       NULL,
    PRIMARY KEY (EmployeeId),
    UNIQUE KEY UK_Employees_EmployeeCode (EmployeeCode)
);

-- Neu bang da ton tai theo schema cu thi bo sung cot thieu
-- (Tuong thich MySQL cu: khong dung ADD COLUMN IF NOT EXISTS)
DELIMITER $$
DROP PROCEDURE IF EXISTS AddColumnIfMissing $$
CREATE PROCEDURE AddColumnIfMissing(
    IN p_table_name VARCHAR(64),
    IN p_column_name VARCHAR(64),
    IN p_column_definition VARCHAR(255)
)
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = p_table_name
          AND COLUMN_NAME = p_column_name
    ) THEN
        SET @sql = CONCAT(
            'ALTER TABLE `', p_table_name, '` ADD COLUMN `',
            p_column_name, '` ', p_column_definition
        );
        PREPARE stmt FROM @sql;
        EXECUTE stmt;
        DEALLOCATE PREPARE stmt;
    END IF;
END $$
DELIMITER ;

CALL AddColumnIfMissing('Employees', 'Phone', 'VARCHAR(20) NULL');
CALL AddColumnIfMissing('Employees', 'Birthday', 'DATETIME NULL');
CALL AddColumnIfMissing('Employees', 'Source', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'HrInCharge', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'Collaborator', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'Country', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'City', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'Ward', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'Address', 'VARCHAR(255) NULL');
CALL AddColumnIfMissing('Employees', 'Educations', 'LONGTEXT NULL');
CALL AddColumnIfMissing('Employees', 'ApplyDate', 'DATETIME NULL');
CALL AddColumnIfMissing('Employees', 'LatestWorkplace', 'VARCHAR(255) NULL');
CALL AddColumnIfMissing('Employees', 'Experiences', 'LONGTEXT NULL');
CALL AddColumnIfMissing('Employees', 'Status', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'ReferrerName', 'VARCHAR(100) NULL');
CALL AddColumnIfMissing('Employees', 'AvatarColor', 'VARCHAR(20) NULL');
CALL AddColumnIfMissing('Employees', 'Rating', 'INT NULL');

DROP PROCEDURE IF EXISTS AddColumnIfMissing;

