Wuchang Fallen Feather Checklist Manager (ASP.NET MVC)

A simple web application built with ASP.NET Core MVC and Entity Framework Core that allows users to manage checklists on gameplay walkthrough separated by chapters or categories — inspired by Wuchang Fallen Feather. Dataset gathered from https://www.neoseeker.com/wuchang-fallen-feathers/Mercury_Workshop.

Features

-CRUD Operations
Create, read, update, and delete Chapters, Categories, and Checklists.
-Authentication & Authorization
SuperAdmin role can add, edit, and delete data.
Guests can only view data.
-Relational Data Modeling
Checklists belong to categories and Chapter.
-Responsive UI
Built with Razor views and Bootstrap.
-Data Validation & Security
Entity Framework Core handles database operations safely. Database used is SQLite. Identity is used to login and logout as superadmin. Datatables.js and AJAX is used in index.cshtml.

How to Run Locally

-Clone the Repository
git clone https://github.com/Zodiark619/WuchangFallenFeatherChecklist.git
cd WuchangFallenFeatherChecklist
-Setup Database
dotnet ef database update
-Run the Application
dotnet run
-Access the App
Go to https://localhost:7231

Default Admin Credentials (for demo)
-username=superadmin@bloggie.com | password=Superadmin@123