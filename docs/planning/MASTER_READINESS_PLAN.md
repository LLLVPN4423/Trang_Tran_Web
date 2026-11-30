# Master Readiness Plan — Trang Trần Hair

**Date:** 2026-11-04  
**Nature:** Planning only (no implementation, deploy, or Git commit)  
**Sources:** Repository + `docs/audit/*` + owner-confirmed facts + public site observation  

---

## A. Executive assessment

### What works today
- Production SPA on Cloudflare Pages with Cloud Run API and Firebase Auth.
- Dual customer funnels: **service appointment request** and **product checkout** with VietQR + manual Paid.
- Admin console for appointments, orders, invoices, revenue (RBAC Platform vs Salon).
- Catalog/shop/SEO foundations (sitemap, JSON-LD, `/khu-vuc` for regional messaging without fake Cần Thơ address).
- Several sound technical controls: server-side product prices, order starts `Pending`, Admin-gated Paid, JWT validation, public-write rate limits.

### What blocks “professional / compliant readiness”
1. **Legal transparency gap:** no privacy, terms, payment, delivery/returns, complaint, or household-business identity pages (owner: Hộ KD; TMĐT notification **not** done).
2. **E-commerce disclosure gap:** online product ordering exists → Luật 122/2025 Art. 11–12–14 obligations are **likely applicable** (direct-seller platform with online ordering); site does not yet publish required condition sets.
3. **Security hardening backlog:** CORS `*.pages.dev`, missing CSP/HSTS/XFO, capability tokens in query strings, verbose `/api/health` (see audit).
4. **Ops clarity:** appointment = request (not auto-confirm); payment = manual bank check — UX/copy and policies must state this unambiguously.
5. **Maintainability:** NTFS-corrupt local files / Live aliases; SePay kept for future but must stay fail-closed and unused as live verifier.

### Readiness verdict
**Operational for salon use; not yet “compliance- and trust-ready” for scalable e-commerce.**  
Priority order: **owner inputs + legal pages + TMĐT notification checklist** → security hardening → workflow polish → UX/SEO growth.

---

## B. Target architecture (keep)

```mermaid
flowchart TB
  Customer --> Pages[CF_Pages_React]
  Pages --> Firebase[Firebase_Auth]
  Pages --> Api[Cloud_Run_ASPNET]
  Pages --> VietQR[VietQR_image]
  Api --> Firestore[(Firestore)]
  Staff --> Admin[Admin_SPA]
  Admin --> Api
  Staff --> Bank[Bank_statement]
  SePayFuture[SePay_webhook_kept_disabled_as_live]
  Api -.-> SePayFuture
```

**Non-negotiables preserved:** request-only appointments; manual Paid; SePay retained but not live verifier; Sóc Trăng physical location only.

---

## C. Prioritized roadmap (summary)

| Phase | Focus | Depends on |
|-------|--------|------------|
| 0 | Owner inputs (MST/reg name, policies, contacts, retention) | Owner |
| 1 | Legal/policy pages + footer/form links + TMĐT notification checklist | Phase 0 text |
| 2 | Security: CORS, headers, health, tokens, SePay fail-closed verify | Owner CORS/SePay intent |
| 3 | Workflow: appointment/order states UX, Paid audit log, validation | Phase 1–2 |
| 4 | UX/a11y/performance polish | Design tokens exist |
| 5 | SEO/content/GBP (honest Sóc Trăng + ĐBSCL travel) | Content owner |
| 6 | Full regression matrix before any release | All above |

Detailed tasks: [`IMPLEMENTATION_BACKLOG.md`](./IMPLEMENTATION_BACKLOG.md).

---

## D. Document index

| File | Purpose |
|------|---------|
| [`WEBSITE_PAGE_SPECIFICATION.md`](./WEBSITE_PAGE_SPECIFICATION.md) | Pages, nav, forms |
| [`LEGAL_COMPLIANCE_MATRIX.md`](./LEGAL_COMPLIANCE_MATRIX.md) | Law mapping |
| [`SECURITY_IMPLEMENTATION_PLAN.md`](./SECURITY_IMPLEMENTATION_PLAN.md) | Security fixes plan |
| [`PRIVACY_DATA_FLOW_PLAN.md`](./PRIVACY_DATA_FLOW_PLAN.md) | Data inventory |
| [`TEST_STRATEGY.md`](./TEST_STRATEGY.md) | Test matrix |
| [`OWNER_INPUT_CHECKLIST.md`](./OWNER_INPUT_CHECKLIST.md) | Owner blanks |
| [`IMPLEMENTATION_BACKLOG.md`](./IMPLEMENTATION_BACKLOG.md) | Ordered backlog |

Existing audit (do not rewrite unless asked): `docs/audit/*`.

---

## E. Planning risk register (summary)

| ID | Priority | Likelihood | Impact | Evidence | Mitigation (later) |
|----|----------|------------|--------|----------|-------------------|
| PRIV/LEG transparency | P0 | Certain | High compliance/trust | No policy routes | Phase 1 pages + owner text |
| LEG Art.14 notification | P0 | Likely | High regulatory | Shop checkout live; owner: not filed | Owner filing per NĐ 248 |
| SEC-02 CORS wildcard | P1 | Medium | Medium | Code + OPTIONS | Explicit origins |
| SEC-07 SePay empty-secret path | P1 | Cond. | High if empty | Handler skips sig | Fail-closed; keep unused as live |
| SEC-03 token in URL | P1 | Medium | Medium | Controllers | Header/body migration |
| SEC-01 headers | P2 | Medium | Medium | Live HEAD | Compatible CSP + HSTS |
| UX dual-cart confusion | P2 | Medium | Conversion | Product vs appointment carts | Phase 4 copy |
| Firestore Rules unknown | P2 | Unknown | High if open | No rules in repo | Owner export / confirm Admin SDK only |

Full matrices: `LEGAL_COMPLIANCE_MATRIX.md`, `SECURITY_IMPLEMENTATION_PLAN.md`, `docs/audit/RISK_REGISTER.md`.

---

## F. Scope confirmation (this task)

- Created planning docs under `docs/planning/` only (+ `TIEN_DO` planning milestone note).
- **No** application source, infra, payment, DB, deploy, commit, or push.
- **No** remediation executed.
- **Stop** — await owner approval before any implementation phase.
