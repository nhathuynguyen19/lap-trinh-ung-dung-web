-- =====================================================================
-- Database/SeedBookDemo.sql — dữ liệu mẫu phong phú cho LibraryManagementDB
-- Idempotent: chạy lại nhiều lần không tạo trùng (khóa tự nhiên + ON CONFLICT).
-- Không xóa/sửa dữ liệu người dùng; chỉ bổ sung dữ liệu mẫu còn thiếu.
-- Ảnh bìa mẫu: Open Library (openlibrary.org), lưu URL, không tải file về.
-- Chạy (Windows PowerShell, sau khi đã tạo schema):
--   psql -h localhost -p 5432 -U postgres -d LibraryManagementDB -v ON_ERROR_STOP=1 -f Database\SeedBookDemo.sql
-- Tài khoản nhân viên mẫu: employee@example.com / Employee@123 (mật khẩu lưu dạng băm PBKDF2).
-- =====================================================================
\set ON_ERROR_STOP on
BEGIN;

-- 1. Ngôn ngữ -----------------------------------------------------------------
INSERT INTO public."Languages" ("LanguageCode", "LanguageName", "IsActive") VALUES
    ('vi', 'Tiếng Việt', true), ('en', 'English', true), ('ja', '日本語 (Tiếng Nhật)', true),
    ('ko', '한국어 (Tiếng Hàn)', true), ('zh', '中文 (Tiếng Trung)', true), ('fr', 'Français (Tiếng Pháp)', true)
ON CONFLICT ("LanguageCode") DO NOTHING;

-- 2. Nhà xuất bản --------------------------------------------------------------
INSERT INTO public."Publishers" ("PublisherName", "Address", "Phone", "Email", "Website", "IsActive")
SELECT v.n, v.a, v.p, v.e, v.w, true FROM (VALUES
    ('Manning Publications', 'Shelter Island, NY, USA', NULL, NULL, 'https://www.manning.com'),
    ('O''Reilly Media', 'Sebastopol, CA, USA', NULL, NULL, 'https://www.oreilly.com'),
    ('Pearson', 'London, UK', NULL, NULL, 'https://www.pearson.com'),
    ('The MIT Press', 'Cambridge, MA, USA', NULL, NULL, 'https://mitpress.mit.edu'),
    ('Crown Business', 'New York, NY, USA', NULL, NULL, 'https://www.penguinrandomhouse.com'),
    ('Springer', 'Berlin, Đức', NULL, NULL, 'https://www.springer.com'),
    ('Wiley', 'Hoboken, NJ, USA', NULL, NULL, 'https://www.wiley.com'),
    ('NXB Trẻ', '161B Lý Chính Thắng, Quận 3, TP. Hồ Chí Minh', '02839316289', 'hopthubandoc@nxbtre.com.vn', 'https://nxbtre.com.vn'),
    ('NXB Kim Đồng', '55 Quang Trung, Hà Nội', '02439434730', NULL, 'https://nxbkimdong.com.vn'),
    ('NXB Văn Học', '18 Nguyễn Trường Tộ, Hà Nội', '02438222135', NULL, NULL),
    ('NXB Dân Trí', '9 Ngõ 26 Hoàng Quốc Việt, Hà Nội', '02437916029', NULL, NULL),
    ('NXB Tổng Hợp TP.HCM', '62 Nguyễn Thị Minh Khai, Quận 1, TP. Hồ Chí Minh', '02838225340', NULL, NULL),
    ('NXB Giáo Dục Việt Nam', '81 Trần Hưng Đạo, Hà Nội', '02438220801', NULL, 'https://nxbgd.vn')
) AS v(n, a, p, e, w)
WHERE NOT EXISTS (SELECT 1 FROM public."Publishers" x WHERE x."PublisherName" = v.n);

