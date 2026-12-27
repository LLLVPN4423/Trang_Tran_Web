# Tiến độ & ngữ cảnh — Trang Tran Hair Web

**Cập nhật:** 2026-12-27 (Admin kiểm tra thay đổi mỗi 15 giây; đóng webhook SePay, siết chống spam/CORS/header; test toàn diện và sửa lỗi điểm/kho/hóa đơn/quyền; nối đơn cũ do salon duyệt; nâng thư viện frontend — **đã deploy**)  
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
| Admin tự cập nhật | Đã deploy 2026-12-27; chờ owner thử bằng tài khoản admin thật |
| Disk `D:\download\TrangTranHair_Web` | **Nhiều file nguồn lỗi đọc (NTFS 1392)** — làm việc & build từ `C:\Projects\Trang_Tran_Web` (clone GitHub sạch) |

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
10. **Hosting (2026-12-27):** giữ Cloud Run + Firebase + Cloudflare; giảm lượt đọc Firestore để nằm trong mức miễn phí. Cloud Run đang để **min instances = 1** nên phần này vẫn tính tiền hằng tháng; đổi về 0 sẽ rẻ hơn nhưng lần mở đầu sau lúc vắng khách bị chậm — chờ owner quyết. Chưa chuyển Railway/Render. Chưa bật spend cap tự ngắt (sẽ dừng đặt lịch khi chạm mức).
11. **Admin tự cập nhật:** `GET /api/admin/changes` (khoảng 5 lượt đọc) mỗi 15 giây, chỉ tải danh sách khi có thay đổi. API kiểm tra lỗi → tải lại mỗi 60 giây. Sửa thẳng trong Firebase Console → tối đa 30 phút hoặc bấm **Làm mới**. Đồng bộ Firebase Auth chỉ chạy khi mở trang Khách hàng (`/api/customers?sync=true`).
12. **Webhook SePay đóng mặc định (2026-12-27):** trả 404 trừ khi `SePay__Enabled=true` **và** secret riêng từ 24 ký tự, không phải giá trị mẫu trong repo. Thanh toán vẫn là VietQR + nhân viên xác nhận tay. Giữ nguyên các biến `VITE_SEPAY_*` (thông tin tài khoản để tạo mã VietQR). Bản này đã chạy trên production, webhook trả 404. Nếu phải quay về bản trước 2026-12-27 thì giữ `SePay__WebhookSecret`: code cũ bỏ qua kiểm tra chữ ký khi secret rỗng.
13. **Giới hạn gửi yêu cầu** tính theo IP thật của từng khách (mục cuối `X-Forwarded-For` trên Cloud Run; IPv6 gộp theo /64). CORS chỉ nhận `trangtran-hair.pages.dev` và các bản preview của nó.
14. **Nối đơn cũ theo SĐT do salon duyệt (2026-12-27):** đăng ký bằng một SĐT không còn tự nhận đơn vãng lai của số đó. Admin mở Khách hàng → **Nối đơn cũ**, gọi lại số để xác nhận rồi chọn đơn. Điểm chỉ tính trên đơn đã gắn với tài khoản. Không dùng OTP (tránh phí SMS).
15. **Đơn chuyển khoản đã hủy vẫn nhận tiền được:** nhân viên bấm **Đã nhận tiền — mở lại đơn** nếu còn đủ hàng và điểm. Đơn đã thanh toán vẫn khóa; đơn COD đã hủy không mở lại được. Hóa đơn dịch vụ giữ hàng 72 giờ, đơn shop giữ 15 phút.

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
- [x] **Giảm lượt đọc Firestore ở admin 2026-12-27:** backend 28/28 test, build FE qua, truy vấn mới chạy đúng trên Firestore thật; nhận biết lịch/đơn mới bằng **số lượng** (không phụ thuộc đồng hồ máy chủ); sửa script CI đỏ từ khi đổi `assets/v2`; smoke test mặc định chỉ đọc (`--write` mới tạo lịch/đơn thử). Mốc trước khi sửa: khoảng 1.100 lượt đọc/24 giờ
- [x] **Siết bảo mật 2026-12-27 (đã deploy):** đóng webhook SePay (secret production đang trùng giá trị mẫu công khai trong repo), giới hạn gửi theo từng khách, CORS hẹp lại, header bảo mật cho Pages, nâng `Microsoft.Bcl.Cryptography` 10.0.16 + `Microsoft.OpenApi` 2.13.1. Giả lập tấn công trên dữ liệu giả đều bị chặn, đặt lịch và xác nhận Paid bằng tay vẫn chạy
- [x] **Test toàn diện bằng thao tác thật 2026-12-27 (đã deploy):** chạy trên Firebase giả lập, không đụng dữ liệu thật — bấm qua giao diện khách + Platform Admin + Salon Admin, 18 trang ở cỡ điện thoại. Đã sửa các lỗi có từ trước:
  - khách vãng lai tiêu được điểm của khách khác;
  - sửa hóa đơn bị từ chối vẫn cộng thêm tồn kho/điểm;
  - mở lại đơn đã thanh toán trừ kho hai lần → đơn **Đã thanh toán không đổi trạng thái được nữa** (đơn đã hủy: xem quyết định 15);
  - nhiều đơn cùng lúc trừ thiếu kho;
  - hóa đơn dùng mã khuyến mãi đã hết lượt không sửa được;
  - Salon Admin đổi được email đăng nhập của chủ tiệm → chỉ Platform Admin sửa tài khoản admin; phải thu hồi quyền trước khi xóa;
  - trang Hóa đơn DV hiện "Đã thu 0 ₫" sai khi đang lọc, nút "Đã CK" không báo lỗi khi xác nhận hỏng;
  - nút Zalo ở thẻ sản phẩm bị lồng trong link.
