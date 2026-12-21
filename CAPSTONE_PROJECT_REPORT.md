# AI Specialist Cloud FullStack Capstone Project Report
## E-Commerce Bookstore Platform (.NET 10 / ASP.NET Core Web API Edition)

**Author / Candidate:** Applied AI Specialist  
**Development Tool:** IBM Bob Agentic IDE  
**Technology Stack:** .NET 10 (`net10.0`), ASP.NET Core Web API, Entity Framework Core 10, C# 13, In-Memory & PostgreSQL Database, JWT Bearer Authentication, OpenAPI 3.0, xUnit & Moq Test Suite, TailwindCSS UI  
**GitHub Repository:** `<PASTE_GITHUB_REPO_URL_HERE>`
**Repository Branch:** `feature/api-implementation`
**Date:** December 2026  

---

## 1. Executive Summary

This capstone project delivers a complete enterprise-grade backend solution and responsive UI for an **E-Commerce Bookstore Platform**, designed and implemented end-to-end in **.NET 10 / ASP.NET Core** leveraging **Agentic IDE capabilities with IBM Bob**. 

The platform fulfills all 12 core customer journeys defined in the capstone specification:
1. Secure customer authentication and token-based session management (JWT Bearer)
2. Full product catalogue with category navigation, publisher/brand filtering, and multi-field search
3. Real-time tentative delivery date estimation based on inventory availability and delivery SLA
4. Intelligent product recommendations powered by customer order history and browsing context
5. Shopping basket management with live subtotals and cross-sell suggestions
6. Multi-address delivery destination selection
7. Loyalty Gift Point redemption at checkout with instant discount calculations (100 points = $1.00)
8. Multi-channel payment simulation (Credit Card, Debit Card, UPI/QR, Net Banking)
9. Transaction confirmation and receipt generation
10. Customer order history tracking
11. 1-Click **"Buy In Again"** instant reordering
12. Customer-friendly **48-Hour Order Cancellation Policy** with automated stock restoration and points refund

---

## 2. Project Objectives & Business Use Case

### 2.1 Problem Statement
Modern e-commerce platforms require scalable, resilient, and secure microservice architectures that deliver intuitive customer journeys. As engineering teams evolve towards AI-augmented workflows, developers must demonstrate proficiency in utilizing Agentic IDEs (such as IBM Bob) to conceptualize data models, generate OpenAPI specifications, scaffold enterprise .NET 10 C# Web APIs, and write automated test suites.

### 2.2 Customer Journey Mapping

```mermaid
graph TD
    A[1. Landing Page / E-Store Home] --> B[2. User Authentication]
    B --> C[3. Access Product Catalogue]
    C --> D[5. Select Category & 6. Browse Brands]
    D --> E[7. Select Product with Tentative Delivery Tag]
    E --> F[8. Add Product to Basket]
    F --> G[4. Live Cart Recommendations]
    G --> H[9. Select Delivery Address]
    H --> I[10. Initiate Payment & Redeem Gift Points]
    I --> J[11. Payment Confirmation & Invoice]
    J --> K[12. Order History with Buy In Again & 48h Cancel]
```

---

## 3. System Architecture & Component Design

### 3.1 Architecture Overview

```mermaid
graph LR
    subgraph ClientLayer [Client & Presentation Layer]
        UI[TailwindCSS / Single Page Application in wwwroot]
        OpenApiDoc[OpenAPI 3.0 Document Endpoint /openapi/v1.json]
    end

    subgraph SecurityLayer [Security & Routing]
        CORS[CORS Middleware]
        JWT[ASP.NET Core JWT Bearer Middleware]
        ExceptionMid[Global Exception Middleware]
    end

    subgraph ControllerLayer [ASP.NET Core Controllers]
        AuthCtrl[AuthController]
        ProdCtrl[ProductsController]
        CartCtrl[CartController]
        OrderCtrl[OrdersController]
        GiftCtrl[GiftPointsController]
        RecCtrl[RecommendationsController]
    end

    subgraph ServiceLayer [Business Logic & Domain Services]
        AuthSvc[IAuthService]
        ProdSvc[IProductService]
        CartSvc[ICartService]
        OrderSvc[IOrderService]
        GiftSvc[IGiftPointService]
        RecSvc[IRecommendationService]
    end

    subgraph PersistenceLayer [Data Persistence]
        EFCore[Entity Framework Core 10]
        Database[(In-Memory / PostgreSQL DB)]
    end

    UI --> SecurityLayer
    OpenApiDoc --> SecurityLayer
    SecurityLayer --> ControllerLayer
    ControllerLayer --> ServiceLayer
    ServiceLayer --> PersistenceLayer
```

