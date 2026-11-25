import type { LegalField } from './types'

/**
 * Household-business / operator identity for legal pages.
 * Do NOT copy SEO constants from salonPublicInfo without owner confirmation.
 */
export const businessInfo = {
  ownerName: {
    value: 'Trần Xuân Trang',
    status: 'CONFIRMED',
    purpose: 'Chủ hộ / người vận hành website (theo thông tin chủ sở hữu cung cấp). Không đồng nghĩa tên HKD đăng ký.',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/dieu-khoan-giao-dich', '/chinh-sach-bao-mat'],
    customerFacing: true,
  } satisfies LegalField<string>,

  registeredBusinessName: {
    value: 'Trần Xuân Trang',
    status: 'CONFIRMED',
    purpose: 'Tên hộ kinh doanh đúng theo giấy đăng ký.',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/dieu-khoan-giao-dich', '/lien-he-khieu-nai'],
    customerFacing: true,
  } satisfies LegalField<string>,

  taxCode: {
    value: '2200718440',
    status: 'CONFIRMED',
    purpose: 'Mã số thuế (nếu công bố theo yêu cầu pháp lý / quyết định chủ sở hữu).',
    usedBy: ['/thong-tin-ho-kinh-doanh'],
    customerFacing: true,
  } satisfies LegalField<string>,

  registrationNumber: {
    value: '59A8011045',
    status: 'CONFIRMED',
    purpose: 'Số đăng ký hộ kinh doanh.',
    usedBy: ['/thong-tin-ho-kinh-doanh'],
    customerFacing: true,
  } satisfies LegalField<string>,

  registrationDate: {
    value: '15/12/2025',
    status: 'CONFIRMED',
    purpose: 'Ngày đăng ký hộ kinh doanh.',
    usedBy: ['/thong-tin-ho-kinh-doanh'],
    customerFacing: true,
  } satisfies LegalField<string>,

  registeredAddress: {
    value:
      '381/51B đường Nguyễn Huệ, khóm 2, phường 9, thành phố Sóc Trăng, tỉnh Sóc Trăng',
    status: 'CONFIRMED',
    purpose: 'Địa chỉ đăng ký kinh doanh trên giấy phép.',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/chinh-sach-bao-mat'],
    customerFacing: true,
  } satisfies LegalField<string>,

  operatingAddress: {
    value: '19 LK2, khu dân cư Tuấn Lan, phường 6, Hùng Vương, TP. Sóc Trăng',
    status: 'CONFIRMED',
    purpose:
      'Địa điểm salon thực tế nếu khác địa chỉ đăng ký. Không tự điền từ bản SEO công khai cho đến khi chủ sở hữu xác nhận.',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/chinh-sach-giao-hang-doi-tra', '/lien-he-khieu-nai'],
    customerFacing: true,
  } satisfies LegalField<string>,

  officialPhone: {
    value: '0986 586 058',
    status: 'CONFIRMED',
    purpose: 'Số điện thoại liên hệ chính thức cho chính sách / khiếu nại.',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/lien-he-khieu-nai', '/chinh-sach-thanh-toan'],
    customerFacing: true,
  } satisfies LegalField<string>,

  supportPhone: {
    value: '0986 586 058',
    status: 'CONFIRMED',
    purpose: 'Số hỗ trợ khách hàng (nếu khác số chính thức).',
    usedBy: ['/lien-he-khieu-nai', '/chinh-sach-thanh-toan'],
    customerFacing: true,
  } satisfies LegalField<string>,

  businessEmail: {
    value: 'trangtrang.060708@gmail.com',
    status: 'CONFIRMED',
    purpose: 'Email doanh nghiệp công bố.',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/lien-he-khieu-nai', '/chinh-sach-bao-mat'],
    customerFacing: true,
  } satisfies LegalField<string>,

  complaintContact: {
    value:
      'Điện thoại 0986 586 058 · Zalo https://zalo.me/0986586058 · Email trangtrang.060708@gmail.com',
    status: 'CONFIRMED',
    purpose: 'Kênh tiếp nhận khiếu nại (SĐT / email / Zalo chính thức).',
    usedBy: ['/lien-he-khieu-nai', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  privacyRequestContact: {
    value:
      'Điện thoại 0986 586 058 · Zalo https://zalo.me/0986586058 · Email trangtrang.060708@gmail.com · hoặc Tài khoản → Quyền riêng tư trên website.',
    status: 'CONFIRMED',
    purpose: 'Kênh tiếp nhận yêu cầu quyền dữ liệu cá nhân.',
    usedBy: ['/chinh-sach-bao-mat', '/lien-he-khieu-nai'],
    customerFacing: true,
  } satisfies LegalField<string>,

  supportHours: {
    value: '8:30 – 20:30 (Thứ Hai – Chủ Nhật)',
    status: 'CONFIRMED',
    purpose: 'Giờ hỗ trợ khách hàng / phản hồi khiếu nại.',
    usedBy: ['/lien-he-khieu-nai', '/thong-tin-ho-kinh-doanh'],
    customerFacing: true,
  } satisfies LegalField<string>,

  websiteUrl: {
    value: 'https://trangtran-hair.pages.dev',
    status: 'CONFIRMED',
    purpose: 'URL website đang vận hành (Cloudflare Pages).',
    usedBy: ['/thong-tin-ho-kinh-doanh', 'all-legal-pages'],
    customerFacing: true,
  } satisfies LegalField<string>,

  businessActivitySummary: {
    value:
      'Cung cấp dịch vụ làm tóc tại salon; đặt lịch dịch vụ qua website. Giới thiệu sản phẩm chăm sóc tóc salon đang dùng — không đặt mua sản phẩm trực tuyến trên website.',
    status: 'CONFIRMED',
    purpose: 'Mô tả hoạt động trên website (không thay thế ngành nghề đăng ký HKD).',
    usedBy: ['/thong-tin-ho-kinh-doanh', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,
} as const

export type BusinessInfoKey = keyof typeof businessInfo
