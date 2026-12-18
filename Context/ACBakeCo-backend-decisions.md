# A&C Bake Co. Backend Decisions

Summary of what we decided so far. Items marked **ASK OWNERS** must be confirmed with April and Christopher before building.

## 1. Backend Structure

Four layers, same as the C# Product API sample.

| Layer | Job | Depends on |
|---|---|---|
| Domain | Entities and their rules | Nothing |
| Application | Commands, queries, validators, handlers | Domain |
| Infrastructure | Database (EF Core, PostgreSQL) | Application |
| Api | Controllers and exception handling | Application, Infrastructure |

Build order: Domain, then Infrastructure, then Application, then Api.

### Decisions
- **No repositories.** Handlers use `IApplicationDbContext` directly. Application cannot use `ApplicationDbContext` itself, because that class is in Infrastructure. EF Core already acts as the repository. If one long query repeats in several handlers, move only that query into a shared method.
- **`GlobalUsings.cs` in each project** with the namespaces most files use. Unused global imports are harmless. Remove one only if it causes a name clash.
- **Package versions are pinned** (.NET 10, MediatR 12.4.1, FluentValidation 12, EF Core 10), because .NET 11 is out and its packages do not fit a .NET 10 project.
- **Start entity design with `Category`, then `Product`, then `Order` and `OrderItem`, then `Payment`, then `User` and login.**

## 2. Users and Roles

One `User` class for everyone who logs in. No separate `Person` or `Employee` class.

```csharp
public sealed class User : AuditableEntity
{
    public long Id { get; private set; }
    public string Email { get; private set; } = null!;       // lowercase, unique
    public string? HashedPassword { get; private set; }      // null = Google-only account
    public string? GoogleSubject { get; private set; }       // only if Google login is added
    public string FullName { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
}

public enum UserRole
{
    Admin,
    Cashier,
    Customer
}
```

- `Role` is an enum stored as text. It is not a separate table, because the roles are fixed and only change with code.
- Customers can log in. Guest checkout is also allowed.
- Address does **not** go on `User`. It goes on a `Customer` record (nullable `UserId`, empty for guests), and the order copies the address when placed.
- If Google login is skipped, remove `GoogleSubject` and make `HashedPassword` non-null.
- For admins, Google login must only work for emails that are already saved. Never auto-create an admin account.
- Store emails in lowercase.
- Refresh tokens, if used, go in their own table.

**Still undecided:** Google login or not, refresh tokens or a single JWT, and how the two admin accounts get created (seed them in a migration or a one-time command).

## 3. Checkout

The customer makes two separate choices:

- **Fulfillment:** Pickup or Delivery
- **Payment:** COD or GCash

### Required fields

| Group | Fields |
|---|---|
| Always | Full name, contact number, cart items and quantities, fulfillment method, payment method |
| Optional for everyone | Email, order notes, preferred date and time (**ASK OWNERS** which products need it) |
| Delivery | Street, barangay, city (required), landmark or notes (optional), delivery date and time (if needed) |
| Pickup | Pickup date and time (if needed). No address. |
| COD | Nothing extra |
| GCash | Reference number, payer name. Payment image is optional and not decided. |

- The customer does not type the amount. The system calculates it from the cart.
- Logged-in customers get their name, contact number, and saved address filled in.
- The order copies the delivery address and item prices when placed. Later changes must not alter old orders.

## 4. Payment

Two methods: Cash on Delivery and GCash.

### COD flow
1. Customer places the order and chooses COD.
2. Order is `Pending`, payment is `Unpaid`.
3. Owners confirm the order and prepare it.
4. Customer pays when the order arrives.
5. Owners mark the payment `Paid` and the order `Completed`.

### GCash flow
1. Customer pays in GCash, then enters the reference number and payer name at checkout.
2. Order is `Pending`, payment is `Unpaid`.
3. Owners look for the reference number in their own GCash app and check that the amount and sender name match.
4. If it matches, they mark the payment `Paid` and confirm the order.
5. If not, they reject the order or contact the customer.

**An order is never marked paid automatically.** A typed number or an image does not prove payment. Only the owners can confirm it.

### Rules
1. Only `Paid` orders count as sales. Cancelled and unpaid orders do not.
2. A GCash reference number can only be used once. Put a unique index on it. COD rows have no reference number (`null`), and PostgreSQL allows many `null` values in a unique index.
3. The database error from a reused number becomes a 409 response through the exception handler.
4. Check the format of the reference number only after the owners tell us what a real one looks like. Until then, check only that it is not empty.

### Payment table

| Field | Type | Notes |
|---|---|---|
| `Id` | long | |
| `OrderId` | long | |
| `Method` | enum | `Cash`, `Gcash`. Stored as text. |
| `Status` | enum | `Unpaid`, `Paid` |
| `Amount` | decimal(12,2) | Amount the owners confirmed |
| `ReferenceNumber` | string? | GCash only. Unique when not empty. |
| `PayerName` | string? | GCash only |
| `PaidAt` | DateTimeOffset? | |
| `VerifiedByUserId` | long? | Which admin marked it paid |
| `CreatedAt`, `UpdatedAt` | DateTimeOffset | From `AuditableEntity` |

### Risks

| Risk | Handling |
|---|---|
| Fake or no-show COD orders | Owners confirm by phone before preparing. Consider GCash only for big or custom orders. |
| Reused or made-up reference number | Unique index. Owners check number, amount, and name in GCash. |
| Wrong amount paid | Owners compare the GCash amount with the order total before marking `Paid`. |
| New customers do not trust the site | COD is available. Show contact and social links. |

## 5. Order Tracking

First release: a **status timeline only**.

`Pending` → `Confirmed` → `Preparing` → `Ready for Pickup` or `Out for Delivery` → `Completed` (or `Cancelled`)

- The customer looks up an order with the reference number (for example `AC-2027-00001`) and their phone number.
- When an order is `Out for Delivery`, show the delivering person's name and phone number so the customer can message them.
- Final statuses must match how the owners actually work. **ASK OWNERS.**

## 6. Removed From the First Release

- **Live map tracking** (rider phone sends location, customer sees a moving marker). Removed for now. Phones pause web pages in the background, it needs geocoding of addresses, it raises privacy questions, and it risks the January 31 date. It can be added later without redoing anything built now.
- Live status updates without refreshing the page (SignalR)
- Online payment gateway
- Email or SMS notifications

## 7. Open Questions for April and Christopher

1. Do any orders have to be paid by GCash first (cakes, custom orders, large totals)?
2. What does a real GCash reference number look like (length, digits only)?
3. For COD, do they confirm orders by phone before preparing?
4. What happens to a GCash payment when an order is cancelled or refunded?
5. Is a deposit needed for large or custom orders?
6. Is pickup available, delivery only, or both? Is COD allowed for both?
7. Who delivers, April and Christopher or a courier? Which areas, and how are delivery fees set?
8. Do products come in sizes or pack quantities with different prices?
9. Which products need advance notice (cakes), and how much?
10. Does anyone besides the two owners need to log in, such as a cashier?
