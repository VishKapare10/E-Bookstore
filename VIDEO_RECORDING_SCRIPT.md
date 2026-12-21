# Video Presentation Script & Recording Guide
## AI Specialist Capstone Project: E-Commerce Bookstore Platform (.NET 10)

> **Purpose:** Step-by-step narration script, screen-sharing guide, and talking points for recording your Capstone Project submission video for your Manager.
> **Target Duration:** 6 minutes (hard cap 7)
> **Golden rule:** Show IBM Bob *on screen* doing the work (prompt → agent actions → generated result). Do not only describe it.
> **GitHub repository:** `<PASTE_GITHUB_REPO_URL_HERE>` — show it on the first and last scene, and paste it in the video description.
> **Recommended Screen Layout:** Split screen or Full screen alternating between VS Code / IDE, Terminal, Web Browser (Storefront UI & OpenAPI), and Architecture slides.

---

## ⏱️ Video Structure & Timeline Summary

| Time | Scene | Screen to Share | Key Talking Points |
| :--- | :--- | :--- | :--- |
| **0:00 - 0:30** | **1. Introduction & Objectives** | Title Slide / GitHub repo page | Candidate intro, capstone goal, repo URL, IBM Bob Agentic IDE workflow. |
| **0:30 - 1:00** | **2. Use Case & 12 Journeys** | Journey diagram | One-line summary of the 12 customer journeys (do not read them all). |
| **1:00 - 1:30** | **3. Architecture & Data Model** | `Entities.cs` / ER diagram | Clean Architecture, .NET 10, EF Core, JWT, OpenAPI 3.0. |
| **1:30 - 3:15** | **4. IBM Bob Live Demo** | **IBM Bob IDE (live)** | Real prompts, Bob's agent steps, generated code/tests. See Scene 4. |
| **3:15 - 4:45** | **5. Live Application Demo** | Browser (`http://127.0.0.1:8080`) | Browse, delivery date, cart, points discount, payment, Buy Again, 48h cancel. |
| **4:45 - 5:30** | **6. Automated Testing** | Terminal (`dotnet test`) | xUnit & Moq tests for cancellation deadline and gift points math. |
| **5:30 - 6:00** | **7. Conclusion & Repo Link** | GitHub repo page | Repo URL, summary of achievements. |

---

## 🎬 Detailed Scene-by-Scene Script & Narration

---

### 📍 Scene 1: Introduction & Capstone Objective (0:00 – 0:30)
**What to show on screen:**
Open the GitHub repository page in the browser (URL visible in the address bar), then the [`README.md`](README.md).

**Narration / What to say:**
> *"Hello everyone and welcome. My name is [Your Name], and today I am presenting my final Capstone Project for the Applied AI Specialist program.*
>
> *The objective of this capstone is to move beyond theory and demonstrate how modern AI-powered engineering workflows function in practice. Using the IBM Bob Agentic IDE, I have designed, implemented, and tested an enterprise-grade backend solution and responsive UI for an E-Commerce Bookstore Platform built in modern .NET 10 and C# 13.*
>
> *The source code is available at this GitHub repository, linked in the description. Let me show how IBM Bob built it."*

---

### 📍 Scene 2: Use Case & 12 Customer Journeys (0:30 – 1:00)
**What to show on screen:**
Show the Customer Journey Flowchart from [`CAPSTONE_PROJECT_REPORT.md`](CAPSTONE_PROJECT_REPORT.md).

**Narration / What to say:**
> *"The platform is an online bookstore covering 12 customer journeys from the wireframes: login, catalogue browsing and filtering, delivery-date tagging, basket, address selection, gift-point redemption, payment, confirmation, order history, one-click Buy Again, and a 48-hour cancellation policy. I'll demo the key ones live shortly."*

---

### 📍 Scene 3: Architecture & Data Model (1:00 – 1:30)
**What to show on screen:**
Open [`src/Bookstore.Api/Models/Entities.cs`](src/Bookstore.Api/Models/Entities.cs) and [`src/Bookstore.Api/Data/BookstoreDbContext.cs`](src/Bookstore.Api/Data/BookstoreDbContext.cs).

**Narration / What to say:**
> *"Now let's examine the system architecture and data model.*
>
> *The backend is structured using Clean Architecture principles in ASP.NET Core on .NET 10:*
> - *The **Presentation Layer** exposes RESTful endpoints with OpenAPI 3.0 metadata and serves our TailwindCSS Single Page Application directly from Kestrel.*
> - *The **Security Layer** enforces JWT Bearer authentication, CORS policies restricted to localhost and trusted domains, and a global exception middleware that standardizes all responses into a typed `ApiResponse<T>` envelope.*
> - *The **Domain & Service Layer** encapsulates all core business rules: `AuthService`, `ProductService`, `CartService`, `OrderService`, `GiftPointService`, and an AI-driven `RecommendationService`.*
> - *The **Persistence Layer** utilizes Entity Framework Core 10 with 12 strongly-typed entities: Users, Addresses, Categories, Authors, Products, Carts, CartItems, Orders, OrderItems, Payments, GiftPoints, and GiftPointTransactions.*
>
> *By default, the application runs on an in-memory database with pre-seeded test data for instant evaluation, while also supporting PostgreSQL for production deployment."*

---

### 📍 Scene 4: IBM Bob Live Demo (1:30 – 3:15)
**What to show on screen:**
The IBM Bob IDE itself, full screen, with the chat panel and file explorer visible. This is the most important scene — do not use slides here.

