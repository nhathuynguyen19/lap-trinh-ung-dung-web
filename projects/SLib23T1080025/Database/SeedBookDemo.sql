-- =====================================================================
-- Database/SeedBookDemo.sql
-- Seed du lieu DEMO cho co so du lieu LibraryManagementDB (chi moi truong phat trien co luc).
--
-- QUY TAC TUYET DOI:
--   * CHI chen du lieu MOI, KHONG sua, KHONG xoa du lieu hien co.
--   * KHONG cung ID dinh danh (identity), KHONG reset sequence.
--   * KHONG luu thong tin nguoc thuc (tac gia la ten gia dinh).
--   * Idempotent: chay lai nhieu lan van khong tao ban ghi trung.
--   * Khong tu khoi dong cung ung dung; chi chay thu cong bang psql khi duoc yeu cau.
--
-- Cach chay (mat khau KHONG duoc ghi vao script):
--   PGPASSFILE=<duong dan tap tin mat khau> psql -h localhost -p 5432 -U <ten dang nhap>
--       -d LibraryManagementDB -v ON_ERROR_STOP=1 -f Database/SeedBookDemo.sql
--
-- Khuyen nghic: sao luu DB truoc khi chay (lan dau tren DB da co du lieu).
-- =====================================================================

\set ON_ERROR_STOP on
BEGIN;

----------------------------------------------------------------------
-- Bo khoa: host localhost (vong dia), co so du lieu LibraryManagementDB
--          (khoi ConnectionStrings:DefaultConnection cua ung dung).
-- Vi tri luu tru (LocationId) o BookCopies cho phep NULL nen KHONG
-- chen ban ghi Locations moi (chi chen Location khi bat buoc).
----------------------------------------------------------------------

----------------------------------------------------------------------
-- 1. Ngon ngu (LanguageCode co UNIQUE constraint) — 2 ngon ngu
----------------------------------------------------------------------
INSERT INTO public."Languages" ("LanguageCode", "LanguageName", "IsActive")
VALUES
    ('VI-DEMO', 'Tieng Viet (du lieu demo)', true),
    ('EN-DEMO', 'English (demo data)', true)
ON CONFLICT ("LanguageCode") DO NOTHING;

----------------------------------------------------------------------
-- 2. Nha xuat ban — 2 nha xuat ban (tra cuu theo ten on dinh)
----------------------------------------------------------------------
INSERT INTO public."Publishers" ("PublisherName", "Address", "Phone", "Email", "Website", "IsActive")
SELECT v."PublisherName", v."Address", v."Phone", v."Email", v."Website", v."IsActive"
FROM (VALUES
    ('NXB [DEMO] Van Hoc', '123 Duong [DEMO], Quan Hai Ba Trung, Ha Noi', '024-DEMO-1001', 'nxb-vanhoc-demo@example.vn', 'https://nxb-vanhoc-demo.example.vn', true),
    ('NXB [DEMO] Khoa Hoc', '456 Duong [DEMO], Quan 1, Thanh pho Ho Chi Minh', '028-DEMO-1002', 'nxb-khoahoc-demo@example.vn', 'https://nxb-khoahoc-demo.example.vn', true)
) AS v("PublisherName", "Address", "Phone", "Email", "Website", "IsActive")
WHERE NOT EXISTS (
    SELECT 1 FROM public."Publishers" p WHERE p."PublisherName" = v."PublisherName"
);

----------------------------------------------------------------------
-- 3. Tac gia — 3 tac gia (ten gia dinh, khong thong tin nguoi thuc)
----------------------------------------------------------------------
INSERT INTO public."Authors" ("AuthorName", "Biography", "IsActive")
SELECT v."AuthorName", v."Biography", v."IsActive"
FROM (VALUES
    ('Nguyen Van [DEMO] An', 'Tac gia gia dinh dung cho du lieu demo SLib.', true),
    ('Tran Thi [DEMO] Binh', 'Tac gia gia dinh dung cho du lieu demo SLib.', true),
    ('Le Hoang [DEMO] Cuong', 'Tac gia gia dinh dung cho du lieu demo SLib.', true)
) AS v("AuthorName", "Biography", "IsActive")
WHERE NOT EXISTS (
    SELECT 1 FROM public."Authors" a WHERE a."AuthorName" = v."AuthorName"
);

