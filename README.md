# Introduction
TrakThis is a list-making website developed using .NET 7.0, ASPNetCore, Entity Framework, and PostgreSQL. Create and manage visually not-unattractive (I promise I tried) lists.

# Running
To run the program, first clone the repository. The first thing you must do is using ```cd TrakThis``` to enter the main project folder. The reason the main project is under a different folder is to allow easier implementation of tests or other solutions if wanted.  Then, you should download its dependences using ```dotnet restore``` (.NET 7.0 must be installed first). Then, create in the main project folder a file called ```appsettings.json``` and add the following content to it:
```
{
  "AllowedHosts": "*",
  "ConnectionStrings": {
   "DefaultConnection": "Host=localhost;Port=5432;Database=TrackThis;Username=USERNAME;Password=PASSWORD"
  }
}
```

Change ```USERNAME``` and ```PASSWORD``` for the username and password in your database. The files are in girignore to protect your credentials. After that is configured, you can use ```dotnet ef database update``` to pass the migrations to the database and create the database. After that, you should be able to use ```dotnet run``` and use the app properly. You can also run the file ```run.bat``` to run the system, and you can create a shortcut to that file and add it to your desktop, if wanted.

# Folder Structure
To facilitate later developments (I tend to forget it frequently) the folder structure is explained below.
TrakThis
|
|-- TrakThis (Main project folder)
|   |
|   |-- Controllers
|   |   |-- MVC Controllers for the app
|   |-- DTOs
|   |   |-- Data Temporary Objects, classes that aren't stored in the database. Used generally to manipulate data in runtime 
|   |-- Migrations
|   |   |-- Automatic transfer from model classes to database tables made by Entity Framework
|   |-- Models
|   |   |-- MVC Models (database) for the app
|   |-- Validations
|   |   |-- Classes for model data validation
|   |-- Views
|   |   |-- MVC Views (front-end) for the app
|   |-- wwwroot
|   |   |-- CSS, JS and other front-end libraries
|   |   |-- img
|   |   |   |-- List
|   |   |   |   |-- Username
|   |   |   |   |   |-- List name from that user's lists
|   |   |   |   |   |   |-- Images used in that list
|   |   |   |-- Profile
|   |   |   |   |-- One image for each profile picture. Still not developed.
|-- TrakThis.sln (Solution file)


# TODO list
The project is under development (rarely, but still), and therefore there are still some features to work around. Remaining features I have in mind:
- Edit profile (add picture and stuff like that)
- Configure extra list displays
   - Horizontal grid
   - Common list (pictures on and off)
- New features in items (list index) 