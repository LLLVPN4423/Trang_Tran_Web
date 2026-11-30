# Owner Input Report — Phase 1A

**Generated:** 2026-11-04  
**Config root:** `frontend/src/shared/config/legal/`  
**Rule:** Do not invent values. Fill fields in the TypeScript config files listed below; pages read the same source.

---

## How to update later

1. Edit the matching field in `businessInfo.ts`, `privacyConfig.ts`, or `transactionPolicy.ts`.
2. Set `value` to the confirmed text.
3. Set `status` to `CONFIRMED` (or `LEGAL_REVIEW_REQUIRED` if lawyer must still review).
4. When all `mandatoryFieldKeys` for a page are filled, set that page’s `publicationStatus` in `legalPages.ts` to `READY_FOR_OWNER_APPROVAL` only after you approve the wording.
5. Rebuild frontend. No need to rewrite each page body by hand.

**Dev diagnostics:** run Vite `npm run dev` — missing fields show labeled placeholders + status chips.  
**Production:** customers see “Thông tin đang được cập nhật.” — never raw status enums.

---

## Confirmed

| Key | Value | File |
|-----|-------|------|
| `businessInfo.ownerName` | Trần Xuân Trang | `businessInfo.ts` |
| `businessInfo.websiteUrl` | https://trangtran-hair.pages.dev | `businessInfo.ts` |
| `businessInfo.businessActivitySummary` | Website activity summary (services + product shop) | `businessInfo.ts` |
| Verified payment / appointment / processor facts | From code | `transactionPolicy.ts`, `privacyConfig.ts` |

---

## Missing — OWNER_INPUT_REQUIRED

| Field key | Why needed | Used by | Config file |
|-----------|------------|---------|-------------|
| `businessInfo.registeredBusinessName` | Official HKD name | Business, terms, privacy, complaints | `businessInfo.ts` |
| `businessInfo.taxCode` | Tax ID if published | Business page | `businessInfo.ts` |
| `businessInfo.registrationNumber` | Registration number | Business page | `businessInfo.ts` |
| `businessInfo.registrationDate` | Registration date | Business page | `businessInfo.ts` |
| `businessInfo.registeredAddress` | Registered address | Business, privacy | `businessInfo.ts` |
| `businessInfo.operatingAddress` | Salon operating address (do not auto-copy SEO NAP) | Business, shipping | `businessInfo.ts` |
| `businessInfo.officialPhone` | Official business phone for policies | Business, payment, complaints | `businessInfo.ts` |
| `businessInfo.supportPhone` | Support phone if different | Payment, complaints | `businessInfo.ts` |
| `businessInfo.businessEmail` | Business email | Business, complaints, privacy | `businessInfo.ts` |
| `businessInfo.complaintContact` | Complaint channel | Complaints, terms | `businessInfo.ts` |
| `businessInfo.privacyRequestContact` | Privacy / DSR channel | Privacy, complaints | `businessInfo.ts` |
| `businessInfo.supportHours` | Support hours | Complaints, business | `businessInfo.ts` |
| `privacyConfig.dataControllerDisplayName` | Controller name on privacy notice | Privacy | `privacyConfig.ts` |
| `privacyConfig.retentionOrders` | Order retention | Privacy | `privacyConfig.ts` |
| `privacyConfig.retentionAppointments` | Appointment retention | Privacy | `privacyConfig.ts` |
| `privacyConfig.retentionAccounts` | Account retention | Privacy | `privacyConfig.ts` |
| `privacyConfig.retentionLogs` | Log retention | Privacy (internal) | `privacyConfig.ts` |
| `privacyConfig.otherProcessors` | Couriers, email, analytics, etc. | Privacy | `privacyConfig.ts` |
| `privacyConfig.marketingCommunicationsPlanned` | Whether marketing exists | Privacy / future consent | `privacyConfig.ts` |
| `transactionPolicy.shippingFeesPolicyText` | Official shipping fee policy text | Shipping page | `transactionPolicy.ts` |
| `transactionPolicy.deliveryTimeEstimates` | Delivery ETA policy | Shipping | `transactionPolicy.ts` |
| `transactionPolicy.productReturnConditions` | Returns | Shipping, terms | `transactionPolicy.ts` |
| `transactionPolicy.productRefundConditions` | Product refunds | Shipping, payment | `transactionPolicy.ts` |
| `transactionPolicy.productCancelConditions` | Cancel product order | Shipping, terms | `transactionPolicy.ts` |
| `transactionPolicy.serviceCancelConditions` | Cancel/reschedule service | Shipping, terms | `transactionPolicy.ts` |
| `transactionPolicy.serviceRefundConditions` | Service refund/rework | Shipping | `transactionPolicy.ts` |
| `transactionPolicy.lateArrivalPolicy` | Late arrival | Shipping | `transactionPolicy.ts` |
| `transactionPolicy.misTransferHandling` | Wrong/under/over/duplicate transfer | Payment | `transactionPolicy.ts` |
| `transactionPolicy.complaintResponseTime` | Complaint SLA | Complaints | `transactionPolicy.ts` |
| `transactionPolicy.ecommerceNotificationStatus` | TMĐT notification status update | Internal / business | `transactionPolicy.ts` |

---

## LEGAL_REVIEW_REQUIRED

| Field key | Why | File |
|-----------|-----|------|
| `privacyConfig.legalBasesReview` | Map processing to Luật 91/2025 + NĐ 356/2025 (incl. HKD Art. 41 carve-outs, not blanket exemption) | `privacyConfig.ts` |

See also `LEGAL_REVIEW_REQUIRED.md`.

---

## Page publication statuses (all start incomplete)

| Route | Status |
|-------|--------|
| `/chinh-sach-bao-mat` | PENDING_OWNER_INPUT |
| `/dieu-khoan-giao-dich` | PENDING_OWNER_INPUT |
| `/chinh-sach-thanh-toan` | PENDING_OWNER_INPUT |
| `/chinh-sach-giao-hang-doi-tra` | PENDING_OWNER_INPUT |
| `/lien-he-khieu-nai` | PENDING_OWNER_INPUT |
| `/thong-tin-ho-kinh-doanh` | PENDING_OWNER_INPUT |

None are `READY_FOR_OWNER_APPROVAL`. Customer banner states content is not the final legal publication.
