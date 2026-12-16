
# 📱 HairiMobilesApp

### Hairi Mobile Repairing Center – Smart Mobile Shopping & Repair Management App

<p align="center">
  <strong>A Modern Android Application Built with .NET MAUI and C#</strong>
</p>

<p align="center">
<img src="HairiMobilesApp/Resources/AppIcon/hairimobiles.png" alt="Hairi Mobiles Logo" width="150"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Android-brightgreen?style=for-the-badge&logo=android"/>
  <img src="https://img.shields.io/badge/Framework-.NET%20MAUI-512BD4?style=for-the-badge&logo=dotnet"/>
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp"/>
  <img src="https://img.shields.io/badge/IDE-Visual%20Studio%202026-5C2D91?style=for-the-badge&logo=visualstudio"/>
</p>

---

## 📖 About The Project

**HairiMobilesApp** is a mobile shopping and repair management Android application developed for **Hairi Mobile Repairing Center**.

The application provides customers with a convenient platform to explore mobile phones, browse accessories, book mobile repair services, manage their shopping cart, and track their orders and repair requests.

The project is developed using **.NET MAUI, C#, XAML, and MVVM architecture** with a modern, user-friendly interface.

---

## ✨ Key Features

### 🏠 Home
- Modern shopping-style home screen.
- Promotional banners and featured products.
- Product and accessory categories.
- Recommended products and repair services.

### 📱 Mobile Shopping
- Browse available smartphones.
- View product details and specifications.
- Product image gallery.
- Add products to cart.
- Buy Now functionality.

### 🎧 Accessories
- Browse mobile accessories.
- Chargers, cables, earbuds, covers and screen guards.
- Multiple product images.
- Accessory details and pricing.
- Add to Cart and Buy Now.

### 🛒 Cart & Checkout
- Add and manage cart items.
- View product images and prices.
- Update shopping order details.
- Checkout and order summary.

### 👤 Customer Account
- Customer login interface.
- Manage personal profile.
- Edit customer information.
- Manage multiple saved addresses.
- Set default delivery address.

### 🔧 Mobile Repair Services
- Book mobile repair services.
- Submit repair details.
- View repair booking information.
- Track repair requests.

### 📦 Order Management
- View placed orders.
- View order details and items.
- Track order status.
- Access order history.

### 📍 Additional Features
- My Orders section.
- Saved Addresses.
- Help & Support.
- About Hairi Mobiles.
- Shop location and contact information.

---

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application logic |
| .NET MAUI | Cross-platform UI framework |
| XAML | User interface design |
| MVVM | Application architecture |
| Shell Navigation | Page navigation |
| Preferences | Local customer data storage |
| Git & GitHub | Version control |

---

## 🎨 UI Design

The application uses a modern shopping-inspired interface.

- Primary Color: Blue `#2874F0`
- Accent Color: Yellow `#FFE500`
- Background: Light Gray `#F1F3F6`
- Clean product cards and image galleries.
- Simple and intuitive navigation.

---

## 📂 Project Structure

```text
HairiMobilesApp/
│
├── Models/
│   ├── Product.cs
│   ├── Accessory.cs
│   ├── CartItem.cs
│   ├── Order.cs
│   ├── CustomerProfile.cs
│   └── SavedAddress.cs
│
├── Services/
│   ├── ProductService.cs
│   ├── AccessoryService.cs
│   ├── CartService.cs
│   ├── OrderService.cs
│   ├── RepairService.cs
│   └── CustomerAccountService.cs
│
├── ViewModels/
│   ├── ProductsViewModel.cs
│   ├── AccessoriesViewModel.cs
│   ├── CartViewModel.cs
│   ├── CheckoutViewModel.cs
│   └── MyOrdersViewModel.cs
│
├── Views/
│   ├── Home/
│   ├── Products/
│   ├── Accessories/
│   ├── Cart/
│   ├── Profile/
│   └── Repair/
│
├── Resources/
│   ├── AppIcon/
│   ├── Images/
│   ├── Splash/
│   └── Styles/
│
├── App.xaml
├── AppShell.xaml
├── MauiProgram.cs
└── HairiMobilesApp.csproj
```

---

## 🚀 Getting Started

### Prerequisites

Make sure you have installed:

- Visual Studio 2026
- .NET 10 SDK
- .NET MAUI workload
- Android SDK
- Android Emulator or Android Device

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/alokfgiet2019/HairiMobilesApp.git
```

**2. Open the project**

Open `HairiMobilesApp.csproj` in Visual Studio.

**3. Restore dependencies**

```bash
dotnet restore
```

**4. Build the Android application**

```bash
dotnet build -f net10.0-android
```

**5. Run the application**

Select an Android Emulator or connected Android device in Visual Studio and click Run.

---

## 🔮 Future Enhancements

- Real backend API integration.
- Secure OTP-based authentication.
- Online payment gateway.
- Persistent cloud database.
- Real-time order and repair tracking.
- Push notifications.
- Admin dashboard.
- Inventory and stock management.

---

## 🏪 About Hairi Mobile Repairing Center

**Business Name:** Hairi Mobile Repairing Center

**Address:** Bagiya Chauraha, Diyara Road

**Services:**
- Mobile Phone Sales
- Mobile Accessories
- Mobile Repairing
- Customer Order Management

---

## 👨‍💻 Developer

**Designed & Developed By: Alok Gupta**

Software Engineer

GitHub: [@alokfgiet2019](https://github.com/alokfgiet2019)

---

## 📄 Project Status

**Status:** Under Development 🚧

This project is being developed as a practical learning project using .NET MAUI and C#.

---

<p align="center">
  <strong>Made with ❤️ using .NET MAUI</strong>
  <br/>
  © Hairi Mobile Repairing Center
</p>
