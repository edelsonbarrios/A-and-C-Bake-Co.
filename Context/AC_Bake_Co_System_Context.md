# A&C Bake Co. — Online Ordering & Management System

## 1. Project Overview

**Project name:** A&C Bake Co. — Online Ordering & Management System  
**Business:** A&C Bake Co.  
**Business owners:** April and Christopher  
**Family connection:** Their daughter is named Azraela. The name was inspired by the angel Azrael.  
**Target completion date:** January 31, 2027  
**Project type:** Personal / real-world practice project intended to support a small bakery business.

A&C Bake Co. is a small baking business that sells products such as muffins, cookies, cakes, and other baked goods. The business does not currently have a physical storefront or stall. The goal is to build a website where customers can view available products and place orders, while April and Christopher can manage orders and monitor business performance through a private administration area.

The system should be practical for a small business. The first release should focus on the essential ordering and management workflows rather than trying to implement every possible e-commerce feature.

## 2. Main Objectives

The system should:

1. Give customers an easy way to browse the bakery's products.
2. Allow customers to place orders online.
3. Give April and Christopher a private admin area to manage products and customer orders.
4. Help the owners track sales and understand how the business is performing.
5. Reduce the need to organize orders manually through messages or spreadsheets.
6. Provide a foundation that can be expanded as the business grows.

## 3. Users and System Areas

The application will have two main areas.

### 3.1 Customer Website

This is the public-facing part of the website. Customers should be able to discover products, add items to a cart, and submit an order.

### 3.2 Admin Area

This is a private, authenticated area for the business owners. April and Christopher should be able to manage the bakery's products, review and process orders, and view sales information.

## 4. Customer-Side Features

The following features are planned for the customer website.

### 4.1 Homepage

- Introduce A&C Bake Co. and its products.
- Feature selected or popular products.
- Show product categories.
- Provide basic business information and contact or social media links.
- Make it easy for visitors to browse products and start an order.

### 4.2 Product Catalog

Customers should be able to:

- Browse the available bakery products.
- Browse products by category, such as muffins, cookies, cakes, and other pastries.
- View product details, descriptions, prices, and photographs.
- See whether a product is currently available.

Potential product information:

- Product name
- Description
- Price
- Product image(s)
- Category
- Availability

Product variations (for example, cake sizes or different pack quantities) may be considered once the owners' actual product offerings are known.

### 4.3 Shopping Cart

Customers should be able to:

- Add products to a cart.
- Change item quantities.
- Remove items.
- Review the items in the cart.
- See the order subtotal and applicable total before submitting an order.

### 4.4 Checkout and Order Placement

The intended checkout workflow should collect the information needed to fulfill an order, such as:

- Customer name
- Contact information
- Ordered products and quantities
- Fulfillment method
- Preferred fulfillment date or schedule, if applicable
- Delivery address, when delivery is supported
- Payment method or payment details, depending on the final payment process

A customer account is not required for the initial version unless that requirement is decided later. Guest checkout is currently being considered to keep ordering simple.

After a successful order submission, the system should create an order reference number that the customer can use when asking about or tracking the order.

Example reference format: `AC-2027-00001`.

### 4.5 Customer Order Tracking

Order tracking is a planned improvement. Customers may be able to look up an order using its reference number and a verification detail, such as their contact number.

Possible order statuses:

- Pending
- Confirmed
- Preparing
- Ready for Pickup
- Out for Delivery
- Completed
- Cancelled

The final statuses should match the actual process used by the owners.

## 5. Admin-Side Features

### 5.1 Admin Authentication

- Provide a secure login for authorized business administrators.
- Restrict access to the admin area and management operations.
- The initial system is intended for the business owners, April and Christopher. The exact number of admin accounts and permission levels can be decided during requirements gathering.

### 5.2 Dashboard

The dashboard should give the owners a quick overview of the business.

Potential dashboard metrics:

