# Tiến độ & ngữ cảnh — Trang Tran Hair Web

**Cập nhật:** 2026-12-20 (Liquid Glass khôi phục; Salon Admin cấp bằng Gmail; đồng bộ khách hàng 2 chiều Firebase Auth ↔ Firestore)  
**Rule:** mỗi lần thêm/xóa/sửa code → cập nhật file này (`.cursor/rules/update-tien-do.mdc`).  
**Dùng file này** khi mở agent/chat mới — đọc trước transcript Cursor (nếu cần chi tiết).

**Production:** https://trangtran-hair.pages.dev  
**API:** Cloud Run `trangtran-api-327982031536.asia-southeast1.run.app`  
**Deploy FE:** Cloudflare Pages project `trangtran-hair` (sau fix → `scripts/deploy-pages.ps1` hoặc build `frontend` + `wrangler pages deploy`)

---

## Trạng thái hiện tại (tóm tắt)

| Hạng mục | Trạng thái |
|----------|-----------|
| Web khách + đặt lịch + shop + admin | Đang chạy production |
| TMĐT sản phẩm (Platform toggle) | API + FE runtime; mặc định **tắt** (showcase) |
| Thanh toán shop (ops) | VietQR + **staff xác nhận tay**; **không** dùng SePay làm verifier |
| Gallery video-first + swipe mobile | Đã deploy |
| SEO / GSC | Sitemap + JSON-LD Organization/HKD; `llms.txt` mở rộng; fix URL HKD sitemap; checklist `docs/SEO_TIM_KIEM_SALON.md` |
| Trang `/khu-vuc` | Có URL + sitemap; **ẩn menu** khách |
| **Security & Legal audit (docs-only)** | **Xong báo cáo** — `docs/audit/*` — **chờ duyệt remediation** (chưa sửa code) |
| **Master readiness planning (docs-only)** | **Xong** — `docs/planning/*` (2026-11-04) — **chờ owner duyệt trước khi implement** |
| **Phase 1 Legal system** | **1A–1D production**; **HKD công bố** 2026-11-25 (MST, GCN, 2 địa chỉ trên 5 trang pháp lý) |
| Auto-deploy / TIEN_DO rules | `.cursor/rules/*` |
| Liquid Glass UI | Khôi phục 2026-12-20 (đã commit `main`, không còn bị deploy đè) |
| Khách hàng Firebase Auth ↔ Firestore | Đồng bộ 2 chiều khi mở admin Khách hàng; admin Thêm/Sửa/Xóa ghi cả 2 nơi |
| Disk `D:\download\TrangTranHair_Web` | **Nhiều file nguồn lỗi đọc (NTFS 1392)** — làm việc & build từ bản clone GitHub sạch |

---

## Quyết định quan trọng

1. **Địa chỉ thật:** Sóc Trăng. **Không** giả địa chỉ nội thành Cần Thơ.
2. **AI / local:** nhận khách Cần Thơ & ĐBSCL; `/khu-vuc` ẩn menu, giữ index.
3. **Thanh toán:** QR chuyển khoản + xác nhận thủ công; SePay không phải luồng live.
4. Commit khi user yêu cầu; fix khách → deploy Pages (rule).
5. **Audit:** chỉ docs cho đến khi owner duyệt remediation riêng.
6. **Nguồn sự thật tài khoản:** Firebase Authentication quyết định tài khoản nào tồn tại + email; Firestore `customers` giữ hồ sơ (SĐT, điểm). Xóa trên Firebase → hồ sơ tự xóa khi admin mở danh sách; đơn hàng cũ giữ lại để đối soát. Tài khoản admin không tự thành khách.
7. **Mọi thay đổi UI phải commit lên `main`** trước/sau khi deploy tay — tránh lặp lại sự cố glass bị build từ `main` đè mất.
8. **Deploy Pages = push `main`** (Cloudflare Git integration tự build). Không deploy thêm bằng wrangler cho cùng commit — deploy chồng làm đổi chunk liên tục. Cấu hình build Cloudflare (đổi 2026-12-20): root `frontend`, lệnh `npm ci && npm run build`, output `dist` — trước đó root rỗng nên bản Git build **thiếu Functions** (`/api`, `/__/auth`, `/assets`).
9. **`/assets/*` qua Function `frontend/functions/assets/[[path]].js`:** chunk thiếu → 404 `no-store` (trước đây SPA trả HTML 200 + immutable 1 năm → trình duyệt cache nhầm, admin kẹt "Phiên bản web vừa cập nhật"). Build ra `assets/v2/` để bỏ qua cache hỏng cũ.

