<div align="center">

<!-- Animated Wave Header -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:0f172a,50:1e3a8a,100:0ea5e9&height=210&section=header&text=IIDVLMS&fontSize=64&fontColor=ffffff&fontAlignY=38&desc=Intelligent%20Integrated%20Driving%20%26%20Vehicle%20License%20Management%20System&descAlignY=64&descSize=16&animation=fadeIn" width="100%" alt="IIDVLMS Banner" />

<!-- Animated Typing Tagline -->
<a href="https://jaafarmaatouk.github.io/IIDVLMS-Theory-Portal/">
  <img src="https://readme-typing-svg.demolab.com?font=Segoe+UI&weight=600&size=20&duration=2800&pause=900&color=0EA5E9&center=true&vCenter=true&width=780&lines=3-Tier+C%23+.NET+4.7.2+%2B+SQL+Server+Enterprise+Desktop+App;Integrated+Web+Theory+Exam+Portal+via+Supabase+Cloud+Bridge;Full+Bilingual+Arabic+(RTL)+%26+English+(LTR)+Interface;33+Passing+xUnit+Tests+%7C+SHA-256+%2B+RBAC+%2B+RLS+Security" alt="Typing Animation" />
</a>

<br/>

<!-- Shields.io Status & Tech Badges -->
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C# WinForms](https://img.shields.io/badge/C%23-Windows_Forms-239120?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-20_Tables_%7C_5_Views-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Supabase](https://img.shields.io/badge/Supabase-PostgreSQL_%2B_RLS-3ECF8E?style=for-the-badge&logo=supabase&logoColor=white)
![Unit Tests](https://img.shields.io/badge/xUnit_Tests-33_Passed-15803D?style=for-the-badge)
![Security](https://img.shields.io/badge/Security-SHA--256_%7C_TLS_1.2-0F172A?style=for-the-badge)
![Bilingual](https://img.shields.io/badge/UI-Arabic_(RTL)_%26_English_(LTR)-1D4ED8?style=for-the-badge)

<br/>

[![Live Theory Portal](https://img.shields.io/badge/Live_Theory_Exam_Portal-Launch_App-0EA5E9?style=for-the-badge&logo=githubpages&logoColor=white)](https://jaafarmaatouk.github.io/IIDVLMS-Theory-Portal/)
[![Companion Repo](https://img.shields.io/badge/Companion_Repo-IIDVLMS--Theory--Portal-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/JaafarMaatouk/IIDVLMS-Theory-Portal)
[![Release Status](https://img.shields.io/badge/Release-v2.0_Cloud_Integrated-16A34A?style=for-the-badge)](#release-evolution)

<br/>

<p>
  <a href="#overview">Overview</a> •
  <a href="#system-architecture">Architecture</a> •
  <a href="#desktop-modules">Desktop Modules</a> •
  <a href="#web-theory-exam-portal">Web Exam Portal</a> •
  <a href="#cloud-bridge-sync">Cloud Sync</a> •
  <a href="#security-architecture">Security</a> •
  <a href="#testing--qa">Testing</a> •
  <a href="#getting-started">Setup</a>
</p>

</div>

---

> [!IMPORTANT]
> **Full-Stack Integration Complete (v2.0):** **IIDVLMS** combines a centralized **C# WinForms + SQL Server** desktop application for department officers with a **live bilingual Web Theory Exam Portal** ([Launch Live Portal](https://jaafarmaatouk.github.io/IIDVLMS-Theory-Portal/)), synchronized securely through a **Supabase (PostgreSQL)** cloud bridge.

---

## Overview

### Why IIDVLMS Exists (Problem vs. Solution)

| Operational Challenge | Legacy Approach | IIDVLMS Solution |
| :--- | :--- | :--- |
| **Data Fragmentation** | Paper archives and isolated tools causing duplicated or lost records | Centralized **`SQL Server` (`IIDVLMS_DB`)** with **20 normalized tables** and **5 views** |
| **Manual Validation Errors** | Staff manually checking age limits, vision tests, or unpaid fines | Automated business-rule checks across **BLL** before every license action or transfer |
| **Disconnected Theory Exams** | Paper tests or manual score entry into desktop records | Responsive **100-question web portal** syncing results via **Supabase Cloud Bridge** |
| **Vehicle History Gaps** | Unrecorded accidents, mileage tampering, or undocumented modifications | Full lifecycle tracking: **VIN/engine specs, accidents, inspections, violations & transfers** |
| **Weak Access Security** | Shared plain-text accounts with unrestricted actions | **RBAC** permissions (`clsRole`), **`SHA-256`** hashing, and **`RLS`** policies in the cloud |
| **Language Barriers** | Single-language workflows | Full mirrored **Arabic (`RTL`) & English (`LTR`)** interfaces on both desktop and web |

---

## System Architecture

**IIDVLMS** follows a strict **3-Tier (N-Tier) Architecture** on the desktop, extended with a **Cloud Bridge Pattern** so public web applicants never connect directly to the local `SQL Server` database.

```mermaid
flowchart LR
    subgraph PUBLIC["🌐 Public Web Tier (GitHub Pages)"]
        direction TB
        W["Theory Exam Portal<br/>HTML / CSS / JS / Inline SVG<br/>100 Bilingual Questions"]
    end

    subgraph CLOUD["☁️ Cloud Staging Bridge (Supabase)"]
        direction TB
        API["Auto REST API<br/>(PostgREST + JSON)"]
        PG[("PostgreSQL<br/>online_exam_results<br/>RLS + CHECK + Index")]
        API --- PG
    end

    subgraph DESKTOP["🖥️ Licensing Office Desktop (C# .NET Framework 4.7.2)"]
        direction TB
        UI["Presentation Layer<br/>DVLD_PresentationLayer<br/>(EN & AR Forms + UserControls)"]
        BLL["Business Logic Layer<br/>DVLD_BussnessLayer<br/>(Rules, Validations, clsOnlineExamResult)"]
        DAL["Data Access Layer<br/>DVLD_DataAccessLayer<br/>(ADO.NET + clsOnlineExamData / TLS 1.2)"]
        DB[("Local SQL Server<br/>IIDVLMS_DB<br/>20 Tables • 5 Views")]
        UI --> BLL --> DAL --> DB
    end

    W -- "POST (JSON + apikey)" --> API
    DAL -- "GET pending / PATCH consumed<br/>(HTTPS • TLS 1.2)" --> API

    classDef web fill:#0ea5e9,stroke:#0369a1,color:#ffffff,stroke-width:2px;
    classDef cloud fill:#10b981,stroke:#047857,color:#ffffff,stroke-width:2px;
    classDef ui fill:#1d4ed8,stroke:#1e3a8a,color:#ffffff,stroke-width:2px;
    classDef bll fill:#6366f1,stroke:#4338ca,color:#ffffff,stroke-width:2px;
    classDef dal fill:#f59e0b,stroke:#b45309,color:#0f172a,stroke-width:2px;
    classDef db fill:#dc2626,stroke:#991b1b,color:#ffffff,stroke-width:2px;

    class W web;
    class API,PG cloud;
    class UI ui;
    class BLL bll;
    class DAL dal;
    class DB db;
```

> [!NOTE]
> **Zero External NuGet Dependencies for Cloud Sync:** Desktop integration with Supabase relies exclusively on built-in `.NET Framework 4.7.2` assemblies — `System.Configuration` (`App.config`), `System.Net.Http` (`HttpClient`), and `System.Web.Extensions` (`JavaScriptSerializer`) — keeping deployment lightweight and self-contained.

---

## Desktop Modules

### 1. People, Users & Access Control
* Complete CRUD management for citizens and system users with **National Number uniqueness checks** and **regex validation** (`clsValidation`).
* Stores full demographic records, contact details, and personal photos managed safely via **GUID-based file copying** (`clsUtil`).
* **Role-Based Access Control (`RBAC`):** Enforces permission boundaries through `clsRole` and `frmMain` (Admin, Employee, Viewer, and runtime Tester role).
* **Password Security:** **`SHA-256`** hashing implemented in `clsUser`, `frmAddUpdateUser`, and `frmChangePaasword` with centralized credential and config handling (`clsGlobal`, `App.config`).

### 2. Driver & License Management
* **7 License Classes** with class-specific minimum ages, validity periods, and fee schedules.
* End-to-end workflows for **first-time issuance, renewal, lost/damaged replacements, and international driving permits**.
* **License Detainment & Release:** Tracks detained licenses, release fines, and eligibility checks (e.g., blocking renewals when violations or detentions remain unresolved).

### 3. Application Processing & 3-Stage Testing
* Supports **8 driving license application types** with dynamic context-menu state enforcement (`cmsApplications_Opening`).
* Enforces sequential test progression:
  1. **Vision Test** *(Medical eligibility)*
  2. **Written / Theory Test** *(Automatically fetches pending online results from Supabase)*
  3. **Street Test** *(Practical driving evaluation)*
* Online exam status UI (`lblOnlineExamResult` & `btnRefreshOnlineExam`) is **strictly isolated to `WrittenTest`** appointments so Vision and Street workflows incur zero network calls.

### 4. Comprehensive Vehicle Management
* **Registration & Technical Specs:** Tracks full vehicle identity including **VIN, engine number, displacement (CC), cylinders, horsepower, torque, and fuel tank capacity**.
* **Modification & Swap Limits:** Automated business rules in `clsVehicle` enforcing allowed engine/specification swap thresholds.
* **Transactional Ownership Transfer:** `ExecuteOwnershipTransfer` performs atomic SQL Server transfers guarded by **5 validation rules** while preserving complete **ownership history**.
* **Technical Inspections:** Tracks periodic roadworthiness checks and helper queries (`clsTechnicalInspection`).
* **Accident History & Odometer Integrity:** Logs accident records, severity levels, **total-loss rules**, and **odometer tampering checks**.
* **Traffic Violations & Impoundment:** Records fines linked to drivers/vehicles and enforces payment before vehicle release or license renewal.
* **Unified Overview Dashboard:** Consolidated vehicle inspection and lifecycle visualization (`frmVehiclesOverview`).

### 5. Bilingual UI, UX & Accountability
* Full mirrored **Arabic (`RTL`)** forms inside `(Arabic Forms)/` alongside **English (`LTR`)** forms (`frmListTestAppointments_AR`, `frmTakeTest_AR`, `frmFindPerson_AR`, etc.).
* Reusable WinForms **UserControls** (e.g., `ctrlDriverLicenseInfoWithFilter`, `ctrlPersonCardWithFilter`) to reduce code duplication.
* **`AutoScroll` & screen-aware layout practices** to keep tall forms accessible on lower-resolution laptops (`1366×768`) and scaled displays.
* **Accountability & History:** Records `CreatedBy` employee attribution, ownership/accident/inspection histories, and consumed online-exam timestamps (`consumed_at`, `linked_appointment_id`).

---

## Web Theory Exam Portal

**Live Demo:** https://jaafarmaatouk.github.io/IIDVLMS-Theory-Portal/  
**Repository:** https://github.com/JaafarMaatouk/IIDVLMS-Theory-Portal

A standalone, zero-build static web application (`HTML5` / `CSS3` / `Vanilla JS` / `Inline SVG`) hosted on **GitHub Pages** that pairs directly with `IIDVLMS-Desktop-App`:

* **100 Unique Bilingual Questions:** **50 Traffic Signs & Rules** + **50 Mechanics & Maintenance** (`1` point each; **passing mark: `60 / 100`**).
* **Resolution-Independent Inline SVGs:** Crisp vector road signs and mechanical illustrations with no external image dependencies.
* **Responsive Grid (`3 / 2 / 1`):** 3 columns on desktop/laptop, 2 on tablet, 1 on mobile, with instant **AR (`RTL`) ↔ EN (`LTR`)** toggling.
* **Pre-Exam Instructions & Privacy:** Side-by-side instructions/warnings card dynamically populated from `config.js`, empty National Number input (`autocomplete="off"`, no example numbers).
* **Configurable Countdown Timer (`30` min default):** Uses `Date.now()` elapsed-time tracking to resist throttling; turns **amber** in the final 5 minutes and **pulsing red** in the last 60 seconds.
* **Two-Option Timeout Handling (`00:00`):** Freezes all answers and presents **Lock Exam Without Sending** or **Submit Current Answers & Close** (blank answers score `0`).
* **Fullscreen Enforcement & Safe Exit:** Enters fullscreen automatically at start, restores the normal window automatically on lock or timeout submit, and includes explicit **Return to Normal Screen** buttons after completion.
* **3-Violation Anti-Cheat Monitor:** Detects tab switching (`visibilitychange`), window blur / <kbd>Alt</kbd>+<kbd>Tab</kbd> (`blur`), and exiting fullscreen (`fullscreenchange`) with a `1200 ms` cooldown — **2 warnings, permanent lock on violation #3**.
* **Input & Shortcut Restrictions:** During active exams only, blocks right-click, copy/cut/paste, text selection, <kbd>F12</kbd>, <kbd>F5</kbd>, <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>I/J/C</kbd>, <kbd>Ctrl</kbd>+<kbd>U/C/V/X/S/P/A/R</kbd>, and warns on tab close/refresh (`beforeunload`).
* **Unanswered Question Validation:** Prevents incomplete submission, displays the exact missing count, highlights unanswered cards in amber, and smoothly scrolls to the first blank question.
* **Resilient Sync:** Displays real-time submission feedback and a **Retry Send** button on network failure.

<details>
<summary><b>⚙️ View Web Portal Configuration Keys (<code>config.js</code>)</b></summary>

<br/>

| Key | Default | Purpose |
| :--- | :---: | :--- |
| `SUPABASE_URL` | Project URL | Base URL of the Supabase project |
| `SUPABASE_KEY` | `sb_publishable_...` | Public RLS-scoped publishable API key |
| `TABLE_NAME` | `online_exam_results` | Target staging table in PostgreSQL |
| `PASS_SCORE` | `60` | Minimum passing score out of 100 |
| `EXAM_DURATION_MINUTES` | `30` | Exam timer limit (updates instructions automatically) |
| `WARNING_MINUTES` | `5` | Final minutes threshold for amber warning state |
| `MAX_VIOLATIONS` | `3` | Violations allowed before permanent lock |
| `VIOLATION_COOLDOWN_MS` | `1200` | Cooldown preventing duplicate event counting |
| `ENABLE_FULLSCREEN` | `true` | Auto-activate fullscreen mode on exam start |
| `ENABLE_ANTI_CHEAT` | `true` | Monitor tab switch, blur, and fullscreen exit |
| `ENABLE_BLOCK_SHORTCUTS` | `true` | Block right-click, clipboard, and dev shortcuts |

</details>

---

## Cloud Bridge Sync

When an applicant completes the theory exam online, the result flows end-to-end into `SQL Server` without exposing the local database to the internet — and is strictly **consumed once**:

```mermaid
sequenceDiagram
    autonumber
    actor A as Applicant (Web)
    participant W as GitHub Pages Portal
    participant S as Supabase (PostgREST + PG)
    participant D as Desktop App (C# WinForms)
    participant L as Local SQL Server

    A->>W: Enter National No. & submit 100 answers
    W->>S: POST /online_exam_results (JSON, is_consumed = false)
    Note over S: Validated by CHECK constraints & INSERT RLS policy
    S-->>W: 201 Created
    W-->>A: Show score breakdown & sync confirmation

    D->>S: GET latest pending (national_no + is_consumed = false, limit=1)
    Note over S: Accelerated by composite lookup index
    S-->>D: 200 OK (Signs /50, Mechanics /50, Total /100)
    D->>L: Officer opens frmTakeTest & saves result (IsLocked = 1)
    Note over D: Detects !wasLocked → appointmentAfter.IsLocked
    D->>S: PATCH ?id=eq.<id>&is_consumed=eq.false<br/>(Prefer: return=representation)
    Note over S: One-way UPDATE RLS: FALSE → TRUE + linked_appointment_id
    S-->>D: 200 OK (Confirmed updated row)
```

> [!TIP]
> **Why `wasLocked` → `IsLocked`?** `frmListTestAppointments` and `frmListTestAppointments_AR` snapshot the appointment's lock state before opening `frmTakeTest.ShowDialog()` and issue the `PATCH` call **only** when the appointment transitions from unlocked to locked — leaving `frmTakeTest`, `clsTest`, and `clsTestAppointment` completely untouched.

---

## Security Architecture

| Layer | Measure | Protection Provided |
| :--- | :--- | :--- |
| **Desktop Auth** | `SHA-256` + `clsRole` (RBAC) | Prevents plaintext password storage and unauthorized actions |
| **Desktop Config** | `App.config` (`<appSettings>`) | Centralizes `SupabaseUrl`, `SupabaseKey`, and `SupabaseTable` outside source logic |
| **Transport** | `HTTPS` + forced **`TLS 1.2`** | Encrypts cloud traffic on `.NET Framework 4.7.2` with server certificate verification |
| **Cloud Schema** | PostgreSQL `CHECK` Constraints | Rejects empty `national_no`, out-of-range section scores, mismatched totals, or forged pass flags |
| **Cloud Performance** | `idx_online_exam_results_lookup` | Composite index on `(national_no, is_consumed, submitted_at DESC)` matching desktop lookup queries |
| **Cloud Access** | **3 `RLS` Policies** | `INSERT` forces `is_consumed = FALSE`; `SELECT` exposes pending lookup; `UPDATE` allows one-way `FALSE → TRUE` only with `linked_appointment_id` |
| **API Key Hygiene** | `sb_publishable_...` only | Secret `service_role` / `secret` keys are never stored in client repositories or apps |
| **Browser Safeguards** | Fullscreen + Anti-Cheat + Validation | Deters tab switching, copy/paste, accidental closes, and blank submissions |
| **Audit & Idempotency** | `Prefer: return=representation` | Confirms the exact row was updated and prevents duplicate result consumption |

> [!WARNING]
> **Production Hardening Note:** Standard browsers cannot disable OS-level shortcuts (<kbd>Alt</kbd>+<kbd>Tab</kbd>) or the window close button (`X`). For government exam centers, deploy the portal inside **Kiosk Mode**, **Safe Exam Browser (SEB)**, or an embedded **`WebView2`** control inside `IIDVLMS-Desktop-App`. Score calculation should also move to a **Supabase Edge Function** in production so answer keys never reach the browser.

---

## Testing & QA

* **Automated Unit Testing:** **`xUnit`** test suite (**`33` passing tests**) covering core business validations and logic (`IIDVLMS.UnitsTests`).
* **End-to-End Cloud Sync Verification:** Validated full lifecycle across live **GitHub Pages → Supabase → C# Desktop → SQL Server → Supabase `PATCH`**, verifying:
  * Isolation on Vision & Street tests (zero network traffic, hidden controls).
  * Applicant-specific filtering (`national_no`) and Arabic/English UI rendering.
  * One-way consumption (`is_consumed = true`, `linked_appointment_id`, `consumed_at`) and duplicate-use prevention on refresh.
  * Timeout dual-action modal, 3-violation lockout, and unanswered-question validation.
* **Agile Workflow:** Tracked with **Jira** (`ASPU-ITE-20261`), **Git** feature commits, and descriptive release tags.

---

## Release Evolution

```diff
# Highlights Upgraded from Core Desktop (v1.0) → Cloud-Integrated Release (v2.0)
- Single-language desktop licensing workflows without online exam sync
+ Full Bilingual UI: Mirrored Arabic (RTL) & English (LTR) WinForms modules
+ Expanded Vehicle Management: VIN/Engine specs, 5-rule atomic transfer, inspections, accidents & odometer checks
+ Hardened Security: SHA-256 password hashing, RBAC (clsRole), TLS 1.2 & centralized App.config
+ Automated QA: 33 passing xUnit unit tests (IIDVLMS.UnitsTests)
+ Live Web Theory Exam Portal: 100 bilingual SVG questions, 30-min timer, fullscreen & 3-violation anti-cheat
+ Supabase Cloud Bridge: Auto REST API (PostgREST), CHECK constraints, composite index & 3 RLS policies
+ Non-Invasive Sync: clsOnlineExamData + clsOnlineExamResult with zero extra NuGet packages
! Future Work: Server-side Edge Function grading, Outbox retry pattern & WebView2/Kiosk lockdown
```

---

## Project Structure

<details>
<summary><b>📂 Expand Repository Layout</b></summary>

```text
IIDVLMS-Desktop-App/
├── DVLD_PresentationLayer/          # Presentation Layer (WinForms UI)
│   ├── (Arabic Forms)/              # Mirrored Arabic RTL forms (e.g., frmListTestAppointments_AR)
│   ├── Applications/                # Local & International driving license application forms
│   ├── Drivers/                     # Driver records & history forms
│   ├── Licenses/                    # Issuance, renewal, replacement & detention forms
│   ├── People/                      # Citizen CRUD & reusable UserControls (ctrlPersonCardWithFilter)
│   ├── Tests/                       # Vision, Written (Supabase-integrated) & Street test forms
│   ├── Users/                       # User management, RBAC & SHA-256 password change forms
│   ├── Vehicles/                    # Registration, transfers, inspections, accidents & violations
│   ├── Properties/                  # Embedded icons & UI resources
│   └── App.config                   # Connection string & Supabase appSettings
│
├── DVLD_BussnessLayer/              # Business Logic Layer (Entities & Validation Rules)
│   ├── clsOnlineExamResult.cs       # Async fetch & one-time consume business wrapper
│   ├── clsVehicle.cs                # Vehicle specs, modification limits & atomic transfer logic
│   ├── clsTechnicalInspection.cs    # Inspection rules & helpers
│   ├── clsUser.cs / clsRole.cs      # Authentication (SHA-256) & RBAC permission checks
│   ├── clsValidation.cs             # Centralized regex & input validation
│   └── ...                          # People, Applications, Licenses, Tests & Violations entities
│
├── DVLD_DataAccessLayer/            # Data Access Layer (SQL Server ADO.NET & REST Client)
│   ├── clsOnlineExamData.cs         # Native HttpClient, JavaScriptSerializer & TLS 1.2 client
│   ├── clsVehicleData.cs            # Vehicle SQL queries & ExecuteOwnershipTransfer transaction
│   └── ...                          # Parameterized ADO.NET data classes for IIDVLMS_DB
│
├── IIDVLMS.UnitsTests/              # xUnit Automated Unit Test Project (33 passing tests)
└── README.md                        # Project documentation
```

</details>

---

## Technology Stack

| Category | Technologies |
| :--- | :--- |
| **Desktop Application** | C#, `.NET Framework 4.7.2`, Windows Forms, Visual Studio 2022 |
| **Local Database** | Microsoft SQL Server (`IIDVLMS_DB` — 20 Tables, 5 Views), ADO.NET |
| **Web Theory Portal** | HTML5, CSS3 (Grid/Flexbox), Vanilla JavaScript (ES6+), Inline SVG |
| **Cloud Bridge & API** | Supabase (`PostgreSQL`, `PostgREST` REST API, `RLS`, `CHECK` Constraints) |
| **Desktop Cloud Client** | `HttpClient`, `JavaScriptSerializer`, `System.Configuration`, `TLS 1.2` |
| **Testing & Tooling** | `xUnit` (33 Tests), Git, GitHub, GitHub Pages, GitHub Actions, Jira (Agile) |
| **Modeling & Diagrams** | Mermaid, PlantUML, ERDPlus |

---

## Getting Started

### 1. Desktop Application (`IIDVLMS-Desktop-App`)
1. Clone the repository and open the solution in **Visual Studio 2022**.
2. Restore/create the local **`IIDVLMS_DB`** database in **Microsoft SQL Server** and verify the connection string in `DVLD_PresentationLayer/App.config`.
3. Configure the Supabase bridge settings inside `<appSettings>` in `DVLD_PresentationLayer/App.config`:
   ```xml
   <appSettings>
     <add key="SupabaseUrl" value="https://<your-project>.supabase.co" />
     <add key="SupabaseKey" value="<your-sb_publishable_key>" />
     <add key="SupabaseTable" value="online_exam_results" />
   </appSettings>
   ```
4. Build (`Ctrl+Shift+B`) and run (`F5`). Ensure `IIDVLMS.UnitsTests` passes all **33** tests via Test Explorer.

### 2. Web Theory Exam Portal (`IIDVLMS-Theory-Portal`)
* Use the live deployment directly: **https://jaafarmaatouk.github.io/IIDVLMS-Theory-Portal/**
* Or run locally by opening `index.html` with **Live Server** in **VS Code**.

---

## Screenshots

> Add your UI screenshots inside a `docs/screenshots/` folder and link them here (or drag-and-drop directly in GitHub's Markdown editor):
> * Login & Bilingual Main Dashboard (`EN` / `AR`)
> * Vehicle Overview, Technical Inspection & Ownership Transfer Workflow
> * Web Theory Portal: Instructions Card, 100-Question Grid, Validation Warning & Result Screen
> * Desktop `Written Test Appointments` Showing Live Fetched & Consumed Supabase Result

---

## Roadmap / Future Work

* **Server-Side Grading:** Move theory exam grading and insertion into a **Supabase Edge Function**.
* **Outbox Retry Pattern:** Store consumed `result_id` with a `UNIQUE` constraint in SQL Server to handle partial-failure network drops automatically.
* **Kiosk / `WebView2` Lockdown:** Host the web portal inside an embedded `WebView2` view or Safe Exam Browser on exam center terminals.
* **Analytical Reporting Dashboard:** Expand real-time KPI charts for license issuance, violations, and staff throughput.

---

## Author

<div align="center">

**Jaafar Nazem Maatouk** (`@JaafarMaatouk`)  
Faculty of Informatics Engineering — Al-Sham Private University (ASPU), Damascus, Syria  

[![GitHub Profile](https://img.shields.io/badge/GitHub-JaafarMaatouk-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/JaafarMaatouk)
[![Live Exam Portal](https://img.shields.io/badge/Live_Demo-Theory_Portal-0EA5E9?style=for-the-badge&logo=githubpages&logoColor=white)](https://jaafarmaatouk.github.io/IIDVLMS-Theory-Portal/)

<!-- Animated Wave Footer -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:0ea5e9,50:1e3a8a,100:0f172a&height=110&section=footer" width="100%" alt="IIDVLMS Footer" />

</div>
