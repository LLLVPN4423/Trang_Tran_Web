import type { LegalField } from './types'

/**
 * Transaction / shipping / refund policy choices.
 * Do not invent fees or deadlines. Checkout may show system fees separately — legal text stays empty until owner confirms.
 */
export const transactionPolicy = {
  acceptedPaymentMethods: {
    value:
      'Dịch vụ salon: thanh toán tại tiệm (tiền mặt/chuyển khoản theo thỏa thuận). Sản phẩm: mua tại salon hoặc liên hệ Zalo/điện thoại — website không có thanh toán sản phẩm trực tuyến.',
    status: 'CONFIRMED',
    purpose: 'Phương thức thanh toán đang có trong checkout.',
    usedBy: ['/chinh-sach-thanh-toan', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  paymentVerificationMethod: {
    value:
      'Nhân viên đối chiếu sao kê ngân hàng thực tế với mã nội dung chuyển khoản (PaymentCode) rồi cập nhật trạng thái Paid trên hệ thống. Website không tự xác nhận đã nhận tiền.',
    status: 'VERIFIED_FROM_CODE',
    purpose: 'Luồng xác minh thanh toán vận hành thực tế.',
    usedBy: ['/chinh-sach-thanh-toan', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  appointmentIsRequestOnly: {
    value:
      'Yêu cầu đặt lịch không đồng nghĩa lịch đã được xác nhận. Salon sẽ liên hệ và xác nhận sau khi nhân viên xử lý.',
    status: 'VERIFIED_FROM_CODE',
    purpose: 'Ngữ nghĩa nghiệp vụ appointment.',
    usedBy: ['/dieu-khoan-giao-dich', '/chinh-sach-giao-hang-doi-tra'],
    customerFacing: true,
  } satisfies LegalField<string>,

  fulfillmentMethods: {
    value: 'Sản phẩm: nhận tại salon hoặc theo thỏa thuận qua kênh liên hệ. Dịch vụ: thực hiện tại địa điểm salon sau khi lịch được xác nhận.',
    status: 'CONFIRMED',
    purpose: 'Phương thức fulfillment trong mã nguồn.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  shippingFeesPolicyText: {
    value: 'Không áp dụng giao hàng sản phẩm qua website (không đặt mua trực tuyến).',
    status: 'CONFIRMED',
    purpose:
      'Phí giao hàng chính thức công bố trong chính sách. (Hệ thống checkout có bảng phí kỹ thuật — không tự đưa vào văn bản pháp lý trước khi owner xác nhận.)',
    usedBy: ['/chinh-sach-giao-hang-doi-tra'],
    customerFacing: true,
  } satisfies LegalField<string>,

  deliveryTimeEstimates: {
    value: 'Không áp dụng — website không giao sản phẩm.',
    status: 'CONFIRMED',
    purpose: 'Thời gian giao hàng dự kiến theo khu vực.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra'],
    customerFacing: true,
  } satisfies LegalField<string>,

  productReturnConditions: {
    value:
      'Sản phẩm lỗi hoặc sai so với thỏa thuận khi mua tại salon: báo trong 07 ngày, nguyên seal/chưa qua sử dụng; đổi hoặc hoàn theo thỏa thuận tại điểm bán.',
    status: 'CONFIRMED',
    purpose: 'Điều kiện đổi/trả sản phẩm.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  productRefundConditions: {
    value:
      'Hoàn tiền sản phẩm (nếu có) qua chuyển khoản trong 07 ngày làm việc sau khi salon đồng ý; chỉ áp dụng mua tại salon/kênh liên hệ chính thức.',
    status: 'CONFIRMED',
    purpose: 'Điều kiện hoàn tiền sản phẩm.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra', '/chinh-sach-thanh-toan'],
    customerFacing: true,
  } satisfies LegalField<string>,

  productCancelConditions: {
    value: 'Không có hủy đơn sản phẩm trên website. Giao dịch sản phẩm tại salon thỏa thuận trực tiếp trước khi thanh toán.',
    status: 'CONFIRMED',
    purpose: 'Hủy đơn hàng sản phẩm trước/sau thanh toán.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  serviceCancelConditions: {
    value:
      'Hủy hoặc đổi lịch: báo trước ít nhất 24 giờ qua Zalo/điện thoại. Yêu cầu trên website là đặt lịch chờ xác nhận — salon liên hệ trước khi ghi nhận chính thức.',
    status: 'CONFIRMED',
    purpose: 'Hủy / đổi lịch dịch vụ salon.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra', '/dieu-khoan-giao-dich'],
    customerFacing: true,
  } satisfies LegalField<string>,

  serviceRefundConditions: {
    value:
      'Dịch vụ đã thực hiện không hoàn tiền; chỉnh sửa kỹ thuật (nếu có) theo thỏa thuận tại salon.',
    status: 'CONFIRMED',
    purpose: 'Hoàn tiền / bồi hoàn dịch vụ salon (nếu có).',
    usedBy: ['/chinh-sach-giao-hang-doi-tra'],
    customerFacing: true,
  } satisfies LegalField<string>,

  lateArrivalPolicy: {
    value:
      'Đến muộn quá 15 phút so với giờ đã thỏa thuận: salon có thể rút ngắn dịch vụ hoặc đổi ca tùy chỗ trống.',
    status: 'CONFIRMED',
    purpose: 'Quy định đến muộn khi đã xác nhận lịch.',
    usedBy: ['/chinh-sach-giao-hang-doi-tra'],
    customerFacing: true,
  } satisfies LegalField<string>,

  misTransferHandling: {
    value:
      'Liên hệ 0986 586 058, Zalo hoặc email trangtrang.060708@gmail.com trong 48 giờ, kèm biên lai và mã đơn (nếu có). Salon đối chiếu sao kê; xử lý trong 07 ngày làm việc. Áp dụng đơn cũ đã tạo trước khi ngừng đặt mua SP trên web.',
    status: 'CONFIRMED',
    purpose: 'Xử lý sai nội dung CK / thiếu-thừa tiền / chuyển trùng.',
    usedBy: ['/chinh-sach-thanh-toan'],
    customerFacing: true,
  } satisfies LegalField<string>,

  complaintResponseTime: {
    value:
      'Trong giờ 8:30–20:30 (T2–CN): phản hồi ban đầu trong 24–48 giờ; hoàn tất tùy mức độ, tối đa 07 ngày làm việc.',
    status: 'CONFIRMED',
    purpose: 'Thời gian phản hồi khiếu nại mục tiêu.',
    usedBy: ['/lien-he-khieu-nai'],
    customerFacing: true,
  } satisfies LegalField<string>,

  ecommerceNotificationStatus: {
    value:
      'Website không có chức năng đặt mua sản phẩm trực tuyến (chỉ giới thiệu sản phẩm + đặt lịch dịch vụ). Chưa nộp thông báo TMĐT kiểu bán hàng online; nếu bật lại checkout sản phẩm cần thủ tục theo quy định.',
    status: 'CONFIRMED',
    purpose: 'Trạng thái thủ tục thông báo TMĐT — cập nhật khi đã nộp.',
    usedBy: ['LEGAL_REVIEW_REQUIRED.md', '/thong-tin-ho-kinh-doanh'],
    customerFacing: false,
  } satisfies LegalField<string>,
} as const

export type TransactionPolicyKey = keyof typeof transactionPolicy
