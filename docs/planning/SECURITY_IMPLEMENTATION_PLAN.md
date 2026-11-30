# Security Implementation Plan — Trang Trần Hair

**Basis:** `docs/audit/SECURITY_AUDIT.md` + source verification (`Program.cs`, controllers, `SePayWebhookHandler`, `AccessTokenGenerator`).  
**Mode:** Planning only — no code/config changes in this task.

---

## 1. Findings → proposed fixes

| ID | Finding | Severity | Proposed fix (later) | Likely files |
|----|---------|----------|----------------------|--------------|
| SEC-01 | Missing CSP / HSTS / XFO / Permissions-Policy on Pages | Medium | Add `_headers` (and/or CF transform) with **app-compatible** CSP allowing Firebase, fonts, VietQR image hosts, Cloud Run API | `frontend/public/_headers` |
| SEC-02 | CORS `*.pages.dev` + credentials | Medium | Explicit allowlist: production Pages URL (+ optional preview origins via env); keep localhost for Development | `Program.cs`, `appsettings*.json`, Cloud Run env |
| SEC-03 | Capability tokens in query string | Medium | Prefer `Authorization: Bearer <accessToken>` or POST body for customer actions; short-lived tokens; migrate deep links gradually; keep FixedTimeEquals | Controllers, frontend order/appointment URLs |
| SEC-04 | Verbose `/api/health` | Low | Public: `{ status: "ok" }` only; move diagnostics behind Admin | `HealthController.cs` |
| SEC-05 | Weak appointment validation | Medium | VN phone format; preferred time required/validated; optional expiry of stale Pending | `AppointmentService.cs` |
| SEC-06 | Phone presence-only on orders | Low–Med | Shared phone validator | `OrderService.cs` |
| SEC-07 | SePay webhook fail-open if secret empty | Medium (potential) | **Fail-closed:** empty secret → 503/401, never ConfirmPayment; keep endpoint for future; do **not** enable as live verifier | `SePayWebhookHandler.cs` |
| — | Paid audit trail | Gap (insufficient evidence of actor log) | Persist staff UID, timestamp, orderId, optional bank ref on Paid | Order domain + admin UI |
| — | Firestore Rules | Insufficient evidence | Export/review rules or document Admin-SDK-only access | Firebase console (**OWNER**) |

**Positive controls to preserve:** JWT validation; Admin-only Paid; server-side prices; Pending default; FixedTimeEquals; public-write rate limit; QR does not mark Paid.

---

## 2. CORS (D1)

**Current:** `SetIsOriginAllowed` → any host ending `.pages.dev` + `AllowCredentials()` (`Program.cs`). Live preflight from `evil-preview.pages.dev` returned 204 with reflected ACAO (audit).

**Frontend auth model:** Firebase ID token as Bearer — not cookie session for API (verify on implement). CORS still matters for browser calls from attacker Pages origins with a stolen/pasted token.

**Proposal:**
1. Production allowlist: `https://trangtran-hair.pages.dev` (+ future custom domain).
2. Optional: explicit preview URLs via `Cors:Origins` config — **not** wildcard.
3. Development: `http://localhost:5173` (and documented ports).
4. Acceptance: preflight from random `*.pages.dev` → **no** ACAO.

---

## 3. Security headers (D2)

| Header | Proposal | Caution |
|--------|----------|---------|
| CSP | `default-src 'self'`; script/connect for Firebase + API; img for VietQR/CDN; style/font as needed | Start Report-Only if possible |
| HSTS | `max-age=15552000; includeSubDomains` on HTTPS Pages | Confirm CF already adds; avoid duplicate conflict |
| X-Content-Type-Options | `nosniff` (partially present) | Keep |
| frame-ancestors / XFO | `DENY` or `SAMEORIGIN` | Avoid breaking admin embeds if any |
| Referrer-Policy | `strict-origin-when-cross-origin` | Helps token-in-URL residual risk |
| Permissions-Policy | Disable unused camera/mic/geo | |

---

## 4. Access tokens (D3)

**Current:** 32-byte hex; returned in `CreatedAtAction` query; `GET ?token=`; FixedTimeEquals match.

**Risks:** history, Referer, proxy logs, chat forwarding.

**Migration plan (phased):**
1. Stop putting token in `Location` query where avoidable; return in JSON body only.
2. Customer actions: header or body token.
3. Optional: rotate on use; TTL for guest tokens.
4. Document staff: prefer authenticated `/account` over sharing raw links when possible.
5. Do not break existing open guest links without dual-read period.

---

## 5. AuthZ (D4)

| Area | Status | Plan |
|------|--------|------|
| Firebase JWT | Positive control | Keep; regression tests |
| Admin policy | Admin-gated status | Matrix test each admin route |
| Customer ownership | Token or customerId path | Explicit IDOR suite in staging |
| Firestore Rules | **Not in repo** | OWNER: export rules or confirm clients never talk to Firestore directly |

---

## 6. Health (D5)

Minimize public response. Diagnostics: Admin-only or authenticated ops endpoint.

---

## 7. SePay (D6) — keep code, not live verifier

| Check | Code evidence | Prod config |
|-------|---------------|-------------|
| Endpoint exists | `POST /api/webhooks/sepay` | Keep |
| Signature HMAC + timestamp window | `ValidateSignature` | — |
| Empty secret | **Skips** validation then may ConfirmPayment | **UNVERIFIED** in prod without env inspection; treat as must-fix fail-closed |
| Unsigned probe → 401 | Observed in prior audit | Consistent with non-empty-secret *code path*, but master task requires **do not treat as definitive secret proof** → **UNVERIFIED** |
| Idempotency | Already Paid → ack | Keep |
| Amount check | TransferAmount vs TotalAmount | Keep |
| Live payment | Owner: **manual VietQR** | Do not enable SePay as verifier |

**No production webhook testing with real payloads.** Staging only after secret set + fail-closed.

---

## 8. Payment state machine (D7)

**Existing enum:** `Pending` → `Paid` | `Cancelled`.

| Transition | Who | Rule |
|------------|-----|------|
| Create → Pending | Public/customer | Never Paid |
| Pending → Paid | Admin (manual) or SePay handler (dormant) | Staff bank check SOP |
| Pending → Cancelled | Admin / rules | Stock release paths exist for pending expiry (invoices) |
| Customer → Paid | Forbidden | Preserve |

**Propose audit log fields:** actorUid, at, orderId, previousStatus, newStatus, bankRef (optional), note.

---

## 9. Appointment workflow (D8)

**Existing enum:** `Pending`, `Confirmed`, `Cancelled`, `Completed`.  
**Proposed optional:** `Rejected` (mark as **new** if implemented).

Preserve: create = request (`Pending`); staff confirms later.  
Do **not** treat missing slot-locking as confirmed vulnerability (SEC-05 is validation/spam, not calendar integrity CVE).

---

## 10. Dependencies / infra (D9)

| Item | Plan |
|------|------|
| CVE scan | Run `npm audit` / `dotnet list package --vulnerable` in implementation Phase 2 (not done this planning pass) |
| Secrets | Cloud Run secrets; never commit; SePay secret required for fail-closed |
| Logging | Redact tokens/PII in logs |
| Backup | Confirm Firestore backup SOP (**OWNER**) |
| Env separation | Dev empty-secret must not match prod behavior after fail-closed fix |

---

## 11. Verification (security)

See `TEST_STRATEGY.md` SEC-* cases. Acceptance per fix: automated test or documented staging probe; no production destructive tests.

## 12. Rollback

Feature-flag or config rollback for CORS/headers; webhook fail-closed is safer default — rollback only if legitimate SePay staging breaks (document).