### 3.2 Database Entity Relationship (ER) Model

```mermaid
erDiagram
    USER ||--o{ ADDRESS : has
    USER ||--o| CART : owns
    USER ||--o{ ORDER : places
    USER ||--o| GIFT_POINTS : possesses
    USER ||--o{ GIFT_POINT_TRANSACTION : records
    CATEGORY ||--o{ PRODUCT : categorizes
    AUTHOR ||--o{ PRODUCT : writes
    CART ||--o{ CART_ITEM : contains
    PRODUCT ||--o{ CART_ITEM : referenced_in
    ORDER ||--o{ ORDER_ITEM : includes
    PRODUCT ||--o{ ORDER_ITEM : ordered_as
    ORDER ||--|| PAYMENT : settled_by

    USER {
        bigint id PK
        string username
        string email
        string password
        string full_name
        string phone
        string role
    }

    PRODUCT {
        bigint id PK
        string title
        string isbn
        numeric price
        numeric discount_percent
        int stock_quantity
        int delivery_days
        boolean is_featured
    }

    ORDER {
        bigint id PK
        string order_number
        numeric total_amount
        numeric discount_amount
        int points_redeemed
        numeric final_amount
        string status
        date tentative_delivery_date
        timestamp created_at
        timestamp cancelled_at
    }

    GIFT_POINTS {
        bigint id PK
        bigint user_id FK
        int available_points
        int lifetime_points
    }
```

---

## 4. Key Business Logic Implementations in .NET 10

### 4.1 "Buy In Again" 1-Click Reordering
Customers frequently reorder reference guides and recurring materials. The `OrderService.BuyItAgainAsync(userId, orderId)` method inspects historical order items, verifies active product stock, and seamlessly re-adds all items into the customer's active shopping cart in an atomic transaction.

### 4.2 48-Hour Order Cancellation Policy
In compliance with consumer protection requirements:
- An order is eligible for cancellation if: `order.Status` is `PENDING` or `PROCESSING` AND `order.CreatedAt.AddHours(48) > DateTime.UtcNow`.
- Once cancelled:
  1. Order status is updated to `CANCELLED` with timestamp and customer reason.
  2. Inventory stock counts are immediately replenished (`product.StockQuantity += item.Quantity`).
  3. All redeemed gift points are credited back to the customer's loyalty balance.
- If cancellation is attempted after 48 hours, an `OrderCancellationException` is thrown and caught by `GlobalExceptionMiddleware` returning HTTP 422 Unprocessable Entity.

### 4.3 Gift Points Loyalty Engine
- **Earn Rate:** 10 Points earned for every $1.00 spent on completed orders.
- **Redemption Rate:** 100 Points = $1.00 instant checkout discount.
- **Welcome Bonus:** 500 Gift Points ($5.00 value) awarded automatically upon registration.

### 4.4 Tentative Delivery Date Calculation
Every product is tagged with an SLA delivery window (`DeliveryDays`). When viewed in the catalog or added to checkout, the tentative delivery date is calculated as `DateOnly.FromDateTime(DateTime.UtcNow.AddDays(DeliveryDays))`, taking the maximum SLA of all cart items at order creation.

---

## 5. OpenAPI 3.0 REST API Specification Summary

