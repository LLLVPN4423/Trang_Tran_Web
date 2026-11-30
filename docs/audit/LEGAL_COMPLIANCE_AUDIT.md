# Legal Compliance Audit (Vietnam) — Trang Tran Hair

**Audit date:** 2026-11-04  
**Nature:** Technical–operational compliance gap analysis against **currently applicable** instruments.  
**Not a formal legal opinion or finding of violation by a competent authority.**

---

## 1. Instruments used

| Instrument | Role in this audit |
|------------|--------------------|
| Luật 91/2025/QH15 (BVDLCN) | Primary PDPA — effective **2026-01-01** ([vanban.chinhphu.vn](https://vanban.chinhphu.vn/?docid=214590)) |
| Nghị định 356/2025/NĐ-CP | Implementing PDPA — apply only in-force, applicable clauses |
| Luật 122/2025/QH15 (TMĐT) | E-commerce — effective **2026-07-01** ([chinhphu.vn](https://chinhphu.vn/?classid=1&docid=216503)) |
| Nghị định 248/2026/NĐ-CP | Implementing TMĐT — notification/registration and related duties as applicable |
| Luật Giao dịch điện tử 2023 / Luật Quảng cáo (as amended) | Secondary; only where site functions clearly trigger duties |
| **Nghị định 13/2023/NĐ-CP** | **Not treated as currently effective PDPA baseline after 2026-01-01.** Mentioned only as historical predecessor; no finding relies on it as current law. |

---

## 2. Business model determination (e-commerce)

### Preliminary → verified from product behavior

| Question | Conclusion | Evidence |
|----------|------------|----------|
| Marketplace / intermediary? | **No (direct seller)** | Shop lists salon’s own products; checkout creates `OrderKind.Retail` for products owned in catalog; no multi-merchant marketplace APIs |
| Sells own services online? | **Yes (booking requests)** | Public appointment create; staff confirm offline/admin |
| Online ordering of goods? | **Yes** | `/shop` + `/booking` + bank QR |

**Classification:** Direct seller of own goods/services — **not** an intermediary platform.  
**Owner question:** Confirm legal form (hộ KD vs DN) and any Bộ Công Thương notification/registration status.

---

## 3. Findings

### LEG-01 — Personal-data notice / transparency gap  
**Classification:** Legal compliance gap  
**Related:** PRIV-01  

**Evidence:** Website collects personal data (booking, checkout, registration) without a published Privacy / personal-data processing notice.  

**Law:** Luật 91/2025/QH15 + NĐ 356/2025 (subject-information / transparency obligations as applicable to this controller).  

**Caveat:** Some organisational obligations may be reduced for hộ KD / micro enterprises under Luật 91 Điều 38-style carve-outs — **operator size is an owner question**, not assumed.

---

### LEG-02 — Merchant / transaction-condition disclosure incomplete for online sales  
**Classification:** Legal compliance gap / Owner question  

**Evidence:** Public site shows services/products and enables ordering with bank transfer QR, but lacks clear published bundle of: merchant legal identity (MST), full transaction conditions (delivery, returns, refunds, complaint handling) as typically required for e-commerce platforms with online ordering under Luật 122/2025 and implementing rules (e.g. NĐ 248/2026 disclosure themes). Footer shows salon trade name + address + phone only.

**Do not invent** MST or licences.

**Owner must supply:** Legal name, MST, registered address, whether notification/registration completed, return/refund policy text.

---

### LEG-03 — Possible notification duty for direct-seller site with online ordering  
**Classification:** Owner question + Potential risk (compliance)  

**Evidence of activity:** Online product checkout exists.  
**Insufficient evidence:** Whether the operator already notified/registered on the state e-commerce management system; exact threshold/duty text for this operator under NĐ 248/2026 Article set.

**Action:** Owner confirms filing status; legal counsel should map exact articles to hộ KD vs DN.

---

### LEG-04 — Advertising / IP  
**Classification:** Insufficient evidence of violation  

**Notes:** Brand “Trang Tran Hair”, Moroccanoil product sales — authenticity/authorization of brand resale is **owner question**, not verified. No ad-tech pixels found (reduces some ad-law tracking issues).

---

## 4. Positive / mitigating observations

- Prices for catalog services/products are shown on site (supports price transparency).  
- Contact channels (phone, Zalo, Maps) are published.  
- No fabricated corporate identity in this audit package.

---

## 5. Explicit statements

1. **Verified legal violations by a court/inspectorate:** none identified in this audit (we document **gaps/risks** relative to published law).  
2. **NĐ 13/2023** is not the current PDPA operating baseline used herein after 2026-01-01.  
3. Remediation (privacy page, merchant block, TMĐT filing) requires **owner-supplied facts** — do not invent.