-- 3. Tác giả -------------------------------------------------------------------
INSERT INTO public."Authors" ("AuthorName", "Biography", "BirthDate", "DeathDate", "IsActive")
SELECT v.n, v.b, v.bd::date, v.dd::date, true FROM (VALUES
    ('Andrew Lock', 'Kỹ sư phần mềm, tác giả sách ASP.NET Core.', NULL, NULL),
    ('Regina Obe', 'Chuyên gia PostgreSQL, đồng sáng lập BostonGIS.', NULL, NULL),
    ('Leo Hsu', 'Chuyên gia cơ sở dữ liệu PostgreSQL.', NULL, NULL),
    ('Robert C. Martin', 'Kỹ sư phần mềm, tác giả Clean Code và Clean Architecture.', '1952-12-05', NULL),
    ('Thomas H. Cormen', 'Giáo sư khoa học máy tính tại Dartmouth.', '1956-05-19', NULL),
    ('Charles E. Leiserson', 'Giáo sư khoa học máy tính tại MIT.', '1953-11-10', NULL),
    ('Ronald L. Rivest', 'Giáo sư khoa học máy tính tại MIT, đồng phát minh RSA.', '1947-05-06', NULL),
    ('Clifford Stein', 'Giáo sư khoa học máy tính tại Columbia.', NULL, NULL),
    ('Eric Ries', 'Doanh nhân, tác giả The Lean Startup.', '1978-09-22', NULL),
    ('Martin Kleppmann', 'Nhà nghiên cứu hệ thống phân tán tại Cambridge.', NULL, NULL),
    ('Roberto Ierusalimschy', 'Giáo sư tại PUC-Rio, trưởng nhóm phát triển Lua.', NULL, NULL),
    ('Martin Fowler', 'Kỹ sư phần mềm, tác giả Refactoring.', '1963-12-18', NULL),
    ('Andrew Hunt', 'Đồng tác giả The Pragmatic Programmer.', NULL, NULL),
    ('David Thomas', 'Đồng tác giả The Pragmatic Programmer.', NULL, NULL),
    ('Eric Freeman', 'Đồng tác giả Head First Design Patterns.', NULL, NULL),
    ('Elisabeth Robson', 'Đồng tác giả Head First Design Patterns.', NULL, NULL),
    ('Nguyễn Nhật Ánh', 'Nhà văn Việt Nam, nổi tiếng với truyện tuổi học trò.', '1955-05-07', NULL),
    ('Tô Hoài', 'Nhà văn Việt Nam, tác giả Dế Mèn phiêu lưu ký.', '1920-09-27', '2014-07-06'),
    ('Nam Cao', 'Nhà văn hiện thực phê phán Việt Nam.', '1915-10-29', '1951-11-30'),
    ('Vũ Trọng Phụng', 'Nhà văn, nhà báo Việt Nam.', '1912-10-20', '1939-10-13'),
    ('Haruki Murakami', 'Nhà văn Nhật Bản đương đại.', '1949-01-12', NULL),
    ('J.K. Rowling', 'Nhà văn Anh, tác giả Harry Potter.', '1965-07-31', NULL),
    ('George Orwell', 'Nhà văn Anh, tác giả 1984.', '1903-06-25', '1950-01-21'),
    ('Yuval Noah Harari', 'Sử gia Israel, tác giả Sapiens.', '1976-02-24', NULL),
    ('Dale Carnegie', 'Tác giả Đắc nhân tâm.', '1888-11-24', '1955-11-01')
) AS v(n, b, bd, dd)
WHERE NOT EXISTS (SELECT 1 FROM public."Authors" x WHERE x."AuthorName" = v.n);

-- 4. Thể loại (cha trước, con sau) ----------------------------------------------
INSERT INTO public."Categories" ("CategoryName", "ParentCategoryId", "Description", "IsActive")
SELECT v.n, NULL, v.d, true FROM (VALUES
    ('Công nghệ thông tin', 'Lập trình, dữ liệu và hệ thống phần mềm.'),
    ('Kinh tế - Kinh doanh', 'Khởi nghiệp, quản trị và marketing.'),
    ('Văn học', 'Tác phẩm văn học trong và ngoài nước.'),
    ('Kỹ năng sống', 'Giao tiếp, phát triển bản thân.'),
    ('Lịch sử', 'Lịch sử nhân loại và Việt Nam.'),
    ('Thiếu nhi', 'Sách cho độc giả nhỏ tuổi.'),
    ('Ngoại ngữ', 'Giáo trình và tài liệu ngoại ngữ.')
) AS v(n, d)
WHERE NOT EXISTS (SELECT 1 FROM public."Categories" x WHERE x."CategoryName" = v.n);

INSERT INTO public."Categories" ("CategoryName", "ParentCategoryId", "Description", "IsActive")
SELECT v.n, p."CategoryId", v.d, true FROM (VALUES
    ('Lập trình', 'Công nghệ thông tin', 'Ngôn ngữ và kỹ thuật lập trình.'),
    ('Cơ sở dữ liệu', 'Công nghệ thông tin', 'Thiết kế và quản trị cơ sở dữ liệu.'),
    ('Thuật toán', 'Công nghệ thông tin', 'Thuật toán và cấu trúc dữ liệu.'),
    ('Kiến trúc phần mềm', 'Công nghệ thông tin', 'Thiết kế hệ thống và mã nguồn sạch.'),
    ('Khởi nghiệp', 'Kinh tế - Kinh doanh', 'Xây dựng sản phẩm và doanh nghiệp mới.'),
    ('Văn học Việt Nam', 'Văn học', 'Tác phẩm của tác giả Việt Nam.'),
    ('Văn học nước ngoài', 'Văn học', 'Tác phẩm dịch từ nước ngoài.')
) AS v(n, pn, d)
JOIN public."Categories" p ON p."CategoryName" = v.pn
WHERE NOT EXISTS (SELECT 1 FROM public."Categories" x WHERE x."CategoryName" = v.n);

