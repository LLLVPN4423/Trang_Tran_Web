# Workspace dev — `trang-tran-virtual-salon`

**Đường dẫn:** `C:\Users\ACER\Downloads\trang-tran-virtual-salon`  
**Clone từ GitHub:** `main` (NTFS, tránh exFAT D:)

## Mục đích

Làm **nâng cấp UI / feature** trên máy local **không tự động đổi** site production  
(https://trangtran-hair.pages.dev) trừ khi bạn build + deploy chủ đích.

## Chạy local

```powershell
cd C:\Users\ACER\Downloads\trang-tran-virtual-salon\frontend
npm run dev
```

API: đọc `VITE_API_URL` trong `.env` (đã copy từ workspace cũ).

## Git an toàn

```powershell
cd C:\Users\ACER\Downloads\trang-tran-virtual-salon
git checkout -b feat/ten-nang-cap
# ... sửa ...
git add ...
git commit -m "..."
git push -u origin feat/ten-nang-cap
```

Production giữ nguyên cho đến khi merge `main` + deploy.

## Prototype tour ảnh

Thư mục `_ui-prototype/` — virtual salon HTML tách (thử UI 2.5D), **không** là build Vite chính.

## Không dùng

`D:\download\TrangTranHair_Web` — có thể còn file ghost exFAT.