# KickBlast Judo Training Fee Management System

A C# .NET Windows Forms application developed for KickBlast Judo to manage athletes and calculate monthly training fees.

## Features

- Athlete registration and management
- Beginner, Intermediate and Elite training plans
- Monthly training fee calculation
- Competition fee calculation
- Private coaching fee calculation
- Maximum 5 hours of private coaching per week
- Competition eligibility validation
- Weight category comparison
- Monthly fee record management
- Dashboard summary
- Input validation and error messages
- Local database for storing athlete and fee records

## Training Fee Structure

| Training Plan | Weekly Fee | Monthly Fee |
|---|---:|---:|
| Beginner | $250.00 | $1,000.00 |
| Intermediate | $300.00 | $1,200.00 |
| Elite | $350.00 | $1,400.00 |

- Competition Entry Fee: **$220.00 per competition**
- Private Coaching Fee: **$90.50 per hour**
- Maximum Private Coaching: **5 hours per week**
- One month is calculated as **4 weeks**
- Only **Intermediate** and **Elite** athletes can enter competitions.

## Technologies Used

- C#
- .NET
- Windows Forms
- Visual Studio
- SQLite
- Git & GitHub

## Main Modules

### Dashboard
Displays an overview of athletes, competition-eligible athletes and monthly fee records.

### Athlete Management
Allows users to register and manage athlete information including training plan, current weight and competition weight category.

### Fee Calculation
Calculates monthly training fees, competition fees and private coaching fees and displays the total monthly cost.

### Fee Records
Stores and displays previously calculated monthly fee records.

## Fee Calculation

Monthly Training Fee:

`Weekly Training Fee × 4`

Competition Fee:

`Number of Competitions × $220.00`

Private Coaching Fee:

`Private Coaching Hours per Week × $90.50 × 4`

Total Monthly Cost:

`Training Fee + Competition Fee + Private Coaching Fee`

## How to Run

1. Clone or download the repository.
2. Open `KickBlastJudo.sln` in Visual Studio.
3. Restore the required NuGet packages.
4. Build the solution.
5. Run the application.

## Project Purpose

This application was developed as part of the **Unit 01 – Programming** assignment for the **Pearson BTEC HND in Computing**.

The project demonstrates algorithm design, object-oriented and event-driven programming, GUI development, database integration, input validation and debugging using Visual Studio.

## Author

**Suruthy**
