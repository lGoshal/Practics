#pragma once

#ifdef MATHLIB_EXPORTS
#define MATHLIB_API __declspec(dllexport)
#else
#define MATHLIB_API __declspec(dllimport)
#endif

extern "C" {
    MATHLIB_API double MathAdd(double a, double b);
    MATHLIB_API double MathSubtract(double a, double b);
    MATHLIB_API double MathMultiply(double a, double b);
    MATHLIB_API double MathDivide(double a, double b);

    MATHLIB_API double MathPower(double base, double exponent);
    MATHLIB_API double MathNthRoot(double number, double n);

    MATHLIB_API double MathFactorial(int n);
    MATHLIB_API double MathAbs(double x);
    MATHLIB_API double MathMax(double a, double b);
    MATHLIB_API double MathMin(double a, double b);
}