-- 5. Loại độc giả ---------------------------------------------------------------
INSERT INTO public."MemberTypes" ("TypeName", "MaxActiveLoans", "LoanPeriodDays", "MaxRenewals", "IsActive") VALUES
    ('Sinh viên', 3, 14, 1, true), ('Học sinh', 2, 7, 1, true),
    ('Giảng viên', 5, 30, 2, true), ('Bạn đọc thường', 3, 14, 1, true),
    ('Thành viên ưu tiên', 7, 30, 3, true)
ON CONFLICT ("TypeName") DO NOTHING;

-- 6. Nơi lưu trữ ----------------------------------------------------------------
INSERT INTO public."Locations" ("LocationCode", "LocationName", "Floor", "Room", "Shelf", "Description", "IsActive")
SELECT v.c, v.n, v.f, v.r, v.s, v.d, true FROM (VALUES
    ('A1-01', 'Kệ A1-01', '1', 'Phòng đọc 1', 'A1', 'Sách công nghệ thông tin'),
    ('A1-02', 'Kệ A1-02', '1', 'Phòng đọc 1', 'A1', 'Sách lập trình'),
    ('A2-01', 'Kệ A2-01', '1', 'Phòng đọc 1', 'A2', 'Sách cơ sở dữ liệu'),
    ('A2-02', 'Kệ A2-02', '1', 'Phòng đọc 1', 'A2', 'Sách thuật toán'),
    ('B1-01', 'Kệ B1-01', '2', 'Phòng đọc 2', 'B1', 'Văn học Việt Nam'),
    ('B1-02', 'Kệ B1-02', '2', 'Phòng đọc 2', 'B1', 'Văn học nước ngoài'),
    ('B2-01', 'Kệ B2-01', '2', 'Phòng đọc 2', 'B2', 'Kinh tế - khởi nghiệp'),
    ('B2-02', 'Kệ B2-02', '2', 'Phòng đọc 2', 'B2', 'Kỹ năng sống'),
    ('C1-01', 'Kệ C1-01', '3', 'Phòng thiếu nhi', 'C1', 'Sách thiếu nhi'),
    ('C1-02', 'Kệ C1-02', '3', 'Phòng thiếu nhi', 'C1', 'Truyện tranh và truyện dài'),
    ('C2-01', 'Kệ C2-01', '3', 'Phòng ngoại ngữ', 'C2', 'Giáo trình ngoại ngữ'),
    ('KHO-01', 'Kho lưu trữ', 'Tầng hầm', 'Kho', 'K1', 'Sách ít lưu thông')
) AS v(c, n, f, r, s, d)
ON CONFLICT ("LocationCode") DO NOTHING;

-- 7. Nhân viên (mật khẩu mẫu Employee@123, lưu dạng băm PBKDF2-SHA256) -----------
INSERT INTO public."Employees" ("FirstName", "LastName", "DateOfBirth", "Email", "Phone", "Address", "Password", "IsWorking")
SELECT v.fn, v.ln, v.dob::date, v.e, v.p, 'Huế', 'pbkdf2-sha256$100000$U0xpYkRlbW9TYWx0MTIzNA==$MnFLPQVkQeZOc63Mg7ac6dpVgjV/dDNFIeZQtD19nNI=', v.w
FROM (VALUES
    ('Demo', 'Nhân Viên', '1995-01-01', 'employee@example.com', '0900000000', true),
    ('An', 'Nguyễn Văn', '1990-03-15', 'an.nguyen@example.com', '0901000001', true),
    ('Bình', 'Trần Thị', '1992-07-20', 'binh.tran@example.com', '0901000002', true),
    ('Cường', 'Lê Hoàng', '1988-11-02', 'cuong.le@example.com', '0901000003', true),
    ('Dung', 'Phạm Thu', '1996-05-25', 'dung.pham@example.com', '0901000004', true),
    ('Huy', 'Nguyễn Đình Nhật', '2005-01-10', 'huy.nguyen@example.com', '0901000005', true),
    ('Lan', 'Hoàng Thị', '1994-09-09', 'lan.hoang@example.com', '0901000006', true),
    ('Minh', 'Võ Quang', '1991-12-30', 'minh.vo@example.com', '0901000007', false)
) AS v(fn, ln, dob, e, p, w)
WHERE NOT EXISTS (SELECT 1 FROM public."Employees" x WHERE LOWER(x."Email") = LOWER(v.e));

-- 8. Đầu sách (7 sách thật có ảnh bìa Open Library + sách văn học/kỹ thuật) -------
INSERT INTO public."Books" ("ISBN", "Title", "Subtitle", "PublisherId", "LanguageId",
    "PublicationYear", "Edition", "Description", "PageCount", "CoverImagePath", "IsActive")
