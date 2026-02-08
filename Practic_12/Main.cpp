#define STRICT
#define WIN32_LEAN_AND_MEAN
#define _CRT_SECURE_NO_WARNINGS
#include <cmath>
#include <windows.h>
#include <tchar.h>
#include <stdio.h>
#include <math.h>
#include "MathLib.h"
#include <MathLib.h>
#pragma comment(lib, "gdi32.lib")
#pragma comment(lib, "user32.lib")
#pragma comment(lib, "kernel32.lib")

const TCHAR szClassName[] = TEXT("MathAppWindow");
const TCHAR szWindowTitle[] = TEXT("Калькулятор с математической библиотекой C++");

LRESULT CALLBACK WindowProc(HWND hWnd, UINT uMsg, WPARAM wParam, LPARAM lParam);
void CenterWindow(HWND hWnd);
void CreateMathControls(HWND hWnd);
double GetNumberFromEdit(HWND hEdit);
void UpdateResultField(HWND hEditResult, double result);
void ShowError(HWND hWnd, const TCHAR* message);

HWND g_hEditA = NULL;
HWND g_hEditB = NULL;
HWND g_hEditN = NULL;
HWND g_hEditResult = NULL;
HWND g_hBtnAdd = NULL;
HWND g_hBtnSub = NULL;
HWND g_hBtnMul = NULL;
HWND g_hBtnDiv = NULL;
HWND g_hBtnPower = NULL;
HWND g_hBtnRoot = NULL;
HWND g_hBtnFactorial = NULL;
HWND g_hBtnAbs = NULL;
HWND g_hBtnMax = NULL;
HWND g_hBtnMin = NULL;

COLORREF g_windowColor = COLOR_WINDOW;
TCHAR g_statusText[256] = TEXT("Готов к работе");
HBRUSH g_hBackgroundBrush = NULL;

int WINAPI WinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance,
    LPSTR lpCmdLine, int nCmdShow)
{
    HWND hWnd;
    MSG msg;
    WNDCLASSEX wndClass;

    g_hBackgroundBrush = CreateSolidBrush(GetSysColor(COLOR_WINDOW));

    ZeroMemory(&wndClass, sizeof(WNDCLASSEX));
    wndClass.cbSize = sizeof(WNDCLASSEX);
    wndClass.style = CS_HREDRAW | CS_VREDRAW;
    wndClass.lpfnWndProc = WindowProc;
    wndClass.hInstance = hInstance;
    wndClass.hIcon = LoadIcon(NULL, IDI_APPLICATION);
    wndClass.hCursor = LoadCursor(NULL, IDC_ARROW);
    wndClass.hbrBackground = g_hBackgroundBrush;
    wndClass.lpszClassName = szClassName;
    wndClass.hIconSm = LoadIcon(NULL, IDI_APPLICATION);

    if (!RegisterClassEx(&wndClass))
    {
        MessageBox(NULL, TEXT("Ошибка регистрации класса окна!"), TEXT("Ошибка"), MB_ICONERROR | MB_OK);
        return 0;
    }

    hWnd = CreateWindow(
        szClassName,
        szWindowTitle,
        WS_OVERLAPPEDWINDOW | WS_VISIBLE,
        CW_USEDEFAULT,
        CW_USEDEFAULT,
        950,
        750,
        NULL,
        NULL,
        hInstance,
        NULL
    );

    if (!hWnd)
    {
        MessageBox(NULL, TEXT("Ошибка создания окна!"), TEXT("Ошибка"), MB_ICONERROR | MB_OK);
        return 0;
    }

    ShowWindow(hWnd, nCmdShow);
    UpdateWindow(hWnd);
    CenterWindow(hWnd);

    CreateMathControls(hWnd);

    while (GetMessage(&msg, NULL, 0, 0))
    {
        TranslateMessage(&msg);
        DispatchMessage(&msg);
    }

    if (g_hBackgroundBrush)
        DeleteObject(g_hBackgroundBrush);

    UnregisterClass(szClassName, hInstance);
    return (int)msg.wParam;
}

