# Weekly and daily standup
## -> [Sprint meeting](https://github.com/hevolx/OOSU2-VT25-Grupp-09/wiki/Sprint-meeting)

# Sportmanagement System
Laboration in 
[Objectoriented Programming 2](https://hb.instructure.com/courses/9315)
at [Högskolan i Borås](https://www.hb.se/)

## Purpose
The purpose of the lab is to demonstrate the ability to apply an iterative process for object-oriented analysis and design in software development, specifically following the Agile Unified Process (one of many).

## Assignment
This system is used by sports clubs to manage equipment, members, and training sessions. The system helps club administrators and coaches keep track of inventory and plan training sessions. Users log in with a username and password to access the system.

The system will consist of two parts: a staff application and a visitor application. Primarily, the interfaces and classes in the business layer of the staff application should be designed and partially implemented.

The visitor application is not included in this lab but will be introduced in later labs.

## Installation
We have used migrations to create entities that are represented in the database. Therefore, it may be necessary to enter this command in the NuGet Package Console

```csharp
Update-Database
```

> [!TIP]
> NuGet Packages that needs to be installed on the Datalayer.proj:
> 1. Microsoft.EntityFrameworkCore
> 2. Microsoft.EntityFrameworkCore.SqlServer
> 3. Microsoft.EntityFrameworkCore.Tools<br>

> [!TIP]
> NuGet Packages that needs to be installed on the Presentationlayer.proj:
> 1. Microsoft.EntityFramework.Design
