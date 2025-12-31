# MediTrack – Pharmacy Medicine Management System

MediTrack is a simple **Single Page Application (SPA)** built for managing pharmacy medicines.  
It allows pharmacy staff to **add medicines, track stock, monitor expiry dates, and record sales**, using a **.NET Core Web API** and **JavaScript** frontend.

---

## 🚀 Features

### Medicine Management
- Add new medicines with:
  - Medicine Name
  - Brand / Manufacturer
  - Price
  - Available Quantity
  - Expiry Date
- View all medicines in a grid
- Search medicines by name

### Visual Indicators
-  **Expiring Soon** – Medicines with expiry within 30 days
-  **Low Stock** – Medicines with stock less than 10 units

### Sales Management
- Sell / issue medicines
- Automatically reduces stock
- Prevents selling more than available quantity
- Maintains complete sales history

### User Experience
- Single Page Application (no page reloads)
- Form validation with user-friendly messages
- Disabled action buttons until required fields are filled
- Clean Bootstrap-based UI

---

## 🛠 Technology Stack

### Backend
- **.NET 6 / .NET Core Web API**
- JSON files used as server-side data storage
  - `medicines.json`
  - `sales.json`

### Frontend
- HTML
- Vanilla JavaScript
- Bootstrap 5
- Fetch API for backend communication

---

## ▶️ How to Run the Application

### Step 1: Create the project

dotnet new console -n PharmacyApp

### Step 2: Run the application

dotnet run --project MyConsoleApp

### Step 3: Access the application

Use Open Preview (or browser)

Navigate to:

https://localhost:{port}/index.html


---

### API Endpoints 
**Medicines**

GET /api/medicines – Get all medicines

GET /api/medicines/search?name={value} – Search medicines

POST /api/medicines – Add new medicine

**Sales**

POST /api/sales – Record a sale

GET /api/sales – Get sales history

---

### Design Decisions

JSON as Database: Used as per requirement for lightweight persistence

Thin Controllers: Business logic handled in services

Atomic Stock Update: Sale and stock update handled together

SPA Architecture: Improves performance and user experience

Frontend Validation: Prevents invalid actions before API calls

<img width="1272" height="1087" alt="image" src="https://github.com/user-attachments/assets/9e379c38-01e2-4836-94c3-f2e50dc9d1ab" />

<img width="1270" height="1085" alt="image" src="https://github.com/user-attachments/assets/ee94d9c5-2df7-4d9c-848a-60b2f0e7905b" />




