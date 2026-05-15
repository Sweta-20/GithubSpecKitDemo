---
description: "Task list for Employee Management API — 001-employee-management"
---

# Tasks: Employee Management API

**Input**: Design documents from `specs/001-employee-management/`
**Prerequisites**: plan.md ✅ | spec.md ✅

**Organization**: Tasks are grouped by user story to enable independent
implementation and verification of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to

---

## Phase 1: Project Setup (Shared Infrastructure)

**Purpose**: Convert the class library to an ASP.NET Core Web API and add all
required dependencies. These tasks are blocking prerequisites for every user story.

- [x] T001 Convert `GitHubSpecKitDemo.csproj` from `SDK.NET` to `SDK.Web`
- [x] T002 Add NuGet packages: `Microsoft.EntityFrameworkCore.InMemory`, `Swashbuckle.AspNetCore`
- [x] T003 [P] Create `Models/Employee.cs` — domain entity (Id, Name, Email, Department, CreatedAt)
- [x] T004 [P] Create `DTOs/EmployeeDtos.cs` — EmployeeDto, CreateEmployeeDto, UpdateEmployeeDto with Data Annotations
- [x] T005 Create `Data/AppDbContext.cs` — EF Core context, model config, unique email index, seed data
- [x] T006 Create `appsettings.json` + `appsettings.Development.json`

---

## Phase 2: Repository Layer (Data Access)

**Purpose**: Isolate all EF Core I/O behind an interface so the service layer
(and future tests) never reference `DbContext` directly.

- [x] T007 Create `Repositories/IEmployeeRepository.cs` — contract with async methods
- [x] T008 Create `Repositories/EmployeeRepository.cs` — EF Core implementation (AsNoTracking for reads, FindAsync for writes)

---

## Phase 3: Service Layer (Business Logic)

**Purpose**: All business rules (email uniqueness, UTC timestamp, input trimming)
live here. Controllers stay thin.

- [x] T009 Create `Services/IEmployeeService.cs` + `ServiceResult<T>` record
- [x] T010 Create `Services/EmployeeService.cs` — implement all business rules and entity↔DTO mapping

---

## Phase 4: US1 + US2 — Browse & View Employees

**Stories**: User Story 1 (Get all), User Story 2 (Get by Id)

- [x] T011 Create `Controllers/EmployeesController.cs` — `GET /api/employees` → `GetAll()`
- [x] T012 Add `GET /api/employees/{id}` → `GetById()` with 404 handling

**Verification**:
- [ ] T013 Run `dotnet run`, open Swagger UI at `/`
- [x] T013 Run `dotnet run`, open Swagger UI at `/`
- [x] T014 Execute `GET /api/employees` — expect 200 + 3 seeded employees
- [x] T015 Execute `GET /api/employees/1` — expect 200 + Alice's record
- [x] T016 Execute `GET /api/employees/9999` — expect 404 + error message
**Story**: User Story 3 (Create employee)

- [x] T017 Add `POST /api/employees` → `Create()` with 201+Location, 409 duplicate, 400 validation handling

**Verification**:
- [ ] T018 POST valid body → expect 201, Location header, EmployeeDto in body
- [x] T018 POST valid body → expect 201, Location header, EmployeeDto in body
- [x] T019 POST same email again → expect 409 Conflict
- [x] T020 POST with missing Name → expect 400 with validation error

**Story**: User Story 4 (Update employee)

- [x] T021 Add `PUT /api/employees/{id}` → `Update()` with 200, 404, 409 handling

**Verification**:
- [ ] T022 PUT valid change to Id 1 → expect 200 + updated EmployeeDto
- [x] T022 PUT valid change to Id 1 → expect 200 + updated EmployeeDto
- [x] T023 PUT email already owned by Id 2 onto Id 1 → expect 409 Conflict
- [x] T024 PUT to non-existent Id 999 → expect 404

**Story**: User Story 5 (Delete employee)

- [x] T025 Add `DELETE /api/employees/{id}` → `Delete()` with 204, 404 handling

**Verification**:
- [x] T026 DELETE Id 2 → expect 204 No Content
- [x] T027 DELETE Id 2 again → expect 404 Not Found
## Phase 8: DI & Swagger Wiring

**Purpose**: Wire everything together in `Program.cs`.

- [x] T028 Configure `Program.cs` — DI registrations, InMemory DB, Swashbuckle, EnsureCreated seed
- [x] T029 Set Swagger UI `RoutePrefix = string.Empty` so it loads at root `/`

---

## Phase 9: Final Verification

- [ ] T030 Run `dotnet build` — confirm zero warnings, zero errors
- [x] T030 Run `dotnet build` — confirm zero warnings, zero errors
- [x] T031 Run `dotnet run` — open `/` and verify all 5 endpoint groups appear in Swagger UI
- [x] T032 Confirm seeded data (3 employees) is returned by `GET /api/employees`
- [x] T033 Walk through full CRUD flow in Swagger: Create → Read → Update → Delete
| Phase | Tasks | Status |
|---|---|---|
| 1 — Project Setup | T001–T006 | ✅ Complete |
| 2 — Repository Layer | T007–T008 | ✅ Complete |
| 3 — Service Layer | T009–T010 | ✅ Complete |
| 4 — US1+US2 Browse/View | T011–T016 | ✅ Implemented / 🔲 Verify |
| 5 — US3 Create | T017–T020 | ✅ Implemented / 🔲 Verify |
| 6 — US4 Update | T021–T024 | ✅ Implemented / 🔲 Verify |
| 7 — US5 Delete | T025–T027 | ✅ Implemented / 🔲 Verify |
| 8 — DI & Swagger | T028–T029 | ✅ Complete |
| 9 — Final Verification | T030–T033 | 🔲 Pending |
| 4 — US1+US2 Browse/View | T011–T016 | ✅ Complete |
| 5 — US3 Create | T017–T020 | ✅ Complete |
| 6 — US4 Update | T021–T024 | ✅ Complete |
| 7 — US5 Delete | T025–T027 | ✅ Complete |
| 8 — DI & Swagger | T028–T029 | ✅ Complete |
| 9 — Final Verification | T030–T033 | ✅ Complete |
