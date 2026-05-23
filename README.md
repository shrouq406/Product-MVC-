# Product MVC CRUD Project

## Overview
This project is an ASP.NET Core MVC application that performs CRUD operations for products using static mock data.

The project includes:

- Product List Page
- Product Details Page
- Create Product
- Update Product
- Delete Product
- Search/Filter Products by Name

---

# Technologies Used

- ASP.NET Core MVC
- C#
- Bootstrap
- Razor Views

---

# Product Model

The Product model contains:

```csharp
Id
ProductName
Description
Image
```

---

# Features

## Product List
- Displays all products in a table
- Shows:
  - Product ID
  - Product Name
  - Description
  - Product Image
- Includes buttons for:
  - Details
  - Edit
  - Delete

---

## Product Details
Displays all product information inside a card.

---

## Create Product
Allows users to add a new product.

---

## Edit Product
Allows users to update product information.

---

## Delete Product
Displays confirmation alert before deleting a product.

---

## Search Filter (Bonus)
Users can search products by product name.

---

# Project Structure

```text
MVCProject
│
├── Controllers
│   └── ProductController.cs
│
├── Models
│   └── Product.cs
│
├── Repository
│   └── ProductRepository.cs
│
├── Views
│   └── Product
│       ├── Index.cshtml
│       ├── Details.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       └── Delete.cshtml
│
├── wwwroot
│   └── images
│       ├── 1.jpg
│       ├── 2.jpg
│       └── 3.jpg
```

---

# How to Run

1. Open the project in Visual Studio
2. Run the application
3. Navigate to:

```text
/Product
```

---

# URLs

## Product List

```text
/Product
```

## Product Details

```text
/Product/Details/1
```

## Edit Product

```text
/Product/Edit/1
```

## Delete Product

```text
/Product/Delete/1
```

---

# Author

Shrouq Ramadan
