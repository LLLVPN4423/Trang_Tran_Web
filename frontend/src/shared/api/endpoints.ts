import { apiClient } from './client'
import { normalizeFulfillmentMethod, normalizeOrderKind, normalizePaymentMethod } from '@/shared/lib/orderLabels'
import { normalizeFulfillmentStatus } from '@/shared/lib/orderFulfillment'
import { mergeSiteContentForm } from '@/shared/lib/siteContentDefaults'
import type {
  CreateOrderRequest,
  CreateProductRequest,
  CreatePromotionRequest,
  CreateServiceRequest,
  CustomerResponse,
  LoyaltySummaryResponse,
  LoyaltyTransactionResponse,
  OrderResponse,
  OrderStatus,
  OrderKind,
  CreateServiceInvoiceRequest,
  UpdateServiceInvoiceRequest,
  ProductResponse,
  PromotionResponse,
  ServiceResponse,
  SyncCustomerRequest,
  UpdateCustomerRequest,
  UpdateProductRequest,
  UpdatePromotionRequest,
  UpdateServiceRequest,
  ValidatePromotionResponse,
  CreateAppointmentRequest,
  AppointmentResponse,
  AppointmentStatus,
  SubmitDisputeRequest,
  UpdateShipmentRequest,
  ShippingZoneOption,
  SiteContentResponse,
  UpdateSiteContentRequest,
  CommerceSettingsResponse,
  UpdateCommerceSettingsRequest,
  LookbookAspect,
  CreatePrivacyRequestRequest,
  PrivacyRequestCustomerResponse,
  PrivacyRequestAdminResponse,
  PrivacyRequestType,
  PrivacyRequestStatus,
  AdminUpdatePrivacyRequestRequest,
} from './types'

export async function fetchServices(): Promise<ServiceResponse[]> {
  const { data } = await apiClient.get<ServiceResponse[]>('/api/services')
  return data.filter((s) => s.isActive).map(normalizeService)
}

export async function fetchService(id: string): Promise<ServiceResponse> {
  try {
    const { data } = await apiClient.get<ServiceResponse>(`/api/services/${encodeURIComponent(id)}`)
    return normalizeService(data)
  } catch (err) {
    const { data } = await apiClient.get<ServiceResponse[]>('/api/services')
    const found = data.find((s) => s.id === id)
    if (found) return normalizeService(found)
    throw err
  }
}

export async function fetchAllServices(): Promise<ServiceResponse[]> {
  const { data } = await apiClient.get<ServiceResponse[]>('/api/services')
  return data.map(normalizeService)
}

export async function fetchProducts(): Promise<ProductResponse[]> {
  const { data } = await apiClient.get<ProductResponse[]>('/api/products')
  return data.filter((p) => p.isActive).map(normalizeProduct)
}

export async function fetchProduct(id: string): Promise<ProductResponse> {
  try {
    const { data } = await apiClient.get<ProductResponse>(`/api/products/${encodeURIComponent(id)}`)
    return normalizeProduct(data)
  } catch (err) {
    const { data } = await apiClient.get<ProductResponse[]>('/api/products')
    const found = data.find((p) => p.id === id)
    if (found) return normalizeProduct(found)
    throw err
  }
}

function normalizeService(service: ServiceResponse): ServiceResponse {
  return {
    ...service,
    galleryUrls: service.galleryUrls ?? [],
  }
}

function normalizeProduct(product: ProductResponse): ProductResponse {
  return {
    ...product,
    galleryUrls: product.galleryUrls ?? [],
  }
}

export async function fetchAllProducts(): Promise<ProductResponse[]> {
  const { data } = await apiClient.get<ProductResponse[]>('/api/products')
  return data.map(normalizeProduct)
}

export async function createService(request: CreateServiceRequest): Promise<ServiceResponse> {
  const { data } = await apiClient.post<ServiceResponse>('/api/services', request)
  return data
}

export async function updateService(id: string, request: UpdateServiceRequest): Promise<ServiceResponse> {
  const { data } = await apiClient.put<ServiceResponse>(`/api/services/${id}`, request)
  return data
}

export async function deleteService(id: string): Promise<void> {
  await apiClient.delete(`/api/services/${id}`)
}

export async function createProduct(request: CreateProductRequest): Promise<ProductResponse> {
  const { data } = await apiClient.post<ProductResponse>('/api/products', request)
  return data
}

