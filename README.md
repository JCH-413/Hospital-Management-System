# HOSPITAL MANAGEMENT SYSTEM (DBMS PROJECT)

I made this Hospital Management System as my DBMS project in my 4th semester in 2024.

It is a Windows Forms application built in C# on .NET Framework 4.7.2 with Oracle as the backend. The goal of the project was to simulate the basic workflow of a clinic or hospital and handle different user roles in one system.

## Project Overview

This is a role-based healthcare management system with separate screens for:

- Patients
- Doctors / Nurses
- Admins
- Receptionists
- Customer Support

The app starts at the sign-in form and routes users to the appropriate dashboard after login.

The system was designed to show how a real database-backed application can manage users, appointments, and staff records through separate modules instead of keeping everything in one screen.

## Main features

- Patient sign-up and sign-in
- Appointment booking and appointment viewing
- Staff management
- Profile, attendance, salary, and feedback screens

## How it works

- Users log in with their email and password.
- Based on the selected role, the app opens the correct dashboard.
- Patients can book and view appointments.
- Admins can manage staff records.
- Doctors, receptionists, and customer support users have their own role-specific forms for viewing or managing related information.

## Tech stack

- C# WinForms
- .NET Framework 4.7.2
- Oracle Database
- Oracle Managed Data Access

## Notes

- The project expects an Oracle XE database running locally.
- The current connection string in the source points to `localhost:1521/XE`.
- If you clone this repo on another machine, you may need to update the Oracle connection settings in `SigninForm.cs` and other forms that open database connections.

## Opening the project

Open `DB_PROJECT.sln` in Visual Studio and build the solution.
