# Security Audit — Trang Tran Hair

**Audit date:** 2026-11-04 (UTC+7)  
**Scope:** Source repository + authorized public HTTP (`trangtran-hair.pages.dev`, Cloud Run API)  
**Mode:** Documentation-only (no code/config/deploy changes)  
**Business payment model (owner-confirmed):** VietQR bank-transfer QR + **manual** staff confirmation. SePay is **not** the live payment verifier.

---

## 1. System summary

| Layer | Technology |
|-------|------------|
| Frontend | React 19.1 + Vite 6.3, Cloudflare Pages |
| API | ASP.NET Core on Google Cloud Run |
| Auth | Firebase Authentication (JWT Bearer validation) |
| Data | Firestore (production health reports `mode: firestore`) |
| Payments (ops) | VietQR image URL; staff marks Paid after bank check |
| Leftover code | SePay webhook controller/handler still present |

---

## 2. Finding taxonomy

Used labels: **Confirmed vulnerability** | **Configuration weakness** | **Potential risk** | **Positive control** | **Insufficient evidence** | **Owner question**

---

## 3. Verified findings

### SEC-01 — Missing browser security headers on Pages  
**Classification:** Configuration weakness  
**Severity:** Medium  

**Evidence:** `curl -sI https://trangtran-hair.pages.dev/` returns `referrer-policy` and `x-content-type-options: nosniff`, but **no** `content-security-policy`, `strict-transport-security`, `x-frame-options`, or `permissions-policy`. Repo [`frontend/public/_headers`](../../frontend/public/_headers) only sets cache/`Content-Type` for static SEO files.

**Affected:** Cloudflare Pages static responses  

**Method:** Non-destructive HEAD request + source review  

**Impact:** Weaker clickjacking / XSS blast-radius / HTTPS enforcement signaling (HSTS often also set at CDN edge; not observed on this response).  

**Severity rationale:** Common hardening gap; no exploit demonstrated in this audit.

---

### SEC-02 — API CORS allows any `*.pages.dev` origin with credentials  
**Classification:** Configuration weakness  
**Severity:** Medium  

**Evidence:** [`Program.cs`](../../backend/src/TrangTranHair.Api/Program.cs) `SetIsOriginAllowed` returns true when host `EndsWith(".pages.dev")`, with `.AllowCredentials()`. Live preflight:

```text
OPTIONS /api/health
Origin: https://evil-preview.pages.dev
→ 204
access-control-allow-origin: https://evil-preview.pages.dev
access-control-allow-credentials: true
```

**Affected:** Cloud Run API CORS policy  

**Method:** Code review + OPTIONS preflight (no authenticated abuse)  

**Impact:** A malicious Pages preview under an attacker-controlled `*.pages.dev` subdomain could call the API from a browser with credentialed CORS. Practical impact depends on stolen Firebase tokens / victim sessions.

**Severity rationale:** Verified misconfiguration expanding browser attack surface; not a direct unauthenticated RCE.

---

### SEC-03 — Order/appointment capability tokens returned in URL query  
**Classification:** Configuration weakness  
**Severity:** Medium  

**Evidence:**  
- [`OrdersController.Create`](../../backend/src/TrangTranHair.Api/Controllers/OrdersController.cs) → `CreatedAtAction(..., token = order.AccessToken)`  
- [`AppointmentsController.Create`](../../backend/src/TrangTranHair.Api/Controllers/AppointmentsController.cs) → same pattern  
- `GET` by id accepts `?token=` and compares via `AccessTokenGenerator.Matches`  

Tokens are 32-byte hex from `RandomNumberGenerator` ([`AccessTokenGenerator.cs`](../../backend/src/TrangTranHair.Application/Common/AccessTokenGenerator.cs)) — entropy is strong; **placement in URLs** risks Referer/history/log leakage.

**Affected:** Guest order/appointment deep links  

**Method:** Code review (no live order created)  

**Impact:** Bearer of leaked URL token can view order/appointment and call token-gated customer actions (`confirm-received`, dispute).  

**Note:** These are **not** Firebase ID tokens.

---

### SEC-04 — Public `/api/health` discloses infrastructure metadata  
**Classification:** Configuration weakness  
**Severity:** Low  

**Evidence:** `GET https://…run.app/api/health` (unauthenticated) returns JSON including persistence mode, Firebase project id, `credentialsFound`, `adminAllowlistConfigured`, allowlist counts (values redacted in this report narrative; observed live).

**Affected:** [`HealthController.cs`](../../backend/src/TrangTranHair.Api/Controllers/HealthController.cs)  

**Impact:** Aids reconnaissance; does not alone grant admin access.

---

### SEC-05 — Weak appointment field validation; no double-booking controls  
**Classification:** Configuration weakness  
**Severity:** Medium  

