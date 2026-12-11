# A6 Weekly Team Reflection Template

> [!NOTE]
> **Git History Source Note**: Repository commits (`dc767dd`, `f26c03c`, `d602f95`, `fd58545`) on `main` are authored by `ni18ki03ta06` (Nikita Bansod). Task lists for Team Member 1 below are pre-filled from that git history, verified tests (`63/63`), and live `k6` runs; **Concept Applied** tags, **Challenge**, and **What I Learned** reflection sections—along with weekly entries for Team Members 2–4—are left blank for each team member to complete.

---

## Team Member 1: Nikita Bansod (`ni18ki03ta06`)

### Period / Milestone 1: Repository Baseline & As-Built Architecture Audit
* **Tasks Done**:
  - Initialized repository baseline (`dc767dd`) with Clean Architecture folders (`Controllers/`, `Application/`, `Core/`, `Infrastructure/`, `Data/`, `Services/`, `Hubs/`, `Helpers/`) and walkthrough documentation (`README.md`, `PROJECT_UNDERSTANDING.md`, `images/`).
  - Read existing system implementation and produced [`docs/ARCHITECTURE_AS_BUILT.md`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/docs/ARCHITECTURE_AS_BUILT.md) documenting layers, database providers per environment, auth mechanisms, SignalR, roles, request status strings, and `IMemoryCache` usage.
* **Concept Applied** *(Architecture / Usability / Performance / Security)*:
  *(To be filled)*
* **Challenge**:
  *(To be filled)*
* **What I Learned**:
  *(To be filled)*
* **Evidence Link**:
  - Commit: `dc767dd` (*baseline before system-design changes*)
  - File: [`docs/ARCHITECTURE_AS_BUILT.md`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/docs/ARCHITECTURE_AS_BUILT.md)

---

### Period / Milestone 2: Authentication, Secrets & Hub Security Hardening
* **Tasks Done**:
  - Replaced unsalted SHA-256 hashing in `Data/PasswordHasher.cs` with salted BCrypt (`BCrypt.Net-Next`) plus transparent SHA-256 verification and rehash-on-login across `AccountController.cs`, `ApiAuthController.cs`, and `DonorService.cs`.
  - Removed hardcoded JWT and API secrets from `appsettings.json`, `Program.cs`, and `JwtService.cs`; moved secrets to configuration/`dotnet user-secrets` with startup check requiring `Jwt:Secret` $\ge 32$ chars.
  - Added `[Authorize]` to `Hubs/NotificationHub.cs`, removed query-string `userId`/`role` reading, derived identity/role from authenticated claims/session, and restricted the `"Admins"` group to `Admin`/`SuperAdmin`.
  - Added `[Authorize]` and role attributes across `/api/*` controllers.
* **Concept Applied** *(Architecture / Usability / Performance / Security)*:
  *(To be filled)*
* **Challenge**:
  *(To be filled)*
* **What I Learned**:
  *(To be filled)*
* **Evidence Link**:
  - [`BloodDonationApp/Data/PasswordHasher.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Data/PasswordHasher.cs)
  - [`BloodDonationApp/Services/JwtService.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Services/JwtService.cs)
  - [`BloodDonationApp/Hubs/NotificationHub.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Hubs/NotificationHub.cs)
  - [`BloodDonationApp/Program.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Program.cs)

---

### Period / Milestone 3: Request State Machine & Hospital / BloodBank Roles
* **Tasks Done**:
  - Replaced free-text `BloodRequest.Status` with `RequestStatus { Open, Matched, Fulfilled, Cancelled }` enum and created EF Core data migration `20261119082109_RequestStatusEnumAndRoles.cs`.
  - Added `ValidateStatusTransition()` in `BloodRequestService.cs` enforcing `Open -> Matched/Cancelled` and `Matched -> Fulfilled/Cancelled`, plus `AuditService.LogAction()` entries on status changes.
  - Added `Hospital` and `BloodBank` entities, registration/login flows (`AccountController.cs`), `AuthFilter.cs` checks, dedicated controllers (`HospitalController.cs`, `BloodBankController.cs`), sidebar layouts (`_HospitalLayout.cshtml`, `_BloodBankLayout.cshtml`), request confirmation with Request ID/status, and cancellation confirmation prompts.
* **Concept Applied** *(Architecture / Usability / Performance / Security)*:
  *(To be filled)*
* **Challenge**:
  *(To be filled)*
* **What I Learned**:
  *(To be filled)*
