# Implementation Backlog — Trang Trần Hair

**Order is dependency-aware.** Do not start until owner explicitly approves implementation.  
Effort: T-shirt (S ≤0.5d, M ≈1–2d, L ≈3–5d) based on current React/ASP.NET structure — not a fixed quote.

---

## Phase 0 — Owner inputs  
**Objective:** Unlock accurate legal pages and config decisions.  
**Effort:** Owner time (not engineering).  
**Deps:** None.  
**Tasks:** Complete `OWNER_INPUT_CHECKLIST.md`.  
**Acceptance:** Checklist A–C filled enough to draft policies without placeholders.  
**Rollback:** N/A.  
**Deploy:** None.

---

## Phase 1 — Legal & transparency  
**Objective:** Publish approved policies; wire nav/forms.  
**Effort:** M–L.  
**Deps:** Phase 0.  
**Owner:** Final text approval.  

| ID | Task | Modules | AC |
|----|------|---------|-----|
| P1-01 | Routes + pages B1–B6 | `App.tsx`, new page modules, i18n/copy | Routes 200; VN content owner-approved |
| P1-02 | Footer + optional soft `/khu-vuc` | `SalonPresenceFooter`, header | Legal links visible mobile+desktop |
| P1-03 | FormLegalNotice on appointment/checkout/register | Forms | Links B1–B4; no pre-check marketing |
| P1-04 | Checkout/order confirmation links to terms | Booking/order UI | Post-order access to terms |
| P1-05 | TMĐT notification owner checklist PDF/md | `docs/` only | Checklist delivered; **no filing by devs** |
| P1-06 | Sitemap/robots update for new routes | `public/` | New URLs listed after go-live |

**Risk:** Publishing invented legal facts — mitigate with owner sign-off.  
**Test:** F-POL-01, P-NOT-*.  
**Rollback:** Remove routes / revert footer.  
**Deploy:** Pages only after approval.

---

## Phase 2 — Security hardening  
**Objective:** Reduce verified config weaknesses.  
**Effort:** M.  
**Deps:** D1–D3 owner answers preferred.  

| ID | Task | Modules | AC |
|----|------|---------|-----|
| P2-01 | CORS allowlist | `Program.cs`, appsettings, Cloud Run | Evil `*.pages.dev` denied |
| P2-02 | Pages security headers | `_headers` | CSP compatible with Firebase/VietQR |
| P2-03 | Minimal `/api/health` | `HealthController` | No Firebase project/credentials flags public |
| P2-04 | SePay fail-closed empty secret | `SePayWebhookHandler` | Empty secret never Confirms Paid |
| P2-05 | Token handling migration (phased) | Orders/Appointments API + FE | New links avoid query where possible; old still work during dual-read |
| P2-06 | Phone validation shared | Application services | Invalid phone → 400 |
| P2-07 | Dependency vulnerability scan | CI/local | Report filed; criticals triaged |

**Risk:** Strict CSP breaks login/QR — use report-only first if available.  
**Test:** S-CORS-*, S-HDR-01, S-WEB-01, S-HLTH-01.  
**Rollback:** Config revert CORS/headers; keep fail-closed.  
**Deploy:** Cloud Run + Pages.

---

## Phase 3 — Workflow reliability  
**Objective:** Clear request/Paid semantics; auditability.  
**Effort:** M.  
**Deps:** Phase 1 copy; Phase 2 authz intact.  

| ID | Task | Modules | AC |
|----|------|---------|-----|
| P3-01 | Appointment UX banner “chờ xác nhận” | Appointment pages | Cannot read as auto-confirmed |
| P3-02 | Optional Rejected status | Enum + admin (mark **new**) | Or map Rejected→Cancelled with reason |
| P3-03 | Paid audit log | Order entity + admin UI | actorUid, time, orderId, bankRef optional |
| P3-04 | Admin SOP hints near Mark Paid | OrdersAdminPanel | Reminds bank check |
| P3-05 | Stale Pending appointment handling | AppointmentService | Policy per owner retention |

**Risk:** Enum changes need FE + Firestore string compat.  
**Test:** F-APT-*, F-PAY-*, F-ADM-02.  
**Rollback:** Feature-flag audit fields.  
**Deploy:** API + Pages.

---

## Phase 4 — UX / a11y / performance  
**Objective:** Polish without rebrand.  
**Effort:** M.  
**Deps:** Phase 1 nav.  

| ID | Task | AC |
|----|------|-----|
| P4-01 | Dual-cart clarity (service vs product) | Copy/icons reduce wrong cart |
| P4-02 | Empty/error/loading consistency | Shared components used |
| P4-03 | Focus/contrast pass on forms | Basic WCAG-oriented fixes |
| P4-04 | Image/gallery weight check | No major LCP regression |

**Deploy:** Pages.

---

## Phase 5 — SEO & marketing readiness  
**Objective:** Honest local growth.  
**Effort:** S–M.  
**Deps:** Compliance foundation preferred before ads.  

| ID | Task | AC |
|----|------|-----|
| P5-01 | Service/product meta + schema review | Accurate LocalBusiness Sóc Trăng |
| P5-02 | Content plan: services, tips, gallery, testimonials (real only) | Editorial calendar |
| P5-03 | GBP readiness checklist | Owner executes |
| P5-04 | KPIs dashboard definition | Impressions, clicks, requests, confirmed, paid |
| P5-05 | Analytics only if owner + privacy update | No silent pixels |

**Deploy:** Pages / content.

---

## Phase 6 — Full verification  
**Objective:** Release gate.  
**Effort:** M.  
**Deps:** Phases 1–5 as scoped for release.  

| ID | Task | AC |
|----|------|-----|
| P6-01 | Execute P0 tests in `TEST_STRATEGY.md` | All P0 PASS or waived in writing |
| P6-02 | Security regression | S-CORS, S-AUTH, Paid admin-only |
| P6-03 | Legal content re-read | No placeholders; honesty `/khu-vuc` |
| P6-04 | Production checklist | Secrets, CORS, headers, smoke |
| P6-05 | Owner go-live approval | Signed |

**Rollback:** Previous Pages deployment / Cloud Run revision.

---

## Suggested execution order (first sprint after approval)

1. P1-01…P1-04 (policies + links)  
2. P2-01, P2-03, P2-04 (CORS, health, SePay fail-closed)  
3. P2-02 headers (careful CSP)  
4. P3-01, P3-03 (UX + audit log)  
5. Remainder by priority

---

## Explicitly out of scope until separate approval

- Enabling SePay as live payment verifier  
- Auto-confirming appointments  
- Inventing HKD registration data  
- Fake Cần Thơ salon address  
- Large redesign / stack rewrite  
- Production destructive security testing  