----------------------------------------------------------------------
-- 4. The loai — 3 the loai (tra cuu theo ten on dinh)
----------------------------------------------------------------------
INSERT INTO public."Categories" ("CategoryName", "ParentCategoryId", "Description", "IsActive")
SELECT v."CategoryName", v."ParentCategoryId", v."Description", v."IsActive"
FROM (VALUES
    ('[DEMO] Cong nghe thong tin', NULL::integer, 'The loai demo cho sach cong nghe va lap trinh.', true),
    ('[DEMO] Kinh te - Kinh doanh', NULL, 'The loai demo cho sach kinh te va khoi nghiep.', true),
    ('[DEMO] Giao duc - Tai lieu', NULL, 'The loai demo cho sach giao duc va tu hoc.', true)
) AS v("CategoryName", "ParentCategoryId", "Description", "IsActive")
WHERE NOT EXISTS (
    SELECT 1 FROM public."Categories" c WHERE c."CategoryName" = v."CategoryName"
);

----------------------------------------------------------------------
-- 5. Dau sach — 7 cuon, ma ISBN on dinh lam khoa tu nhien (KHONG cung BookId)
----------------------------------------------------------------------
INSERT INTO public."Books" ("ISBN", "Title", "Subtitle", "PublisherId", "LanguageId",
                            "PublicationYear", "Edition", "Description", "PageCount", "CoverImagePath", "IsActive")
SELECT v."ISBN", v."Title", v."Subtitle",
       (SELECT "PublisherId" FROM public."Publishers" WHERE "PublisherName" = v."Publisher" LIMIT 1),
       (SELECT "LanguageId" FROM public."Languages" WHERE "LanguageCode" = v."LanguageCode" LIMIT 1),
       v."PublicationYear", v."Edition", v."Description", v."PageCount", NULL, true
FROM (VALUES
    ('978-DEMO-00001', '[DEMO] Lap trinh web voi ASP.NET Core', 'Huong dan xay dung ung dung web', 'NXB [DEMO] Van Hoc', 'VI-DEMO', 2024, 'Dau tien', 'Sach demo gioi thieu ASP.NET Core cho phat trien web.', 350),
    ('978-DEMO-00002', '[DEMO] Co so du lieu PostgreSQL', 'Truy van va quan tri', 'NXB [DEMO] Khoa Hoc', 'VI-DEMO', 2023, 'Sua doi', 'Sach demo ve PostgreSQL cho phat trien phan mem.', 420),
    ('978-DEMO-00003', '[DEMO] Thiet ke phan mem thuc dung', 'Kien truc va mo hinh bao tri', 'NXB [DEMO] Van Hoc', 'VI-DEMO', 2022, 'Dau tien', 'Sach demo ve thiet ke phan mem de bao tri.', 380),
    ('978-DEMO-00004', '[DEMO] Introduction to Algorithms', 'Demo edition for library catalog', 'NXB [DEMO] Khoa Hoc', 'EN-DEMO', 2020, 'Ba', 'Sach demo ve thuat toan va cau truc du lieu.', 600),
    ('978-DEMO-00005', '[DEMO] Kinh doanh khoi nghiep', 'Tu y tuong den san pham', 'NXB [DEMO] Van Hoc', 'VI-DEMO', 2025, 'Dau tien', 'Sach demo ve khoi nghiep doanh nho nho.', 290),
    ('978-DEMO-00006', '[DEMO] Ve so do Excalidraw', 'Thu thuat minh hoa y tuong ky thuat so', 'NXB [DEMO] Khoa Hoc', 'VI-DEMO', 2024, 'Dau tien', 'Sach demo ve ve so do ky thuat so.', 210),
    ('978-DEMO-00007', '[DEMO] Lap trinh Lua', 'Ngon ngu nhe nhang va nhung', 'NXB [DEMO] Van Hoc', 'EN-DEMO', 2023, 'Dau tien', 'Sach demo ve ngon ngu lap trinh Lua.', 180)
) AS v("ISBN", "Title", "Subtitle", "Publisher", "LanguageCode", "PublicationYear", "Edition", "Description", "PageCount")
WHERE NOT EXISTS (
    SELECT 1 FROM public."Books" b0 WHERE b0."ISBN" = v."ISBN"
);

