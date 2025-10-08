# BMI Calculator

A simple console application to calculate Body Mass Index (BMI) written in C#.

## Features

- Calculate BMI based on height and weight input through Terminal

## How to Run

### Running the Application

1. Clone or download this repository
2. Navigate to the project directory:

   ```bash
   cd bmi-cal
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

### Example

```
Welcome to BMI Calculator
Enter your height (cm):
=> 175
Enter your weight (kg):
=> 70
Your BMI is: 22.86
Category: Normal weight
```

## BMI Categories

| BMI Range   | Category      |
| ----------- | ------------- |
| < 18.5      | Underweight   |
| 18.5 - 24.9 | Normal weight |
| 25.0 - 29.9 | Overweight    |
| ≥ 30.0      | Obese         |

## Project Structure

```
bmi-cal/
├── Program.cs          # Main application code
├── bmi-cal.csproj     # Project configuration
├── .gitignore         # Git ignore file
└── readme.md          # This file
```
