# Privacy & Data Flow Plan — Trang Trần Hair

**Basis:** Source (Auth, Appointment/Order services, Firestore repos, VietQR UI) + `docs/audit/PRIVACY_AUDIT.md`.  
**Rule:** No real customer records in this document. Planning only.

---

## 1. Data inventory

| Data | Subject | Collection point | Purpose | API / storage | Recipients | Retention | Access | Deletion | Legal note | Unknowns |
|------|---------|------------------|---------|---------------|------------|-----------|--------|----------|------------|----------|
| Firebase Auth UID, email, phone (if set) | Customer / staff | Register, Login, Google | Identity | Firebase Auth | Google/Firebase | Firebase defaults | User + Admin | Firebase delete / OWNER process | Auth necessary for account | Exact Auth retention settings |
| Profile name, phone, email | Customer | Register / profile sync | Contact, orders, loyalty | API → Firestore customers | GCP | **OWNER** | Self + Admin | **OWNER** DSR process | Transaction / account | Written retention policy |
| Appointment request: name, phone, serviceInterest, notes, preferred time (UI) | Customer / guest | `/appointment` | Schedule request | `POST` appointments → Firestore | Staff via Admin | **OWNER** | Token or Admin | **OWNER** | Necessary for service request | PreferredAt persistence gaps (validation) |
| Order: name, phone, email?, address, items, PaymentCode, status | Customer / guest | `/booking` | Fulfill product sale | Orders API → Firestore | Staff; bank sees transfer content | **OWNER** | Token / account / Admin | **OWNER** | Contract / payment | Shipping partner if any |
| AccessToken (capability) | Guest with link | Create response / `?token=` | View/act on order or appointment | Stored on entity | Anyone with URL | Until rotate/delete | Bearer of token | On entity delete | Security vs convenience | Leak via Referer |
| PaymentCode / VietQR params | Customer | Checkout UI builds QR image URL | Instruct bank transfer | Client → VietQR image provider | VietQR/CDN; bank statement shows content | Transient image + code on order | Customer + staff | N/A image cache | Payment instruction | VietQR operator DPA |
| SePay webhook payload (if ever used) | Payer | Webhook | Auto Paid (dormant) | Handler → ConfirmPayment | SePay | Logs? | System | N/A | Not live ops | Prod secret **UNVERIFIED** |
| Admin actions | Staff | Admin SPA | Ops | API + Firebase Admin claims/allowlist | GCP | Logs **OWNER** | Admin | — | Legitimate interest / contract | Actor audit completeness |
| Loyalty points | Customer | Account / orders | Loyalty | Firestore | Staff | **OWNER** | Self + Admin | **OWNER** | Contract / consent? | Program T&Cs |
| Server logs | Indirect | Cloud Run | Ops/security | GCP Logging | Google | Platform default | Ops | Platform | Security | PII in logs? |
| Analytics / ads | — | Not verified as installed for marketing | — | — | — | — | — | — | Do not add without owner | Confirm no third-party pixels |

**Legend:** Verified from code | Inferred | Unknown | OWNER INPUT REQUIRED.

---

## 2. Data flow diagram

```mermaid
flowchart LR
  subgraph Client
    FE[React_Pages]
    QR[VietQR_image_URL]
  end
  subgraph Google
    FA[Firebase_Auth]
    FS[(Firestore)]
    CR[Cloud_Run_API]
  end
  Bank[Customer_bank_transfer]
  Staff[Salon_staff]
  FE --> FA
  FE --> CR
  FE --> QR
  CR --> FS
  CR --> FA
  QR -.-> Bank
  Staff --> FE
  Staff --> Bank
  SePay[SePay_webhook_dormant] -.-> CR
```

| Edge | Confidence |
|------|------------|
| FE → Firebase Auth | Verified |
| FE → Cloud Run API Bearer JWT | Verified |
| API → Firestore Admin SDK | Verified |
| FE → VietQR image URL | Verified (client-side QR) |
| Customer bank → salon account | Ops (manual) |
| SePay → API | Code exists; **not** live verifier |
| Client → Firestore direct | **Unknown** (no `firestore.rules` in repo) |

---

## 3. Privacy notice requirements (map to `/chinh-sach-bao-mat`)

Every published statement must map to a row above. Do not claim:

- Automatic payment verification.
- Processing purposes that do not exist (e.g. marketing) unless owner adds them.
- That a privacy page alone replaces consent where consent is required.
- That HKD Art. 41 exemption removes all transparency/security duties.

**Minimum notice blocks:** identity (**OWNER**), categories, purposes, legal bases (transaction, request, security — lawyer refine), Firebase/GCP, VietQR, retention (**OWNER**), rights, contact for requests (**OWNER**), update date.

---

## 4. Forms → notice UX

See `WEBSITE_PAGE_SPECIFICATION.md` §4. Separate:

- **Necessary** processing for appointment/order/account.
- **Optional marketing** — default **off**; only if owner decides.

No pre-checked consent boxes.

---

## 5. Retention & access questions (OWNER)

1. How long keep Pending appointments / cancelled orders / Paid orders?
2. Who answers data subject requests (email/Zalo/phone)?
3. Process for account deletion vs order retention for tax/consumer law?
4. Is any marketing communication planned?
5. Confirm no third-party chat widgets injecting trackers.
6. Confirm Firestore client access model / rules export.

---

## 6. Implementation tasks (later)

1. Publish privacy page after owner-approved text.
2. FormLegalNotice component on appointment, checkout, register.
3. Internal runbook for access/deletion requests.
4. Log redaction of AccessToken and phone where feasible.
5. Re-assess Art. 41 NĐ 356 exceptions (volume, sensitive data, processor role).
