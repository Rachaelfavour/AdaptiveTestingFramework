# Human-Adaptive and Carbon-Aware Automated Testing Framework

## Project Title

**Human-Adaptive and Carbon-Aware Automated Testing Framework for CI/CD Pipelines Using Behaviour-Driven Test Prioritisation**

# Overview

This project presents a prototype **Human-Adaptive and Carbon-Aware Automated Testing Framework** designed to improve automated test prioritisation within Continuous Integration and Continuous Deployment (CI/CD) pipelines.

Modern software delivery relies heavily on automated testing to maintain quality and accelerate releases. However, as test suites continue to grow, executing all available tests with equal priority can lead to longer pipeline execution times, increased computational resource usage, and higher energy consumption.

This framework explores an adaptive approach where test execution decisions are influenced by behavioural patterns, historical execution data, fault detection effectiveness, and future carbon-aware optimisation considerations.

The goal is to investigate how intelligent test prioritisation can improve software quality while supporting more efficient and sustainable CI/CD practices.

# Research Motivation

Large-scale CI/CD pipelines frequently execute thousands of automated tests. Although comprehensive testing improves software reliability, executing every test during every pipeline run may result in:

* Increased execution time
* Higher computational demand
* Greater infrastructure usage
* Increased energy consumption

This project explores whether adaptive and carbon-aware testing strategies can optimise test execution while maintaining effective fault detection.

The core research question is:

> **How can behavioural intelligence and environmental awareness improve automated test prioritisation in CI/CD pipelines?**

# Research Concept

The framework introduces a **Human-Adaptive Testing approach**, where automated test prioritisation adapts based on simulated user behaviour patterns and historical testing information.

Instead of treating every test case equally, the framework aims to prioritise tests that provide the highest value based on:

* User behaviour patterns
* Business-critical workflows
* Historical execution results
* Fault detection capability
* Execution efficiency
* Environmental impact considerations

The long-term vision is to extend adaptive testing decisions with carbon-aware optimisation, allowing testing systems to consider not only software quality but also resource usage and energy efficiency.

# Current Prototype Implementation

The current prototype focuses on the **Human-Adaptive Testing component**.

It demonstrates:

* Behaviour-driven test prioritisation
* Simulated user behaviour profiles
* Heuristic-based test scoring
* Execution history feedback
* Dynamic test ordering
* APFD-based evaluation

Example simulated user behaviour profiles include:

* Login-focused users
* Search-focused users
* Checkout-focused users

These profiles represent different software usage patterns and demonstrate how behavioural information can influence test prioritisation decisions.

# Carbon-Aware Testing Vision

Carbon-aware optimisation represents the future extension of this framework.

Future development will investigate how environmental factors can be incorporated into automated testing decisions, including:

* Reducing unnecessary test execution
* Improving computational resource efficiency
* Considering energy consumption during test selection
* Balancing fault detection effectiveness with sustainability goals

The aim is to explore how future CI/CD pipelines can become both quality-focused and environmentally responsible.

# Evaluation Methodology

The prototype is evaluated using:

## Average Percentage of Fault Detection (APFD)

APFD measures how quickly faults are detected during a prioritised test execution sequence.

The adaptive approach is compared against a random test ordering baseline.

Evaluation considers:

* Early fault detection effectiveness
* Test prioritisation quality
* Improvement compared with non-adaptive execution strategies

# Results

Experimental evaluation showed that the adaptive approach achieved higher APFD scores compared with random test ordering within the prototype environment.

These results indicate that behaviour-driven test prioritisation has the potential to improve early fault detection and increase testing efficiency in CI/CD environments.

# Output

When running the framework, it produces:

* User behaviour profile
* Prioritised test execution order
* APFD score
* Random baseline comparison
* Statistical evaluation results

# Repository

The source code for this prototype is available at:

https://github.com/Rachaelfavour/AdaptiveTestingFramework

# How to Run

## Prerequisites

Before running the prototype, ensure you have:

* .NET SDK installed
* Git installed
* A terminal or command prompt

## Steps

1. Clone the repository:

```bash
git clone https://github.com/Rachaelfavour/AdaptiveTestingFramework.git
```

2. Navigate to the project directory:

```bash
cd AdaptiveTestingFramework
```

3. Run the application:

```bash
dotnet run
```

The system will execute the adaptive testing simulation and display:

* User behaviour profile
* Prioritised test execution order
* APFD score
* Random baseline comparison
* Statistical evaluation results

# Future Research Directions

Future development of this framework will explore:

* Integration with real production user behaviour data
* Machine learning-based adaptive prioritisation
* Real CI/CD pipeline integration
* Carbon-aware test selection strategies
* Energy-efficient test execution models
* Evaluation using industrial datasets

# Purpose

The purpose of this project is to explore how intelligent, adaptive, and sustainable testing approaches can improve the future of software quality assurance.

The framework aims to contribute towards a future where CI/CD pipelines can balance:

* Software quality
* Faster delivery
* Efficient resource utilisation
* Environmental sustainability

# Technologies

* C#
* .NET
* CI/CD Testing Concepts
* Test Prioritisation Techniques
* APFD Evaluation Metrics
* Software Quality Engineering Principles
* Object-Oriented Programming

# Author

**Rachael Isike**

Exploring research directions in:

* Software Testing
* Quality Engineering
* AI-Assisted Testing
* DevOps
* Green Software Engineering
* Sustainable CI/CD