SELECT v.isbn, v.t, v.st,
    (SELECT "PublisherId" FROM public."Publishers" WHERE "PublisherName" = v.pub LIMIT 1),
    (SELECT "LanguageId" FROM public."Languages" WHERE "LanguageCode" = v.lang LIMIT 1),
    v.yr, v.ed, v.des, v.pg, v.cov, true
FROM (VALUES
    ('9781633438620', 'ASP.NET Core in Action', 'Third Edition', 'Manning Publications', 'en', 2024, '3rd', 'Xây dựng ứng dụng web với ASP.NET Core.', 900, 'https://covers.openlibrary.org/b/id/13344191-L.jpg'),
    ('9781449326333', 'PostgreSQL: Up and Running', 'A Practical Guide to the Advanced Open Source Database', 'O''Reilly Media', 'en', 2012, '1st', 'Hướng dẫn thực hành PostgreSQL.', 230, 'https://covers.openlibrary.org/b/id/8708196-L.jpg'),
    ('9780134494166', 'Clean Architecture', 'A Craftsman''s Guide to Software Structure and Design', 'Pearson', 'en', 2017, '1st', 'Nguyên tắc kiến trúc phần mềm bền vững.', 432, 'https://covers.openlibrary.org/b/id/8510059-L.jpg'),
    ('9780262046305', 'Introduction to Algorithms', 'Fourth Edition', 'The MIT Press', 'en', 2022, '4th', 'Giáo trình thuật toán kinh điển CLRS.', 1312, 'https://covers.openlibrary.org/b/id/13768952-L.jpg'),
    ('9780307887894', 'The Lean Startup', 'How Today''s Entrepreneurs Use Continuous Innovation', 'Crown Business', 'en', 2011, '1st', 'Phương pháp khởi nghiệp tinh gọn.', 336, 'https://covers.openlibrary.org/b/id/7104760-L.jpg'),
    ('9781449373320', 'Designing Data-Intensive Applications', 'The Big Ideas Behind Reliable, Scalable, and Maintainable Systems', 'O''Reilly Media', 'en', 2017, '1st', 'Thiết kế hệ thống dữ liệu lớn tin cậy và mở rộng.', 616, 'https://covers.openlibrary.org/b/id/8434671-L.jpg'),
    ('9788590379867', 'Programming in Lua', 'Fourth Edition', 'Wiley', 'en', 2016, '4th', 'Lập trình với ngôn ngữ Lua.', 350, 'https://covers.openlibrary.org/b/id/9372924-L.jpg'),
    ('9780132350884', 'Clean Code', 'A Handbook of Agile Software Craftsmanship', 'Pearson', 'en', 2008, '1st', 'Viết mã nguồn sạch và dễ bảo trì.', 464, NULL),
    ('9780135957059', 'The Pragmatic Programmer', 'Your Journey to Mastery', 'Pearson', 'en', 2019, '2nd', 'Kỹ năng nghề lập trình thực dụng.', 352, NULL),
    ('9780134757599', 'Refactoring', 'Improving the Design of Existing Code', 'Pearson', 'en', 2018, '2nd', 'Cải tiến thiết kế mã nguồn hiện có.', 448, NULL),
    ('9781492078005', 'Head First Design Patterns', 'Building Extensible and Maintainable Object-Oriented Software', 'O''Reilly Media', 'en', 2020, '2nd', 'Mẫu thiết kế hướng đối tượng dễ hiểu.', 672, NULL),
    (NULL, 'Dế Mèn phiêu lưu ký', NULL, 'NXB Kim Đồng', 'vi', 1941, NULL, 'Truyện thiếu nhi kinh điển của Tô Hoài.', 200, NULL),
    (NULL, 'Cho tôi xin một vé đi tuổi thơ', NULL, 'NXB Trẻ', 'vi', 2008, NULL, 'Truyện dài của Nguyễn Nhật Ánh.', 208, NULL),
    (NULL, 'Chí Phèo', NULL, 'NXB Văn Học', 'vi', 1941, NULL, 'Truyện ngắn hiện thực của Nam Cao.', 120, NULL),
    (NULL, 'Số Đỏ', NULL, 'NXB Văn Học', 'vi', 1936, NULL, 'Tiểu thuyết trào phúng của Vũ Trọng Phụng.', 240, NULL),
    (NULL, '1984', NULL, 'NXB Trẻ', 'vi', 2020, NULL, 'Tiểu thuyết phản địa đàng của George Orwell (bản dịch).', 328, NULL),
    (NULL, 'Harry Potter và Hòn đá Phù thủy', NULL, 'NXB Trẻ', 'vi', 2017, NULL, 'Tập đầu bộ truyện Harry Potter (bản dịch).', 360, NULL),
    (NULL, 'Rừng Na Uy', NULL, 'NXB Trẻ', 'vi', 2019, NULL, 'Tiểu thuyết của Haruki Murakami (bản dịch).', 424, NULL),
    (NULL, 'Sapiens: Lược sử loài người', NULL, 'NXB Dân Trí', 'vi', 2017, NULL, 'Lịch sử loài người của Yuval Noah Harari (bản dịch).', 552, NULL),
    (NULL, 'Đắc nhân tâm', NULL, 'NXB Tổng Hợp TP.HCM', 'vi', 2016, NULL, 'Nghệ thuật giao tiếp của Dale Carnegie (bản dịch).', 320, NULL)
) AS v(isbn, t, st, pub, lang, yr, ed, des, pg, cov)
WHERE NOT EXISTS (SELECT 1 FROM public."Books" x
                  WHERE x."Title" = v.t OR (v.isbn IS NOT NULL AND x."ISBN" = v.isbn));