LRESULT CALLBACK WindowProc(HWND hWnd, UINT uMsg, WPARAM wParam, LPARAM lParam)
{
    TCHAR buffer[256];

    switch (uMsg)
    {
    case WM_CREATE:
        _tcscpy_s(g_statusText, 256, TEXT("Калькулятор инициализирован"));
        InvalidateRect(hWnd, NULL, TRUE);
        return 0;

    case WM_ACTIVATE:
        switch (LOWORD(wParam))
        {
        case WA_ACTIVE:
        case WA_CLICKACTIVE:
            g_windowColor = COLOR_ACTIVECAPTION;
            _tcscpy_s(g_statusText, 256, TEXT("Окно активировано"));
            break;
        case WA_INACTIVE:
            g_windowColor = COLOR_INACTIVECAPTION;
            _tcscpy_s(g_statusText, 256, TEXT("Окно деактивировано"));
            break;
        }

        if (g_hBackgroundBrush)
            DeleteObject(g_hBackgroundBrush);
        g_hBackgroundBrush = CreateSolidBrush(GetSysColor(g_windowColor));
        SetClassLongPtr(hWnd, GCLP_HBRBACKGROUND, (LONG_PTR)g_hBackgroundBrush);
        InvalidateRect(hWnd, NULL, TRUE);
        return 0;

    case WM_MOVE:
    {
        int x = LOWORD(lParam);
        int y = HIWORD(lParam);
        _stprintf_s(buffer, 256, TEXT("Позиция: (%d, %d)"), x, y);
        _tcscpy_s(g_statusText, 256, buffer);
        InvalidateRect(hWnd, NULL, TRUE);
        return 0;
    }

    case WM_RBUTTONDBLCLK:
    {
        static int colorIndex = 0;
        COLORREF colors[] = {
            COLOR_WINDOW, COLOR_ACTIVECAPTION, COLOR_HIGHLIGHT,
            COLOR_MENU, COLOR_BTNFACE, COLOR_INFOBK, COLOR_3DFACE
        };

        colorIndex = (colorIndex + 1) % 7;
        g_windowColor = colors[colorIndex];

        if (g_hBackgroundBrush)
            DeleteObject(g_hBackgroundBrush);
        g_hBackgroundBrush = CreateSolidBrush(GetSysColor(g_windowColor));
        SetClassLongPtr(hWnd, GCLP_HBRBACKGROUND, (LONG_PTR)g_hBackgroundBrush);

        _tcscpy_s(g_statusText, 256, TEXT("Цвет фона изменен"));
        InvalidateRect(hWnd, NULL, TRUE);

        MessageBox(hWnd, TEXT("Цвет фона изменен двойным щелчком ПКМ"),
            TEXT("Информация"), MB_OK | MB_ICONINFORMATION);
        return 0;
    }

    case WM_PAINT:
    {
        PAINTSTRUCT ps;
        HDC hdc = BeginPaint(hWnd, &ps);
        RECT rect;

        GetClientRect(hWnd, &rect);

        SetTextColor(hdc, RGB(0, 0, 139));
        SetBkMode(hdc, TRANSPARENT);

        HFONT hFontTitle = CreateFont(
            32, 0, 0, 0, FW_BOLD, FALSE, FALSE, FALSE,
            DEFAULT_CHARSET, OUT_DEFAULT_PRECIS,
            CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
            DEFAULT_PITCH | FF_DONTCARE,
            TEXT("Arial")
        );

        HFONT hOldFont = (HFONT)SelectObject(hdc, hFontTitle);

        DrawText(hdc, TEXT("Математический калькулятор C++"), -1, &rect,
            DT_CENTER | DT_TOP | DT_SINGLELINE);

        SelectObject(hdc, hOldFont);
        DeleteObject(hFontTitle);

        HFONT hFontStatus = CreateFont(
            20, 0, 0, 0, FW_NORMAL, FALSE, FALSE, FALSE,
            DEFAULT_CHARSET, OUT_DEFAULT_PRECIS,
            CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
            DEFAULT_PITCH | FF_DONTCARE,
            TEXT("Arial")
        );

        SelectObject(hdc, hFontStatus);
        rect.top += 50;

        DrawText(hdc, g_statusText, -1, &rect,
            DT_CENTER | DT_TOP | DT_SINGLELINE);

        rect.top += 40;
        DrawText(hdc, TEXT("Используется статическая библиотека MathLib"), -1, &rect,
            DT_CENTER | DT_TOP | DT_SINGLELINE);

        SelectObject(hdc, hOldFont);
        DeleteObject(hFontStatus);

        EndPaint(hWnd, &ps);
        return 0;
    }

    case WM_COMMAND:
    {
        HWND hControl = (HWND)lParam;
        double a, b, n, result;

        if (hControl == g_hBtnAdd)
        {
            a = GetNumberFromEdit(g_hEditA);
            b = GetNumberFromEdit(g_hEditB);
            result = MathAdd(a, b);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Выполнено сложение"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnSub)
        {
            a = GetNumberFromEdit(g_hEditA);
            b = GetNumberFromEdit(g_hEditB);
            result = MathSubtract(a, b);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Выполнено вычитание"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnMul)
        {
            a = GetNumberFromEdit(g_hEditA);
            b = GetNumberFromEdit(g_hEditB);
            result = MathMultiply(a, b);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Выполнено умножение"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnDiv)
        {
            a = GetNumberFromEdit(g_hEditA);
            b = GetNumberFromEdit(g_hEditB);
            result = MathDivide(a, b);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Выполнено деление"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnPower)
        {
            a = GetNumberFromEdit(g_hEditA);
            n = GetNumberFromEdit(g_hEditN);
            result = MathPower(a, n);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Вычислена степень"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnRoot)
        {
            a = GetNumberFromEdit(g_hEditA);
            n = GetNumberFromEdit(g_hEditN);
            result = MathNthRoot(a, n);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Вычислен корень"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnFactorial)
        {
            int num = (int)GetNumberFromEdit(g_hEditA);
            result = MathFactorial(num);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Вычислен факториал"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnAbs)
        {
            a = GetNumberFromEdit(g_hEditA);
            result = MathAbs(a);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Вычислен модуль"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnMax)
        {
            a = GetNumberFromEdit(g_hEditA);
            b = GetNumberFromEdit(g_hEditB);
            result = MathMax(a, b);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Найден максимум"));
            InvalidateRect(hWnd, NULL, TRUE);
        }
        else if (hControl == g_hBtnMin)
        {
            a = GetNumberFromEdit(g_hEditA);
            b = GetNumberFromEdit(g_hEditB);
            result = MathMin(a, b);
            UpdateResultField(g_hEditResult, result);
            _tcscpy_s(g_statusText, 256, TEXT("Найден минимум"));
            InvalidateRect(hWnd, NULL, TRUE);
        }

        switch (LOWORD(wParam))
        {
        case 1001:
            MessageBox(hWnd,
                TEXT("Математический калькулятор\n")
                TEXT("С использованием статической библиотеки C++\n")
                TEXT("Студент: ..."),
                TEXT("О программе"),
                MB_OK | MB_ICONINFORMATION);
            break;

        case 1002:
            SetWindowText(g_hEditA, TEXT("0"));
            SetWindowText(g_hEditB, TEXT("0"));
            SetWindowText(g_hEditN, TEXT("2"));
            SetWindowText(g_hEditResult, TEXT(""));
            _tcscpy_s(g_statusText, 256, TEXT("Поля сброшены"));
            InvalidateRect(hWnd, NULL, TRUE);
            break;

        case 1003:
            SetWindowText(g_hEditA, TEXT("12.5"));
            SetWindowText(g_hEditB, TEXT("3.2"));
            SetWindowText(g_hEditN, TEXT("3"));
            _tcscpy_s(g_statusText, 256, TEXT("Загружены примеры"));
            InvalidateRect(hWnd, NULL, TRUE);
            break;

        case 1004:
            DestroyWindow(hWnd);
            break;
        }
        return 0;
    }

    case WM_CLOSE:
        if (MessageBox(hWnd, TEXT("Вы уверены, что хотите выйти?"),
            TEXT("Подтверждение"), MB_YESNO | MB_ICONQUESTION) == IDYES)
        {
            DestroyWindow(hWnd);
        }
        return 0;

    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;

    default:
        return DefWindowProc(hWnd, uMsg, wParam, lParam);
    }
}

double GetNumberFromEdit(HWND hEdit)
{
    TCHAR buffer[256];
    GetWindowText(hEdit, buffer, 256);

    if (_tcslen(buffer) == 0)
        return 0.0;

    return _ttof(buffer);
}

void UpdateResultField(HWND hEditResult, double result)
{
    TCHAR buffer[256];

    if (std::isnan(result) || std::isinf(result))
    {
        _tcscpy_s(buffer, 256, TEXT("ОШИБКА"));
    }
    else
    {
        _stprintf_s(buffer, 256, TEXT("%.10g"), result);
    }

    SetWindowText(hEditResult, buffer);
}

void CenterWindow(HWND hWnd)
{
    RECT rc;
    GetWindowRect(hWnd, &rc);

    int screenWidth = GetSystemMetrics(SM_CXSCREEN);
    int screenHeight = GetSystemMetrics(SM_CYSCREEN);

    int x = (screenWidth - (rc.right - rc.left)) / 2;
    int y = (screenHeight - (rc.bottom - rc.top)) / 2;

    SetWindowPos(hWnd, NULL, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER);
}

void CreateMathControls(HWND hWnd)
{
    int y = 150;
    int x = 50;
    int width = 200;
    int height = 25;
    int spacing = 35;

    CreateWindow(TEXT("STATIC"), TEXT("Число A:"),
        WS_CHILD | WS_VISIBLE | SS_LEFT,
        x, y, 80, height, hWnd, NULL, NULL, NULL);

    g_hEditA = CreateWindow(TEXT("EDIT"), TEXT("0"),
        WS_CHILD | WS_VISIBLE | WS_BORDER | ES_LEFT | ES_NUMBER,
        x + 90, y, width, height, hWnd, NULL, NULL, NULL);

    y += spacing;

    CreateWindow(TEXT("STATIC"), TEXT("Число B:"),
        WS_CHILD | WS_VISIBLE | SS_LEFT,
        x, y, 80, height, hWnd, NULL, NULL, NULL);

    g_hEditB = CreateWindow(TEXT("EDIT"), TEXT("0"),
        WS_CHILD | WS_VISIBLE | WS_BORDER | ES_LEFT | ES_NUMBER,
        x + 90, y, width, height, hWnd, NULL, NULL, NULL);

    y += spacing;

    CreateWindow(TEXT("STATIC"), TEXT("Число N:"),
        WS_CHILD | WS_VISIBLE | SS_LEFT,
        x, y, 80, height, hWnd, NULL, NULL, NULL);

    g_hEditN = CreateWindow(TEXT("EDIT"), TEXT("2"),
        WS_CHILD | WS_VISIBLE | WS_BORDER | ES_LEFT | ES_NUMBER,
        x + 90, y, width, height, hWnd, NULL, NULL, NULL);

    y += spacing + 20;

    int btnWidth = 180;
    int btnHeight = 30;
    int btnSpacing = 10;

    g_hBtnAdd = CreateWindow(TEXT("BUTTON"), TEXT("Сложение (A + B)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    g_hBtnSub = CreateWindow(TEXT("BUTTON"), TEXT("Вычитание (A - B)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + btnWidth + btnSpacing, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    y += btnHeight + btnSpacing;

    g_hBtnMul = CreateWindow(TEXT("BUTTON"), TEXT("Умножение (A × B)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    g_hBtnDiv = CreateWindow(TEXT("BUTTON"), TEXT("Деление (A ÷ B)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + btnWidth + btnSpacing, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    y += btnHeight + btnSpacing;

    g_hBtnPower = CreateWindow(TEXT("BUTTON"), TEXT("Степень (A^N)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    g_hBtnRoot = CreateWindow(TEXT("BUTTON"), TEXT("Корень (√N из A)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + btnWidth + btnSpacing, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    y += btnHeight + btnSpacing;

    g_hBtnFactorial = CreateWindow(TEXT("BUTTON"), TEXT("Факториал (A!)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    g_hBtnAbs = CreateWindow(TEXT("BUTTON"), TEXT("Модуль (|A|)"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + btnWidth + btnSpacing, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    y += btnHeight + btnSpacing;

    g_hBtnMax = CreateWindow(TEXT("BUTTON"), TEXT("Максимум (max(A,B))"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    g_hBtnMin = CreateWindow(TEXT("BUTTON"), TEXT("Минимум (min(A,B))"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + btnWidth + btnSpacing, y, btnWidth, btnHeight, hWnd, NULL, NULL, NULL);

    y += btnHeight + 40;

    CreateWindow(TEXT("STATIC"), TEXT("Результат:"),
        WS_CHILD | WS_VISIBLE | SS_LEFT,
        x, y, 80, height, hWnd, NULL, NULL, NULL);

    g_hEditResult = CreateWindow(TEXT("EDIT"), TEXT(""),
        WS_CHILD | WS_VISIBLE | WS_BORDER | ES_LEFT | ES_READONLY,
        x + 90, y, width + 100, height, hWnd, NULL, NULL, NULL);

    y += spacing + 20;

    CreateWindow(TEXT("BUTTON"), TEXT("Сбросить все"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x, y, 120, 35, hWnd, (HMENU)1002, NULL, NULL);

    CreateWindow(TEXT("BUTTON"), TEXT("Загрузить примеры"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + 130, y, 140, 35, hWnd, (HMENU)1003, NULL, NULL);

    CreateWindow(TEXT("BUTTON"), TEXT("Выход"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
        x + 280, y, 80, 35, hWnd, (HMENU)1004, NULL, NULL);

    int rightX = 500;
    int rightY = 150;
}