# Adaptive Testing Framework

## Project Title
Human-Adaptive and Carbon-Aware Automated Testing Framework for CI/CD Pipelines Based on Real User Behaviour

---

## How to Run

dotnet run

---

## Overview

This project is a prototype adaptive test prioritisation system for CI/CD pipelines.

It uses:
- test case scoring (heuristic-based)
- simulated user behaviour profiles
- execution history feedback
- APFD evaluation

The system dynamically changes test execution order based on context.

---

## Output

When you run the system, it shows:

- USER PROFILE (e.g. Login, Search, Checkout)
- PRIORITISED TEST ORDER
- APFD SCORE
- BASELINE COMPARISON (random ordering)
- STATISTICAL RESULTS

---

## Purpose

The goal is to optimise test execution order so that faults are detected earlier in CI/CD pipelines.

---

## Note

This is a prototype system demonstrating adaptive test prioritisation using behavioural signals and feedback-based scoring.