---

## Việc đã xong gần đây

- [x] SEO/AI: sitemap, robots, llms.txt, FAQ khu vực, ẩn nav `/khu-vuc`
- [x] Git push tiến độ + Live bypasses (các commit trước)
- [x] GSC: request index `/shop` (hết hạn ngạch ngày trước đã qua)
- [x] **Audit docs-only 2026-11-04:** SECURITY / LEGAL / PRIVACY / RISK / REMEDIATION / TESTING
- [x] **Master readiness planning 2026-11-04:** `docs/planning/MASTER_READINESS_PLAN.md` + 7 satellite plans — **planning only, no code**
- [x] **Phase 1A 2026-11-04:** 6 legal routes + centralized `config/legal` + reports — **build/preview PASS; no deploy/commit**
- [x] **Phase 1B 2026-11-04:** Footer 3 nhóm + contextual links (register/appointment/checkout/order/account) — **build/preview PASS; no deploy/commit**
- [x] **Phase 1C 2026-11-04:** Register privacy disclosure + acknowledgement gate (≠ consent); marketing deferred to 1F — **build/preview PASS; no deploy/commit**
- [x] **Phase 1D audit 2026-11-04:** `PHASE_1D_AUDIT_REPORT.md` — Profile PASS/PARTIAL; privacy-request workflow MISSING
- [x] **Phase 1D implement 2026-11-04:** WP1–WP5 + WP7; WP6 accessToken audit-only; reports `PHASE_1D_IMPLEMENTATION/TEST/PRIVACY_RIGHTS` + `PHASE_1D_WP6_ACCESSTOKEN_AUDIT`
- [x] **Phase 1A–1D production 2026-11-04:** merge PR #1 → `main` (`80263a2`); Cloud Run privacy API **401**/not 404; Pages production legal + Privacy Center; smoke **40/40**
- [x] **HKD owner input 2026-11-25:** `businessInfo` + `dataControllerDisplayName` — 5 trang pháp lý
- [x] **Liên hệ pháp lý 2026-11-25:** SĐT/Zalo/giờ 8:30–20:30 trong `businessInfo` — HKD, khiếu nại, thanh toán, bảo mật
- [x] **Shop showcase 2026-11-25:** không giỏ/checkout SP khi TMĐT tắt; email + transaction/privacy legal fill; deploy Pages
- [x] **TMĐT + admin RBAC 2026-11-25:** `commerce-settings` API; Platform toggle `/admin/tools`; Salon quản lý SP showcase (không giá/đơn); bật TMĐT → retail như cũ
- [x] **TMĐT polish 2026-11-25:** Shop/booking/legal theo runtime; `useRetailShowcase`; Salon ẩn doanh thu SP; API chặn Salon đơn retail khi tắt; toggle xóa giỏ
- [x] **Git push 2026-11-25:** `f0bd0ca` → `main`; Cloud Run deploy OK; `GET /api/commerce-settings` → `retailOrderingOnline: false`; Pages GitHub workflow fail (thiếu CF secrets) — FE đã deploy wrangler trước đó
- [x] **SEO discovery 2026-11-30:** NAP/HKD trong JSON-LD + geo meta; FAQ/shop showcase; sitemap `/thong-tin-ho-kinh-doanh` + liên hệ; footer email; doc GBP checklist
- [x] **README + GitHub about 2026-12-08:** mô tả production (Pages + Cloud Run, TMĐT tắt, VietQR thủ công, legal 1A–1D); homepage `trangtran-hair.pages.dev`
- [x] **Liquid Glass 2026-12-20:** dựng lại theo bản deploy `a4c236ff` (source cũ đã mất, chưa từng commit) — header/sidebar/footer/card glass; commit `f84a12c`
- [x] **Salon Admin bằng Gmail 2026-12-20:** `/admin/tools` nhập email hoặc UID; danh sách hiện email; lỗi email chưa đăng ký trả 400 rõ ràng
- [x] **Đồng bộ khách hàng 2026-12-20:** admin Khách hàng tự đối chiếu Firebase Auth (thêm/xóa/email); nút Thêm/Sửa (Admin) + Xóa (Platform) ghi cả Auth + Firestore; khách tự sửa hồ sơ → cập nhật Auth; trình duyệt tự đăng xuất khi tài khoản bị xóa/khóa. Sản phẩm/dịch vụ: chỉ Firestore, không cache — không lệch
- [x] **Fix admin "Không tải được trang" 2026-12-20:** Đơn hàng / Hóa đơn DV / Lịch hẹn kẹt do cache HTML-as-JS sau 3 lần deploy liên tiếp — Function 404 cho asset thiếu + đổi thư mục build `assets/v2/`; smoke test kiểm tra thêm chunk thiếu → 404

