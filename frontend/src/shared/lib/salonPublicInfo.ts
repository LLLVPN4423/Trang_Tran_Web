import { SALON_META_KEYWORDS } from '@/shared/lib/salonKeywords'
import { buildAreaServedJsonLd } from '@/shared/lib/salonServiceArea'

/** Thông tin công khai salon — SEO, JSON-LD, CTA (đồng bộ với site content mặc định). */
export const SALON_PUBLIC = {
  name: 'Trang Tran Hair Salon',
  nameVi: 'Salon Trang Trần',
  siteUrl: 'https://trangtran-hair.pages.dev',
  phoneRaw: '0986586058',
  phoneDisplay: '0986 586 058',
  address: '18–19 LK2, KDC Tuấn Lan, Hùng Vương, TP. Sóc Trăng',
  openingHours: '8:30 – 20:30, Thứ Hai – Chủ Nhật',
  geo: { latitude: 9.6032, longitude: 105.98 },
  keywords: SALON_META_KEYWORDS,
  facebook: 'https://www.facebook.com/TrangTranHair/',
  portfolioUrl: 'https://trang-tran-portfolio.vercel.app/',
  zalo: 'https://zalo.me/0986586058',
  email: 'trangtrang.060708@gmail.com',
  /** Tên HKD công bố — khớp trang thông tin doanh nghiệp. */
  legalName: 'Trần Xuân Trang',
  taxId: '2200718440',
  mapsSearchUrl:
    'https://www.google.com/maps/search/?api=1&query=18-19+LK2+Tu%E1%BA%A5n+Lan+H%C3%B9ng+V%C6%B0%C6%A1ng+S%C3%B3c+Tr%C4%83ng',
  /** Ảnh preview khi share link (Facebook/Zalo) — file có sẵn trên host, không phí CDN riêng. */
  ogImagePath: '/images/hero/Hero.jpg',
  /** Tiệm ở Sóc Trăng; nhận khách đi từ Cần Thơ & ĐBSCL (không giả địa chỉ Cần Thơ). */
  serviceAreaSummary:
    'Phục vụ khách Sóc Trăng và nhận khách từ Cần Thơ, Hậu Giang, Vĩnh Long, Bạc Liêu (Đồng bằng sông Cửu Long).',
} as const

export function salonOgImageUrl(origin: string = SALON_PUBLIC.siteUrl): string {
  return `${origin.replace(/\/$/, '')}${SALON_PUBLIC.ogImagePath}`
}

export function buildHairSalonJsonLd(origin: string = SALON_PUBLIC.siteUrl) {
  return {
    '@type': 'HairSalon',
    name: SALON_PUBLIC.name,
    alternateName: SALON_PUBLIC.nameVi,
    url: origin,
    telephone: `+84${SALON_PUBLIC.phoneRaw.replace(/^0/, '')}`,
    address: {
      '@type': 'PostalAddress',
      streetAddress: '18–19 LK2, KDC Tuấn Lan, Hùng Vương',
      addressLocality: 'Sóc Trăng',
      addressRegion: 'Sóc Trăng',
      addressCountry: 'VN',
    },
    geo: {
      '@type': 'GeoCoordinates',
      latitude: SALON_PUBLIC.geo.latitude,
      longitude: SALON_PUBLIC.geo.longitude,
    },
    openingHoursSpecification: [
      {
        '@type': 'OpeningHoursSpecification',
        dayOfWeek: ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'],
        opens: '08:30',
        closes: '20:30',
      },
    ],
    email: SALON_PUBLIC.email,
    taxID: SALON_PUBLIC.taxId,
    identifier: {
      '@type': 'PropertyValue',
      name: 'Mã số thuế',
      value: SALON_PUBLIC.taxId,
    },
    contactPoint: [
      {
        '@type': 'ContactPoint',
        telephone: `+84${SALON_PUBLIC.phoneRaw.replace(/^0/, '')}`,
        contactType: 'customer service',
        availableLanguage: ['Vietnamese'],
        areaServed: 'VN',
        url: SALON_PUBLIC.zalo,
      },
      {
        '@type': 'ContactPoint',
        email: SALON_PUBLIC.email,
        contactType: 'customer support',
        availableLanguage: ['Vietnamese'],
      },
    ],
    potentialAction: [
      {
        '@type': 'ReserveAction',
        target: {
          '@type': 'EntryPoint',
          urlTemplate: `${origin}/appointment`,
          inLanguage: 'vi-VN',
          actionPlatform: [
            'http://schema.org/DesktopWebPlatform',
            'http://schema.org/MobileWebPlatform',
          ],
        },
        name: 'Đặt lịch salon online',
      },
    ],
    sameAs: [
      origin,
      `${origin}/thong-tin-ho-kinh-doanh`,
      SALON_PUBLIC.facebook,
      SALON_PUBLIC.portfolioUrl,
      SALON_PUBLIC.mapsSearchUrl,
      'https://www.instagram.com/trang_tran_hair',
      'https://www.tiktok.com/@trangtranhair',
    ],
    priceRange: '$$',
    areaServed: buildAreaServedJsonLd(),
    knowsAbout: [
      'nhuộm tóc',
      'balayage',
      'uốn tóc',
      'duỗi tóc',
      'phục hồi tóc',
      'salon tóc Sóc Trăng',
      'làm tóc Cần Thơ',
      'salon tóc Đồng bằng sông Cửu Long',
    ],
    description: `${SALON_PUBLIC.nameVi} tại ${SALON_PUBLIC.address}. ${SALON_PUBLIC.serviceAreaSummary} Đặt lịch ${SALON_PUBLIC.phoneDisplay}.`,
    image: salonOgImageUrl(origin),
  }
}