**Evidence:** [`AppointmentService.CreateAsync`](../../backend/src/TrangTranHair.Application/Services/AppointmentService.cs) only requires non-empty name/phone; stores free-text `ServiceInterest`; no preferred-time field validation in service; no overlap/capacity check. Status changes require `[Authorize(Policy = "Admin")]` on controller (positive for authz). Rate limit `public-writes` (30/min/IP) applies to create.

**Impact:** Spam/abuse of booking pipeline; inconsistent schedule data; not IDOR on status (admin-gated).

---

### SEC-06 — Phone validation is presence-only on orders  
**Classification:** Configuration weakness  
**Severity:** Low–Medium  

**Evidence:** [`OrderService.ValidateRequest`](../../backend/src/TrangTranHair.Application/Services/OrderService.cs) requires non-empty phone/name; no VN format/length check.

**Impact:** Data quality / support abuse; limited direct confidentiality impact.

---

### SEC-07 — SePay webhook code remains reachable (not live payment ops)  
**Classification:** Potential risk (dormant integration) + **Positive control** on prod signature enforcement  
**Severity:** Medium (potential), conditional  

**Owner-confirmed ops:** SePay is **not** used to verify customer payments. Live flow = VietQR + manual staff Paid.

**Code evidence:**  
- Route `POST /api/webhooks/sepay` — [`SePayWebhookController.cs`](../../backend/src/TrangTranHair.Api/Controllers/SePayWebhookController.cs)  
- If `SePay:WebhookSecret` empty → signature validation **skipped** then may `ConfirmPaymentAsync` ([`SePayWebhookHandler.cs`](../../backend/src/TrangTranHair.Application/Services/SePayWebhookHandler.cs))  

**Live probe (non-destructive):** POST without signature headers → `{"success":false,"message":"Missing signature headers."}` HTTP **401** — indicates **production currently has a non-empty webhook secret** and rejects unsigned calls.

**Impact if secret empty or leaked:** Attacker who knows/guesses `paymentCode` and amount could mark orders Paid without bank credit.  
**Impact under current prod behavior:** Unsigned calls fail; residual risk is secret leakage + unused attack surface.

**Do not classify as:** “Active SePay payment vulnerability in the business payment flow.”

---

## 4. Positive controls (verified)

| ID | Control | Evidence |
|----|---------|----------|
| POS-01 | Firebase JWT issuer/audience/lifetime validation | [`AuthenticationExtensions.cs`](../../backend/src/TrangTranHair.Api/Extensions/AuthenticationExtensions.cs): `ValidIssuer`, `ValidAudience`, `ValidateLifetime = true`, Authority `securetoken.google.com/{projectId}` |
| POS-02 | Admin order Paid transition gated | `PATCH …/status` → `[Authorize(Policy = "Admin")]` |
| POS-03 | Retail order amounts from server product prices | `BuildProductItemAsync` uses `product.Price`; create sets `Status = Pending` |
| POS-04 | Payment code server-generated | `PaymentCode = DH` + random hex segment |
| POS-05 | Access token compare is fixed-time | `CryptographicOperations.FixedTimeEquals` |
| POS-06 | Public write rate limiting | `public-writes` 30/min/IP on order/appointment create |
| POS-07 | QR generation does not mark Paid | Create path leaves `Pending`; owner ops = manual confirm |
| POS-08 | JS source maps not exposed | `*.js.map` returns SPA HTML, not map JSON |
| POS-09 | No `dangerouslySetInnerHTML` in scanned readable frontend sources | Grep over readable trees (some NTFS-corrupt files unscanned — see limitations) |

---

## 5. Insufficient evidence / not fully tested

- Firebase **Security Rules** file: **not in repo** (0 `firestore.rules`). Client direct Firestore access unknown; backend uses Admin SDK.
- Whether every admin Paid action is logged with actor UID (audit log product feature).
- Full IDOR matrix with live authenticated customer accounts (avoided: no real customer PII probing).
- Dependency CVE sweep (`npm audit` / `dotnet list package --vulnerable`) not run this pass.
- Exact CSP/HSTS at custom domain (if any) beyond `pages.dev`.

---

## 6. Owner questions (security)

1. Confirm Cloud Run env: keep or remove SePay webhook entirely (ops say unused).  
2. Confirm intended CORS allowlist (production Pages URL only vs all `*.pages.dev`).  
3. Confirm staff SOP: never mark Paid without matching bank credit + payment code.  
4. Are order deep links with `?token=` shared over chat apps?  

---

## 7. Explicit non-findings

- No confirmed XSS exploit demonstrated.  
- No confirmed authentication bypass of Firebase JWT with valid project config.  
- No CRITICAL unauthenticated database dump observed.  
- Firebase web API keys in frontend are **expected public** config — distinct from service-account JSON (gitignored patterns exist).
