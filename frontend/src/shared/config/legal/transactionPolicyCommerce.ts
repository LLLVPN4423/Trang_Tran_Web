import type { LegalField } from './types'
import { transactionPolicy } from './transactionPolicy'

/** Văn bản pháp lý khi website **bật** đặt mua sản phẩm trực tuyến (TMĐT). */
const retailOnlineOverrides = {
  acceptedPaymentMethods: {
    ...transactionPolicy.acceptedPaymentMethods,
    value:
      'Dịch vụ salon: thanh toán tại tiệm hoặc theo hóa đơn dịch vụ trên web. Sản phẩm trên website: chuyển khoản (VietQR) hoặc COD theo lựa chọn khi đặt hàng; salon đối chiếu và xác nhận thanh toán.',
  } satisfies LegalField<string>,

  fulfillmentMethods: {
    ...transactionPolicy.fulfillmentMethods,
    value:
      'Sản phẩm: nhận tại salon hoặc giao hàng (nếu chọn trên form đặt hàng). Dịch vụ: thực hiện tại salon sau khi lịch được xác nhận.',
  } satisfies LegalField<string>,

  shippingFeesPolicyText: {
    ...transactionPolicy.shippingFeesPolicyText,
    value:
      'Phí giao hàng (nếu chọn nhận tại địa chỉ) hiển thị trên trang thanh toán đơn hàng theo khu vực hệ thống; thanh toán cùng đơn.',
  } satisfies LegalField<string>,

  deliveryTimeEstimates: {
    ...transactionPolicy.deliveryTimeEstimates,
    value:
      'Giao hàng trong khu vực Sóc Trăng / ĐBSCL: thỏa thuận sau khi đơn được xác nhận, thường 1–3 ngày làm việc (chưa tính ngày lễ).',
  } satisfies LegalField<string>,

  productCancelConditions: {
    ...transactionPolicy.productCancelConditions,
    value:
      'Đơn sản phẩm trên website ở trạng thái chờ thanh toán có thể hủy theo hướng dẫn trên đơn; sau khi salon xác nhận thanh toán — liên hệ kênh chính thức để thỏa thuận hủy/đổi.',
  } satisfies LegalField<string>,

  productRefundConditions: {
    ...transactionPolicy.productRefundConditions,
    value:
      'Hoàn tiền đơn sản phẩm online (nếu đồng ý) qua chuyển khoản trong 07 ngày làm việc sau khi salon xác nhận; áp dụng theo chính sách đổi trả công bố.',
  } satisfies LegalField<string>,

  ecommerceNotificationStatus: {
    ...transactionPolicy.ecommerceNotificationStatus,
    value:
      'Website có chức năng đặt mua sản phẩm trực tuyến (chuyển khoản/COD). Chủ hộ kinh doanh chịu trách nhiệm đảm bảo thủ tục TMĐT / thông báo bán hàng online theo quy định khi bật tính năng này.',
    customerFacing: true,
  } satisfies LegalField<string>,
} as const

export type CommercePolicyKey = keyof typeof retailOnlineOverrides

export function resolveTransactionPolicy(retailOrderingOnline: boolean) {
  if (!retailOrderingOnline) return transactionPolicy
  return { ...transactionPolicy, ...retailOnlineOverrides }
}

export const businessActivitySummaryOnline: LegalField<string> = {
  value:
    'Cung cấp dịch vụ làm tóc tại salon; đặt lịch dịch vụ qua website. Bán sản phẩm chăm sóc tóc trực tuyến trên website (đặt hàng, thanh toán theo chính sách công bố).',
  status: 'CONFIRMED',
  purpose: 'Mô tả hoạt động khi TMĐT bật.',
  usedBy: ['/thong-tin-ho-kinh-doanh', '/dieu-khoan-giao-dich'],
  customerFacing: true,
}