-- Bổ sung ảnh bìa cho sách thật nếu bản ghi cũ chưa có (không ghi đè ảnh người dùng tải).
UPDATE public."Books" b SET "CoverImagePath" = v.cov, "UpdatedAt" = LOCALTIMESTAMP(0)
FROM (VALUES
    ('9781633438620', 'https://covers.openlibrary.org/b/id/13344191-L.jpg'),
    ('9781449326333', 'https://covers.openlibrary.org/b/id/8708196-L.jpg'),
    ('9780134494166', 'https://covers.openlibrary.org/b/id/8510059-L.jpg'),
    ('9780262046305', 'https://covers.openlibrary.org/b/id/13768952-L.jpg'),
    ('9780307887894', 'https://covers.openlibrary.org/b/id/7104760-L.jpg'),
    ('9781449373320', 'https://covers.openlibrary.org/b/id/8434671-L.jpg'),
    ('9788590379867', 'https://covers.openlibrary.org/b/id/9372924-L.jpg')
) AS v(isbn, cov)
WHERE b."ISBN" = v.isbn AND (b."CoverImagePath" IS NULL OR b."CoverImagePath" = '');

-- 9. Liên kết sách - tác giả ------------------------------------------------------
INSERT INTO public."BookAuthors" ("BookId", "AuthorId", "AuthorOrder", "Contribution")
SELECT b."BookId", a."AuthorId", v.o, 'Tác giả'
FROM (VALUES
    ('ASP.NET Core in Action', 'Andrew Lock', 1), ('PostgreSQL: Up and Running', 'Regina Obe', 1),
    ('PostgreSQL: Up and Running', 'Leo Hsu', 2), ('Clean Architecture', 'Robert C. Martin', 1),
    ('Introduction to Algorithms', 'Thomas H. Cormen', 1), ('Introduction to Algorithms', 'Charles E. Leiserson', 2),
    ('Introduction to Algorithms', 'Ronald L. Rivest', 3), ('Introduction to Algorithms', 'Clifford Stein', 4),
    ('The Lean Startup', 'Eric Ries', 1), ('Designing Data-Intensive Applications', 'Martin Kleppmann', 1),
    ('Programming in Lua', 'Roberto Ierusalimschy', 1), ('Clean Code', 'Robert C. Martin', 1),
    ('The Pragmatic Programmer', 'Andrew Hunt', 1), ('The Pragmatic Programmer', 'David Thomas', 2),
    ('Refactoring', 'Martin Fowler', 1), ('Head First Design Patterns', 'Eric Freeman', 1),
    ('Head First Design Patterns', 'Elisabeth Robson', 2), ('Dế Mèn phiêu lưu ký', 'Tô Hoài', 1),
    ('Cho tôi xin một vé đi tuổi thơ', 'Nguyễn Nhật Ánh', 1), ('Chí Phèo', 'Nam Cao', 1),
    ('Số Đỏ', 'Vũ Trọng Phụng', 1), ('1984', 'George Orwell', 1),
    ('Harry Potter và Hòn đá Phù thủy', 'J.K. Rowling', 1), ('Rừng Na Uy', 'Haruki Murakami', 1),
    ('Sapiens: Lược sử loài người', 'Yuval Noah Harari', 1), ('Đắc nhân tâm', 'Dale Carnegie', 1)
) AS v(t, an, o)
JOIN public."Books" b ON b."Title" = v.t
JOIN public."Authors" a ON a."AuthorName" = v.an
ON CONFLICT ("BookId", "AuthorId") DO NOTHING;

