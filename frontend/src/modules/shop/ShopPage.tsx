import { ModuleErrorBoundary } from '@/shared/components/ModuleErrorBoundary'
import { PageLayout } from '@/shared/components/PageLayout'
import { LoadingState } from '@/shared/components/LoadingState'
import { ApiErrorState } from '@/shared/components/ApiErrorState'
import { ProductCard } from '@/modules/catalog/components/ProductCard'
import { useCatalogData } from '@/modules/catalog/hooks/useCatalogData'
import { Link } from 'react-router-dom'
import { RETAIL_SHOWCASE_NOTICE } from '@/shared/config/retailOnline'
import { SALON_PUBLIC } from '@/shared/lib/salonPublicInfo'
import { useRetailShowcase } from '@/shared/commerce/RetailCommerceProvider'

export function ShopPage() {
  return (
    <ModuleErrorBoundary moduleName="Shop">
      <ShopContent />
    </ModuleErrorBoundary>
  )
}

function ShopContent() {
  const { showcase, loading: commerceLoading } = useRetailShowcase()
  const { data, error, loading, reload } = useCatalogData()
  const products = data?.products ?? []

  return (
    <PageLayout>
      <div className="section-inner px-5 py-12 sm:px-8 sm:py-16">
        <p className="section-eyebrow">Moroccanoil</p>
        <h1 className="section-title">
          {showcase && !commerceLoading ? 'Sản phẩm salon đang sử dụng' : 'Mua sản phẩm Moroccanoil'}
        </h1>
        <p className="section-body mt-4 max-w-2xl">
          {showcase ? (
            <>
              {RETAIL_SHOWCASE_NOTICE}{' '}
              <a href={SALON_PUBLIC.zalo} className="text-gold-700 hover:text-gold-300">
                Zalo {SALON_PUBLIC.phoneDisplay}
              </a>
              .
            </>
          ) : (
            <>
              Chọn sản phẩm, thêm vào giỏ và thanh toán tại{' '}
              <Link to="/booking" className="text-gold-700 hover:text-gold-300">
                trang thanh toán
              </Link>
              .
            </>
          )}{' '}
          <Link to="/catalog" className="text-gold-700 hover:text-gold-300">
            Bảng giá dịch vụ
          </Link>
          {' · '}
          <Link to="/appointment" className="text-gold-700 hover:text-gold-300">
            Đặt lịch dịch vụ
          </Link>
          .
        </p>

        {loading && <LoadingState label="Đang tải sản phẩm..." />}
        {error && !loading && <ApiErrorState message={error} onRetry={reload} />}

        {!loading && !error && (
          <div className="mt-10 grid grid-cols-2 gap-2.5 sm:gap-4 lg:grid-cols-3">
            {products.map((product) => (
              <ProductCard key={product.id} product={product} />
            ))}
            {products.length === 0 && (
              <p className="col-span-full py-12 text-center text-ink-subtle">Chưa có sản phẩm.</p>
            )}
          </div>
        )}
      </div>
    </PageLayout>
  )
}