# Capstone Project Quick-Start & Testing Guide (.NET 10)
## E-Commerce Bookstore Platform

### 1. Prerequisites
- **.NET SDK:** .NET 10 (`net10.0`)
- **Database (Optional):** In-Memory DB enabled by default (zero install). PostgreSQL supported via connection string in `appsettings.json`.

---

### 2. Project Structure
```text
playground/
├── src/
│   └── Bookstore.Api/              # ASP.NET Core .NET 10 Web API
│       ├── Controllers/            # Auth, Products, Categories, Cart, Orders, GiftPoints, Recs
│       ├── Services/               # Domain Business Logic & AI Recommendations
│       ├── Models/                 # EF Core Entities & Relationships
│       ├── DTOs/                   # Request/Response Records
│       ├── Data/                   # BookstoreDbContext & Seed Data
│       ├── Common/                 # GlobalExceptionMiddleware & Custom Exceptions
│       ├── wwwroot/                # Interactive Single Page Application Storefront
│       ├── Program.cs              # ASP.NET Core Pipeline, JWT & OpenAPI Config
│       └── Bookstore.Api.csproj    # TargetFramework: net10.0
├── tests/
│   └── Bookstore.Tests/            # xUnit & Moq Unit & Integration Test Suite
│       ├── ProductServiceTests.cs
│       ├── OrderCancellationTests.cs
│       └── GiftPointServiceTests.cs
├── api-spec/                       # OpenAPI 3.0 Specifications (YAML & JSON)
│   └── openapi.yaml
├── Bookstore.slnx                  # .NET 10 Solution File
├── CAPSTONE_PROJECT_REPORT.md       # Formal 10-section Capstone Report
├── AI_WORKFLOW_REPORT.md           # Agentic IDE Development Log with IBM Bob
└── RUN_AND_TEST_GUIDE.md           # Execution & Verification Guide
```

---

### 3. Step-by-Step Execution

#### Step 3.1: Run Backend & Web Storefront (.NET 10)
```bash
dotnet restore
dotnet run --project src/Bookstore.Api
```
The server will start on port `8080` (bound securely to `127.0.0.1:8080`).

#### Step 3.2: Access Web UI & API Documentation
- **Web Storefront:** [`http://127.0.0.1:8080/`](http://127.0.0.1:8080/)
- **OpenAPI 3.0 Document:** [`http://127.0.0.1:8080/openapi/v1.json`](http://127.0.0.1:8080/openapi/v1.json)

#### Step 3.3: Run Automated Test Suite
```bash
dotnet test
```

---

### 4. Testing All 12 Customer Journeys

1. **Authentication (Journeys 1 & 2):**
   - Click "Sign In" on top right. Use demo credentials: `john_doe` / `password123`.
2. **Category & Brand Browsing (Journeys 3, 5, 6):**
   - Click category pills (e.g. *Artificial Intelligence*, *Cloud & DevOps*).
   - Use the Brand/Publisher dropdown to filter by *O'Reilly Media*, *MIT Press*, etc.
3. **Product Details & SLA Delivery (Journey 7):**
   - Click any book card to open the detail modal.
   - Verify the **Tentative Delivery Date** tag (e.g., +2 or +3 business days).
   - Review **Related Books You Might Like**.
4. **Shopping Basket (Journey 8):**
   - Click "+ Add to Basket" on any book.
   - Click the Cart icon to review quantities, remove items, or view live recommendations.
5. **Checkout, Address & Gift Points (Journeys 9 & 10):**
   - Click "Proceed to Checkout".
   - Select or add a delivery address.
   - Enter Gift Points to redeem (e.g. `200` points = `$2.00` discount) and click **Apply Points Discount**.
6. **Payment & Confirmation (Journeys 10 & 11):**
   - Select Credit Card / UPI / Net Banking.
   - Click **Complete Purchase** to generate order confirmation and transaction ID.
7. **Order History, Buy In Again & 48h Cancellation (Journeys 4 & 12):**
   - Click "Orders" in navigation header.
   - Click **Buy In Again** on any past order to re-populate the cart in 1-click.
   - Click **Cancel Order (48h)** on eligible recent orders to cancel and auto-refund points.

---

### 5. Git & Submission Commands (Slide 12 Step 9)
```bash
git init
git checkout -b feature/api-implementation
git add .
git commit -m "Implement .NET 10 Web API and Capstone Report for e-commerce bookstore"
```