export async function updateProduct(id: string, request: UpdateProductRequest): Promise<ProductResponse> {
  const { data } = await apiClient.put<ProductResponse>(`/api/products/${id}`, request)
  return data
}

export async function deleteProduct(id: string): Promise<void> {
  await apiClient.delete(`/api/products/${id}`)
}

function normalizeOrder(order: OrderResponse): OrderResponse {
  return {
    ...order,
    kind: normalizeOrderKind(order.kind),
    appointmentId: order.appointmentId ?? null,
    internalNotes: order.internalNotes ?? null,
    manualDiscountAmount: order.manualDiscountAmount ?? 0,
    createdByAdminUid: order.createdByAdminUid ?? null,
    paymentMethod: normalizePaymentMethod(order.paymentMethod),
    fulfillmentMethod: normalizeFulfillmentMethod(order.fulfillmentMethod),
    deliveryAddress: order.deliveryAddress ?? null,
    shippingFee: order.shippingFee ?? 0,
    shippingZone: order.shippingZone ?? null,
    fulfillmentStatus: normalizeFulfillmentStatus(order.fulfillmentStatus),
    trackingCode: order.trackingCode ?? null,
    trackingUrl: order.trackingUrl ?? null,
    carrier: order.carrier ?? null,
    approvedAt: order.approvedAt ?? null,
    shippedAt: order.shippedAt ?? null,
    deliveredAt: order.deliveredAt ?? null,
    completedAt: order.completedAt ?? null,
    disputeReason: order.disputeReason ?? null,
    disputeNotes: order.disputeNotes ?? null,
    disputedAt: order.disputedAt ?? null,
  }
}

export async function createOrder(request: CreateOrderRequest): Promise<OrderResponse> {
  const { data } = await apiClient.post<OrderResponse>('/api/orders', request)
  return normalizeOrder(data)
}

export async function fetchOrder(
  id: string,
  accessToken?: string,
  options?: { live?: boolean },
): Promise<OrderResponse> {
  const { data } = await apiClient.get<OrderResponse>(`/api/orders/${encodeURIComponent(id)}`, {
    params: {
      ...(accessToken ? { token: accessToken } : {}),
      ...(options?.live ? { _t: Date.now() } : {}),
    },
    headers: options?.live ? { 'Cache-Control': 'no-cache' } : undefined,
  })
  return normalizeOrder(data)
}

export async function fetchOrders(
  params?: { status?: OrderStatus; phone?: string; kind?: OrderKind; live?: boolean },
): Promise<OrderResponse[]> {
  const { live, ...query } = params ?? {}
  const { data } = await apiClient.get<OrderResponse[]>('/api/orders', {
    params: {
      ...query,
      ...(live ? { _t: Date.now() } : {}),
    },
    headers: live ? { 'Cache-Control': 'no-cache' } : undefined,
  })
  return data.map(normalizeOrder)
}

export async function updateOrderStatus(id: string, status: OrderStatus): Promise<OrderResponse> {
  const { data } = await apiClient.patch<OrderResponse>(`/api/orders/${id}/status`, { status })
  return normalizeOrder(data)
}

export async function fetchServiceInvoices(params?: {
  status?: OrderStatus
  phone?: string
  appointmentId?: string
  live?: boolean
}): Promise<OrderResponse[]> {
  const { live, ...query } = params ?? {}
  const { data } = await apiClient.get<OrderResponse[]>('/api/admin/service-invoices', {
    params: { ...query, ...(live ? { _t: Date.now() } : {}) },
    headers: live ? { 'Cache-Control': 'no-cache' } : undefined,
  })
  return data.map(normalizeOrder)
}

export async function createServiceInvoice(request: CreateServiceInvoiceRequest): Promise<OrderResponse> {
  const { data } = await apiClient.post<OrderResponse>('/api/admin/service-invoices', request)
  return normalizeOrder(data)
}

export async function updateServiceInvoice(
  id: string,
  request: UpdateServiceInvoiceRequest,
): Promise<OrderResponse> {
  const { data } = await apiClient.put<OrderResponse>(`/api/admin/service-invoices/${id}`, request)
  return normalizeOrder(data)
}

