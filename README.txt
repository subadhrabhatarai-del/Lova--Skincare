LOVA - ASP.NET Web Forms (C#) + SQL Server, using a Master Page (Site.master)

REQUIREMENTS
- Visual Studio 2019 or 2022 with the "ASP.NET and web development" workload
  (this also installs .NET Framework 4.8 and SQL Server LocalDB)

RUN
1. Unzip LOVA.zip.
2. Visual Studio > File > Open > Web Site... > choose the LOVA folder > Open.
   (Choose "Web Site", not "Project/Solution".)
3. In Solution Explorer right-click Default.aspx > Set As Start Page.
4. Press F5 (or Ctrl+F5).
The database LovaDB, its tables and 40 LOVA products are created automatically on first run.

USING ANOTHER SQL SERVER
Edit the LovaConn connection string in Web.config (alternatives are listed in the comment there).
If you prefer to create the database yourself, run App_Data/Lova.sql in SQL Server Management Studio.

ROLES: every account is a Customer or an Admin (Users.Role). A default admin is created on first run:
  email: admin@lova.com   password: Admin@123   (change it after your first login)
Login.aspx routes customers to their LOVA account and admins to the management dashboard. Registration always
creates a Customer account; administrator access is assigned to an existing account from Admin.aspx and is
never selected on the login form. Admin.aspx is restricted by Web.config and a code check. It shows totals,
members (make admin / make customer / delete), the latest contact messages and newsletter subscribers.
Admins cannot change their own account, and role changes take effect immediately.

SHOPPING: product prices are shown in INR. Customers can add products to the session cart, update quantities,
and place an order with Cash on Delivery. Checkout requires a signed-in customer account and a delivery name,
Indian mobile number, address, city, state and PIN code. Orders and price snapshots are saved in the Orders and
OrderItems tables; the Admin dashboard shows recent orders and their item summaries.

ORDER CONFIRMATIONS: after a customer places a COD order, the branded receipt is emailed to the account email
with the customer's name, order items, total, delivery address and checkout phone. Gmail SMTP uses
smtp.gmail.com:587. Enable 2-Step Verification and create a Gmail App Password, then run
Setup-CustomerOrderEmail.ps1 in PowerShell. The script prompts for the Gmail sender and App Password, which
are stored in your Windows user environment outside the project. Restart Visual Studio/IIS Express after setup.
The Continue Shopping link uses the current site host; set OrderShopUrl in Web.config if production runs behind
a proxy or at a different public address. Orders remain saved if email is unavailable; checkout reports status.

LOVA GUIDE: an animated virtual presenter named Lova appears bottom-right on every page (Scripts/lova-guide.js,
included once in Site.master). She waves, blinks and talks. Click her or "Talk to us" to chat, tap "Play brand
intro" to hear/see her present the brand, or use the speaker button for voice (browser text-to-speech).
Her answers are rule-based and edited in the KB list inside lova-guide.js.

PRICES: all prices are in Indian rupees (INR) and shown with the rupee sign.

PAGES: Home, About, Products, Gallery, Contact, Cart, Login, Registration - all use Site.master.
RESPONSIVE: layouts adapt to desktop, tablet (<=900px) and mobile (<=480px); the menu becomes a burger menu.
TO TEST LOGIN: open Register.aspx, create an account, then log in at Login.aspx.

TROUBLESHOOTING
- "Products could not be loaded": SQL Server is not reachable. Check the connection string and that LocalDB / SQL Server is installed.
- Prompt to install .NET Framework 4.8 targeting pack: accept it, or install it from the Visual Studio Installer (Individual components).

STRUCTURE
Site.master        shared header, footer and newsletter form (saves to Subscribers)
Default.aspx       home page (hero, stats, featured products, advisers)
Gallery.aspx       image gallery with category filter and lightbox (reads Products)
Admin.aspx         admin dashboard (admins only)
Cart.aspx          session cart, customer delivery details and COD order confirmation
Login.aspx         role-aware member login (Forms authentication, remember me, sign-in cooldown)
Register.aspx      member registration (saves to Users, salted PBKDF2 password hash)
About.aspx         about page
Products.aspx      40 products with category filter
Contact.aspx       contact form with validation (saves to ContactMessages)
Global.asax        creates the database on first start
App_Code/PasswordHasher.cs  salted password hashing
App_Code/Db.cs     ADO.NET helper (parameterised queries)
App_Code/DbSetup.cs  runs App_Data/Lova.sql
App_Code/OrderNotifications.cs  sends customer order email confirmations
Content/Site.css, Scripts/site.js, Images/  styles, animations, photos

----------------------------------------------------------------------
LOVA CHAT GUIDE (Lova)
----------------------------------------------------------------------
Works out of the box: it knows all products (Scripts/lova-catalog.js, generated from
App_Data/Lova.sql), recommends by skin concern / category / budget, builds routines and
answers brand questions. If you change products in the database, update lova-catalog.js too.

Real AI answers (optional): put your Anthropic API key in Web.config -> AnthropicApiKey.
Chat.ashx then answers open questions (also in Hindi/Hinglish) using your live product list.
Without a key, or if the call fails, the built-in assistant answers instead.
Keep the key only in Web.config, never in JavaScript.

Google sign-in on the welcome screen: set window.LOVA_GOOGLE_CLIENT_ID in Site.master.

----------------------------------------------------------------------
WELCOME / SIGN-IN SCREEN
----------------------------------------------------------------------
Shown before the site opens (not for logged-in users, not on Login/Register pages).
Tabs: Log in / Sign up (email + password, remember me, show/hide password), Continue with Google,
Continue as guest. Handled by Auth.ashx using the same Users table and login cookie as Login.aspx.
Google: put your OAuth Client ID in Web.config -> GoogleClientId and add your site address under
"Authorized JavaScript origins" in Google Cloud Console. Auth.ashx verifies the Google token on the
server (audience, issuer, verified email) before signing the person in.
Forgot password currently links to the Contact page (no email sending is set up).
