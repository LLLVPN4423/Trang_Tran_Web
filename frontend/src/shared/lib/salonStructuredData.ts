import { buildFaqJsonLd } from '@/shared/lib/salonFaq'
import { SALON_PUBLIC, buildHairSalonJsonLd, salonOgImageUrl } from '@/shared/lib/salonPublicInfo'

const SALON_ID = '#trang-tran-hair-salon'

export function buildHairSalonNode(origin: string) {
  return {
    ...buildHairSalonJsonLd(origin),
    '@id': `${origin}${SALON_ID}`,
    hasMap: SALON_PUBLIC.mapsSearchUrl,
    parentOrganization: { '@id': `${origin}/#organization` },
  }
}

export function buildWebSiteJsonLd(origin: string) {
  return {
    '@type': 'WebSite',
    '@id': `${origin}/#website`,
    // Tên ngắn — Google site name ưu tiên brand ngắn, không dùng "Cloudflare"
    name: 'Trang Tran Hair',
    alternateName: [SALON_PUBLIC.name, SALON_PUBLIC.nameVi, 'Salon Trang Tran'],
    url: origin,
    description: `Salon tóc Sóc Trăng — nhận khách Cần Thơ & ĐBSCL. Nhuộm, uốn, balayage. ${SALON_PUBLIC.address}.`,
    inLanguage: 'vi-VN',
    publisher: { '@id': `${origin}${SALON_ID}` },
  }
}

const BREADCRUMB_LABELS: Record<string, string> = {
  '/catalog': 'Bảng giá dịch vụ',
  '/appointment': 'Đặt lịch',
  '/shop': 'Sản phẩm salon Moroccanoil',
  '/khu-vuc': 'Khu vực phục vụ',
  '/booking': 'Thanh toán',
  '/login': 'Đăng nhập',
  '/register': 'Đăng ký',
  '/thong-tin-ho-kinh-doanh': 'Thông tin hộ kinh doanh',
  '/lien-he-khieu-nai': 'Liên hệ & khiếu nại',
  '/chinh-sach-bao-mat': 'Chính sách bảo mật',
  '/chinh-sach-thanh-toan': 'Chính sách thanh toán',
}

export function buildBreadcrumbJsonLd(origin: string, pathname: string) {
  if (pathname === '/' || pathname.startsWith('/admin')) return null
  const label = BREADCRUMB_LABELS[pathname]
  if (!label) return null
  return {
    '@type': 'BreadcrumbList',
    itemListElement: [
      { '@type': 'ListItem', position: 1, name: 'Trang chủ', item: `${origin}/` },
      { '@type': 'ListItem', position: 2, name: label, item: `${origin}${pathname}` },
    ],
  }
}

function buildOrganizationJsonLd(origin: string) {
  return {
    '@type': 'Organization',
    '@id': `${origin}/#organization`,
    name: SALON_PUBLIC.legalName,
    legalName: SALON_PUBLIC.legalName,
    url: `${origin}/thong-tin-ho-kinh-doanh`,
    taxID: SALON_PUBLIC.taxId,
    email: SALON_PUBLIC.email,
    telephone: `+84${SALON_PUBLIC.phoneRaw.replace(/^0/, '')}`,
    address: {
      '@type': 'PostalAddress',
      streetAddress: '18–19 LK2, KDC Tuấn Lan, Hùng Vương',
      addressLocality: 'Sóc Trăng',
      addressRegion: 'Sóc Trăng',
      addressCountry: 'VN',
    },
  }
}

export function buildSalonGraphJsonLd(origin: string, pathname: string) {
  const graph: object[] = [
    buildHairSalonNode(origin),
    buildWebSiteJsonLd(origin),
    buildOrganizationJsonLd(origin),
    buildFaqJsonLd(),
  ]
  const crumb = buildBreadcrumbJsonLd(origin, pathname)
  if (crumb) graph.push(crumb)
  if (pathname && pathname !== '/') {
    graph.push({
      '@type': 'WebPage',
      '@id': `${origin}${pathname}#webpage`,
      url: `${origin}${pathname}`,
      name: BREADCRUMB_LABELS[pathname] ?? 'Trang Tran Hair',
      isPartOf: { '@id': `${origin}/#website` },
      about: { '@id': `${origin}#trang-tran-hair-salon` },
      inLanguage: 'vi-VN',
    })
  }
  return { '@context': 'https://schema.org', '@graph': graph }
}

export { salonOgImageUrl }