-- 10. Liên kết sách - thể loại ----------------------------------------------------
INSERT INTO public."BookCategories" ("BookId", "CategoryId")
SELECT b."BookId", c."CategoryId"
FROM (VALUES
    ('ASP.NET Core in Action', 'Lập trình'), ('PostgreSQL: Up and Running', 'Cơ sở dữ liệu'),
    ('Clean Architecture', 'Kiến trúc phần mềm'), ('Introduction to Algorithms', 'Thuật toán'),
    ('The Lean Startup', 'Khởi nghiệp'), ('Designing Data-Intensive Applications', 'Cơ sở dữ liệu'),
    ('Designing Data-Intensive Applications', 'Kiến trúc phần mềm'), ('Programming in Lua', 'Lập trình'),
    ('Clean Code', 'Kiến trúc phần mềm'), ('The Pragmatic Programmer', 'Lập trình'),
    ('Refactoring', 'Kiến trúc phần mềm'), ('Head First Design Patterns', 'Kiến trúc phần mềm'),
    ('Dế Mèn phiêu lưu ký', 'Thiếu nhi'), ('Dế Mèn phiêu lưu ký', 'Văn học Việt Nam'),
    ('Cho tôi xin một vé đi tuổi thơ', 'Văn học Việt Nam'), ('Chí Phèo', 'Văn học Việt Nam'),
    ('Số Đỏ', 'Văn học Việt Nam'), ('1984', 'Văn học nước ngoài'),
    ('Harry Potter và Hòn đá Phù thủy', 'Thiếu nhi'), ('Harry Potter và Hòn đá Phù thủy', 'Văn học nước ngoài'),
    ('Rừng Na Uy', 'Văn học nước ngoài'), ('Sapiens: Lược sử loài người', 'Lịch sử'),
    ('Đắc nhân tâm', 'Kỹ năng sống')
) AS v(t, cn)
JOIN public."Books" b ON b."Title" = v.t
JOIN public."Categories" c ON c."CategoryName" = v.cn
ON CONFLICT ("BookId", "CategoryId") DO NOTHING;

-- 11. Bản sao sách: 3-5 bản mỗi đầu sách, mã vạch ổn định, vị trí luân phiên ------
INSERT INTO public."BookCopies" ("BookId", "Barcode", "LocationId", "AcquisitionDate",
    "AcquisitionPrice", "CopyCondition", "CopyStatus", "Notes")
SELECT b."BookId",
    'SLIB-' || upper(substr(md5(b."Title"), 1, 6)) || '-' || g.n,
    l."LocationId",
    DATE '2025-01-15' + ((abs(hashtext(b."Title")) % 300) + g.n * 7),
    60000 + (abs(hashtext(b."Title")) % 40) * 10000,
    (ARRAY['New', 'Good', 'Good', 'Fair', 'Good'])[g.n],
    'Available', 'Bản sao mẫu ' || g.n
FROM public."Books" b
CROSS JOIN LATERAL generate_series(1, 3 + (abs(hashtext(b."Title")) % 3)) AS g(n)
JOIN LATERAL (
    SELECT "LocationId" FROM (
        SELECT "LocationId", row_number() OVER (ORDER BY "LocationCode") AS rn
        FROM public."Locations") s
    WHERE s.rn = 1 + ((abs(hashtext(b."Title")) + g.n) % 12)
) l ON true
WHERE b."Title" IN ('ASP.NET Core in Action', 'PostgreSQL: Up and Running', 'Clean Architecture',
    'Introduction to Algorithms', 'The Lean Startup', 'Designing Data-Intensive Applications',
    'Programming in Lua', 'Clean Code', 'The Pragmatic Programmer', 'Refactoring',
    'Head First Design Patterns', 'Dế Mèn phiêu lưu ký', 'Cho tôi xin một vé đi tuổi thơ',
    'Chí Phèo', 'Số Đỏ', '1984', 'Harry Potter và Hòn đá Phù thủy', 'Rừng Na Uy',
    'Sapiens: Lược sử loài người', 'Đắc nhân tâm')
ON CONFLICT ("Barcode") DO NOTHING;

-- 12. Độc giả: 30 người, mã DG001-DG030 -------------------------------------------
INSERT INTO public."Members" ("MemberCode", "MemberTypeId", "FullName", "DateOfBirth", "Gender",
    "Email", "Phone", "Address", "Organization", "RegisteredAt", "ExpiredAt", "MemberStatus", "Notes")
