# Tìm kiếm salon & website — checklist vận hành

Mục tiêu: khách tìm **“salon Sóc Trăng / Cần Thơ / nhuộm balayage”** và **thông tin salon Trang Tran Hair** thấy NAP (tên–địa chỉ–điện thoại) thống nhất trên web, Google, mạng xã hội.

## Trên website (đã tích hợp)

| Kênh kỹ thuật | Nội dung |
|---------------|----------|
| JSON-LD | HairSalon, Organization (HKD), WebSite, FAQPage, Breadcrumb, WebPage |
| `llms.txt` | NAP + HKD + link trang quan trọng cho AI/search assistant |
| `sitemap.xml` | Trang công khai, gồm thông tin HKD & liên hệ |
| Meta / geo | `geo.position`, từ khóa địa phương |
| Footer | NAP + email hiển thị mọi trang khách |

**NAP chuẩn (dùng ở mọi nơi):**

- **Trang Tran Hair** · 18–19 LK2, KDC Tuấn Lan, Hùng Vương, TP. Sóc Trăng  
- **0986 586 058** · **trangtrang.060708@gmail.com**  
- **8:30–20:30** (T2–CN)

## Google Business Profile (GBP) — làm thủ công, miễn phí

1. Đăng nhập [Google Business](https://business.google.com) → tạo/chỉnh **Doanh nghiệp địa phương** “Trang Tran Hair”.
2. Địa chỉ & giờ **khớp 100%** với NAP trên (không dùng địa chỉ Cần Thơ).
3. Danh mục: *Hair salon* / *Beauty salon*.
4. Thêm dịch vụ: nhuộm, balayage, uốn, phục hồi.
5. Website: `https://trangtran-hair.pages.dev` (hoặc domain custom sau này).
6. Ảnh: logo, nội thất, before/after (có phép khách).
7. Bài đăng định kỳ: khuyến mãi, bảng giá, link `/appointment`.
8. **Xác minh** (thư/bưu điện/điện thoại) — bắt buộc để hiện Maps.

## Đồng bộ NAP bên ngoài

- Facebook Page: cùng địa chỉ, SĐT, link web.
- Instagram/TikTok bio: Sóc Trăng + link web.
- Zalo OA (nếu có): cùng số 0986586058.
- Mọi thư mục/đánh giá địa phương (Foody, v.v.): chỉ dùng NAP trên, không tạo địa chỉ ảo.

## Sau deploy

1. [Google Search Console](https://search.google.com/search-console) → thêm property → gửi `sitemap.xml`.
2. Kiểm tra [Rich Results Test](https://search.google.com/test/rich-results) với URL trang chủ.
3. Tìm thử: `Trang Tran Hair`, `salon tóc Sóc Trăng Tuấn Lan`, `site:trangtran-hair.pages.dev`.

## Lưu ý TMĐT showcase

Khi tắt bán online, FAQ và `/shop` mô tả **mua tại tiệm / Zalo** — tránh hứa đặt hàng TMĐT trong nội dung công khai.