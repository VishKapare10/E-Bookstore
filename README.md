# E-Commerce Bookstore Platform — AI Specialist Capstone Project (.NET 10)

> **AI-Augmented FullStack Solution built with IBM Bob Agentic IDE in .NET 10**
>
> **GitHub Repository:** `<PASTE_GITHUB_REPO_URL_HERE>`
> **Demo Video:** `<PASTE_VIDEO_URL_HERE>`

[![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-blue.svg)](https://dotnet.microsoft.com/apps/aspnet)
[![EF Core](https://img.shields.io/badge/EF_Core-10.0-green.svg)](https://learn.microsoft.com/ef/core/)
[![OpenAPI](https://img.shields.io/badge/OpenAPI-3.0-brightgreen.svg)](https://swagger.io/)
[![xUnit](https://img.shields.io/badge/xUnit-2.9-orange.svg)](https://xunit.net/)
[![License](https://img.shields.io/badge/License-Apache_2.0-blue.svg)](LICENSE)

---

## 📌 Project Overview

This repository contains the complete implementation and comprehensive documentation for the **E-Commerce Bookstore Platform** Capstone Project for Applied AI Specialists, implemented in **.NET 10 (`net10.0`)** and **C# 13**.

The project demonstrates an end-to-end development workflow leveraging **IBM Bob Agentic IDE** to implement all 12 core customer journeys:
1. **User Authentication & Session Management:** JWT Bearer token authentication with welcome loyalty bonus.
2. **Product Catalogue Browsing:** Search, category navigation, and publisher/brand filtering.
3. **Tentative Delivery Date Tagging:** Dynamic SLA delivery calculation based on inventory availability.
4. **Shopping Basket Management:** Quantity controls, live subtotals, and checkout integration.
5. **Multi-Address Delivery Selection:** Saved customer address books.
6. **Gift Point Redemption:** Loyalty points discount calculator at checkout (100 points = $1.00).
7. **Payment Processing:** Multi-channel simulated payment gateway (Credit/Debit Card, UPI, Net Banking).
8. **Purchase Confirmation:** Instant receipt and invoice generation.
9. **Order History & Tracking:** Past order monitoring and status updates.
10. **1-Click "Buy In Again":** Re-order past purchases directly into the active basket.
11. **48-Hour Order Cancellation:** Policy enforcement with stock restoration and point refunds.
12. **AI-Driven Recommendations:** Contextual book recommendations derived from user order history.

---

## 📂 Repository Contents

| Directory / File | Description |
| :--- | :--- |
| [`CAPSTONE_PROJECT_REPORT.md`](CAPSTONE_PROJECT_REPORT.md) | **Formal 10-Section Capstone Project Report** covering architecture, data models, business rules, and validation. |
| [`AI_WORKFLOW_REPORT.md`](AI_WORKFLOW_REPORT.md) | **IBM Bob Agentic IDE Development Log** detailing prompt engineering, code synthesis, and UI vibe coding. |
| [`RUN_AND_TEST_GUIDE.md`](RUN_AND_TEST_GUIDE.md) | **Quick-Start & Verification Guide** for local execution, .NET 10 Web API run, and automated testing. |
| [`src/Bookstore.Api/`](src/Bookstore.Api/) | **ASP.NET Core .NET 10 Web API** with EF Core 10 entities, DTO records, DbContext, services, controllers, and SPA UI in `wwwroot`. |
| [`tests/Bookstore.Tests/`](tests/Bookstore.Tests/) | **xUnit & Moq Unit & Integration Test Suite** validating business rules and calculations. |
| [`api-spec/openapi.yaml`](api-spec/openapi.yaml) | **OpenAPI 3.0 Specification** containing 18 endpoints across 7 domain modules. |
| [`Bookstore.slnx`](Bookstore.slnx) | **.NET 10 Solution File** grouping API and Test projects. |

---

## 🚀 Quick Start (Local Run)

### 1. Build and Run Backend
```bash
dotnet restore
dotnet run --project src/Bookstore.Api
```

### 2. Access Platform Endpoints
- **Web Storefront:** [`http://127.0.0.1:8080/`](http://127.0.0.1:8080/)
- **OpenAPI 3.0 Document:** [`http://127.0.0.1:8080/openapi/v1.json`](http://127.0.0.1:8080/openapi/v1.json)

### 3. Run Automated Tests
```bash
dotnet test
```
