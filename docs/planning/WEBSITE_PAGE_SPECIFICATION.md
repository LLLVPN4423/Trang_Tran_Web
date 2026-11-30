# Website Page Specification — Trang Trần Hair

**Planning only.** Routes marked *proposed* must not be built until implementation approval.

---

## 1. Existing routes (verified in `App.tsx`)

| Route | Status | Purpose |
|-------|--------|---------|
| `/` | Implemented | Portfolio home: hero, gallery `#gallery`, FAQ `#faq`, quick booking |
| `/catalog` | Implemented | Service list / prices |
| `/catalog/service/:id` | Implemented | Service detail + media |
| `/shop` | Implemented | Product grid → product cart |
| `/catalog/product/:id` | Implemented | Product detail |
| `/appointment` | Implemented | Service cart → appointment **request** form |
| `/booking` | Implemented | Product checkout + VietQR/COD |
| `/orders/:id` | Implemented | Order detail (`?token=` capability) |
| `/khu-vuc` | Implemented, **hidden from nav** | Regional service-area copy (Sóc Trăng + travel from Cần Thơ/ĐBSCL) |
| `/login` `/register` | Implemented | Firebase auth |
| `/account` | Implemented | Profile, orders, appointments, loyalty tabs |
| `/account/loyalty` | Redirect | → `/account?tab=points` |
| `/admin/*` | Implemented | Staff/platform ops |
| `*` | Implemented | NotFound |

**Missing today:** privacy, terms, payment policy, delivery/returns, complaints, household-business info pages.

---

## 2. Proposed legal / trust pages

### B1. `/chinh-sach-bao-mat` — Privacy & personal data
Map statements to real flows (Firebase Auth, appointments, orders, VietQR URL params, admin access).  
Must include: controller identity (**OWNER INPUT**), data categories, purposes, recipients (Firebase/GCP/VietQR), retention (**OWNER**), rights, contact for requests (**OWNER**), update date.  
Do **not** claim consent covers every legal basis; separate optional marketing (default: **no** marketing signup unless owner decides).

### B2. `/dieu-khoan-giao-dich` — Terms & transaction conditions
Scope of site; account use; **appointment = request until staff confirms**; product purchase conditions; liability/dispute pointer to complaints page; effective date.  
Explicit Vietnamese sentence required: *Yêu cầu đặt lịch không đồng nghĩa lịch đã được xác nhận.*

### B3. `/chinh-sach-thanh-toan` — Payment
VietQR steps; amount + transfer content (`PaymentCode`); Pending vs Paid; staff verifies bank credit; incorrect/under/over/duplicate transfer handling (**OWNER** periods); refunds (**OWNER**).  
Must state: **no automatic bank verification**; SePay may exist technically but is **not** the live verifier.

### B4. `/chinh-sach-giao-hang-doi-tra` — Delivery / service / returns
**Products:** zones (code has shipping zones — align with `ShippingCalculator`), methods, fees, damage/wrong item, return eligibility (**OWNER**).  
**Services:** at Sóc Trăng salon; confirmation; cancel/reschedule/late (**OWNER**); complaints/rework (**OWNER**).  
Do not invent courier names or SLA days.

### B5. `/lien-he-khieu-nai` — Contact & complaints
Channels already public (phone, Zalo, FB, Maps) + registered contact (**OWNER**); how to cite order/appointment id; stages; response time (**OWNER**).

### B6. `/thong-tin-ho-kinh-doanh` — Household business identity
Fields only: registered name, owner/rep if applicable, registration info, registered address, **actual salon address** (known public: Tuấn Lan, Sóc Trăng), support contacts, domain, hours.  
**All registration fields = OWNER INPUT — never invent.**

### B7. Other
| Need | Recommendation |
|------|----------------|
| About | Optional section on home / site-content admin — avoid duplicate page if content exists |
| FAQ | Keep `/#faq`; expand answers for request vs confirm, VietQR, shipping |
| Appointment help | Short block on `/appointment` + FAQ; optional `/huong-dan-dat-lich` later |
| Order help | Link from `/orders/:id` and `/booking` success |
| `/khu-vuc` | Keep; optionally soft-link from footer “Khu vực phục vụ” **or** FAQ only (owner UX preference) |
| Accessibility statement | Optional Phase 5 |

---

## 3. Navigation & footer (proposed)

**Header (customer):** keep Catalog, Appointment, Shop, Booking, Account.  
**Footer columns:**  
1. Explore (catalog, shop, appointment, FAQ)  
2. Policies (B1–B5 links)  
3. Business (B6, Maps, Zalo, phone)  
**Checkout `/booking` & appointment form:** checkbox/acknowledgement linking to B2+B3+B1 before submit (exact UX in §4).  
**Mobile:** sticky CTA bar unchanged; ensure policy links reachable without desktop footer only.

---

## 4. Forms & consent UX

| Form | Fields | Notice / consent |
|------|--------|------------------|
| Appointment | name*, phone*, preferredAt*, notes, services from cart | Link B1+B2; state “yêu cầu chờ xác nhận”; no pre-checked boxes |
| Checkout | name*, phone*, email?, address?, zone, payment, promo, points | Link B1+B2+B3+B4; review totals before submit (Art. 12 alignment) |
| Register | name*, phone*, email*, password* | Agree to B1+B2 before account create (Art. 11.4 theme) |
| Profile sync | name, phone, email | Link B1 |
| Marketing | none today | Do **not** add unless owner requests; then separate optional opt-in |

Validation: keep required fields; plan VN phone format in implementation phase (see security backlog).

---

## 5. UX assessment (current) → target

**Brand:** Dark Luxury × Editorial (`index.css` gold/ink/Cormorant+Inter) — **preserve**.  

| Area | Current | Proposed improvement (later) |
|------|---------|------------------------------|
| Dual carts | Service vs product carts — easy to confuse | Stronger copy + icons; empty states already OK |
| Appointment | Works as request | Banner “chờ nhân viên xác nhận” |
| Checkout | QR path clear | Show policy links; payment pending explanation |
| `/khu-vuc` | Orphan SEO page | Soft discoverability without cluttering primary nav |
| Admin | Feature-rich | Paid audit log + clearer Pending→Paid SOP UI |
| Legal | Absent | Phase 1 pages |

**Design system recommendation:** extend existing tokens; add `.link-policy`, consistent form notice component; no full rebrand.

---

## 6. Component inventory (reuse)

`PageLayout`, `SiteHeader`, `SalonPresenceFooter`, `MobileSalonCtaBar`, `LoadingState`, `ApiErrorState`, `NotFoundPage`, `SalonFaqSection`, `SalonLocalSeo`, admin panels, `CheckoutForm`, `AppointmentForm`, `VietQrPayment`.

New (implementation later): `PolicyPageLayout`, `PolicyNav`, `FormLegalNotice`, `BusinessIdentityBlock`.
