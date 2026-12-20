/**
 * Cloudflare Pages — /assets/* (JS/CSS có hash).
 * File không tồn tại (chunk của bản deploy cũ) bị SPA fallback trả index.html với mã 200
 * và header immutable 1 năm → trình duyệt cache nhầm HTML, admin báo "Phiên bản web vừa cập nhật" mãi.
 * Trả 404 không cache để lazyWithRetry tải lại trang và lấy chunk mới.
 */
const IMMUTABLE = 'public, max-age=31536000, immutable'

export async function onRequest(context) {
  const response = await context.env.ASSETS.fetch(context.request)
  const contentType = response.headers.get('content-type') || ''

  if (contentType.includes('text/html')) {
    return new Response('Asset not found', {
      status: 404,
      headers: {
        'Content-Type': 'text/plain; charset=utf-8',
        'Cache-Control': 'no-store',
      },
    })
  }

  if (!response.ok) return response

  const headers = new Headers(response.headers)
  headers.set('Cache-Control', IMMUTABLE)
  return new Response(response.body, {
    status: response.status,
    statusText: response.statusText,
    headers,
  })
}
