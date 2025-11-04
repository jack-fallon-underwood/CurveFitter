# Polynomial and Curve Fitting Utility

## Overview
This project provides functions to perform **linear, polynomial, exponential, and power-law curve fitting** on a set of data points. It includes methods to compute regression coefficients, fit curves using least-squares approximation, and output the resulting equations in **standard mathematical form**.

## Features
- **Linear Fit**: Fits a straight line \(y = m x + c\) to data.
- **Polynomial Fit**: Fits polynomials of arbitrary degree using least-squares regression.
- **Exponential Fit**: Fits curves of the form \(y = a \cdot e^{b x}\) by linearizing and applying regression.
- **Power-Law Fit**: Fits curves of the form \(y = a \cdot x^b\) using logarithmic transformation.
- **Console Output**: Displays the resulting equations in standard form with coefficients rounded to 4 decimal places.

## Requirements
- .NET 7.0 or later

## Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/CurveFittingUtility.git
   cd CurveFittingUtility
2. dotnet restore
3. dotnet build

## Notes
- This project was created specifically for CISC 7412X Artificial Intelligence II.

- The example data used is random and meant for demonstration purposes.