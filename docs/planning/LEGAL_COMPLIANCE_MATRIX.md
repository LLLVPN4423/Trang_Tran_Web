# Legal Compliance Matrix — Trang Trần Hair

**Audit date context:** Planning documents prepared with owner-confirmed facts (hộ kinh doanh; TMĐT notification not completed; privacy notice not published).  
**Disclaimer:** Technical compliance assessment for planning — **not** a substitute for advice from a qualified Vietnamese lawyer.  
**Sources priority:** vanban.chinhphu.vn / official portals. Exact article text should be re-verified against the official gazette before filing notifications.

---

## 1. Legal references (priority)

| Instrument | Focus for this site |
|------------|---------------------|
| Luật 122/2025/QH15 (E-commerce) | Art. 11–12 public info & transaction conditions; Art. 14 direct-selling / online ordering |
| Nghị định 248/2026/NĐ-CP | Detail notification / procedures for Art. 14 class |
| Luật 91/2025/QH15 (PDPD) | Personal data processing duties |
| Nghị định 356/2025/NĐ-CP | Art. 41 household-business carve-outs vs Art. 21, 22, Art. 33(2) Luật 91 |
| Luật 19/2023/QH15 (Consumer rights) | Information, contracts, complaints for consumers |

Confidence for cite-level claims: **Medium–High** pending lawyer re-read of official text on filing day.

---

## 2. Classification (C1)

| Question | Finding | Confidence |
|----------|---------|------------|
| Is the site a direct-selling e-commerce surface with online product ordering? | **Yes** — `/shop` → `/booking` creates orders with VietQR/COD | High (code + production UI) |
| Does appointment request alone = confirmed online order under Art. 14? | **No** — request + staff confirm; do not treat as auto-contract | High (owner + UX intent) |
| Does product checkout fall within Art. 14 scope? | **Likely yes** — plan for notification | Medium–High |
| Does publishing policy pages complete notification? | **No** | High |
| Who files notification? | **Owner** via online.gov.vn / competent authority per NĐ 248 | Owner + lawyer |

**Owner checklist (notification):** prepare HKD identity docs; product/service descriptions; domain; payment method description (manual VietQR); contact; follow NĐ 248 procedure — **do not invent registration numbers**.

---

## 3. Compliance matrix

| Requirement | Legal basis | Applicability | Current evidence | Gap | Action | Owner input |
|-------------|-------------|---------------|------------------|-----|--------|-------------|
| Identify e-commerce operator / business on site | L122 Art. 11 | Applicable | Salon address/phone/Zalo public; no formal HKD registration block | Missing B6 page | Publish `/thong-tin-ho-kinh-doanh` after owner data | Registered name, address, registration info |
| Privacy / personal data policy published | L122 Art. 11; L91 transparency | Applicable | No `/chinh-sach-bao-mat`; owner confirmed not published | Confirmed gap | Draft from data map; publish after approval | Controller identity, retention, contact |
| Rights & obligations of parties | L122 Art. 11–12 | Applicable to shop + appointments | No terms page | Confirmed gap | `/dieu-khoan-giao-dich` | Cancel/reschedule rules |
| Complaint procedure | L122; L19 | Applicable | Informal Zalo/phone only | Gap | `/lien-he-khieu-nai` | SLA, escalation |
| Pricing transparency | L122 Art. 12 | Applicable | Catalog/shop show prices | Partial OK | Keep accuracy; show fees at checkout | Shipping fee rules |
| Payment method disclosure | L122 Art. 12 | Applicable | VietQR/COD in checkout; no payment policy page | Gap | `/chinh-sach-thanh-toan` | Refund / mis-transfer rules |
| Delivery / provision / return-refund | L122 Art. 12 | Products + services | Shipping calculator exists; no policy page | Gap | `/chinh-sach-giao-hang-doi-tra` | Zones, returns, service refunds |
| Review/correct before order | L122 Art. 12 | Product checkout | Cart → checkout review | Verify UX completeness | Ensure summary + edit before POST | — |
| Access to terms after order | L122 Art. 12 | Applicable | Order page; no durable terms link | Gap | Link policies on order confirmation | — |
| TMĐT notification | L122 Art. 14; NĐ 248 | Likely applicable (product ordering) | Owner: **not completed** | Confirmed gap | Owner filing checklist | All HKD docs |
| Fake/auto payment confirmation | Consumer trust / L19 | Must not mislead | Manual Paid; SePay not live | Maintain | Policies + UI must say staff verifies | — |
| Cần Thơ as physical salon | Advertising honesty | N/A to invent | `/khu-vuc` travel framing | Keep honest | No fake address | Confirm copy OK |
| Tax ID public display | — | **Do not assert mandatory** without exact cite | Not shown | Insufficient evidence of duty | Only if lawyer confirms | Ask lawyer |
| HKD exemption Art. 21, 22, 33(2) L91 | NĐ 356 Art. 41 | Conditional | HKD confirmed; volume/sensitive/processor status unknown | Potential over-claim if treated as full PDPD waiver | Assess exceptions | Volume ≥100k subjects?; sensitive data?; processor role? |
| Remaining PDPD duties (transparency, security, etc.) | L91 + NĐ 356 | Still apply beyond carve-outs | Weak public notice; technical security gaps | Confirmed / potential | Privacy page + security Phase 2 | Retention, DSR contact |
| Consent vs other legal bases | L91 | Applicable | Forms collect without structured notice | Gap | Form legal notices; no blanket pre-checked marketing | Marketing planned? |

### Status legend
- **Confirmed gap** — evidence shows missing required transparency / process.
- **Potential** — depends on filing interpretation or exceptions.
- **Insufficient evidence** — cannot conclude from code alone.
- **Owner question** — needs business fact.
- **N/A** — not invented / not claimed.

---

## 4. Household-business (C3) — Art. 41 NĐ 356

**Owner fact:** Hộ kinh doanh.

**Assessment plan:**
1. Confirm HKD status remains true at implementation time.
2. Map whether any processing is: (a) as a personal-data processing **service provider**; (b) **sensitive** personal data; (c) ≥ **100,000** data subjects as defined by regulation.
3. If none of the exceptions apply → exemption from **Art. 21, 22, and Clause 2 Art. 33** Luật 91 only — **not** a blanket waiver of all PDPD obligations (security, transparency, lawful basis, etc. still need analysis).
4. If an exception applies → treat full relevant obligations as in scope.

**Do not** conclude “HKD = no privacy work.”

---

## 5. Owner action checklist (legal)

1. Supply HKD identity fields for B6 (see `OWNER_INPUT_CHECKLIST.md`).
2. Approve policy wording (no placeholders as final).
3. Complete TMĐT notification per NĐ 248 — website team only prepares checklist/content, **does not file**.
4. Confirm delivery/return/cancel/refund rules in writing.
5. Confirm complaint channels and response times.
6. Confirm whether marketing SMS/Zalo/email is planned.
7. Optional: lawyer review of Art. 14 classification + Art. 41 exceptions before go-live of policies.
