CREATE DATABASE QuanLyNhanSu;
GO
USE QuanLyNhanSu;
GO

CREATE TABLE Department (
    DeptId    INT IDENTITY(1,1) PRIMARY KEY,
    DeptName NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Employee (
    EmpId      INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName   NVARCHAR(50) NOT NULL,
    Gender     NVARCHAR(10) NULL,
    Birthday   DATE          NULL,
    Address    NVARCHAR(200) NULL,
    DeptId     INT           NOT NULL,
    CONSTRAINT FK_Employee_Department
        FOREIGN KEY (DeptId) REFERENCES Department(DeptId)
);
GO

-- Dữ liệu mẫu
INSERT INTO Department (DeptName) VALUES
    (N'Phòng Kỹ thuật'),
    (N'Phòng Kinh doanh'),
    (N'Phòng Nhân sự');
GO

INSERT INTO Employee (FirstName, LastName, Gender, Birthday, Address, DeptId) VALUES
    (N'An',    N'Nguyễn Văn', N'Nam', '1995-03-12', N'12 Lê Lợi, Huế',     1),
    (N'Bình',  N'Trần Thị',   N'Nữ',  '1997-07-20', N'45 Hùng Vương, Huế',  2),
    (N'Cường', N'Lê Văn',     N'Nam', '1993-11-05', N'8 Nguyễn Huệ, Huế',  1),
    (N'Dung',  N'Phạm Thị',   N'Nữ',  '1998-01-30', N'23 Bà Triệu, Huế',   3);
GO
