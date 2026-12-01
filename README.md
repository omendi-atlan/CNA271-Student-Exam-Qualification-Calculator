# CNA271 — Student Exam Qualification Calculator

A .NET 10 console application that calculates a student's weighted semester mark and determines whether the student meets the 50% exam-entry threshold.

## Assessment weighting

| Component | Weight |
|---|---:|
| Test 1 | 30% |
| Test 2 | 50% |
| Assignment 1 | 10% |
| Project | 10% |
| **Total** | **100%** |

`Final mark = (Test 1 × 0.30) + (Test 2 × 0.50) + (Assignment 1 × 0.10) + (Project × 0.10)`

Each input must be a number from 0 to 100 inclusive. Invalid input is rejected and requested again. A result of 50.00% or higher qualifies.

## Run locally

Install the .NET 10 SDK, then:

```bash
dotnet run --project src/ConsoleApp1.csproj
```

## Run with Docker

Build the image from the repository root:

```bash
docker build -t student-exam-qualification-calculator .
docker run --rm -i student-exam-qualification-calculator
```

Non-interactive smoke test:

```bash
printf '60\n60\n60\n60\n' | docker run --rm -i student-exam-qualification-calculator
```

## Automated validation

GitHub Actions builds the .NET project and checks both qualifying and non-qualifying CLI outcomes on pushes and pull requests to `main`.

## Project structure

- `src/ConsoleApp1.csproj` — .NET 10 console project
- `src/Program.cs` — input validation, weighted calculation and qualification decision
- `Dockerfile` — multi-stage container build
- `docs/` — architecture, research and presentation materials

## Academic note

Confirm the weighting and qualification threshold against the current module brief before using the result for an official academic decision.