----------------------------------------------------------------------
-- 6. Liet ket sach - tac gia (khoa tu nhien BookId/AuthorId tra cuu)
----------------------------------------------------------------------
INSERT INTO public."BookAuthors" ("BookId", "AuthorId", "AuthorOrder", "Contribution")
SELECT b."BookId", a."AuthorId", v."AuthorOrder", v."Contribution"
FROM (VALUES
    ('978-DEMO-00001', 'Nguyen Van [DEMO] An', 1, 'Tac gia chinh'),
    ('978-DEMO-00002', 'Tran Thi [DEMO] Binh', 1, 'Tac gia chinh'),
    ('978-DEMO-00003', 'Nguyen Van [DEMO] An', 1, 'Tac gia chinh'),
    ('978-DEMO-00003', 'Le Hoang [DEMO] Cuong', 2, 'Dong tac gia'),
    ('978-DEMO-00004', 'Le Hoang [DEMO] Cuong', 1, 'Tac gia chinh'),
    ('978-DEMO-00005', 'Tran Thi [DEMO] Binh', 1, 'Tac gia chinh'),
    ('978-DEMO-00006', 'Nguyen Van [DEMO] An', 1, 'Tac gia chinh'),
    ('978-DEMO-00006', 'Tran Thi [DEMO] Binh', 2, 'Dong tac gia'),
    ('978-DEMO-00007', 'Le Hoang [DEMO] Cuong', 1, 'Tac gia chinh')
) AS v("ISBN", "AuthorName", "AuthorOrder", "Contribution")
JOIN public."Books" b ON b."ISBN" = v."ISBN"
JOIN public."Authors" a ON a."AuthorName" = v."AuthorName"
ON CONFLICT ("BookId", "AuthorId") DO NOTHING;

----------------------------------------------------------------------
-- 7. Liet ket sach - the loai (khoa tu nhien BookId/CategoryId tra cuu)
----------------------------------------------------------------------
INSERT INTO public."BookCategories" ("BookId", "CategoryId")
SELECT b."BookId", c."CategoryId"
FROM (VALUES
    ('978-DEMO-00001', '[DEMO] Cong nghe thong tin'),
    ('978-DEMO-00002', '[DEMO] Cong nghe thong tin'),
    ('978-DEMO-00003', '[DEMO] Cong nghe thong tin'),
    ('978-DEMO-00004', '[DEMO] Giao duc - Tai lieu'),
    ('978-DEMO-00005', '[DEMO] Kinh te - Kinh doanh'),
    ('978-DEMO-00006', '[DEMO] Giao duc - Tai lieu'),
    ('978-DEMO-00007', '[DEMO] Cong nghe thong tin')
) AS v("ISBN", "CategoryName")
JOIN public."Books" b ON b."ISBN" = v."ISBN"
JOIN public."Categories" c ON c."CategoryName" = v."CategoryName"
ON CONFLICT ("BookId", "CategoryId") DO NOTHING;

