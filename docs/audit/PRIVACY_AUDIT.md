# Privacy Audit — Trang Tran Hair

**Audit date:** 2026-11-04  
**Legal baseline for PDPA:** Luật 91/2025/QH15 (effective 2026-01-01) and applicable provisions of Nghị định 356/2025/NĐ-CP.  
**NĐ 13/2023/NĐ-CP:** Not used as current primary baseline after 2026-01-01 (historical/transitional only if a specific surviving rule is cited — none relied upon here).

---

## 1. Personal data flows (mapped)

| Flow | Data elements | Collection point | Storage / processing | Third parties |
|------|---------------|------------------|----------------------|---------------|
| Account auth | Email, password hash (Firebase), display name, phone (profile) | `/login`, `/register`, Account | Firebase Auth + API `POST /api/customers/sync` → Firestore customer | Google Firebase |
| Google sign-in | Google account identity | OAuth popup/redirect | Firebase Auth; `sessionStorage` return path keys only | Google |
| Appointment booking | Name, phone, service interest text, notes | Home `#contact` / `/appointment` | API `POST /api/appointments` → Firestore | Cloud Run / Google Cloud |
| Product order | Name, phone, email (optional), delivery address (if delivery), cart, payment method, payment code | `/booking` checkout | API `POST /api/orders` → Firestore | Cloud Run; VietQR.io for QR **image** (amount + addInfo) |
| Payment reference | Server `PaymentCode`, amount | Shown in UI / QR | Order document; QR URL to `img.vietqr.io` | VietQR image CDN |
| Admin ops | Customer PII in admin panels | `/admin/*` | Same backend; Firebase admin UIDs | Staff browsers |
| Public health | No customer PII | `/api/health` | N/A | — |

**No marketing pixels / GA** found in application source (privacy-positive).

---

## 2. Consent, notice, and transparency

### PRIV-01 — No Privacy Policy / personal-data notice on the website  
**Classification:** Legal compliance gap  
**Severity:** High (compliance), not a technical exploit  

**Evidence:**  
- No routes/pages for privacy/terms in `App.tsx` routing set.  
- Footer component has no “Chính sách” / Privacy links (source + prior public crawl).  
- Site still collects name/phone (and more) via booking and checkout.

**Applicable duties (high level):** Under Luật 91/2025/QH15, controllers generally must inform subjects about processing purposes, types of data, retention, recipients, and rights — exact articles/implementing detail to be applied per NĐ 356/2025 and operator size. This audit verifies the **absence of on-site notice**, not a court determination of liability.

**Owner questions:** Provide intended privacy notice text; retention periods; contact for data-subject requests; whether operator is hộ KD / SME (carve-outs for some organisational duties may apply — **owner must confirm**).

---

### PRIV-02 — Third-party processors without on-site disclosure  
**Classification:** Legal compliance gap / Owner question  

**Evidence:** Firebase Auth, Google Cloud (Firestore/Cloud Run), VietQR image URLs process or receive data related to identity or payment references. No public DPA/processor list on site.

**Insufficient evidence:** Signed DPAs / Google Cloud terms acceptance by the business.

---

### PRIV-03 — Payment QR sends amount + reference to VietQR URL  
**Classification:** Potential risk (transparency)  

**Evidence:** [`vietqr.ts`](../../frontend/src/shared/lib/vietqr.ts) builds `img.vietqr.io` URL with amount and `paymentCode`. Bank account display fields come from `VITE_SEPAY_BANK_*` env names (legacy naming) — public by nature for QR.

**Impact:** Third-party CDN learns amount/reference when QR is loaded; expected for VietQR pattern if disclosed.

---

## 3. Storage and client-side data

| Mechanism | Content | Notes |
|-----------|---------|-------|
| Firebase Auth persistence | Session/user | `browserLocalPersistence` |
| `sessionStorage` | Google auth return path; pending order helper; lazy retry flags | Not long-term PII store |
| Access tokens in URLs | Capability tokens | See SECURITY SEC-03 — may expose order linkage if URLs leak |

---

## 4. Positive privacy-related observations

- No third-party advertising pixels identified in app source.  
- Admin areas require Firebase auth + role policies.  
- Public product/service catalogs do not require login.

---

## 5. Owner questions (privacy)

1. Legal name of controller (hộ kinh doanh / doanh nghiệp) and contact for data requests.  
2. Retention: how long appointments/orders/customer profiles are kept; deletion process.  
3. Is any data transferred outside Vietnam beyond Google/Firebase default regions?  
4. Do you use customer phone/email for marketing SMS/Zalo beyond service messages?

---

## 6. Limitations

- No review of live Firestore documents or customer records.  
- No interview of staff handling paper/Zalo bookings outside the web.  
- NTFS-corrupt local files limited some frontend greps; core auth/booking/checkout paths were readable.