export async function fetchRevenueSummary(params: {
  from: string
  to: string
}): Promise<import('./types').RevenueSummaryResponse> {
  const { data } = await apiClient.get('/api/admin/revenue/summary', { params })
  return data as import('./types').RevenueSummaryResponse
}

export async function approveOrderFulfillment(id: string): Promise<OrderResponse> {
  const { data } = await apiClient.post<OrderResponse>(`/api/orders/${id}/approve`)
  return normalizeOrder(data)
}

export async function updateOrderShipment(id: string, request: UpdateShipmentRequest): Promise<OrderResponse> {
  const { data } = await apiClient.patch<OrderResponse>(`/api/orders/${id}/shipment`, request)
  return normalizeOrder(data)
}

export async function markOrderDelivered(id: string): Promise<OrderResponse> {
  const { data } = await apiClient.post<OrderResponse>(`/api/orders/${id}/delivered`)
  return normalizeOrder(data)
}

export async function confirmOrderReceived(id: string, accessToken?: string): Promise<OrderResponse> {
  const { data } = await apiClient.post<OrderResponse>(`/api/orders/${encodeURIComponent(id)}/confirm-received`, null, {
    params: accessToken ? { token: accessToken } : undefined,
  })
  return normalizeOrder(data)
}

export async function submitOrderDispute(
  id: string,
  request: SubmitDisputeRequest,
  accessToken?: string,
): Promise<OrderResponse> {
  const { data } = await apiClient.post<OrderResponse>(`/api/orders/${encodeURIComponent(id)}/dispute`, request, {
    params: accessToken ? { token: accessToken } : undefined,
  })
  return normalizeOrder(data)
}

export async function fetchShippingZones(): Promise<ShippingZoneOption[]> {
  const { data } = await apiClient.get<ShippingZoneOption[]>('/api/shipping/zones')
  return data
}

export async function fetchSiteContent(): Promise<SiteContentResponse> {
  const { data } = await apiClient.get<SiteContentResponse>('/api/site-content')
  return normalizeSiteContent(data)
}

export async function updateSiteContent(request: UpdateSiteContentRequest): Promise<SiteContentResponse> {
  const { data } = await apiClient.put<SiteContentResponse>('/api/site-content', request)
  return normalizeSiteContent(data)
}

export async function fetchCommerceSettings(): Promise<CommerceSettingsResponse> {
  const { data } = await apiClient.get<CommerceSettingsResponse>('/api/commerce-settings')
  return { retailOrderingOnline: Boolean(data.retailOrderingOnline) }
}

export async function updateCommerceSettings(
  request: UpdateCommerceSettingsRequest,
): Promise<CommerceSettingsResponse> {
  const { data } = await apiClient.put<CommerceSettingsResponse>('/api/commerce-settings', request)
  return { retailOrderingOnline: Boolean(data.retailOrderingOnline) }
}

function normalizeSiteContent(content: SiteContentResponse): SiteContentResponse {
  const merged = mergeSiteContentForm(content)
  return {
    ...merged,
    lookbook: {
      ...merged.lookbook,
      items: merged.lookbook.items.map((item) => ({
        ...item,
        aspect: (['tall', 'wide', 'square'].includes(item.aspect) ? item.aspect : 'square') as LookbookAspect,
      })),
    },
  }
}

export async function syncCustomer(request: SyncCustomerRequest): Promise<CustomerResponse> {
  const { data } = await apiClient.post<CustomerResponse>('/api/customers/sync', request)
  return data
}

export async function fetchCustomerMe(): Promise<CustomerResponse> {
  const { data } = await apiClient.get<CustomerResponse>('/api/customers/me')
  return data
}

export async function updateCustomerMe(request: UpdateCustomerRequest): Promise<CustomerResponse> {
  const { data } = await apiClient.put<CustomerResponse>('/api/customers/me', request)
  return data
}

/** `sync` reconciles with Firebase Authentication first — slow, only the Customers page needs it. */
export async function fetchAllCustomers(options?: { sync?: boolean }): Promise<CustomerResponse[]> {
  const { data } = await apiClient.get<CustomerResponse[]>('/api/customers', {
    params: options?.sync ? { sync: true } : undefined,
  })
  return data
}

export async function fetchCustomerCount(): Promise<number> {
  try {
    const { data } = await apiClient.get<{ count: number }>('/api/customers/count')
    return data.count
  } catch {
    // API version without /count (mid-deploy): count the list instead.
    return (await fetchAllCustomers()).length
  }
}