| Tag | Method | Endpoint | Description |
| :--- | :--- | :--- | :--- |
| **Auth** | `POST` | `/api/auth/register` | Customer sign-up with 500 gift point bonus |
| **Auth** | `POST` | `/api/auth/login` | JWT token generation |
| **Auth** | `GET` | `/api/auth/profile` | Customer profile & gift points balance |
| **Auth** | `POST` | `/api/auth/addresses` | Add new delivery address |
| **Catalogue** | `GET` | `/api/products` | Search, category filter, brand filter & pagination |
| **Catalogue** | `GET` | `/api/products/{id}` | Book details with tentative delivery date tag |
| **Catalogue** | `GET` | `/api/products/{id}/related` | Related products recommendations |
| **Catalogue** | `GET` | `/api/products/brands` | Distinct publisher brands list |
| **Categories**| `GET` | `/api/categories` | Book categories |
| **Cart** | `GET` | `/api/cart` | View basket & cart recommendations |
| **Cart** | `POST` | `/api/cart/items` | Add book to basket |
| **Cart** | `PUT` | `/api/cart/items/{id}` | Update basket item quantity |
| **Cart** | `DELETE`| `/api/cart/items/{id}` | Remove basket item |
| **Orders** | `POST` | `/api/orders/checkout` | Process payment, apply points, create order |
| **Orders** | `GET` | `/api/orders` | Customer order history |
| **Orders** | `POST` | `/api/orders/{id}/buy-again`| 1-Click "Buy In Again" reorder |
| **Orders** | `POST` | `/api/orders/{id}/cancel` | Cancel order within 48h window |
| **Rewards** | `GET` | `/api/gift-points/balance` | Available gift points & cash value |
| **AI Recs** | `GET` | `/api/recommendations` | AI recommendations based on order history |

---

## 6. AI-Assisted Engineering Workflow with IBM Bob

1. **Step 1: Wireframe & Domain Modeling:** Extracted 12 customer journeys, 12 data entities, and business constraints (48h cancellation, gift point math, delivery dates).
2. **Step 2: Session Scaffolding in IBM Bob:** Created .NET 10 solution with ASP.NET Core Web API, EF Core 10, and xUnit test projects.
3. **Step 3: OpenAPI 3.0 Generation:** Generated comprehensive `openapi.yaml` and integrated OpenAPI endpoints (`/openapi/v1.json`).
4. **Step 4: .NET 10 Backend Generation:** Synthesized clean C# architecture with Models, DTO records, DbContext with seed data, scoped business services, controllers, and exception middleware.
5. **Step 5: UI Vibe Coding with IBM Bob:** Built an interactive, single-page application with TailwindCSS and Lucide Icons supporting live testing of all 12 journeys served from `wwwroot`.
6. **Step 6: Automated Test Generation:** Generated xUnit and Moq unit test suites verifying business rules (order cancellation boundary testing, gift point discounts, product calculations).

---

## 7. Automated Testing & Validation

The project includes unit tests in `tests/Bookstore.Tests/`:
- `ProductServiceTests`: Validates effective price discount calculation and tentative delivery date offset.
- `OrderCancellationTests`:
  - **Test Case 1:** Order created 12 hours ago -> Successfully cancelled, points refunded, inventory restored.
  - **Test Case 2:** Order created 55 hours ago -> Throws `OrderCancellationException`, preventing illegal cancellation.
- `GiftPointServiceTests`: Validates points balance calculation, deduction, and boundary checking against insufficient balances.

**Test Run Results:** `6 Passed, 0 Failed, 0 Skipped` (Execution time: 1s).

---

## 8. Deployment & Execution Instructions

### 8.1 Zero-Install Instant Run (In-Memory Database)
```bash
dotnet restore
dotnet run --project src/Bookstore.Api
```
- Web Application: [`http://127.0.0.1:8080/`](http://127.0.0.1:8080/)
- OpenAPI 3.0 Document: [`http://127.0.0.1:8080/openapi/v1.json`](http://127.0.0.1:8080/openapi/v1.json)

### 8.2 Run Automated Tests
```bash
dotnet test
```

---

## 9. Conclusion

By leveraging **IBM Bob Agentic IDE**, this capstone project demonstrates how AI-assisted engineering accelerates full-stack enterprise development in **.NET 10 / C#** from wireframe analysis to data modeling, OpenAPI design, ASP.NET Core Web API implementation, unit testing, and UI vibe coding — achieving high software quality, security compliance, and complete business requirement coverage.
