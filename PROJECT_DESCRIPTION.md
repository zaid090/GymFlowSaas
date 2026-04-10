# GymFlow Project Description

## Overview
GymFlow is a layered ASP.NET Core 8 Web API for multi-tenant gym operations.

The system currently supports:
- Tenant management
- Authentication with JWT
- Staff management (with role type enum)
- Client management
- Prospect management (pre-membership leads)
- Follow-up tracking by reception staff
- Membership records per client
- Client-to-staff assignments
- Biometric attendance ingestion and gym visit creation

## Solution Structure
The solution follows clean layered boundaries:

- GymFlow.API: HTTP entry point (controllers, auth middleware, Swagger)
- GymFlow.Application: DTOs and service interfaces (use-case contracts)
- GymFlow.Domain: Core entities, enums, and shared base model
- GymFlow.Infrastructure: EF Core DbContext, service implementations, DI wiring

## Core Architecture
### API Layer
Controllers are thin and delegate to application services.

Main controllers:
- TenantsController
- AuthController
- ClientsController
- StaffsController
- ProspectsController
- MembershipsController
- AssignmentsController
- BiometricController

### Application Layer
Defines contracts and transport objects only:
- Interfaces in Application/Interfaces
- Request/response DTOs in Application/DTOs

This keeps API and persistence concerns separated from business workflows.

### Domain Layer
Defines persistent business entities with shared multi-tenant base:
- BaseEntity has Id and TenantId
- Tenant, User, Staff, Client, Prospect, ProspectFollowUp, Membership, ClientAssignment, BiometricUser, AttendanceLog, GymVisit
- StaffType enum models staff roles (Trainer, Receptionist, Manager, Nutritionist, Cleaner)
- ProspectStatus and MembershipStatus enums model lead and membership lifecycle states

### Infrastructure Layer
Implements services and database access:
- GymFlowDbContext configures entity mappings, indexes, constraints, and relationships
- Service classes implement CRUD and business validation rules
- DependencyInjection wires interfaces to implementations

## Data and Tenant Model
GymFlow is tenant-scoped by design:
- Most business entities carry TenantId
- Service methods query and validate by tenant
- Controllers for tenant resources use route format: api/tenants/{tenantId}/...

Key relationships:
- Tenant -> Staffs, Clients, Prospects, ProspectFollowUps, Memberships, Assignments, BiometricUsers, AttendanceLogs, GymVisits
- ClientAssignment links a Client and a Staff record
- ProspectFollowUp links a Prospect and a reception staff member
- Membership links a Client to plan and duration records
- BiometricUser links device user id to a client
- AttendanceLog can produce a GymVisit through processing

## Authentication and Security
- JWT Bearer authentication is enabled
- Login endpoint issues access tokens with tenant and role claims
- Most business controllers require authorization

Current security note:
- Password comparison is plain-text in current implementation and should be upgraded to hashed password verification.

## Attendance Workflow
Biometric attendance endpoint:
1. Validates tenant
2. Stores raw AttendanceLog
3. Resolves biometric device user mapping
4. Checks duplicate window (2 hours)
5. Creates GymVisit when not duplicate
6. Marks log as processed

This provides both raw audit logs and normalized visit records.

## Prospect To Client Workflow
1. Walk-in lead is captured as a Prospect
2. Reception staff records follow-up calls/messages/visits
3. Prospect status is updated (Prospect, ConvertedToClient, NotInterested)
4. On conversion, prospect can reference the created Client record
5. Membership records are created and maintained for each client

## What Is Implemented Well
- Clear separation of concerns across layers
- Consistent async service patterns
- Multi-tenant validation in service methods
- Reasonable EF indexes and uniqueness constraints
- Staff refactor is completed and builds successfully

## Known Gaps
- No EF migrations tracked in repository yet
- No automated test project yet
- No global exception middleware/ProblemDetails strategy yet
- Secrets are in appsettings and should move to environment/user secrets/key vault
- Authorization policies can be improved with stronger role and tenant checks

## Recommended Next Steps
1. Add EF migrations and baseline schema management
2. Introduce secure password hashing and user management flow
3. Add policy-based authorization and tenant claim enforcement
4. Add unit and integration tests for services and API endpoints
5. Add global exception handling and standardized API error responses
6. Add pagination/filtering/sorting for list endpoints

## Build Status
The solution builds successfully with the current refactor.
