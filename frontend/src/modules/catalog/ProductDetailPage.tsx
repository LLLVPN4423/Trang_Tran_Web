import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { fetchProduct } from '@/shared/api/endpoints'
import type { ProductResponse } from '@/shared/api/types'
import { useCartStore } from '@/shared/store/cartStore'
import { selectCartItemCount } from '@/shared/store/cartSelectors'
import { ModuleErrorBoundary } from '@/shared/components/ModuleErrorBoundary'
import { PageLayout } from '@/shared/components/PageLayout'
import { LoadingState } from '@/shared/components/LoadingState'
import { ApiErrorState } from '@/shared/components/ApiErrorState'
import { ProductGalleryFromProduct } from './components/ProductGallery'
import { getProductGallery } from '@/shared/lib/productMedia'
import { RETAIL_SHOWCASE_NOTICE } from '@/shared/config/retailOnline'
import { useRetailShowcase } from '@/shared/commerce/RetailCommerceProvider'
import { formatVnd } from '@/shared/api/types'
import { SALON_PUBLIC } from '@/shared/lib/salonPublicInfo'

export function ProductDetailPage() {
  return (
    <ModuleErrorBoundary moduleName="ProductDetail">
      <ProductDetailContent />
    </ModuleErrorBoundary>
  )
}

function ProductDetailContent() {
  const { id } = useParams<{ id: string }>()
  const [product, setProduct] = useState<ProductResponse | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [added, setAdded] = useState(false)
  const addProduct = useCartStore((s) => s.addProduct)
  const itemCount = useCartStore(selectCartItemCount)
  const { showcase } = useRetailShowcase()

  useEffect(() => {
    if (!id) return
    setLoading(true)
    setError(null)
    fetchProduct(id)
      .then(setProduct)
      .catch((err) => setError(err instanceof Error ? err.message : 'Không tải được sản phẩm'))
      .finally(() => setLoading(false))
  }, [id])

  const outOfStock = (product?.stock ?? 0) <= 0
  const galleryCount = product ? getProductGallery(product).length : 0

  const handleAdd = () => {
    if (!product || outOfStock) return
    addProduct(product)
    setAdded(true)
    setTimeout(() => setAdded(false), 1500)
  }

  return (
    <PageLayout>
      <div className="section-inner px-5 py-12 sm:px-8 sm:py-16">
        <Link to="/shop" className="text-xs uppercase tracking-widest text-gold-700 hover:text-gold-300">
          ← Sản phẩm salon
        </Link>

        {loading && (
          <div className="mt-10">
            <LoadingState label="Đang tải sản phẩm..." />
          </div>
        )}
        {error && !loading && (
          <div className="mt-10">
            <ApiErrorState message={error} />
          </div>
        )}

        {!loading && !error && product && !product.isActive && (
          <p className="mt-10 text-center text-ink-subtle">Sản phẩm không còn giới thiệu.</p>
        )}

        {!loading && !error && product && product.isActive && (
          <div className="mt-8 grid gap-10 lg:grid-cols-2 lg:gap-14">
            <div>
              <ProductGalleryFromProduct product={product} />
            </div>

            <div>
              <p className="catalog-card-meta mb-2 sm:text-[0.65rem]">{product.brand}</p>
              <h1 className="catalog-detail-title">{product.name}</h1>
              {showcase ? (
                <p className="mt-4 text-sm leading-relaxed text-ink-muted">{RETAIL_SHOWCASE_NOTICE}</p>
              ) : (
                <>
                  <p className="mt-4 font-serif text-3xl text-gold-500">{formatVnd(product.price)}</p>
                  <p className="mt-2 text-sm text-ink-subtle">
                    {outOfStock ? 'Hết hàng' : `Còn ${product.stock} sản phẩm`}
                    {galleryCount > 0 && ` · ${galleryCount} ảnh`}
                    {product.videoUrl && ' · Có video'}
                  </p>
                </>
              )}

              {product.description && (
                <div className="mt-8 border-t border-edge/80 pt-6">
                  <h2 className="text-xs uppercase tracking-widest text-ink-subtle">Mô tả</h2>
                  <p className="mt-3 whitespace-pre-line text-sm leading-relaxed text-ink-muted">
                    {product.description}
                  </p>
                </div>
              )}

              <div className="mt-8 flex flex-wrap gap-3">
                {showcase ? (
                  <>
                    <a href={SALON_PUBLIC.zalo} className="btn-gold">
                      Liên hệ Zalo
                    </a>
                    <a href={`tel:${SALON_PUBLIC.phoneRaw}`} className="btn-editorial px-6 py-3">
                      {SALON_PUBLIC.phoneDisplay}
                    </a>
                  </>
                ) : (
                  <>
                    <button
                      type="button"
                      onClick={handleAdd}
                      disabled={outOfStock}
                      className="btn-gold disabled:cursor-not-allowed disabled:opacity-40"
                    >
                      {added ? 'Đã thêm ✓' : 'Thêm vào giỏ'}
                    </button>
                    {itemCount > 0 && (
                      <Link to="/booking" className="btn-editorial px-6 py-3">
                        Thanh toán ({itemCount})
                      </Link>
                    )}
                  </>
                )}
              </div>
            </div>
          </div>
        )}
      </div>
    </PageLayout>
  )
}