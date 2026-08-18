# LMS - Learning Management System

This project represents the semester project completed as part of Full-Stack Application Development with C# in the Summer 2026 term.

The initial repository is kept in a private organization repository, but with instructor permission, I have reproduced here my work on the project for demonstrative purposes.

## Project Organization


### Library.LMS

Contains the data models used throughout the program, as well as the service proxies used by any desired frontend and assorted helper functions, including an instructor-provided WebRequestHelper

### MAUI.LMS

Provides frontend for the project through the use of .NET MAUI to create a UI driven by the MVVM model

### API.LMS

Provides backend for the project, creating a web API using ASP.NET, and utilizes Entity Framework, here leveraging a LocalDB instance of Microsoft SQL Server Express, to provide data persistence