* **Evidence Link**:
  - [`BloodDonationApp/Core/Entities/BloodRequest.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Core/Entities/BloodRequest.cs)
  - [`BloodDonationApp/Application/Services/BloodRequestService.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Application/Services/BloodRequestService.cs)
  - [`BloodDonationApp/Controllers/HospitalController.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Controllers/HospitalController.cs)
  - [`BloodDonationApp/Controllers/BloodBankController.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Controllers/BloodBankController.cs)
  - [`BloodDonationApp/Migrations/20261119082109_RequestStatusEnumAndRoles.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Migrations/20261119082109_RequestStatusEnumAndRoles.cs)

---

### Period / Milestone 4: Scalability, Caching, Indexing, Rate Limiting & Background Queue
* **Tasks Done**:
  - Refactored `DonorRecommendationService.cs` to push blood compatibility, city, and state filters into SQL (`AsNoTracking()`) and limit results to top 20 donors.
  - Implemented `PagedResult<T>` pagination (`pageSize = 20`) across donor list, request list, audit log, and notifications (`_Pagination.cshtml`).
  - Added composite Fluent API indexes in `ApplicationDbContext.cs` (`20261119192719_AddPerformanceIndexes.cs`).
  - Added 30-second `IMemoryCache` caching for public blood stock in `BloodInventoryService.cs` with cache invalidation on stock changes.
  - Configured ASP.NET Core 8 `AddRateLimiter` (`"LoginPolicy"`: 5/min/IP; `"ApiPolicy"`: 100/min/IP returning HTTP 429).
  - Built `NotificationQueue.cs` (`System.Threading.Channels`) and `NotificationDispatcherHostedService.cs` (`BackgroundService` with 3 retries and Serilog logging).
* **Concept Applied** *(Architecture / Usability / Performance / Security)*:
  *(To be filled)*
* **Challenge**:
  *(To be filled)*
* **What I Learned**:
  *(To be filled)*
* **Evidence Link**:
  - [`BloodDonationApp/Services/DonorRecommendationService.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Services/DonorRecommendationService.cs)
  - [`BloodDonationApp/Application/Services/BloodInventoryService.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Application/Services/BloodInventoryService.cs)
  - [`BloodDonationApp/Infrastructure/Services/NotificationQueue.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Infrastructure/Services/NotificationQueue.cs)
  - [`BloodDonationApp/Infrastructure/BackgroundServices/NotificationDispatcherHostedService.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Infrastructure/BackgroundServices/NotificationDispatcherHostedService.cs)
  - [`BloodDonationApp/Migrations/20261119192719_AddPerformanceIndexes.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Migrations/20261119192719_AddPerformanceIndexes.cs)

---

### Period / Milestone 5: Unit Testing, Load Testing & UML/SRS Documentation
* **Tasks Done**:
  - Created `BloodDonationApp.Tests` xUnit suite covering `BloodCompatibilityHelper`, `DonorRecommendationService`, request state transitions, `AuthFilter`, `PasswordHasher`, and `BloodStockHelper` (`63/63` tests passing).
  - Authored `load-test/load-test.js` (`50 VUs`, `1m`), installed Grafana `k6 v2.4.0`, and recorded live Before (`f74fb51`: avg `1.53s`, p95 `3.60s`, `26.16 req/s`) vs After (`main`: avg `322.27 ms`, p95 `944.96 ms`, `75.34 req/s`) benchmarks in `load-test/README.md`.
  - Produced SRS traceability and UML specifications (`srs-updates.md`, `uml-state-machine.md`, `uml-sequence-request.md`, `uml-component-deployment.md`, `uml-class-er.md`, `open-questions.md`).
* **Concept Applied** *(Architecture / Usability / Performance / Security)*:
  *(To be filled)*
* **Challenge**:
  *(To be filled)*
* **What I Learned**:
  *(To be filled)*
* **Evidence Link**:
  - [`BloodDonationApp.Tests/`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp.Tests/)
  - [`load-test/load-test.js`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/load-test/load-test.js)
  - [`docs/srs-updates.md`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/docs/srs-updates.md)

---

### Period / Milestone 6: WCAG 2.1 AA Accessibility & Usability Improvements
* **Tasks Done**:
  - Audited and fixed color contrast ratios across `light-theme.css`, `dark-theme.css`, `site.css`, and `_EmergencyAlert.cshtml`, recording before/after ratios in `docs/accessibility-audit.md`.
  - Updated registration, request creation, and login forms with dark sentence-case labels, explicit `for`/`id`, `aria-describedby`, semantic `autocomplete`, and focus-first-invalid JS validation.
  - Added "View Request" and "Respond" buttons to `_EmergencyAlert.cshtml`, synchronized stock thresholds and relative timestamps via `BloodStockHelper.cs`, synced Admin Emergency card dates (`RequiredDate >= DateTime.Today`), added skip-to-content links across all 5 layouts, and added `aria-label` / `aria-live="polite"` attributes.
* **Concept Applied** *(Architecture / Usability / Performance / Security)*:
  *(To be filled)*
* **Challenge**:
  *(To be filled)*
* **What I Learned**:
  *(To be filled)*
* **Evidence Link**:
  - [`docs/accessibility-audit.md`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/docs/accessibility-audit.md)
  - [`BloodDonationApp/Helpers/BloodStockHelper.cs`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Helpers/BloodStockHelper.cs)
  - [`BloodDonationApp/Views/Shared/_EmergencyAlert.cshtml`](file:///c:/Users/tbans/Downloads/BloodDonationApp-main/BloodDonationApp-main/BloodDonationApp/Views/Shared/_EmergencyAlert.cshtml)

---

## Team Member 2: Snehal Chavan

| Week / Milestone | Tasks Done | Concept Applied (Architecture / Usability / Performance / Security) | Challenge | What I Learned | Evidence Link (Commit or File) |
|---|---|---|---|---|---|
| Week 1 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 2 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 3 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 4 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 5 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 6 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |

---

## Team Member 3: Shravni Kharale

| Week / Milestone | Tasks Done | Concept Applied (Architecture / Usability / Performance / Security) | Challenge | What I Learned | Evidence Link (Commit or File) |
|---|---|---|---|---|---|
| Week 1 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 2 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 3 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 4 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 5 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 6 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |

---

## Team Member 4: Shreyshi Bidkar

| Week / Milestone | Tasks Done | Concept Applied (Architecture / Usability / Performance / Security) | Challenge | What I Learned | Evidence Link (Commit or File) |
|---|---|---|---|---|---|
| Week 1 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 2 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 3 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 4 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 5 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
| Week 6 | *(To be filled)* | | *(To be filled)* | *(To be filled)* | |
