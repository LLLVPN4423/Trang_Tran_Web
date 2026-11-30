# Owner Input Checklist — Trang Trần Hair

**Do not invent values.** Leave blank until owner supplies and approves publication.

---

## A. Household business identity (`/thong-tin-ho-kinh-doanh`)

| # | Field | Value | Approved to publish? |
|---|-------|-------|----------------------|
| A1 | Tên hộ kinh doanh đăng ký | | ☐ |
| A2 | Chủ hộ / người đại diện (nếu công bố) | | ☐ |
| A3 | Số đăng ký / thông tin đăng ký HKD | | ☐ |
| A4 | Địa chỉ đăng ký kinh doanh | | ☐ |
| A5 | Địa điểm salon thực tế (đã public: Tuấn Lan, Sóc Trăng — xác nhận còn đúng) | | ☐ |
| A6 | Giờ mở cửa chính thức | | ☐ |
| A7 | Domain / URL chính thức | `https://trangtran-hair.pages.dev` (confirm) | ☐ |
| A8 | Hotline / Zalo / email hỗ trợ chính thức để đưa vào chính sách | | ☐ |

---

## B. E-commerce notification (Luật 122 / NĐ 248)

| # | Question | Answer |
|---|----------|--------|
| B1 | Xác nhận website bán hàng online (shop/checkout) thuộc diện thông báo? (lawyer if needed) | |
| B2 | Đã nộp thông báo TMĐT chưa? | Owner confirmed: **chưa** — update if changes |
| B3 | Ai nộp hồ sơ? Tài khoản online.gov.vn? | |
| B4 | Tài liệu HKD cần chuẩn bị (list from authority) | |

Website team prepares checklist/content only — **does not file** on owner's behalf.

---

## C. Policy content decisions

| # | Topic | Decision |
|---|-------|----------|
| C1 | Thời hạn giữ dữ liệu đơn hàng / lịch hẹn | |
| C2 | Liên hệ tiếp nhận yêu cầu dữ liệu cá nhân (DSR) | |
| C3 | Quy trình hủy / đổi lịch hẹn; đến muộn | |
| C4 | Hoàn tiền dịch vụ (có/không; điều kiện) | |
| C5 | Khu vực giao hàng sản phẩm; phí; SLA (không bịa) | |
| C6 | Đổi trả sản phẩm: điều kiện, thời hạn | |
| C7 | Sai nội dung CK / thiếu-thừa tiền / chuyển trùng | |
| C8 | Thời gian phản hồi khiếu nại mục tiêu | |
| C9 | Kênh leo thang khiếu nại | |
| C10 | Có làm marketing SMS/Zalo/email không? (mặc định: không) | |

---

## D. Security / ops

| # | Question | Answer |
|---|----------|--------|
| D1 | CORS: chỉ production origin hay thêm preview URLs cụ thể? | |
| D2 | SePay: giữ endpoint (khuyến nghị) — xác nhận **không** bật làm verifier live | |
| D3 | Cloud Run: `SEPAY_WEBHOOK_SECRET` có set không? (**UNVERIFIED** từ phía kỹ thuật) | |
| D4 | SOP: chỉ mark Paid khi khớp sao kê + PaymentCode? | |
| D5 | Có chia sẻ link `?token=` qua Zalo/FB không? | |
| D6 | Firestore: client có ghi trực tiếp không? Export rules? | |
| D7 | Backup Firestore / khôi phục: ai chịu trách nhiệm? | |

---

## E. Marketing / SEO

| # | Question | Answer |
|---|----------|--------|
| E1 | Google Business Profile: đã claim? service areas? | |
| E2 | Có muốn hiện soft-link `/khu-vuc` ở footer không? | |
| E3 | Nội dung trước/sau, testimonial: nguồn thật? | |
| E4 | Analytics (GA/GTM): có triển khai không? (privacy notice nếu có) | |

---

## F. Sign-off

| Milestone | Owner date |
|-----------|------------|
| Phase 0 inputs complete | |
| Policy texts approved (no placeholders) | |
| Authorization to start Phase 1 implementation | |
| Authorization for production deploy after Phase 6 | |
