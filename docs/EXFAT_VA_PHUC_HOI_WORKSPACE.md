# Ổ exFAT / file “ghost” và cách phục hồi

## Triệu chứng

- Git báo hàng loạt file **modified** nhưng nội dung bị **0 byte** hoặc `Permission denied`.
- `git restore` / `checkout` lỗi: `unable to unlink old … Invalid argument`.
- `del \\?\path` báo **The file or directory is corrupted and unreadable**.

Nguyên nhân thường gặp: project nằm trên **exFAT / USB** bị lỗi metadata — tên file còn, inode hỏng.

## Cách xử lý đúng (đã áp dụng)

1. **Không** `git add -A` trên ổ hỏng — dễ commit “xóa hết file”.
2. Clone sạch sang **NTFS** (ví dụ `C:\Users\ACER\TrangTranHair_Web_clean`):
   ```powershell
   git clone https://github.com/LLLVPN4423/Trang_Tran_Web.git C:\Users\ACER\TrangTranHair_Web_clean
   ```
3. Mở workspace Cursor tại **bản NTFS**, làm việc và commit từ đó.
4. Sao chép file chưa track (nếu đọc được) bằng `robocopy`, không dùng git trên ổ D:.
5. Chạy `chkdsk D: /F` (cần reboot nếu là ổ hệ thống) — có thể không sửa hết ghost; vẫn nên chuyển repo.

## Script tiện ích

- `scripts/setup-workspace-ntfs.ps1` — gợi ý clone + copy `.env` (không commit).

## Bản sao lưu

- **GitHub `main`** là nguồn chính sau mỗi push.
- Các file `*Live.*` / `*. __fix` trùng tên đã gỡ khỏi repo; lịch sử vẫn truy được qua commit cũ.

## Sau khi chuyển

```powershell
cd C:\Users\ACER\TrangTranHair_Web_clean
copy D:\download\TrangTranHair_Web\.env .env   # nếu .env trên D: còn đọc được
npm run build:frontend
dotnet build backend/src/TrangTranHair.Api/TrangTranHair.Api.csproj
```