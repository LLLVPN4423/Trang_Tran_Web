# Trang Tran Hair — Website & Admin

Website vận hành cho **Salon Trang Trần** (Sóc Trăng, nhận khách Cần Thơ & ĐBSCL): portfolio, bảng giá dịch vụ, đặt lịch online, showcase sản phẩm Moroccanoil, tài khoản + tích điểm, trang pháp lý / quyền riêng tư, và **Admin Portal**.

**Production:** https://trangtran-hair.pages.dev  
**API:** https://trangtran-api-327982031536.asia-southeast1.run.app  
**Repo:** https://github.com/LLLVPN4423/Trang_Tran_Web

---

## Sản phẩm hiện tại (production)

| Hạng mục | Trạng thái |
|----------|-----------|
| Portfolio (hero, artist, gallery/lookbook, FAQ) | Đang chạy |
| Bảng giá dịch vụ + chi tiết dịch vụ | Đang chạy |
| Đặt lịch dịch vụ (giỏ lịch → `/appointment`) | Đang chạy — admin xác nhận giờ |
| Shop Moroccanoil | **Showcase** — TMĐT mua online mặc định **tắt** (bật bằng Platform Admin) |
| Thanh toán đơn SP (khi bật TMĐT) | VietQR / CK + **nhân viên xác nhận tay** (không dùng SePay làm verifier live) |
| Đăng ký / đăng nhập (email + Google) | Đang chạy — Firebase Auth |
| Tài khoản, tích điểm, Privacy Center | Đang chạy |
| Trang pháp lý + thông tin HKD | Đang chạy (Phase 1A–1D) |
| Admin: dịch vụ, SP, KM, lịch, hóa đơn DV, khách, doanh thu, tools | Đang chạy (RBAC Platform / Salon) |
| SEO / khám phá (sitemap, JSON-LD, `llms.txt`) | Đã triển khai |
| Email/SMS tự động | Chưa có — salon liên hệ Zalo / điện thoại |

Chi tiết tiến độ vận hành: [`docs/TIEN_DO.md`](./docs/TIEN_DO.md).

---

## Công nghệ

| Layer | Stack |
|-------|-------|
| Frontend | React 19, Vite 6, TypeScript, Tailwind CSS 4, Zustand, Firebase Auth |
| Backend | .NET 10, Clean Architecture, Firebase JWT, Firestore |
| Deploy | **Cloudflare Pages** (FE) + **Google Cloud Run** (API) |
| Auth / data | Firebase Auth + Cloud Firestore |

---

## Khởi chạy local

```bash
npm run install:all
copy .env.example .env
# Điền FIREBASE_* / VITE_* (khớp project production nếu cần dữ liệu thật)

npm run dev:all
```

| Dịch vụ | URL mặc định |
|---------|----------------|
| Website | http://localhost:5173 |
| API | http://localhost:5000 |
| Admin | http://localhost:5173/admin |

Seed dữ liệu mẫu (dev, không cần Firebase):

```bash
curl -X POST "http://localhost:5000/api/seed/dev?force=true"
```

---

## Deploy

- **Frontend:** build `frontend` → Cloudflare Pages project `trangtran-hair` (`scripts/deploy-pages.ps1` hoặc `wrangler pages deploy`).
- **Backend:** Cloud Run service `trangtran-api` (xem [`DEPLOY.md`](./DEPLOY.md), workflow `.github/workflows/deploy-cloudrun.yml`).
- Env mẫu Phương án B: [`.env.plan-b.example`](./.env.plan-b.example).

---

## Tài liệu chính

| File | Nội dung |
|------|----------|
| [`docs/TIEN_DO.md`](./docs/TIEN_DO.md) | Tiến độ & quyết định vận hành (đọc trước khi mở agent mới) |
| [`OPERATIONS_GUIDE.md`](./OPERATIONS_GUIDE.md) | Vận hành salon / admin |
| [`HUONG_DAN_VAN_HANH.md`](./HUONG_DAN_VAN_HANH.md) | Checklist chủ salon |
| [`DEVELOPMENT.md`](./DEVELOPMENT.md) | Cấu trúc code, API, môi trường dev |
| [`FIREBASE_SETUP.md`](./FIREBASE_SETUP.md) | Firebase Auth / Admin |
| [`DEPLOY.md`](./DEPLOY.md) | Deploy Pages + Cloud Run |
| [`docs/SEO_TIM_KIEM_SALON.md`](./docs/SEO_TIM_KIEM_SALON.md) | SEO / GBP / khám phá salon |
| [`docs/ADMIN_RBAC.md`](./docs/ADMIN_RBAC.md) | Phân quyền Platform vs Salon |
| [`docs/audit/*`](./docs/audit/) | Audit bảo mật / pháp lý (docs — chờ duyệt remediation) |
| [`docs/planning/*`](./docs/planning/) | Kế hoạch readiness (docs — chờ owner duyệt) |

---

## Cấu trúc repo

```
Trang_Tran_Web/
├── frontend/     # React SPA (Cloudflare Pages)
├── backend/      # .NET API (Cloud Run + Firestore)
├── scripts/      # Deploy, smoke test, admin helpers
├── docs/         # Tiến độ, SEO, audit, planning
└── README.md
```

---

## Liên hệ salon

- **Điện thoại / Zalo:** 0986 586 058  
- **Email:** trangtrang.060708@gmail.com  
- **Địa chỉ:** 18–19 LK2, KDC Tuấn Lan, Hùng Vương, TP. Sóc Trăng  
- **Giờ:** 8:30 – 20:30, Thứ Hai – Chủ Nhật  