SELECT 'DG' || lpad(g.n::text, 3, '0'),
    (SELECT "MemberTypeId" FROM public."MemberTypes"
     WHERE "TypeName" = (ARRAY['Sinh viên', 'Sinh viên', 'Bạn đọc thường', 'Giảng viên', 'Học sinh', 'Thành viên ưu tiên'])[1 + (g.n % 6)]),
    (ARRAY['Nguyễn Văn An', 'Trần Thị Bình', 'Lê Hoàng Cường', 'Phạm Thu Dung', 'Hoàng Minh Đức',
           'Vũ Thanh Hà', 'Đặng Quốc Huy', 'Bùi Ngọc Lan', 'Đỗ Văn Long', 'Hồ Thị Mai',
           'Ngô Đức Nam', 'Dương Thu Nga', 'Lý Văn Phong', 'Trịnh Thị Quỳnh', 'Phan Văn Sơn',
           'Chu Thị Thảo', 'Tạ Minh Tuấn', 'Lưu Ngọc Uyên', 'Đinh Văn Việt', 'Cao Thị Xuân',
           'Trương Quốc Bảo', 'Lâm Thị Cẩm', 'Tôn Văn Dũng', 'Kiều Thị Hạnh', 'Mai Văn Khánh',
           'Tăng Thị Linh', 'Sầm Văn Mạnh', 'Ông Thị Ngọc', 'Thái Văn Phú', 'La Thị Quyên'])[g.n],
    DATE '1990-01-01' + (g.n * 137 % 9000),
    (ARRAY['Male', 'Female'])[1 + (g.n % 2)],
    'docgia' || lpad(g.n::text, 3, '0') || '@example.com',
    '0912' || lpad((100000 + g.n)::text, 6, '0'),
    'Huế',
    (ARRAY['Đại học Khoa học Huế', 'Đại học Sư phạm Huế', 'THPT Quốc Học Huế', 'Công ty phần mềm Huế'])[1 + (g.n % 4)],
    (CURRENT_DATE - (400 - g.n * 5))::timestamp,
    CURRENT_DATE + (CASE WHEN g.n IN (28, 29) THEN -30 ELSE 365 END),
    (CASE WHEN g.n = 27 THEN 'Suspended' WHEN g.n IN (28, 29) THEN 'Expired' ELSE 'Active' END),
    'Độc giả mẫu'
FROM generate_series(1, 30) AS g(n)
ON CONFLICT ("MemberCode") DO NOTHING;

-- 13. Phiếu mượn: đang mượn, đến hạn hôm nay, quá hạn, đã trả đúng/trễ hạn --------
INSERT INTO public."Loans" ("LoanCode", "MemberId", "EmployeeId", "BorrowedAt", "LoanStatus", "Notes")
SELECT v.code, m."MemberId", e."EmployeeId",
    (CURRENT_DATE + v.bo)::timestamp + TIME '09:00', v.st, 'Phiếu mẫu'
FROM (VALUES
    ('PM20260001', 'DG001', 'employee@example.com', -14, 'Active'), ('PM20260002', 'DG002', 'an.nguyen@example.com', -20, 'Active'),
    ('PM20260003', 'DG003', 'binh.tran@example.com', -25, 'Active'), ('PM20260004', 'DG004', 'cuong.le@example.com', -3, 'Active'),
    ('PM20260005', 'DG005', 'dung.pham@example.com', -7, 'Active'), ('PM20260006', 'DG006', 'employee@example.com', -14, 'Active'),
    ('PM20260007', 'DG007', 'an.nguyen@example.com', -30, 'Active'), ('PM20260008', 'DG008', 'binh.tran@example.com', -1, 'Active'),
    ('PM20260009', 'DG009', 'cuong.le@example.com', -10, 'Active'), ('PM20260010', 'DG010', 'dung.pham@example.com', -18, 'Active'),
    ('PM20260011', 'DG011', 'employee@example.com', -40, 'Completed'), ('PM20260012', 'DG012', 'an.nguyen@example.com', -50, 'Completed'),
    ('PM20260013', 'DG013', 'binh.tran@example.com', -35, 'Completed'), ('PM20260014', 'DG014', 'cuong.le@example.com', -60, 'Completed'),
    ('PM20260015', 'DG001', 'dung.pham@example.com', -45, 'Completed'), ('PM20260016', 'DG015', 'employee@example.com', -28, 'Completed'),
    ('PM20260017', 'DG016', 'an.nguyen@example.com', -5, 'Active'), ('PM20260018', 'DG017', 'binh.tran@example.com', -16, 'Active'),
    ('PM20260019', 'DG018', 'cuong.le@example.com', -70, 'Completed'), ('PM20260020', 'DG019', 'dung.pham@example.com', -2, 'Active')
) AS v(code, mc, ee, bo, st)
JOIN public."Members" m ON m."MemberCode" = v.mc
JOIN public."Employees" e ON LOWER(e."Email") = v.ee
ON CONFLICT ("LoanCode") DO NOTHING;

-- Chi tiết phiếu: chọn bản sao mẫu theo thứ tự mã vạch ổn định.
INSERT INTO public."LoanItems" ("LoanId", "BookCopyId", "DueAt", "ReturnedAt", "ItemStatus", "ReturnCondition", "Notes")
SELECT lo."LoanId", cp."BookCopyId",
    (CURRENT_DATE + v.due)::timestamp + TIME '17:00',
    CASE WHEN v.ret IS NULL THEN NULL ELSE (CURRENT_DATE + v.ret)::timestamp + TIME '10:00' END,
    CASE WHEN v.ret IS NULL THEN 'Borrowed' ELSE 'Returned' END,
    CASE WHEN v.ret IS NULL THEN NULL ELSE 'Good' END, 'Chi tiết phiếu mẫu'