**Do this on screen (3 short live prompts, ~30 s each):**

| Step | Action in IBM Bob | What the viewer must see |
| :--- | :--- | :--- |
| A. Spec | In **Plan** or **Agent** mode, prompt: *"Add a `GET /api/books/{id}/recommendations` endpoint to `api-spec/openapi.yaml` based on the order history."* | Bob reading the existing file, then the diff applied to [`api-spec/openapi.yaml`](api-spec/openapi.yaml). |
| B. Code | Prompt: *"Implement this in `RecommendationService` and the controller following existing patterns."* | Bob's tool calls (symbol search, file edits) and the resulting C# diff. |
| C. Test + run | Prompt: *"Add an xUnit test for it and run `dotnet test`."* | Bob creating the test, executing the command, and a green result. |

> *(Tip: pre-test these prompts once so the recording is smooth. If a live run is too slow, trim the wait time in editing, but never skip showing the prompt and the result.)*

**Narration / What to say:**
> *"This is IBM Bob. I describe a change in plain English and Bob acts as an agent: it reads my existing code, edits the OpenAPI spec, implements the service and controller following my project's patterns, writes a unit test, and runs it.*
>
> *The same workflow built this whole project: wireframes to entities, OpenAPI spec with 18 endpoints, .NET 10 scaffolding, the TailwindCSS storefront through vibe coding, and the xUnit suite. Bob also applied our secure-coding rules such as localhost binding, input validation, and password hashing. The full prompt log is in `AI_WORKFLOW_REPORT.md`."*

---

### 📍 Scene 5: Live Application Demonstration (3:15 – 4:45)
**What to show on screen:**
Open the browser at `http://127.0.0.1:8080/`.

**Narration & Actions to perform:**
> 1. **Authentication:**
>    *"Let's demonstrate the live platform. In the top right, we see the user profile authenticated as John Doe with 1,250 gift points."*
>
> 2. **Catalogue & Filtering:**
>    *(Click on 'Artificial Intelligence' category, then filter by 'O'Reilly Media' brand)*  
>    *"Here we see category navigation and brand filtering in action. The catalogue updates dynamically with real-time pricing and discount badges."*
>
> 3. **Product Details & Delivery Date SLA:**
>    *(Click on 'Building Microservices' book card)*  
>    *"When opening a book modal, notice the tentative delivery date tag calculated based on SLA days, along with related book suggestions."*
>
> 4. **Basket Management:**
>    *(Click '+ Add to Basket', then open the Cart view)*  
>    *"In the shopping basket, we can adjust quantities or remove items with live subtotal updates."*
>
> 5. **Checkout, Address & Gift Points:**
>    *(Click 'Proceed to Checkout')*  
>    *"At checkout, we select a delivery address and enter 200 gift points to redeem. Notice how our bill instantly applies a $2.00 discount."*
>
> 6. **Payment & Order Confirmation:**
>    *(Select Credit Card and click 'Complete Purchase')*  
>    *"We commit payment, generating an order number, transaction ID, and delivery tracking date."*
>
> 7. **Order History, 1-Click Buy In Again & 48h Cancel:**
>    *(Click 'Orders' in navigation)*  
>    *"In our Order History, we can click **'Buy In Again'** to immediately re-add items from a past order into our active cart. Furthermore, for orders placed within the last 48 hours, the **'Cancel Order (48h)'** button is active, allowing customers to cancel, replenish stock, and automatically receive refunded gift points."*

---

### 📍 Scene 6: Automated Testing & Verification (4:45 – 5:30)
**What to show on screen:**
Open terminal in VS Code and run `dotnet test`.

**Narration / What to say:**
> *(Run `dotnet test` in terminal)*  
> *"Now let's verify our automated test suite in .NET 10.*
>
> *Running `dotnet test`, we see that all 6 test cases across `ProductServiceTests`, `OrderCancellationTests`, and `GiftPointServiceTests` execute and pass with zero failures.*
>
> *Specifically:*
> - *We test that orders created within 12 hours cancel successfully and refund points.*
> - *We test that orders created 55 hours ago throw an `OrderCancellationException`, preventing unauthorized cancellation.*
> - *And we test that gift point deductions accurately compute cash values and block overdrafts."*

---

### 📍 Scene 7: Conclusion & Repo Link (5:30 – 6:00)
**What to show on screen:**
The GitHub repository page with the URL clearly visible in the address bar.

**Narration / What to say:**
> *"In summary, IBM Bob took this project from wireframes to a tested .NET 10 Web API with a working storefront. All code, the OpenAPI spec, tests, and the AI workflow log are in the GitHub repository at `<repo URL>`, linked in the description. Thank you for watching."*

---

## 💡 Quick Tips for a Smooth Recording

1. **Start the application before recording:**  
   In a background terminal, run:
   ```powershell
   dotnet run --project src/Bookstore.Api
   ```
2. **Have tabs pre-opened in your browser:**
   - Tab 1: `http://127.0.0.1:8080/` (Web Storefront)
   - Tab 2: `http://127.0.0.1:8080/openapi/v1.json` (OpenAPI Spec)
3. **Use Split Screen or 1080p Full Screen:**  
   Ensure your IDE font size is readable (14px–16px) and terminal text is clear.
4. **Speak clearly and at a steady pace:**  
   You can pause between sections; you don't need to rush.