---

## Việc còn lại (ưu tiên)

### Chờ owner

1. **Owner UAT trên production** (legal pages, register disclosure, Account → Quyền riêng tư, Admin privacy) — rồi mới duyệt Phase 1E.
2. Thêm GitHub secrets `CLOUDFLARE_API_TOKEN` + `CLOUDFLARE_ACCOUNT_ID` (Actions Pages workflow đang fail; Git integration vẫn deploy được).
3. Duyệt công bố pháp lý cuối + luật sư (`legalBasesReview`) — **HKD, liên hệ, email, shop showcase, điều khoản dịch vụ/SP đã điền 2026-11-25**.
4. **Duyệt remediation** bảo mật theo `docs/audit/*` / backlog — tách khỏi Phase 1 legal.
5. Xác nhận giữ endpoint SePay nhưng **không** bật làm verifier live.
6. Duyệt kế hoạch tổng `MASTER_READINESS_PLAN.md` nếu chưa.

### Vận hành / SEO

6. GBP service areas + review; GSC tiếp URL dịch vụ khi còn hạn ngạch.
7. Demo Admin / handover — `JOB_SALON_STATUS.md`

### Kỹ thuật

8. NTFS / package.json ghost files.
9. Sau duyệt audit: branch `security/audit-remediation`.

---

## File ngữ cảnh liên quan

| File | Khi nào đọc |
|------|-------------|
| **`docs/TIEN_DO.md`** | Luôn |
| **`docs/audit/SECURITY_AUDIT.md`** | Bảo mật |
| **`docs/audit/PRIVACY_AUDIT.md`** | Quyền riêng tư / DLCN |
| **`docs/audit/LEGAL_COMPLIANCE_AUDIT.md`** | Pháp lý VN |
| **`docs/audit/RISK_REGISTER.md`** | Tổng hợp rủi ro |
| **`docs/audit/REMEDIATION_ROADMAP.md`** | Kế hoạch sửa (chờ duyệt) |
| **`docs/audit/TESTING_REPORT.md`** | Phương pháp & giới hạn test |
| **`docs/planning/MASTER_READINESS_PLAN.md`** | Kế hoạch readiness tổng (chờ duyệt) |
| **`docs/planning/OWNER_INPUT_CHECKLIST.md`** | Câu hỏi bắt buộc từ owner |
| **`docs/planning/OWNER_INPUT_REPORT.md`** | Field thiếu sau Phase 1A + file config cần sửa |
| **`docs/planning/PHASE_1A_IMPLEMENTATION_REPORT.md`** | Báo cáo triển khai 1A |
| **`docs/planning/PHASE_1B_IMPLEMENTATION_REPORT.md`** | Footer + contextual links |
| **`docs/planning/PHASE_1B_TEST_REPORT.md`** | Kết quả test 1B |
| **`docs/planning/PHASE_1C_IMPLEMENTATION_REPORT.md`** | Auth / privacy disclosure |
| **`docs/planning/PHASE_1C_PRIVACY_DISCLOSURE_REVIEW.md`** | Ack vs consent vs marketing |
| `docs/AI_GOI_Y_SALON.md` | AI / Cần Thơ |
| `DEPLOY.md` / `DEVELOPMENT.md` | Deploy & local |

---

## Prompt gợi ý cho agent mới

> Đọc `docs/TIEN_DO.md`, `docs/planning/MASTER_READINESS_PLAN.md`, `docs/audit/RISK_REGISTER.md`. Production: trangtran-hair.pages.dev. Thanh toán = VietQR + manual Paid. **Không** bắt đầu implementation/remediation nếu chưa có lệnh duyệt riêng. Không giả địa chỉ Cần Thơ.

---

*Cập nhật file này mỗi khi xong milestone lớn hoặc đổi quyết định vận hành.*