FROM (VALUES
    ('PM20260001', 1, 0, NULL), ('PM20260001', 21, 0, NULL), ('PM20260002', 2, -6, NULL),
    ('PM20260003', 3, -11, NULL), ('PM20260004', 4, 11, NULL), ('PM20260004', 22, 11, NULL),
    ('PM20260005', 5, 7, NULL), ('PM20260006', 6, 0, NULL), ('PM20260007', 7, -16, NULL),
    ('PM20260007', 23, -16, NULL), ('PM20260008', 8, 13, NULL), ('PM20260009', 9, 4, NULL),
    ('PM20260010', 10, -4, NULL), ('PM20260011', 11, -26, -27), ('PM20260012', 12, -36, -30),
    ('PM20260013', 13, -21, -21), ('PM20260014', 14, -46, -40), ('PM20260015', 15, -31, -32),
    ('PM20260016', 16, -14, -10), ('PM20260017', 17, 9, NULL), ('PM20260018', 18, -2, NULL),
    ('PM20260019', 19, -56, -57), ('PM20260020', 20, 12, NULL)
) AS v(code, seq, due, ret)
JOIN public."Loans" lo ON lo."LoanCode" = v.code
JOIN (SELECT "BookCopyId", row_number() OVER (ORDER BY "Barcode") AS rn
      FROM public."BookCopies" WHERE "Barcode" LIKE 'SLIB-%') cp ON cp.rn = v.seq
WHERE NOT EXISTS (SELECT 1 FROM public."LoanItems" x
                  WHERE x."LoanId" = lo."LoanId" AND x."BookCopyId" = cp."BookCopyId");

-- Đồng bộ trạng thái bản sao đang được mượn; vài bản sao thất lạc/rút khỏi lưu thông.
UPDATE public."BookCopies" c SET "CopyStatus" = 'OnLoan'
WHERE c."Barcode" LIKE 'SLIB-%' AND c."CopyStatus" = 'Available'
  AND EXISTS (SELECT 1 FROM public."LoanItems" i
              WHERE i."BookCopyId" = c."BookCopyId" AND i."ItemStatus" = 'Borrowed' AND i."ReturnedAt" IS NULL);

UPDATE public."BookCopies" c SET "CopyStatus" = v.st
FROM (SELECT "BookCopyId", row_number() OVER (ORDER BY "Barcode") AS rn
      FROM public."BookCopies" WHERE "Barcode" LIKE 'SLIB-%') s
JOIN (VALUES (70, 'Lost'), (71, 'Withdrawn'), (72, 'Reserved')) AS v(rn, st) ON v.rn = s.rn
WHERE c."BookCopyId" = s."BookCopyId" AND c."CopyStatus" = 'Available'
  AND NOT EXISTS (SELECT 1 FROM public."LoanItems" i WHERE i."BookCopyId" = c."BookCopyId");

-- 14. Tóm tắt số lượng ------------------------------------------------------------
SELECT 'Ngôn ngữ' AS muc, count(*) AS so_luong FROM public."Languages"
UNION ALL SELECT 'Nhà xuất bản', count(*) FROM public."Publishers"
UNION ALL SELECT 'Tác giả', count(*) FROM public."Authors"
UNION ALL SELECT 'Thể loại', count(*) FROM public."Categories"
UNION ALL SELECT 'Loại độc giả', count(*) FROM public."MemberTypes"
UNION ALL SELECT 'Nơi lưu trữ', count(*) FROM public."Locations"
UNION ALL SELECT 'Nhân viên', count(*) FROM public."Employees"
UNION ALL SELECT 'Đầu sách', count(*) FROM public."Books"
UNION ALL SELECT 'Sách có ảnh bìa', count(*) FROM public."Books" WHERE "CoverImagePath" IS NOT NULL AND "CoverImagePath" <> ''
UNION ALL SELECT 'Bản sao', count(*) FROM public."BookCopies"
UNION ALL SELECT 'Độc giả', count(*) FROM public."Members"
UNION ALL SELECT 'Phiếu mượn', count(*) FROM public."Loans"
UNION ALL SELECT 'Chi tiết phiếu', count(*) FROM public."LoanItems"
UNION ALL SELECT 'Đang mượn', count(*) FROM public."LoanItems" WHERE "ItemStatus" = 'Borrowed'
UNION ALL SELECT 'Quá hạn', count(*) FROM public."LoanItems" WHERE "ItemStatus" = 'Borrowed' AND "DueAt"::date < CURRENT_DATE
UNION ALL SELECT 'Đến hạn hôm nay', count(*) FROM public."LoanItems" WHERE "ItemStatus" = 'Borrowed' AND "DueAt"::date = CURRENT_DATE
ORDER BY muc;

COMMIT;
\echo Seed du lieu mau hoan tat.
