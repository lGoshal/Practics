#include <windows.h>
#include <iostream>
#include <vector>
#include <iomanip>
#include <locale>

using namespace std;

bool ReadRegistryString(HKEY hKey, const wchar_t* subKey, const wchar_t* valueName, wstring& result) {
    HKEY hSubKey;
    LONG lResult;

    lResult = RegOpenKeyExW(hKey, subKey, 0, KEY_READ, &hSubKey);
    if (lResult != ERROR_SUCCESS) {
        return false;
    }

    DWORD dataSize = 0;
    lResult = RegQueryValueExW(hSubKey, valueName, NULL, NULL, NULL, &dataSize);
    if (lResult != ERROR_SUCCESS || dataSize == 0) {
        RegCloseKey(hSubKey);
        return false;
    }

    vector<wchar_t> buffer(dataSize / sizeof(wchar_t) + 1);
    lResult = RegQueryValueExW(hSubKey, valueName, NULL, NULL,
        reinterpret_cast<LPBYTE>(buffer.data()), &dataSize);

    RegCloseKey(hSubKey);

    if (lResult == ERROR_SUCCESS) {
        result = buffer.data();
        return true;
    }

    return false;
}

bool ReadRegistryDword(HKEY hKey, const wchar_t* subKey, const wchar_t* valueName, DWORD& result) {
    HKEY hSubKey;
    LONG lResult;

    lResult = RegOpenKeyExW(hKey, subKey, 0, KEY_READ, &hSubKey);
    if (lResult != ERROR_SUCCESS) {
        return false;
    }

    DWORD dataSize = sizeof(DWORD);
    lResult = RegQueryValueExW(hSubKey, valueName, NULL, NULL,
        reinterpret_cast<LPBYTE>(&result), &dataSize);

    RegCloseKey(hSubKey);

    return (lResult == ERROR_SUCCESS);
}

void PrintSystemInfo() {
    wcout << L"=== ИНФОРМАЦИЯ О СИСТЕМЕ ===" << endl;
    wcout << endl;

    wstring value;

    wcout << L"1. Информация об операционной системе:" << endl;
    wcout << L"---------------------------------------" << endl;

    if (ReadRegistryString(HKEY_LOCAL_MACHINE,
        L"SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion",
        L"ProductName", value)) {
        wcout << L"  Название продукта: " << value << endl;
    }
    else {
        wcout << L"  Название продукта: Не удалось прочитать" << endl;
    }

    if (ReadRegistryString(HKEY_LOCAL_MACHINE,
        L"SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion",
        L"ReleaseId", value)) {
        wcout << L"  Выпуск Windows: " << value << endl;
    }
    else {
        wcout << L"  Выпуск Windows: Не удалось прочитать" << endl;
    }

    DWORD buildNumber;
    if (ReadRegistryDword(HKEY_LOCAL_MACHINE,
        L"SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion",
        L"CurrentBuildNumber", buildNumber)) {
        wcout << L"  Номер сборки: " << buildNumber << endl;
    }
    else {
        wcout << L"  Номер сборки: Не удалось прочитать" << endl;
    }

    if (ReadRegistryString(HKEY_LOCAL_MACHINE,
        L"SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion",
        L"SystemRoot", value)) {
        wcout << L"  Системная папка: " << value << endl;
    }
    else {
        wcout << L"  Системная папка: Не удалось прочитать" << endl;
    }

    wcout << endl;
}

