#!/usr/bin/env bash

# Dừng thực thi ngay khi có lỗi hoặc biến chưa khai báo
set -euo pipefail

# ==========================================
# CẤU HÌNH MÀU SẮC & BIẾN TOÀN CỤC
# ==========================================
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

SOLUTION_NAME="SLib23T1080025"

log_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

log_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

log_warn() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# ==========================================
# BƯỚC 1: KIỂM TRA .NET SDK & KHỞI TẠO SOLUTION
# ==========================================
log_info "Kiểm tra danh sách .NET SDK cài đặt trên hệ thống..."
if ! command -v dotnet &> /dev/null; then
    log_error "dotnet CLI không tồn tại trên máy. Vui lòng cài đặt .NET SDK."
    exit 1
fi

# Quét và lấy phiên bản .NET 8.x mới nhất hiện có trên máy
DOTNET_8_SDK=$(dotnet --list-sdks | grep -E '^8\.' | awk '{print $1}' | sort -V | tail -n 1 || true)

if [ -z "$DOTNET_8_SDK" ]; then
    log_error "Không tìm thấy .NET 8.x SDK nào được cài đặt trên máy!"
    log_info "Các SDK hiện có:"
    dotnet --list-sdks
    exit 1
fi

log_success "Đã phát hiện .NET 8 SDK: ${DOTNET_8_SDK}"

# Tạo và chuyển vào thư mục gốc của Solution
log_info "Tạo thư mục gốc và di chuyển vào: ${SOLUTION_NAME}"
mkdir -p "${SOLUTION_NAME}"
cd "${SOLUTION_NAME}"

# Tạo file global.json ghim phiên bản SDK
log_info "Khởi tạo global.json với version ${DOTNET_8_SDK}..."
dotnet new globaljson --sdk-version "${DOTNET_8_SDK}" --roll-forward latestFeature --force

# Tạo Solution file
log_info "Tạo file Solution: ${SOLUTION_NAME}.sln..."
dotnet new sln -n "${SOLUTION_NAME}" --force

# ==========================================
# BƯỚC 2: KHỞI TẠO CÁC PROJECTS (.NET 8)
# ==========================================
log_info "Đang tạo các project .NET 8 (net8.0)..."

# 1. Models (Classlib)
dotnet new classlib -n "${SOLUTION_NAME}.Models" -f net8.0 --force

# 2. DataLayer.Interfaces (Classlib)
dotnet new classlib -n "${SOLUTION_NAME}.DataLayer.Interfaces" -f net8.0 --force

# 3. DataLayer.Postgresql (Classlib)
dotnet new classlib -n "${SOLUTION_NAME}.DataLayer.Postgresql" -f net8.0 --force

# 4. BusinessLayer (Classlib)
dotnet new classlib -n "${SOLUTION_NAME}.BusinessLayer" -f net8.0 --force

# 5. WebApp (ASP.NET Core MVC)
dotnet new mvc -n "${SOLUTION_NAME}.WebApp" -f net8.0 --force

log_success "Khởi tạo 5 projects thành công!"

# ==========================================
# BƯỚC 3: CẤU TRÚC SOLUTION FOLDERS
# ==========================================
log_info "Gắn các project vào Solution Folder tương ứng..."

# Thư mục ảo: Libraries
dotnet sln "${SOLUTION_NAME}.sln" add \
    "${SOLUTION_NAME}.Models/${SOLUTION_NAME}.Models.csproj" \
    "${SOLUTION_NAME}.DataLayer.Interfaces/${SOLUTION_NAME}.DataLayer.Interfaces.csproj" \
    "${SOLUTION_NAME}.DataLayer.Postgresql/${SOLUTION_NAME}.DataLayer.Postgresql.csproj" \
    "${SOLUTION_NAME}.BusinessLayer/${SOLUTION_NAME}.BusinessLayer.csproj" \
    --solution-folder "Libraries"

# Thư mục ảo: Applications
dotnet sln "${SOLUTION_NAME}.sln" add \
    "${SOLUTION_NAME}.WebApp/${SOLUTION_NAME}.WebApp.csproj" \
    --solution-folder "Applications"

log_success "Đã cấu trúc Solution Folders (Libraries & Applications)."