/** Opaque value that changes when appointments, orders or customers change. */
export async function fetchAdminChangeVersion(): Promise<string> {
  const { data } = await apiClient.get<{ version?: string }>('/api/admin/changes', {
    params: { _t: Date.now() },
    timeout: 10_000,
  })
  if (typeof data?.version !== 'string') throw new Error('Invalid admin change version')
  return data.version
}

export type AdminCustomerRequest = { name: string; phone: string; email: string }

export async function createCustomerByAdmin(request: AdminCustomerRequest): Promise<CustomerResponse> {
  const { data } = await apiClient.post<CustomerResponse>('/api/customers', request)
  return data
}

export async function updateCustomerByAdmin(id: string, request: AdminCustomerRequest): Promise<CustomerResponse> {
  const { data } = await apiClient.put<CustomerResponse>(`/api/customers/${encodeURIComponent(id)}`, request)
  return data
}

export async function deleteCustomerByAdmin(id: string): Promise<void> {
  await apiClient.delete(`/api/customers/${encodeURIComponent(id)}`)
}

/** Order placed without an account, under a customer's phone number. */
export type GuestOrder = Pick<
  OrderResponse,
  'id' | 'kind' | 'paymentCode' | 'customerName' | 'customerPhone' | 'totalAmount' | 'status' | 'createdAt'
>

export async function fetchGuestOrders(customerId: string): Promise<GuestOrder[]> {
  const { data } = await apiClient.get<GuestOrder[]>(`/api/customers/${encodeURIComponent(customerId)}/guest-orders`)
  return data
}

export async function linkGuestOrders(
  customerId: string,
  orderIds: string[],
): Promise<{ linked: number; loyaltyPoints: number }> {
  const { data } = await apiClient.post<{ linked: number; loyaltyPoints: number }>(
    `/api/customers/${encodeURIComponent(customerId)}/guest-orders`,
    { orderIds },
  )
  return data
}

export async function createPrivacyRequest(
  request: CreatePrivacyRequestRequest,
): Promise<PrivacyRequestCustomerResponse> {
  const { data } = await apiClient.post<PrivacyRequestCustomerResponse>('/api/privacy-requests', request)
  return data
}

export async function fetchMyPrivacyRequests(): Promise<PrivacyRequestCustomerResponse[]> {
  const { data } = await apiClient.get<PrivacyRequestCustomerResponse[]>('/api/privacy-requests/me')
  return data
}

export async function fetchMyPrivacyRequest(id: string): Promise<PrivacyRequestCustomerResponse> {
  const { data } = await apiClient.get<PrivacyRequestCustomerResponse>(`/api/privacy-requests/me/${id}`)
  return data
}

export async function fetchAdminPrivacyRequests(params?: {
  type?: PrivacyRequestType
  status?: PrivacyRequestStatus
}): Promise<PrivacyRequestAdminResponse[]> {
  const { data } = await apiClient.get<PrivacyRequestAdminResponse[]>('/api/privacy-requests', {
    params: {
      ...(params?.type ? { type: params.type } : {}),
      ...(params?.status ? { status: params.status } : {}),
    },
  })
  return data
}

export async function fetchAdminPrivacyRequest(id: string): Promise<PrivacyRequestAdminResponse> {
  const { data } = await apiClient.get<PrivacyRequestAdminResponse>(`/api/privacy-requests/${id}`)
  return data
}

export async function updateAdminPrivacyRequest(
  id: string,
  request: AdminUpdatePrivacyRequestRequest,
): Promise<PrivacyRequestAdminResponse> {
  const { data } = await apiClient.patch<PrivacyRequestAdminResponse>(`/api/privacy-requests/${id}`, request)
  return data
}

export async function fetchPromotions(): Promise<PromotionResponse[]> {
  const { data } = await apiClient.get<PromotionResponse[]>('/api/promotions')
  return data
}

export async function fetchAllPromotions(): Promise<PromotionResponse[]> {
  const { data } = await apiClient.get<PromotionResponse[]>('/api/promotions/all')
  return data
}

export async function createPromotion(request: CreatePromotionRequest): Promise<PromotionResponse> {
  const { data } = await apiClient.post<PromotionResponse>('/api/promotions', request)
  return data
}