----------------------------------------------------------------------
-- 8. Ban sao sach — khoang 2 ban sao moi cuon, trang thai Available
--    (theo CHECK constraint va DatabaseConstants cua ung dung).
--    LocationId NULL (khong bat buoc chen Location).
----------------------------------------------------------------------
INSERT INTO public."BookCopies" ("BookId", "Barcode", "LocationId", "AcquisitionDate", "AcquisitionPrice", "CopyCondition", "CopyStatus", "Notes")
SELECT b."BookId", v."Barcode", NULL, v."AcquisitionDate"::date, v."AcquisitionPrice", 'Good', 'Available', v."Notes"
FROM (VALUES
    ('978-DEMO-00001', 'DEMO-BC-000001', '2025-01-10', 95000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00001', 'DEMO-BC-000002', '2025-01-10', 95000, 'Ban sao demo 2 - san sang muon'),
    ('978-DEMO-00002', 'DEMO-BC-000003', '2025-02-05', 120000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00002', 'DEMO-BC-000004', '2025-02-05', 120000, 'Ban sao demo 2 - san sang muon'),
    ('978-DEMO-00003', 'DEMO-BC-000005', '2025-02-20', 85000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00003', 'DEMO-BC-000006', '2025-02-20', 85000, 'Ban sao demo 2 - san sang muon'),
    ('978-DEMO-00004', 'DEMO-BC-000007', '2025-03-01', 150000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00004', 'DEMO-BC-000008', '2025-03-01', 150000, 'Ban sao demo 2 - san sang muon'),
    ('978-DEMO-00005', 'DEMO-BC-000009', '2025-03-15', 75000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00005', 'DEMO-BC-000010', '2025-03-15', 75000, 'Ban sao demo 2 - san sang muon'),
    ('978-DEMO-00006', 'DEMO-BC-000011', '2025-03-20', 60000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00006', 'DEMO-BC-000012', '2025-03-20', 60000, 'Ban sao demo 2 - san sang muon'),
    ('978-DEMO-00007', 'DEMO-BC-000013', '2025-03-25', 55000, 'Ban sao demo 1 - san sang muon'),
    ('978-DEMO-00007', 'DEMO-BC-000014', '2025-03-25', 55000, 'Ban sao demo 2 - san sang muon')
) AS v("ISBN", "Barcode", "AcquisitionDate", "AcquisitionPrice", "Notes")
JOIN public."Books" b ON b."ISBN" = v."ISBN"
ON CONFLICT ("Barcode") DO NOTHING;

----------------------------------------------------------------------
-- Tom tat ket qua (chay o trong transaction, in ra sau khi COMMIT thanh cong)
----------------------------------------------------------------------
SELECT 'Ngon ngu demo' AS entity, count(*) AS so_luong FROM public."Languages" WHERE "LanguageCode" LIKE '%DEMO%';
SELECT 'Nha xuat ban demo' AS entity, count(*) AS so_luong FROM public."Publishers" WHERE "PublisherName" LIKE '%[DEMO]%';
SELECT 'Tac gia demo' AS entity, count(*) AS so_luong FROM public."Authors" WHERE "AuthorName" LIKE '%[DEMO]%';
SELECT 'The loai demo' AS entity, count(*) AS so_luong FROM public."Categories" WHERE "CategoryName" LIKE '%[DEMO]%';
SELECT 'Dau sach demo' AS entity, count(*) AS so_luong FROM public."Books" WHERE "Title" LIKE '[DEMO]%';
SELECT 'Lien ket sach-tac gia demo' AS entity, count(*) AS so_luong
FROM public."BookAuthors" ba
JOIN public."Books" b ON b."BookId" = ba."BookId"
WHERE b."Title" LIKE '[DEMO]%';
SELECT 'Lien ket sach-the loai demo' AS entity, count(*) AS so_luong
FROM public."BookCategories" bc
JOIN public."Books" b ON b."BookId" = bc."BookId"
WHERE b."Title" LIKE '[DEMO]%';
SELECT 'Ban sao demo (trang thai Available)' AS entity, count(*) AS so_luong
FROM public."BookCopies" bc
JOIN public."Books" b ON b."BookId" = bc."BookId"
WHERE b."Title" LIKE '[DEMO]%' AND bc."CopyStatus" = 'Available';

----------------------------------------------------------------------
-- 9. Nhan vien demo dang nhap: employee@example.com / Employee@123
--    Mat khau chi luu dang bam PBKDF2-SHA256, khong luu dang ro.
----------------------------------------------------------------------
INSERT INTO public."Employees" ("FirstName", "LastName", "DateOfBirth", "Email", "Phone", "Address", "Password", "IsWorking")
SELECT 'Demo', 'Nhan Vien', DATE '1995-01-01', 'employee@example.com', '0900000000', 'Hue', 'pbkdf2-sha256$100000$U0xpYkRlbW9TYWx0MTIzNA==$MnFLPQVkQeZOc63Mg7ac6dpVgjV/dDNFIeZQtD19nNI=', true
WHERE NOT EXISTS (SELECT 1 FROM public."Employees" WHERE LOWER("Email") = 'employee@example.com');
SELECT 'Nhan vien demo' AS entity, count(*) AS so_luong FROM public."Employees" WHERE LOWER("Email") = 'employee@example.com';

COMMIT;
