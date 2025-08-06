
# EventManagement Platform - Com1plete Guide

## Overview
This is a full stack sports & activity booking platform for venues and users. It allows users to search, book, pay, and review sports venues and activities, while admins manage venues, slots, bookings, payments, and notifications. The platform is built with:
- **Backend:** .NET Core Web API (v8+), Entity Framework Core, SQLite
- **Frontend:** Angular (v20+), SCSS, Responsive UI
- **Authentication:** JWT, role-based access
- **API Documentation:** Swagger

---

## Technologies Used
- **.NET Core Web API**: Backend RESTful API, clean architecture
- **Entity Framework Core**: ORM for SQLite database
- **SQLite**: Lightweight, file-based database
- **Angular v20+**: Frontend SPA, two apps (user-app, admin-app)
- **SCSS**: Modern, responsive styling
- **JWT**: Secure authentication
- **Swagger**: API documentation

---

## Backend Structure
- **EventManagement.API**: Main API project, controllers, startup config
- **EventManagement.Core**: Entities/models (User, Venue, Activity, Slot, Booking, Payment, Review, Membership, Notification)
- **EventManagement.Infrastructure**: DbContext, migrations, data seeding
- **EventManagement.Services**: Business logic/services for each feature

### Key Folders & Their Purpose
- **Controllers/**: API endpoints for each feature (Auth, User, Venue, Activity, Booking, Payment, Review, Membership, Notification)
- **Entities/**: Data models for database tables
- **Services/**: Business logic, called by controllers
- **Migrations/**: Database schema and seed data

### Main Dependencies
- `Microsoft.EntityFrameworkCore.Sqlite`: SQLite support
- `Microsoft.AspNetCore.Authentication.JwtBearer`: JWT authentication
- `Swashbuckle.AspNetCore`: Swagger API docs

### API Controllers & Endpoints
- **AuthController**: `/api/auth/register`, `/api/auth/login` (user registration/login)
- **UserController**: `/api/user/profile` (get/update user profile)
- **VenueController**: `/api/venue` (list venues), `/api/venue/{id}` (venue details)
- **ActivityController**: `/api/activity` (list activities)
- **BookingController**: `/api/booking` (user bookings)
- **PaymentController**: `/api/payment/initiate` (start payment)
- **ReviewController**: `/api/review/venue/{venueId}` (venue reviews)
- **MembershipController**: `/api/membership` (user memberships)
- **NotificationController**: `/api/notification` (user notifications)

---

## Frontend Structure
- **EventManagement-frontend/projects/user-app**: User-facing app (landing, search, booking, profile, memberships, notifications, login/register)
- **EventManagement-frontend/projects/admin-app**: Admin app (dashboard, venue/activity/slot management, bookings, payments, reports, notifications, login)

### Angular Version & Setup
- **Angular v20+** (see `package.json`)
- SCSS for styling
- Routing for all main pages
- Services for API communication

### Main Folders & Their Purpose
- **components/**: UI for each feature (landing, activities, booking, etc.)
- **services/**: API calls for each feature
- **guards/**: Route protection (auth/admin)
- **environments/**: API base URLs

### Routing Example (user-app)
```typescript
export const routes: Routes = [
  { path: '', component: LandingComponent },
  { path: 'activities', component: ActivitiesComponent },
  { path: 'venue/:id', component: VenueDetailsComponent },
  { path: 'booking', component: BookingComponent },
  { path: 'profile', component: ProfileComponent },
  { path: 'memberships', component: MembershipsComponent },
  { path: 'notifications', component: NotificationsComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
];
```

---

## Step-by-Step Feature Guide
### 1. Landing Page
- Video background (`sports-bg.mp4`), parallax scroll, animated categories
- Search bar for venues/activities
- Responsive design

### 2. Authentication (Login/Register)
- Login and registration forms
- Calls backend `/api/auth/login` and `/api/auth/register`
- JWT token stored for session

### 3. Activities & Venues
- List activities and venues from backend
- Venue details page with slots, reviews, booking

### 4. Booking
- Book slots for activities/venues
- View and manage bookings
- Payment integration

### 5. Memberships
- View/buy memberships
- Calls backend `/api/membership`

### 6. Notifications
- View user notifications
- Calls backend `/api/notification`

### 7. Admin App
- Dashboard for venue owners
- Manage venues, activities, slots, bookings, payments, reports, notifications
- Separate login for admins

---

## Why Separate Index/Apps?
- **user-app**: For customers to book, pay, review
- **admin-app**: For venue owners to manage their business
- Keeps code clean, roles separate, easier to maintain

---

## How to Run
1. **Backend:**
   - Open terminal in `EventManagement` folder
   - Run: `dotnet run --project EventManagement.API`
2. **Frontend:**
   - Open terminal in `EventManagement-frontend` folder
   - Run: `npx ng serve --project user-app --port 4200`
   - Run: `npx ng serve --project admin-app --port 4300`
3. **Access:**
   - User app: [http://localhost:4200](http://localhost:4200)
   - Admin app: [http://localhost:4300](http://localhost:4300)
   - API: [http://localhost:5000/swagger](http://localhost:5000/swagger)

---

## API Documentation
- All endpoints documented in Swagger at `/swagger`
- Each controller maps to a feature (see above)
- Example: `POST /api/auth/register` for user registration

---

## Step-by-Step Coding Summary
1. Scaffold backend projects and models
2. Setup DbContext, migrations, seed data
3. Implement authentication, services, controllers
4. Scaffold Angular workspace, user-app, admin-app
5. Create all components and services
6. Setup routing, guards, environment files
7. Implement UI (landing, forms, lists, details)
8. Connect frontend to backend APIs
9. Add animations, responsive styles
10. Test all features end-to-end

---

## For New Developers
- Start with the README and folder structure
- Use Swagger for API reference
- Follow routing and service patterns in Angular
- Each feature is modular and easy to extend
- Ask for help or see code comments for details

---

## Contact
For questions, reach out to the project maintainer.