export async function updatePromotion(id: string, request: UpdatePromotionRequest): Promise<PromotionResponse> {
  const { data } = await apiClient.put<PromotionResponse>(`/api/promotions/${id}`, request)
  return data
}

export async function deletePromotion(id: string): Promise<void> {
  await apiClient.delete(`/api/promotions/${id}`)
}

export async function validatePromotion(code: string, subtotalAmount: number): Promise<ValidatePromotionResponse> {
  const { data } = await apiClient.post<ValidatePromotionResponse>('/api/promotions/validate', {
    code,
    subtotalAmount,
  })
  return data
}

export async function fetchLoyaltySummary(): Promise<LoyaltySummaryResponse> {
  const { data } = await apiClient.get<LoyaltySummaryResponse>('/api/loyalty/me')
  return data
}

export async function fetchLoyaltyHistory(): Promise<LoyaltyTransactionResponse[]> {
  const { data } = await apiClient.get<LoyaltyTransactionResponse[]>('/api/loyalty/me/history')
  return data
}

export async function fetchLoyaltyRules(): Promise<LoyaltySummaryResponse> {
  const { data } = await apiClient.get<LoyaltySummaryResponse>('/api/loyalty/rules')
  return data
}

export async function adjustLoyalty(customerId: string, points: number, description: string): Promise<void> {
  await apiClient.post('/api/loyalty/adjust', { customerId, points, description })
}

export async function createAppointment(request: CreateAppointmentRequest): Promise<AppointmentResponse> {
  const { data } = await apiClient.post<AppointmentResponse>('/api/appointments', request)
  return data
}

export async function fetchMyAppointments(): Promise<AppointmentResponse[]> {
  const { data } = await apiClient.get<AppointmentResponse[]>('/api/appointments/me')
  return data
}

export async function fetchAppointments(
  status?: AppointmentStatus,
  options?: { live?: boolean },
): Promise<AppointmentResponse[]> {
  const { data } = await apiClient.get<AppointmentResponse[]>('/api/appointments', {
    params: {
      ...(status ? { status } : {}),
      ...(options?.live ? { _t: Date.now() } : {}),
    },
    headers: options?.live ? { 'Cache-Control': 'no-cache' } : undefined,
  })
  return data
}

export async function updateAppointmentStatus(id: string, status: AppointmentStatus): Promise<AppointmentResponse> {
  const { data } = await apiClient.patch<AppointmentResponse>(`/api/appointments/${id}/status`, { status })
  return data
}

export async function seedDevData(force = false): Promise<void> {
  await apiClient.post(`/api/seed/dev?force=${force}`)
}

export async function seedAdminData(force = false): Promise<{
  servicesSeeded: number
  productsSeeded: number
  promotionsSeeded: number
  skipped: boolean
  message: string
}> {
  const { data } = await apiClient.post(`/api/seed?force=${force}`)
  return data
}

export type AdminRole = 'platform' | 'salon'

export async function fetchAdminContext(): Promise<{ role: AdminRole } | null> {
  try {
    const { data } = await apiClient.get<{ role?: AdminRole; status?: string }>('/api/health/admin')
    if (data.role === 'platform' || data.role === 'salon') return { role: data.role }
    if (data.status === 'admin') return { role: 'platform' }
    return null
  } catch {
    return null
  }
}

export type SalonAdminEntry = {
  userId: string
  fromFirestore: boolean
  fromEnvironment: boolean
  email?: string | null
}

export async function fetchSalonAdmins(): Promise<SalonAdminEntry[]> {
  const { data } = await apiClient.get<SalonAdminEntry[]>('/api/platform/salon-admins')
  return data
}

export async function grantSalonAdmin(userIdOrEmail: string): Promise<{ userId: string }> {
  const { data } = await apiClient.post<{ userId: string }>('/api/platform/salon-admins', {
    userId: userIdOrEmail,
  })
  return data
}

export async function revokeSalonAdmin(userId: string): Promise<void> {
  await apiClient.delete(`/api/platform/salon-admins/${encodeURIComponent(userId)}`)
}

/** @deprecated use fetchAdminContext */
export async function verifyAdminAccess(): Promise<boolean> {
  const ctx = await fetchAdminContext()
  return ctx !== null
}
