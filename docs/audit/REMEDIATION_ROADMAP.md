# Remediation Roadmap — Trang Tran Hair

**Status:** Proposed only — **awaiting separate explicit owner approval**  
**Do not implement** until approved. Documentation-only audit completed 2026-11-04.

---

## Phase 1 — Highest technical / dormant-abuse priorities

| Item | Action | Notes |
|------|--------|-------|
| SEC-07 | Disable or remove SePay webhook endpoint **or** keep fail-closed; remove unused docs/env confusion | Owner: SePay not used for live payments |
| SEC-02 | Restrict CORS to production origin(s) + localhost for dev; remove blanket `*.pages.dev` | Verify preview deploys if still needed |
| SEC-04 | Reduce public health payload (move sensitive flags behind auth) | Keep simple liveness if needed |

**Exit criteria:** Unsigned webhook cannot mark Paid; CORS allowlist documented; health no longer leaks allowlist/project detail publicly.

---

## Phase 2 — Medium hardening

| Item | Action |
|------|--------|
| SEC-01 | Add CSP (start report-only), HSTS (if TLS always), `X-Frame-Options`/`frame-ancestors`, `Permissions-Policy` via `_headers` / CF |
| SEC-03 | Stop putting access tokens in query where possible; prefer fragment, POST body, or short-lived path; avoid Referer leakage |
| SEC-05 | Validate phone format; optional preferred-at; consider anti-spam (CAPTCHA) if abuse appears |
| SEC-06 | Shared VN phone validator on API |

**Exit criteria:** Headers present on Pages; tokens not in durable query URLs; validation tests pass.

---

## Phase 3 — Privacy & legal compliance (needs owner inputs)

| Item | Action | Blocked on |
|------|--------|------------|
| PRIV-01 / LEG-01 | Publish Vietnamese Privacy / personal-data notice; link in footer | Owner-approved text |
| LEG-02 | Publish merchant identity + transaction conditions (delivery, returns, complaints) | MST, legal name, policies |
| LEG-03 | Complete TMĐT notification/registration if required for direct-seller model | Owner counsel + filing |
| PRIV-02 | Document processors (Firebase, GCP, VietQR) in notice | Owner confirmation |
| Process | Staff SOP: Paid only after bank match on amount + payment code | Training |

**Never invent MST or licences in code/content.**

---

## Phase 4 — Hardening & regression

- `npm` / `dotnet` vulnerability review  
- Regression: booking, checkout QR (Pending), admin mark Paid, login  
- Smoke production after deploy  
- Re-scan headers and CORS  
- Update RISK_REGISTER statuses  

**Suggested branch name (when approved):** `security/audit-remediation`

---

## Out of scope until approved

- Application code changes  
- Firebase / Cloud Run / Cloudflare config changes  
- Deploy, commit, push of remediation  
