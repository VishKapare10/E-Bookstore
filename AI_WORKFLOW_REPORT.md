# AI Specialist Capstone: Agentic IDE Development Log (.NET 10 & IBM Bob)

## Overview
This document records how **IBM Bob Agentic IDE** was utilized throughout the development lifecycle of the E-Commerce Bookstore Platform Capstone project in **.NET 10 (`net10.0`)**, covering the prompt engineering strategy, OpenAPI specification synthesis, ASP.NET Core Clean Web API architecture generation, xUnit automated testing, and UI vibe coding.

---

## 1. Development Phase Log

### Phase 1: Wireframe & Domain Modeling
- **Input:** Wireframe slides (Slide 3 to Slide 10) outlining 12 customer journeys.
- **AI Task in IBM Bob:** Extract data entities, identify cardinality and relationships, and synthesize an ER model.
- **Outcome:** Designed 12 relational entities (`User`, `Address`, `Category`, `Author`, `Product`, `Cart`, `CartItem`, `Order`, `OrderItem`, `Payment`, `GiftPoint`, `GiftPointTransaction`).

### Phase 2: OpenAPI 3.0 Specification Generation
- **Input:** Customer journeys and entity schemas.
- **AI Task in IBM Bob:** Generate compliant OpenAPI 3.0 YAML specification with request/response schemas, parameter validations, JWT Bearer security schemes, and descriptive endpoint summaries.
- **Outcome:** Produced `api-spec/openapi.yaml` with 18 endpoints across 7 functional domain tags, integrated with ASP.NET Core `.MapOpenApi()`.

### Phase 3: ASP.NET Core .NET 10 Web API Code Generation
- **Input:** OpenAPI specification & domain models.
- **AI Task in IBM Bob:** Generate modular enterprise .NET 10 backend with:
  - Entity Framework Core 10 `BookstoreDbContext` with in-memory seed data
  - Business Service Layer enforcing:
    - 48-Hour Order Cancellation Rule (`OrderService.CancelOrderAsync`)
    - 1-Click "Buy In Again" reorder logic (`OrderService.BuyItAgainAsync`)
    - Gift Point loyalty calculations (100 pts = $1.00)
    - Tentative delivery SLA offsets
  - Clean RESTful API Controllers with typed response records
  - JWT Bearer Authentication & Authorization middleware
  - Global Exception Handling Middleware with structured `ApiResponse<T>` envelopes.

### Phase 4: UI Vibe Coding with IBM Bob
- **Input:** Customer journeys and aesthetic requirements.
- **AI Task in IBM Bob:** Vibe-code a clean, high-performance TailwindCSS Single Page Application served directly from `wwwroot` that connects to the REST APIs, supports category/brand filtering, displays delivery SLA badges, provides a shopping cart drawer, interactive checkout with gift point discount calculation, payment method selection, order confirmation, order history with 1-click "Buy In Again" and 48-hour cancellation buttons.
- **Outcome:** Delivered `src/Bookstore.Api/wwwroot/index.html`, `app.js`, and `styles.css`.

### Phase 5: Automated Test Generation
- **Input:** Business rules for pricing, gift points, and cancellation deadlines.
- **AI Task in IBM Bob:** Scaffold xUnit & Moq unit test suites.
- **Outcome:** Delivered `ProductServiceTests`, `OrderCancellationTests`, and `GiftPointServiceTests` passing 6/6 tests.

---

## 2. Productivity & Quality Metrics
- **Development Acceleration:** Full-stack .NET 10 Web API + OpenAPI + UI completed in a single structured agentic session.
- **Security Compliance:** Adherence to IBM secure coding standards (127.0.0.1 binding, parameter validation, password hashing with BCrypt, structured logging).
- **Code Coverage:** Full end-to-end coverage across all 12 requested customer journeys.