- [x] **Sửa nốt các vấn đề còn lại 2026-12-27 (đã deploy):** 52/52 test backend, 108/108 kiểm tra API trên Firebase giả lập, màn hình mới và đăng nhập email đã bấm thử với thư viện mới
  - nối đơn cũ theo SĐT phải qua salon duyệt; `+84…` và `0…` được coi là cùng một số;
  - điểm, tổng chi tiêu, lượt mã khuyến mãi và trạng thái đơn đổi bằng giao dịch Firestore, không lệch khi hai người thao tác cùng lúc;
  - đơn lỗi hoặc bị hủy trả lại đúng một lần kho, điểm và lượt mã khuyến mãi;
  - nhân viên xác nhận chuyển khoản sau 15 phút không còn làm đơn tự hủy;
  - `npm audit` frontend còn 0 cảnh báo (firebase 12.19, axios 1.23, react-router 7.18, vite 6.4; ghim `@grpc/grpc-js` để chưa phải lên Firebase 13).
- [x] **Deploy + test trên production 2026-12-27** (`5dd143a`, `7f4adc9`): smoke test 38/38; đăng ký, đặt lịch, sửa hồ sơ, đăng nhập lại bằng khách thử trên web thật (tài khoản thử đã xóa khỏi Firebase Auth). Phát hiện và sửa: đặt lịch xong trang báo "Chưa chọn dịch vụ nào" thay vì "Đã gửi yêu cầu đặt lịch". Chưa thử trên production: thao tác admin, đăng nhập Google

---

## Việc còn lại (ưu tiên)

### Chờ owner

1. **Owner UAT trên production** (legal pages, register disclosure, Account → Quyền riêng tư, Admin privacy) — rồi mới duyệt Phase 1E.
2. Thêm GitHub secrets `CLOUDFLARE_API_TOKEN` + `CLOUDFLARE_ACCOUNT_ID` (Actions Pages workflow đang fail; Git integration vẫn deploy được).
3. Duyệt công bố pháp lý cuối + luật sư (`legalBasesReview`) — **HKD, liên hệ, email, shop showcase, điều khoản dịch vụ/SP đã điền 2026-11-25**.
4. **Duyệt remediation** bảo mật theo `docs/audit/*` / backlog — tách khỏi Phase 1 legal.
5. ~~Xác nhận SePay~~ — owner xác nhận 2026-12-27: dùng VietQR, không dùng SePay.
6. Duyệt kế hoạch tổng `MASTER_READINESS_PLAN.md` nếu chưa.
7. **Thử trên production bằng tài khoản thật:** đăng nhập Google, mở các trang admin, hủy hai lịch thử ("TEST" và "TEST SAU DEPLOY").

### Vận hành / SEO

6. GBP service areas + review; GSC tiếp URL dịch vụ khi còn hạn ngạch.
7. Demo Admin / handover — `JOB_SALON_STATUS.md`

### Kỹ thuật

8. NTFS / package.json ghost files.
8b. Chưa sửa, ít gặp: lưu chỉnh sửa hóa đơn đúng lúc người khác bấm đã thanh toán có thể ghi đè trạng thái.
8c. Chưa có Content-Security-Policy cho Pages.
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