# ==========================================
# BƯỚC 4: CÀI ĐẶT CÁC GÓI NUGET PACKAGES
# ==========================================
log_info "Cài đặt NuGet Packages cho DataLayer.Postgresql..."
dotnet add "${SOLUTION_NAME}.DataLayer.Postgresql/${SOLUTION_NAME}.DataLayer.Postgresql.csproj" package Dapper
dotnet add "${SOLUTION_NAME}.DataLayer.Postgresql/${SOLUTION_NAME}.DataLayer.Postgresql.csproj" package Npgsql
dotnet add "${SOLUTION_NAME}.DataLayer.Postgresql/${SOLUTION_NAME}.DataLayer.Postgresql.csproj" package Microsoft.Extensions.Configuration

log_info "Cài đặt NuGet Packages cho WebApp..."
dotnet add "${SOLUTION_NAME}.WebApp/${SOLUTION_NAME}.WebApp.csproj" package Dapper
dotnet add "${SOLUTION_NAME}.WebApp/${SOLUTION_NAME}.WebApp.csproj" package Npgsql

log_success "Cài đặt NuGet Packages hoàn tất."

# ==========================================
# BƯỚC 5: THIẾT LẬP PROJECT REFERENCES
# ==========================================
log_info "Thiết lập Project References theo nguyên tắc kiến trúc..."

# DataLayer.Interfaces -> Models
dotnet add "${SOLUTION_NAME}.DataLayer.Interfaces/${SOLUTION_NAME}.DataLayer.Interfaces.csproj" reference \
    "${SOLUTION_NAME}.Models/${SOLUTION_NAME}.Models.csproj"

# DataLayer.Postgresql -> Models, DataLayer.Interfaces
dotnet add "${SOLUTION_NAME}.DataLayer.Postgresql/${SOLUTION_NAME}.DataLayer.Postgresql.csproj" reference \
    "${SOLUTION_NAME}.Models/${SOLUTION_NAME}.Models.csproj" \
    "${SOLUTION_NAME}.DataLayer.Interfaces/${SOLUTION_NAME}.DataLayer.Interfaces.csproj"

# BusinessLayer -> Models, DataLayer.Interfaces (Không tham chiếu DAL cụ thể)
dotnet add "${SOLUTION_NAME}.BusinessLayer/${SOLUTION_NAME}.BusinessLayer.csproj" reference \
    "${SOLUTION_NAME}.Models/${SOLUTION_NAME}.Models.csproj" \
    "${SOLUTION_NAME}.DataLayer.Interfaces/${SOLUTION_NAME}.DataLayer.Interfaces.csproj"

# WebApp -> BusinessLayer, Models, DataLayer.Interfaces, DataLayer.Postgresql
dotnet add "${SOLUTION_NAME}.WebApp/${SOLUTION_NAME}.WebApp.csproj" reference \
    "${SOLUTION_NAME}.BusinessLayer/${SOLUTION_NAME}.BusinessLayer.csproj" \
    "${SOLUTION_NAME}.Models/${SOLUTION_NAME}.Models.csproj" \
    "${SOLUTION_NAME}.DataLayer.Interfaces/${SOLUTION_NAME}.DataLayer.Interfaces.csproj" \
    "${SOLUTION_NAME}.DataLayer.Postgresql/${SOLUTION_NAME}.DataLayer.Postgresql.csproj"

log_success "Thiết lập tham chiếu giữa các Project hoàn tất!"

# ==========================================
# BƯỚC 6: DỌN DẸP CLASS1.CS VÀ KIỂM TRA BUILD
# ==========================================
log_info "Xóa bỏ các file Class1.cs mặc định của template classlib..."
find . -type f -name "Class1.cs" -exec rm -f {} +
log_success "Đã dọn dẹp xong Class1.cs."

log_info "Kiểm tra Build thử toàn bộ Solution..."
dotnet build "${SOLUTION_NAME}.sln"

echo ""
echo -e "${GREEN}================================================================${NC}"
echo -e "${GREEN} KHỞI TẠO SOLUTION ${SOLUTION_NAME} HOÀN TẤT THÀNH CÔNG!${NC}"
echo -e "${GREEN}================================================================${NC}"
echo -e "Thư mục dự án: $(pwd)"
