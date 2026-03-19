# Решение СЛАУ (СЛАУ Solver)

Простое приложение для решения систем линейных алгебраических уравнений (СЛАУ) методом Гаусса. Реализовано на C# с использованием Windows Forms.

## Русский язык

### Описание

Программа предназначена для решения систем линейных уравнений с количеством неизвестных от 2 до 6. Интерфейс реализован с использованием двух форм Windows Forms: приветственной и основной для ввода данных.

### Основные функции

* Выбор количества неизвестных (переменных) в системе: от 2 до 6.
* Переход на форму ввода данных после выбора размерности системы.
* Ввод матрицы коэффициентов $A$ и вектора свободных членов $B$.
* Решение системы методом Гаусса.
* Отображение результата (значения неизвестных $x_1, x_2, \ldots, x_n$).
* Кнопка **«Очистить»** для сброса всех полей ввода и результатов.
* Интуитивно понятный пользовательский интерфейс.

### Интерфейс

Приложение содержит **две формы**:

1. **Приветственная форма (Welcome Form)**:
    * Заголовок: «Решение СЛАУ».
    * Выпадающий список (ComboBox) для выбора количества неизвестных (2–6).
    * Кнопка **«Далее»** для перехода к форме ввода данных.

2. **Форма ввода данных (Data Input Form)**:
    * Динамически генерируемые поля ввода для матрицы коэффициентов $A$ (коэффициенты при неизвестных).
    * Поля ввода для вектора свободных членов $B$.
    * Кнопка **«Решить»** для запуска расчёта.
    * Кнопка **«Очистить»** для очистки всех полей ввода.
    * Область для отображения результата решения (значения $x_1, x_2, \ldots$).

### Использование

1. Запустите проект в Visual Studio.
2. На **приветственной форме** выберите количество неизвестных в вашей системе (например, 3) из выпадающего списка.
3. Нажмите кнопку **«Далее»**, чтобы перейти к форме ввода данных.
4. На **форме ввода данных** заполните поля:
    * в матрице $A$ — коэффициенты при неизвестных для каждого уравнения;
    * в векторе $B$ — свободные члены уравнений.
5. Нажмите кнопку **«Решить»**.
6. Результат (значения $x_1, x_2, x_3$) отобразится в нижней части формы.
7. Для решения новой системы нажмите кнопку **«Очистить»** и повторите шаги 4–6.

### Технологический стек

* Язык программирования: C#
* Платформа: .NET Framework
* Графический интерфейс: Windows Forms (WinForms)
* Алгоритм: метод Гаусса для решения СЛАУ

### Сборка и запуск

**Предварительные требования:**
* Операционная система Windows.
* Установленный .NET Framework версии 4.5 или выше.
* Среда разработки Visual Studio 2019 или новее.

**Сборка и запуск:**
1. Откройте файл решения `kurovaya.sln` в Visual Studio.
2. Восстановите зависимости (NuGet), если требуется.
3. Соберите проект: **Build → Build Solution**.
4. Запустите приложение: **Debug → Start Without Debugging**.

---

## English

### Description

A simple application for solving systems of linear algebraic equations (SLAE) using the Gauss method. Implemented in C# with Windows Forms.

### Key Features

* Selection of the number of unknowns (variables) in the system: from 2 to 6.
* Navigation to the data input form after selecting the system size.
* Input of coefficient matrix $A$ and free terms vector $B$.
* Solving the system using the Gauss elimination method.
* Displaying the result (values of unknowns $x_1, x_2, \ldots, x_n$).
* **«Clear»** button to reset all input fields and results.
* Intuitive user interface.

### Interface

The application contains **two forms**:

1. **Welcome Form**:
    * Title: «SLAE Solver».
    * ComboBox to select the number of unknowns (2–6).
    * **«Next»** button to proceed to the data input form.

2. **Data Input Form**:
    * Dynamically generated input fields for coefficient matrix $A$ (coefficients for unknowns).
    * Input fields for free terms vector $B$.
    * **«Solve»** button to start the calculation.
    * **«Clear»** button to clear all input fields.
    * Area to display the solution result (values of $x_1, x_2, \ldots$).

### How to Use

1. Launch the project in Visual Studio.
2. On the **Welcome Form**, select the number of unknowns in your system (e.g., 3) from the dropdown list.
3. Click the **«Next»** button to go to the data input form.
4. On the **Data Input Form**, fill in the fields:
    * in matrix $A$ — coefficients for unknowns for each equation;
    * in vector $B$ — free terms of equations.
5. Click the **«Solve»** button.
6. The result (values of $x_1, x_2, x_3$) will be displayed at the bottom of the form.
7. To solve a new system, click the **«Clear»** button and repeat steps 4–6.

### Technology Stack

* Programming language: C#
* Platform: .NET Framework
* GUI: Windows Forms (WinForms)
* Algorithm: Gauss elimination method for solving SLAE

### Build and Launch

**Prerequisites:**
* Windows operating system.
* .NET Framework version 4.5 or higher installed.
* Visual Studio 2019 or later.

**Build and launch:**
1. Open the solution file `kurovaya.sln` in Visual Studio.
2. Restore dependencies (NuGet) if required.
3. Build the project: **Build → Build Solution**.
4. Run the application: **Debug → Start Without Debugging**.

---

## License

This project is distributed under the MIT License. See the `LICENSE` file for details.
