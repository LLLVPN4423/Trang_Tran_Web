import { Link } from 'react-router-dom'
import { businessInfo, getLegalPageByPath } from '@/shared/config/legal'
import { useCommerceLegalPolicy } from '@/shared/legal/useCommerceLegalPolicy'
import { LegalFieldView } from '../components/LegalFieldView'
import { PendingPolicyNote, PolicyPageLayout, PolicySection } from '../components/PolicyPageLayout'

const meta = getLegalPageByPath('/chinh-sach-giao-hang-doi-tra')!

export function ShippingReturnsPage() {
  const { policy, retailOrderingOnline } = useCommerceLegalPolicy()

  return (
    <PolicyPageLayout meta={meta}>
      <PolicySection title="A. Sản phẩm vật lý">
        <h3 className="font-display text-xl text-ink">A1. Giao nhận</h3>
        <LegalFieldView label="Phương thức" field={policy.fulfillmentMethods} />
        <p>
          {retailOrderingOnline
            ? 'Đặt mua sản phẩm trên website: chọn nhận tại salon hoặc giao hàng (nếu có trên form).'
            : 'Website hiện không có chức năng đặt giao sản phẩm trực tuyến. Chính sách dưới đây áp dụng khi khách mua sản phẩm tại salon hoặc qua kênh liên hệ chính thức.'}
        </p>
        <LegalFieldView label="Phí giao hàng (văn bản chính sách)" field={policy.shippingFeesPolicyText} />
        <LegalFieldView label="Thời gian giao dự kiến" field={policy.deliveryTimeEstimates} />
        <LegalFieldView label="Địa điểm nhận tại salon" field={businessInfo.operatingAddress} />

        <h3 className="mt-6 font-display text-xl text-ink">A2. Đổi trả · hoàn tiền · hủy đơn</h3>
        <LegalFieldView label="Đổi / trả sản phẩm" field={policy.productReturnConditions} />
        <LegalFieldView label="Hoàn tiền sản phẩm" field={policy.productRefundConditions} />
        <LegalFieldView label="Hủy đơn" field={policy.productCancelConditions} />
        <PendingPolicyNote topic="Hàng hư hỏng / sai sản phẩm khi nhận" />
      </PolicySection>

      <PolicySection title="B. Dịch vụ salon">
        <p>
          Dịch vụ được thực hiện tại địa điểm salon (sau khi lịch được nhân viên xác nhận). Địa chỉ đăng ký / địa điểm
          hoạt động công bố tại{' '}
          <Link to="/thong-tin-ho-kinh-doanh" className="text-gold-700 hover:text-gold-300">
            Thông tin hộ kinh doanh
          </Link>
          .
        </p>
        <p className="font-medium text-ink">{policy.appointmentIsRequestOnly.value}</p>
        <LegalFieldView label="Hủy / đổi lịch" field={policy.serviceCancelConditions} />
        <LegalFieldView label="Hoàn tiền / bồi hoàn dịch vụ" field={policy.serviceRefundConditions} />
        <LegalFieldView label="Đến muộn" field={policy.lateArrivalPolicy} />
      </PolicySection>

      <PolicySection title="C. Liên hệ">
        <p>
          <Link to="/lien-he-khieu-nai" className="text-gold-700 hover:text-gold-300">
            Liên hệ & khiếu nại
          </Link>
          {' · '}
          <Link to="/chinh-sach-thanh-toan" className="text-gold-700 hover:text-gold-300">
            Chính sách thanh toán
          </Link>
        </p>
      </PolicySection>
    </PolicyPageLayout>
  )
}