- Total sales for a selected period
- Today's sales
- Total number of orders
- Pending orders
- Completed orders
- Number of customers

Potential dashboard visualizations and summaries:

- Daily, weekly, or monthly sales chart
- Recent orders
- Best-selling products
- Sales by product category

**Sales calculation rule to preserve:** Sales/revenue figures should not count cancelled or unpaid orders as earned revenue. The exact accounting rule should be confirmed with the owners, particularly how partially paid or refunded orders should be treated.

### 5.3 Order Management

Administrators should be able to:

- View incoming and existing orders.
- Search for orders.
- Filter orders by status or date.
- View the full details of an order.
- Review customer and fulfillment information.
- Confirm or reject orders.
- Update order statuses as work progresses.
- Record or confirm payment information.

An order detail view should include the order reference, customer information, ordered products, quantities, item prices, total amount, fulfillment details, payment details, and order status.

### 5.4 Product Management

Administrators should be able to:

- Create products.
- Edit product information.
- Archive or remove products that are no longer offered.
- Upload or manage product photographs.
- Assign products to categories.
- Set product prices.
- Change product availability.

Because baked goods may be prepared to order, a full inventory system may not be necessary for the first release. A simple availability setting should be considered first. Daily quantity limits or more advanced inventory tracking can be added if the owners need them.

### 5.5 Category Management

Administrators should be able to organize products into categories, such as:

- Muffins
- Cookies
- Cakes
- Cupcakes
- Other pastries

The categories should be manageable so the owners can add or change them without requiring code changes.

### 5.6 Sales Reports

Sales reporting is planned for the initial system if time allows, or as a follow-up feature after the core ordering workflow works reliably.

Potential reports:

- Daily sales
- Weekly sales
- Monthly sales
- Sales by product
- Best-selling products
- Number of completed orders

Date filters and CSV export may be useful additions.

## 6. Suggested MVP Scope

The January release should prioritize the smallest complete workflow that the owners can actually use.

### Must-have for the MVP

- Public homepage
- Product catalog and product details
- Product categories
- Shopping cart
- Customer checkout and order submission
- Unique order reference number
- Admin login
- Admin dashboard with basic sales and order summaries
- Product management
- Category management
- Order management and status updates
- Basic payment recording or payment confirmation, based on the final payment process

### Important, depending on available time

- Customer order tracking
- Sales charts and date filters
- Best-selling product summaries
- Product availability controls
- CSV sales report export

### Future enhancements

- Integrated online payment gateway
- Email or SMS notifications
- Customer accounts and order history
- Discounts and promo codes
- Advanced inventory management
- Customer reviews

These features should not delay the first usable release unless the owners identify one as essential.

## 7. Initial Data Model — Subject to Design

The following entities/tables are an initial design starting point. They are not a finalized database schema.

| Entity / Table | Purpose |
|---|---|
| `users` | Admin user accounts |
| `customers` | Customer contact information |
| `categories` | Product categories |
| `products` | Bakery products and their details |
| `product_images` | Product photographs, if image management is modeled separately |
| `orders` | Customer orders and order-level details |
| `order_items` | Products, quantities, and prices belonging to an order |
| `payments` | Payment records and payment status |
| `addresses` | Customer delivery addresses, if delivery is supported and separate address records are useful |

**Important historical-order rule:** An order item should preserve the product name and unit price at the time the order was placed. If a product is renamed or its price changes later, historical orders must continue to show the original purchased product details and price.

The final schema should be based on the confirmed business workflow and should account for order status, payment status, fulfillment method, quantities, and monetary values.

## 8. Proposed Technology Stack

The following stack is a recommendation, not a confirmed decision:

