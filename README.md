# Patient Database Management System

## Overview

A C# database management application originally developed
during my undergraduate Computer Information Systems
program at West Texas A&M University.

The application was restored and functionally validated
in December 2026 for portfolio publication.

## Technologies

- C#
- .NET 7.0
- Entity Framework Core 7.0.11
- SQLite
- Windows PowerShell

## Features

- Automatic database initialization
- Synthetic patient data seeding
- Patient record creation
- Patient record retrieval
- Patient record updating
- Patient record deletion
- Persistent database storage
- Basic input validation

## Architecture

The application separates patient data models, database
configuration, patient management operations, and the
command-line interface.

## Running the Application

Build the application:

    dotnet build

Initialize and populate the database:

    dotnet run -- seed

List patient records:

    dotnet run -- list

Add a patient:

    dotnet run -- add Demo05 Patient 35 M 2024-05-15 false

Update a patient:

    dotnet run -- update 5 Demo05 Patient 36 M 2024-05-15 true

Remove a patient:

    dotnet run -- remove 5

## Validation Results

Testing completed December 13, 2026.

| Test | Result |
|---|---|
| Database initialization | Passed |
| Patient retrieval | Passed |
| Patient creation | Passed |
| Patient updating | Passed |
| Patient deletion | Passed |
| Database persistence | Passed |
| Negative age rejection | Passed |

All seven functional checks passed.

Results are documented in validation/test-results.csv.

## Portfolio Restoration

The original source was repaired by correcting database
context declarations, resolving class naming conflicts,
initializing model properties, and removing an incomplete
hospital model.

A command-line interface was added to expose the original
patient management operations.

All sample patient records are synthetic.

## Runtime Compatibility

The original .NET 7.0 target was preserved.

Testing used the .NET 9.0.4 runtime with temporary major
version runtime roll-forward.

.NET 7.0 is no longer supported. Modernizing the framework
and dependencies remains future work.

## Limitations

This is an educational database application, not a
production healthcare system.

Authentication, authorization, encryption, audit logging,
healthcare compliance, and concurrent database access
have not been implemented or validated.

No patient database files are included.
