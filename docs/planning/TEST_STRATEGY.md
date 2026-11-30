# Test Strategy — Trang Trần Hair

**Rule:** Unexecuted tests are **NOT RUN**, never PASS. No production destructive tests. No real payments or real PII spam.

Statuses: `PASS` | `FAIL` | `BLOCKED` | `NOT RUN` | `NOT APPLICABLE`

---

## 1. Functional matrix

| Test ID | Preconditions | Steps | Expected | Actual | Risk | Priority | Status |
|---------|---------------|-------|----------|--------|------|----------|--------|
| F-HOME-01 | Prod/staging | Open `/`, click catalog/shop/appointment | Nav works | — | Low | P1 | NOT RUN |
| F-SVC-01 | Catalog API up | Browse `/catalog`, open service detail | Prices/media load | — | Med | P1 | NOT RUN |
| F-APT-01 | Staging | Submit appointment request with test data | Creates Pending; copy says chờ xác nhận | — | High | P0 | NOT RUN |
| F-APT-02 | Admin user | Confirm appointment | Status Confirmed; customer notified if feature exists | — | High | P0 | NOT RUN / BLOCKED if no notify channel |
| F-SHOP-01 | Products seeded | `/shop` → product → cart → `/booking` | Totals match server prices | — | High | P0 | NOT RUN |
| F-PAY-01 | Staging order | Generate VietQR | Order stays Pending | — | Critical | P0 | NOT RUN |
| F-PAY-02 | Admin | Mark Paid after simulated bank check | Pending→Paid; customer cannot | — | Critical | P0 | NOT RUN |
| F-ORD-01 | Guest token | Open `/orders/:id?token=` | Detail visible | — | Med | P1 | NOT RUN |
| F-ACC-01 | Logged-in customer | Account order history | Own orders only | — | High | P0 | NOT RUN |
| F-ADM-01 | Salon admin | Appointments panel | List/filter/update status | — | High | P0 | NOT RUN |
| F-ADM-02 | Salon admin | Orders → Paid | Audit fields present (after impl) | — | High | P0 | NOT RUN |
| F-POL-01 | After Phase 1 | Open each policy route | 200, VN content, footer links | — | Med | P1 | NOT RUN |
| F-KHU-01 | — | `/khu-vuc` | No fake Cần Thơ street address | — | Med | P1 | NOT RUN |

---

## 2. Security matrix

| Test ID | Focus | Expected | Status |
|---------|-------|----------|--------|
| S-CORS-01 | OPTIONS from random `*.pages.dev` | No ACAO after fix | NOT RUN |
| S-CORS-02 | OPTIONS from production origin | Allowed | NOT RUN |
| S-HDR-01 | HEAD Pages | CSP/HSTS/XFO present after fix | NOT RUN |
| S-AUTH-01 | Admin route without token | 401 | NOT RUN |
| S-AUTH-02 | Customer JWT on admin Paid | 403 | NOT RUN |
| S-IDOR-01 | Customer A token on order B | Denied | NOT RUN |
| S-TOK-01 | Token not required in Referer-sensitive path after migration | Pass criteria per design | NOT RUN |
| S-WEB-01 | Staging SePay empty secret | Fail-closed, no Paid | NOT RUN |
| S-WEB-02 | Staging valid signature | Idempotent Paid once | NOT RUN |
| S-WEB-03 | Production live webhook abuse | **Do not run** | NOT APPLICABLE |
| S-RATE-01 | Burst public creates | Rate limited | NOT RUN |
| S-HLTH-01 | Public health | Minimal JSON after fix | NOT RUN |
| S-VAL-01 | Invalid phone appointment/order | 400 | NOT RUN |

---

## 3. Privacy matrix

| Test ID | Focus | Expected | Status |
|---------|-------|----------|--------|
| P-NOT-01 | Appointment form | Policy links visible before submit | NOT RUN |
| P-NOT-02 | Checkout | Payment + privacy + terms links | NOT RUN |
| P-CON-01 | Consent checkboxes | None pre-checked; marketing separate if any | NOT RUN |
| P-MIN-01 | Form fields | Match documented necessity | NOT RUN |
| P-ACL-01 | Account data | Isolation between users | NOT RUN |
| P-DSR-01 | Deletion/export runbook | Documented + dry-run staging | BLOCKED until owner process |

---

## 4. Compatibility

| Test ID | Target | Status |
|---------|--------|--------|
| C-D-01 | Desktop Chrome | NOT RUN |
| C-D-02 | Desktop Edge | NOT RUN |
| C-D-03 | Firefox | NOT RUN |
| C-M-01 | Android Chrome | NOT RUN |
| C-M-02 | iOS Safari | NOT RUN / BLOCKED if no device |
| C-M-03 | In-app browsers (Zalo) | Google sign-in known limitation — document | NOT RUN |

---

## 5. Performance

| Test ID | Focus | Expected | Status |
|---------|-------|----------|--------|
| PF-01 | `vite` build size budget | No unexplained regression | NOT RUN |
| PF-02 | LCP/CLS on `/` mobile | Measure; no fabricated scores | NOT RUN |
| PF-03 | Image lazy/gallery | No layout thrash | NOT RUN |
| PF-04 | API p95 health/catalog | Ops baseline | NOT RUN |

---

## 6. Regression before any release (Phase 6)

1. All P0 functional + S-CORS + S-AUTH + F-PAY-* PASS on staging.  
2. Policy pages content owner-approved (not placeholders).  
3. Smoke: `scripts/smoke-test-production.js` only after deploy approval.  
4. Re-check: appointment still request-only; Paid still admin-only; SePay not live verifier.  
5. `/khu-vuc` honesty check.

---

## 7. Execution notes

- Prefer staging / emulator for write tests.  
- Production: read-only browsing + HEAD/OPTIONS already used in audit — do not create orders.  
- Label BLOCKED when credentials, devices, or owner process missing.
