LOVA - ASP.NET Web Forms (C#) + SQL Server, using a Master Page (Site.master)

REQUIREMENTS
- Visual Studio 2019 or 2022 with the "ASP.NET and web development" workload
  (this also installs .NET Framework 4.8 and SQL Server LocalDB)

RUN
1. Unzip LOVA.zip.
2. Open Lova--SkinCare.slnx (or Lova--SkinCare.csproj) in Visual Studio.
3. In Solution Explorer right-click Default.aspx > Set As Start Page.
4. Press F5 (or Ctrl+F5).
In Debug, the database LovaDB, its tables and 40 sample products are initialized on first run. For Release,
create the database and tables by running App_Data/Lova.sql in SQL Server Management Studio before deployment;
Release disables automatic database initialization so app startup cannot change production data. Serve Release
over HTTPS; its configuration marks authentication cookies secure.

USING ANOTHER SQL SERVER
Edit the LovaConn connection string in Web.config (alternatives are listed in the comment there).
If you prefer to create the database yourself, run App_Data/Lova.sql in SQL Server Management Studio.

ROLES: registration creates Customer accounts only. The project no longer creates a predictable default
administrator. Start the app once to initialize the local database, then run Setup-AdminAccount.ps1 in
PowerShell to create or promote an admin using a locally entered password (16 to 128 characters). The script
does not save the password in the project. Admin.aspx remains role-restricted and shows orders, members,
messages and subscribers; it prevents deleting or demoting the last administrator.

SHOPPING: product prices are shown in INR. Customers can add products to the session cart, update quantities,
and place an order with Cash on Delivery. Checkout requires a signed-in customer account and a delivery name,
Indian mobile number, address, city, state and PIN code. Orders and price snapshots are saved in the Orders and
OrderItems tables; the Admin dashboard shows recent orders and their item summaries.

ORDER CONFIRMATIONS: after a customer places a COD order, the branded receipt is emailed to the account email
with the customer's name, order items, total, delivery address and checkout phone. Gmail SMTP uses
smtp.gmail.com:587. Enable 2-Step Verification and create a Gmail App Password, then run
Setup-CustomerOrderEmail.ps1 in PowerShell. The script prompts for the Gmail sender and App Password, which
are stored in your Windows user environment outside the project. Restart Visual Studio/IIS Express after setup.
The Continue Shopping button is hidden until an HTTPS Products.aspx URL is configured in Web.config's OrderShopUrl setting.
Orders remain saved if email is unavailable; checkout reports status.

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
App_Code/PasswordHasher.cs  salted PBKDF2 password hashing
App_Code/SecurePage.cs  session-bound view state and no-store responses
App_Code/ProductPresentation.cs  safe product image paths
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

Real AI answers (optional): set LOVA_ANTHROPIC_API_KEY in the server environment. Chat.ashx then answers
open questions (also in Hindi/Hinglish) using the live product list. Without a key, or if the call fails,
the built-in assistant answers instead. Never put API secrets in Web.config or JavaScript.

Google sign-in on the welcome screen: set GoogleClientId in Web.config and add the site's HTTPS origin
under "Authorized JavaScript origins" in Google Cloud Console. The client ID is public; never put a client secret here.

----------------------------------------------------------------------
WELCOME / SIGN-IN SCREEN
----------------------------------------------------------------------
Shown before the site opens (not for logged-in users, not on Login/Register pages).
Tabs: Log in / Sign up (email + password, remember me, show/hide password), Continue with Google,
Continue as guest. Handled by Auth.ashx using the same Users table and login cookie as Login.aspx.
Google: put your OAuth Client ID in Web.config -> GoogleClientId and add your site address under
"Authorized JavaScript origins" in Google Cloud Console. Auth.ashx verifies the Google token on the
server (audience, issuer, verified email) before signing the person in.
New passwords must be 12 to 128 characters. Existing passwords are upgraded to the current PBKDF2-SHA256
work factor when the customer next signs in. Forgot password currently directs customers to Contact support.