| Area | Proposed technology | Notes |
|---|---|---|
| Frontend | Angular | Can be used for both the customer website and admin area. |
| Backend | Spring Boot | REST API and application/business logic. |
| Database | PostgreSQL | Stores products, customers, orders, payments, and related data. |
| Product image storage | Cloudinary or another image-storage service | Keeps image files outside the relational database. |
| Deployment | Separate frontend and backend deployments | Similar to the deployment approach used for BudgetFlow; final providers are still to be selected. |

A **modular monolith** is recommended for the backend. Microservices are unnecessary for the expected size and scope of this business system.

## 9. Target Timeline

**Target completion: January 31, 2027.**

An initial schedule is:

| Period | Goal |
|---|---|
| December 18–22, 2026 | Confirm requirements, design the system and database, prepare UI wireframes |
| December 23–29, 2026 | Set up the backend, database, authentication, and product management |
| December 30, 2026 – January 7, 2027 | Build the customer website, catalog, cart, and checkout |
| January 8–14, 2027 | Build order management and the order-status workflow |
| January 15–20, 2027 | Build the dashboard and basic sales analytics |
| January 21–26, 2027 | Test, fix bugs, improve validation, and review security |
| January 27–31, 2027 | Deploy the system, test it with the owners, and make final adjustments |

This schedule is ambitious. The core order workflow should take priority over optional enhancements.

## 10. Decisions Still To Be Confirmed

These questions need answers from April and Christopher before the detailed requirements and database design are finalized.

### Payments

- Will customers pay through GCash, cash, bank transfer, or another method?
- Will customers pay before the order is accepted, after confirmation, or upon pickup/delivery?
- Will the owners manually verify payments and record them in the admin area?
- Is an integrated payment gateway actually needed for the January release?

### Fulfillment

- Will orders be for pickup, delivery, or both?
- If delivery is available, which locations can they serve?
- How will delivery fees be calculated?
- Do customers need to choose a pickup/delivery date and time?
- How much advance notice is needed for cakes and other made-to-order items?

### Customer accounts and tracking

- Should customers check out as guests, create accounts, or have both options?
- Should customers be able to track an order on the website?
- What information should be required to look up an order securely?

### Products and availability

- Do products have sizes, flavors, variants, or pack quantities?
- Are products available every day, or do availability and quantities change daily?
- Should customers be able to order quantities beyond the currently available amount?
- Are some products made to order and therefore subject to advance-order requirements?

### Administration

- Will April and Christopher each have their own admin login?
- Do they need different permissions, or should both have the same access?
- Who will update product information, prices, and availability?

### Technology and deployment

- Confirm whether Angular, Spring Boot, and PostgreSQL will be used.
- Select hosting providers and a product-image storage service.
- Decide whether a custom domain will be purchased and configured.

## 11. Guiding Principles

While designing and implementing the system, follow these principles:

1. **Keep it simple for customers.** A customer should be able to find a product and place an order without unnecessary steps.
2. **Keep it practical for the owners.** The admin area should make daily order handling easier, not add extra work.
3. **Prioritize correctness.** Order totals, item prices, payment records, and order statuses must be handled consistently.
4. **Protect customer and business information.** Admin features must require authentication, and customer information should only be collected when needed to process orders.
5. **Build for the actual business workflow.** Confirm how the owners take orders, receive payments, and fulfill orders before implementing those rules.
6. **Deliver a usable MVP first.** Optional features should not put the January target at risk.

## 12. Definition of a Successful First Release

The first release can be considered successful when:

- Customers can browse products and submit an order through the website.
- The system saves the order and generates a unique reference number.
- April and Christopher can log in to the admin area.
- The owners can review an order and update its status.
- The owners can manage products, categories, prices, and availability.
- The dashboard provides a useful overview of orders and sales using clearly defined calculations.
- The application has been tested with realistic orders and deployed so the owners can try it.

---

**Document status:** Initial project context and planning brief.  
**Last updated:** December 18, 2026.  
**Reminder:** Treat proposed features and technologies as provisional until the business owners confirm their actual ordering, payment, and fulfillment processes.
