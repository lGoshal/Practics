#define MATHLIB_EXPORTS
#include "MathLib.h"
#include <cmath>
#include <limits>

const double MATH_ERROR = std::numeric_limits<double>::quiet_NaN();

double MathAdd(double a, double b)
{
    return a + b;
}

double MathSubtract(double a, double b)
{
    return a - b;
}

double MathMultiply(double a, double b)
{
    return a * b;
}

double MathDivide(double a, double b)
{
    if (b == 0.0)
    {
        return MATH_ERROR;
    }
    return a / b;
}

double MathPower(double base, double exponent)
{
    if (base == 0.0 && exponent <= 0.0)
    {
        return MATH_ERROR;
    }

    if (exponent == static_cast<int>(exponent) && exponent > 0 && exponent < 20)
    {
        double result = 1.0;
        for (int i = 0; i < static_cast<int>(exponent); i++)
        {
            result *= base;
        }
        return result;
    }

    return std::pow(base, exponent);
}

double MathNthRoot(double number, double n)
{
    if (n == 0.0)
    {
        return MATH_ERROR;
    }

    if (number < 0.0 && std::fmod(n, 2.0) == 0.0)
    {
        return MATH_ERROR;
    }

    if (number == 0.0)
    {
        return 0.0;
    }

    if (number < 0.0)
    {
        return -std::pow(-number, 1.0 / n);
    }

    return std::pow(number, 1.0 / n);
}

double MathFactorial(int n)
{
    if (n < 0)
    {
        return MATH_ERROR;
    }

    double result = 1.0;
    for (int i = 2; i <= n; i++)
    {
        result *= i;
    }
    return result;
}

double MathAbs(double x)
{
    return x < 0 ? -x : x;
}

double MathMax(double a, double b)
{
    return a > b ? a : b;
}

double MathMin(double a, double b)
{
    return a < b ? a : b;
}