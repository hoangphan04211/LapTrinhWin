-- =========================
-- Bảng Employees
-- =========================
CREATE TABLE IF NOT EXISTS employees (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    BirthDay TEXT,
    UserName TEXT UNIQUE NOT NULL,
    Password TEXT NOT NULL,
    ActiveLogin INTEGER DEFAULT 0,
    Permit INTEGER DEFAULT 0
);

INSERT INTO employees (Id, FullName, BirthDay, UserName, Password, ActiveLogin, Permit) VALUES
('A001', 'Nguyễn Văn A1', '2002-01-20', 'nguyenvana1', '123456', 1, 1),
('A002', 'Nguyễn Văn A2', '2003-11-01', 'nguyenvana2', '123456', 1, 0),
('A003', 'Nguyễn Văn A3', '2003-10-02', 'nguyenvana3', '123456', 1, 0),
('A004', 'Nguyễn Văn A4', '2001-09-01', 'nguyenvana4', '123456', 1, 0),
('A005', 'Nguyễn Văn A5', '2000-08-01', 'nguyenvana5', '123456', 1, 1),
('A006', 'Nguyễn Văn A6', '2001-11-01', 'nguyenvana6', '123456', 1, 0),
('A007', 'Nguyễn Văn A7', '2002-05-01', 'nguyenvana7', '123456', 1, 1),
('A008', 'Nguyễn Văn A8', '2002-07-01', 'nguyenvana8', '123456', 1, 0);

-- =========================
-- Bảng Categories
-- =========================
CREATE TABLE IF NOT EXISTS categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CateName TEXT NOT NULL,
    Description TEXT,
    FileImg TEXT
);

INSERT INTO categories (CateName, Description, FileImg) VALUES
('Khoa học', 'Sách về khoa học tự nhiên và xã hội', ''),
('Văn học', 'Tiểu thuyết, truyện ngắn, thơ ca', ''),
('Công nghệ', 'Sách về lập trình, máy tính, công nghệ thông tin', ''),
('Kinh doanh', 'Sách về kinh tế, quản trị, marketing', '');

-- =========================
-- Bảng Publishers
-- =========================
CREATE TABLE IF NOT EXISTS publishers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Description TEXT,
    FileImg TEXT
);

INSERT INTO publishers (Name, Description, FileImg) VALUES
('NXB Giáo Dục', 'Nhà xuất bản chuyên sách giáo dục', ''),
('NXB Trẻ', 'Nhà xuất bản chuyên sách thiếu nhi và văn học', ''),
('NXB Khoa Học', 'Nhà xuất bản sách khoa học, công nghệ', '');

-- =========================
-- Bảng Books
-- =========================
CREATE TABLE IF NOT EXISTS books (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    CategoryId INTEGER NOT NULL,
    PublisherId INTEGER,
    Price REAL DEFAULT 0,
    FileImg TEXT
);

INSERT INTO books (Title, CategoryId, PublisherId, Price, FileImg) VALUES
('Vật lý đại cương', 1, 3, 150000, ''),
('Toán cao cấp', 1, 3, 120000, ''),
('Nhật ký Đặng Thùy Trâm', 2, 2, 80000, ''),
('Công nghệ lập trình C#', 3, 3, 200000, ''),
('Quản trị kinh doanh', 4, 1, 180000, '');
