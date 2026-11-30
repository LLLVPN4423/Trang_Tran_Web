# Risk Register — Trang Tran Hair

**Audit date:** 2026-11-04  
**Aligned with:** SECURITY_AUDIT.md, PRIVACY_AUDIT.md, LEGAL_COMPLIANCE_AUDIT.md  

Severity: Critical / High / Medium / Low  
Status: Open (documentation phase — no remediation applied)

| ID | Title | Classification | Severity | Status | Primary evidence |
|----|-------|----------------|----------|--------|------------------|
| SEC-01 | Missing CSP/HSTS/XFO on Pages | Configuration weakness | Medium | Open | Live HEAD + `_headers` |
| SEC-02 | CORS `*.pages.dev` + credentials | Configuration weakness | Medium | Open | `Program.cs` + live OPTIONS |
| SEC-03 | Access tokens in query strings | Configuration weakness | Medium | Open | Orders/Appointments controllers |
| SEC-04 | `/api/health` metadata disclosure | Configuration weakness | Low | Open | Live GET health |
| SEC-05 | Weak appointment validation / no slot lock | Configuration weakness | Medium | Open | `AppointmentService` |
| SEC-06 | Weak phone format validation | Configuration weakness | Low–Medium | Open | `OrderService.ValidateRequest` |
| SEC-07 | Dormant SePay webhook surface | Potential risk | Medium* | Open | Handler + live 401 without sig (*prod secret appears set) |
| PRIV-01 | No privacy/personal-data notice | Legal compliance gap | High (compliance) | Open | No privacy route/footer |
| PRIV-02 | Processors not disclosed on site | Legal compliance gap / Owner Q | Medium | Open | Firebase/GCP/VietQR usage |
| PRIV-03 | VietQR URL receives amount/ref | Potential risk | Low | Open | `vietqr.ts` |
| LEG-01 | PDPA transparency gap | Legal compliance gap | High (compliance) | Open | Same as PRIV-01 |
| LEG-02 | Merchant/transaction disclosures incomplete | Legal compliance gap / Owner Q | Medium–High | Open | Public site content |
| LEG-03 | TMĐT notification/registration status unknown | Owner question / Potential risk | Medium | Open | Online checkout exists; filing unknown |

### No Critical technical findings registered
No confirmed RCE, auth bypass of Firebase JWT, or mass customer-data exfiltration was verified in this pass.

### Positive controls (summary)
POS-01…POS-09 — see SECURITY_AUDIT.md (JWT validation, Admin Paid gate, server-side prices, Pending on create, rate limits, etc.).