void PrintBiosInfo() {
    wcout << L"2. Информация о BIOS:" << endl;
    wcout << L"----------------------" << endl;

    wstring value;

    if (ReadRegistryString(HKEY_LOCAL_MACHINE,
        L"HARDWARE\\DESCRIPTION\\System\\BIOS",
        L"BIOSVendor", value)) {
        wcout << L"  Производитель BIOS: " << value << endl;
    }
    else {
        wcout << L"  Производитель BIOS: Не удалось прочитать" << endl;
    }

    if (ReadRegistryString(HKEY_LOCAL_MACHINE,
        L"HARDWARE\\DESCRIPTION\\System\\BIOS",
        L"BIOSVersion", value)) {
        wcout << L"  Версия BIOS: " << value << endl;
    }
    else {
        wcout << L"  Версия BIOS: Не удалось прочитать" << endl;
    }

    if (ReadRegistryString(HKEY_LOCAL_MACHINE,
        L"HARDWARE\\DESCRIPTION\\System\\BIOS",
        L"SystemManufacturer", value)) {
        wcout << L"  Производитель системы: " << value << endl;
    }
    else {
        wcout << L"  Производитель системы: Не удалось прочитать" << endl;
    }

    wcout << endl;
}

void PrintAutoRunPrograms() {
    wcout << L"3. Программы в автозапуске (HKEY_LOCAL_MACHINE):" << endl;
    wcout << L"------------------------------------------------" << endl;

    HKEY hKey;
    LONG lResult;
    const wchar_t* subKey = L"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";

    lResult = RegOpenKeyExW(HKEY_LOCAL_MACHINE, subKey, 0, KEY_READ, &hKey);
    if (lResult != ERROR_SUCCESS) {
        wcout << L"  Не удалось открыть раздел автозапуска" << endl;
        return;
    }

    DWORD valueCount = 0;
    DWORD maxValueNameLen = 0;
    lResult = RegQueryInfoKeyW(hKey, NULL, NULL, NULL, NULL, NULL, NULL,
        &valueCount, &maxValueNameLen, NULL, NULL, NULL);

    if (lResult != ERROR_SUCCESS || valueCount == 0) {
        wcout << L"  Программы в автозапуске не найдены" << endl;
        RegCloseKey(hKey);
        return;
    }

    maxValueNameLen++;

    vector<wchar_t> valueNameBuffer(maxValueNameLen);
    DWORD valueNameSize;
    DWORD valueType;

    for (DWORD i = 0; i < valueCount; i++) {
        valueNameSize = maxValueNameLen;
        valueNameBuffer[0] = L'\0';

        lResult = RegEnumValueW(hKey, i, valueNameBuffer.data(), &valueNameSize,
            NULL, &valueType, NULL, NULL);

        if (lResult == ERROR_SUCCESS) {
            wcout << L"  " << (i + 1) << L". " << valueNameBuffer.data() << L": ";

            DWORD dataSize = 0;
            lResult = RegQueryValueExW(hKey, valueNameBuffer.data(), NULL, NULL, NULL, &dataSize);

            if (lResult == ERROR_SUCCESS && dataSize > 0) {
                vector<BYTE> dataBuffer(dataSize);
                lResult = RegQueryValueExW(hKey, valueNameBuffer.data(), NULL, &valueType,
                    dataBuffer.data(), &dataSize);

                if (lResult == ERROR_SUCCESS) {
                    if (valueType == REG_SZ || valueType == REG_EXPAND_SZ) {
                        wcout << reinterpret_cast<wchar_t*>(dataBuffer.data());
                    }
                    else if (valueType == REG_DWORD) {
                        DWORD* dwordValue = reinterpret_cast<DWORD*>(dataBuffer.data());
                        wcout << *dwordValue;
                    }
                    else {
                        wcout << L"[Данные другого типа]";
                    }
                }
            }
            wcout << endl;
        }
    }

    RegCloseKey(hKey);
    wcout << endl;
}

void SetupConsole() {
    SetConsoleOutputCP(65001);
    SetConsoleCP(65001);
    setlocale(LC_ALL, "ru_RU.UTF-8");
}

int main() {
    SetupConsole();

    wcout << L"ПРОГРАММА ДЛЯ ЧТЕНИЯ ИНФОРМАЦИИ ИЗ РЕЕСТРА WINDOWS" << endl;
    wcout << endl;
    wcout << L"==================================================" << endl;
    wcout << endl;

    PrintSystemInfo();

    PrintBiosInfo();

    PrintAutoRunPrograms();

    wcout << L"Для выхода нажмите Enter...";
    cin.get();

    return 0;
}