# Testing Report — Security & Legal Audit (initial pass)

**Date:** 2026-11-04  
**Type:** Source review + non-destructive public HTTP  
**Authorization:** Project owner audit request; production read-only probes only as below.

---

## 1. Methods used

| Method | Targets |
|--------|---------|
| Static code review | ASP.NET API auth, CORS, orders, appointments, SePay handler, VietQR helper, frontend env |
| HEAD/GET | Pages homepage headers; API `/api/health` |
| OPTIONS preflight | API CORS with `Origin: https://evil-preview.pages.dev` |
| POST (benign) | `/api/webhooks/sepay` without valid signature (no order marked; expects rejection) |
| Bundle/HTML check | Source map exposure; privacy link absence in footer source |

---

## 2. Tests explicitly NOT performed

- Brute-force, credential stuffing, DoS, fuzzing  
- Real bank transfers or QR payments  
- Creating spam appointments/orders with real customer data  
- Reading Firestore customer documents  
- Attempting forged SePay signatures  
- Authenticated IDOR testing with stolen/third-party accounts  
- Changing production configuration or data  
- Dependency CVE scanners (deferred)  

---

## 3. Key verification results

| Check | Result |
|-------|--------|
| Pages CSP/HSTS/XFO | Absent (SEC-01) |
| CORS `*.pages.dev` | Confirmed allow + credentials (SEC-02) |
| Health public metadata | Confirmed (SEC-04) |
| SePay unsigned POST | Rejected with missing signature headers → secret likely set in prod |
| Order create → Pending + server prices | Confirmed in code (POS-03, POS-07) |
| Admin-only status PATCH | Confirmed in code (POS-02) |
| Privacy pages | Absent (PRIV-01) |
| firestore.rules in repo | Not found |
| JS source maps | Not exposed |

---

## 4. Evidence handling

- Bank account numbers, Firebase API keys, access tokens, and allowlist UIDs are **redacted** from narrative reports.  
- Project id appeared in health JSON during test; treat as sensitive reconnaissance data — minimize redistribution.  

---

## 5. Limitations (honest)

- Partial frontend tree unreadable locally (NTFS corruption); security conclusions for those files deferred or covered via Live aliases / prior knowledge.  
- Production SePay secret value unknown (only behavioral inference).  
- Legal applicability of SME/hộ carve-outs and exact TMĐT filing duty need owner + counsel.  
- This pass does **not** prove absence of all vulnerabilities.

---

## 6. Confirmation: no application/infrastructure changes

This audit execution created/updated **documentation only** under `docs/audit/` and `docs/TIEN_DO.md`. No application source, dependency lockfile, Firebase, Cloud Run, Cloudflare, payment config, or database records were modified by the auditor in this phase. No deploy, commit, or push was performed as part of remediation (none started).
