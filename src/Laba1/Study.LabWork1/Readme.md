<a name='assembly'></a>
# Study.LabWork1

## Contents

- [IRunService](#T-Study-LabWork1-Shared-Abstractions-IRunService 'Study.LabWork1.Shared.Abstractions.IRunService')
  - [RunTask1()](#M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask1 'Study.LabWork1.Shared.Abstractions.IRunService.RunTask1')
  - [RunTask2()](#M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask2 'Study.LabWork1.Shared.Abstractions.IRunService.RunTask2')
  - [RunTask3()](#M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask3 'Study.LabWork1.Shared.Abstractions.IRunService.RunTask3')
- [Program](#T-Study-LabWork1-Program 'Study.LabWork1.Program')
  - [RunTaskNumber](#F-Study-LabWork1-Program-RunTaskNumber 'Study.LabWork1.Program.RunTaskNumber')
  - [Main()](#M-Study-LabWork1-Program-Main 'Study.LabWork1.Program.Main')
- [RationalNumber](#T-Study-LabWork1-Features-Task1-RationalNumber 'Study.LabWork1.Features.Task1.RationalNumber')
  - [#ctor(numerator,denominator)](#M-Study-LabWork1-Features-Task1-RationalNumber-#ctor-System-Int64,System-Int64- 'Study.LabWork1.Features.Task1.RationalNumber.#ctor(System.Int64,System.Int64)')
  - [Denominator](#P-Study-LabWork1-Features-Task1-RationalNumber-Denominator 'Study.LabWork1.Features.Task1.RationalNumber.Denominator')
  - [Numerator](#P-Study-LabWork1-Features-Task1-RationalNumber-Numerator 'Study.LabWork1.Features.Task1.RationalNumber.Numerator')
  - [CompareTo(other)](#M-Study-LabWork1-Features-Task1-RationalNumber-CompareTo-Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.CompareTo(Study.LabWork1.Features.Task1.RationalNumber)')
  - [Equals(other)](#M-Study-LabWork1-Features-Task1-RationalNumber-Equals-Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.Equals(Study.LabWork1.Features.Task1.RationalNumber)')
  - [Equals(obj)](#M-Study-LabWork1-Features-Task1-RationalNumber-Equals-System-Object- 'Study.LabWork1.Features.Task1.RationalNumber.Equals(System.Object)')
  - [GetHashCode()](#M-Study-LabWork1-Features-Task1-RationalNumber-GetHashCode 'Study.LabWork1.Features.Task1.RationalNumber.GetHashCode')
  - [ToString()](#M-Study-LabWork1-Features-Task1-RationalNumber-ToString 'Study.LabWork1.Features.Task1.RationalNumber.ToString')
  - [op_Addition()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_Addition-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_Addition(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_Division()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_Division-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_Division(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_Equality()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_Equality-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_Equality(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_GreaterThan()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_GreaterThan-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_GreaterThan(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_GreaterThanOrEqual()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_GreaterThanOrEqual-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_GreaterThanOrEqual(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_Inequality()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_Inequality-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_Inequality(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_LessThan()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_LessThan-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_LessThan(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_LessThanOrEqual()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_LessThanOrEqual-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_LessThanOrEqual(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_Multiply()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_Multiply-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_Multiply(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_Subtraction()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_Subtraction-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_Subtraction(Study.LabWork1.Features.Task1.RationalNumber,Study.LabWork1.Features.Task1.RationalNumber)')
  - [op_UnaryNegation()](#M-Study-LabWork1-Features-Task1-RationalNumber-op_UnaryNegation-Study-LabWork1-Features-Task1-RationalNumber- 'Study.LabWork1.Features.Task1.RationalNumber.op_UnaryNegation(Study.LabWork1.Features.Task1.RationalNumber)')
- [RunService](#T-Study-LabWork1-Shared-Services-RunService 'Study.LabWork1.Shared.Services.RunService')
  - [RunTask1()](#M-Study-LabWork1-Shared-Services-RunService-RunTask1 'Study.LabWork1.Shared.Services.RunService.RunTask1')
  - [RunTask2()](#M-Study-LabWork1-Shared-Services-RunService-RunTask2 'Study.LabWork1.Shared.Services.RunService.RunTask2')
  - [RunTask3()](#M-Study-LabWork1-Shared-Services-RunService-RunTask3 'Study.LabWork1.Shared.Services.RunService.RunTask3')

<a name='T-Study-LabWork1-Shared-Abstractions-IRunService'></a>
## IRunService `type`

##### Namespace

Study.LabWork1.Shared.Abstractions

##### Summary

Интерфейс для реализации заданий Л/Р

<a name='M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask1'></a>
### RunTask1() `method`

##### Summary

Запуск выполнения задания 1

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask2'></a>
### RunTask2() `method`

##### Summary

Запуск выполнения задания 2

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask3'></a>
### RunTask3() `method`

##### Summary

Запуск выполнения задания 3

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork1-Program'></a>
## Program `type`

##### Namespace

Study.LabWork1

##### Summary

Начальная точка входа

<a name='F-Study-LabWork1-Program-RunTaskNumber'></a>
### RunTaskNumber `constants`

##### Summary

Номер выполняемой задачи

<a name='M-Study-LabWork1-Program-Main'></a>
### Main() `method`

##### Summary

Старт программы

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork1-Features-Task1-RationalNumber'></a>
## RationalNumber `type`

##### Namespace

Study.LabWork1.Features.Task1

##### Summary

Рациональное число в виде несократимой дроби.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-#ctor-System-Int64,System-Int64-'></a>
### #ctor(numerator,denominator) `constructor`

##### Summary

Создает рациональное число и приводит дробь к нормальной форме.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| numerator | [System.Int64](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Int64 'System.Int64') | Числитель дроби. |
| denominator | [System.Int64](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Int64 'System.Int64') | Знаменатель дроби. |

##### Exceptions

| Name | Description |
| ---- | ----------- |
| [System.DivideByZeroException](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.DivideByZeroException 'System.DivideByZeroException') | Знаменатель равен нулю. |

<a name='P-Study-LabWork1-Features-Task1-RationalNumber-Denominator'></a>
### Denominator `property`

##### Summary

Знаменатель дроби.

<a name='P-Study-LabWork1-Features-Task1-RationalNumber-Numerator'></a>
### Numerator `property`

##### Summary

Числитель дроби.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-CompareTo-Study-LabWork1-Features-Task1-RationalNumber-'></a>
### CompareTo(other) `method`

##### Summary

Сравнивает текущее рациональное число с другим.

##### Returns

Отрицательное число, ноль или положительное число согласно результату сравнения.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| other | [Study.LabWork1.Features.Task1.RationalNumber](#T-Study-LabWork1-Features-Task1-RationalNumber 'Study.LabWork1.Features.Task1.RationalNumber') | Рациональное число для сравнения. |

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-Equals-Study-LabWork1-Features-Task1-RationalNumber-'></a>
### Equals(other) `method`

##### Summary

Проверяет равенство текущего рационального числа с другим.

##### Returns

True, если рациональные числа равны.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| other | [Study.LabWork1.Features.Task1.RationalNumber](#T-Study-LabWork1-Features-Task1-RationalNumber 'Study.LabWork1.Features.Task1.RationalNumber') | Рациональное число для сравнения. |

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-Equals-System-Object-'></a>
### Equals(obj) `method`

##### Summary

Проверяет равенство текущего рационального числа с объектом.

##### Returns

True, если объект является равным рациональным числом.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| obj | [System.Object](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.Object 'System.Object') | Объект для сравнения. |

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-GetHashCode'></a>
### GetHashCode() `method`

##### Summary

Возвращает хэш-код рационального числа.

##### Returns

Хэш-код нормализованных числителя и знаменателя.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-ToString'></a>
### ToString() `method`

##### Summary

Возвращает строковое представление дроби.

##### Returns

Строка в формате "числитель/знаменатель" или целое число.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_Addition-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_Addition() `method`

##### Summary

Складывает два рациональных числа.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_Division-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_Division() `method`

##### Summary

Делит первое рациональное число на второе.

##### Parameters

This method has no parameters.

##### Exceptions

| Name | Description |
| ---- | ----------- |
| [System.DivideByZeroException](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.DivideByZeroException 'System.DivideByZeroException') | Второе число равно нулю. |

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_Equality-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_Equality() `method`

##### Summary

Проверяет равенство двух рациональных чисел.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_GreaterThan-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_GreaterThan() `method`

##### Summary

Проверяет, что первое рациональное число больше второго.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_GreaterThanOrEqual-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_GreaterThanOrEqual() `method`

##### Summary

Проверяет, что первое рациональное число больше или равно второму.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_Inequality-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_Inequality() `method`

##### Summary

Проверяет неравенство двух рациональных чисел.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_LessThan-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_LessThan() `method`

##### Summary

Проверяет, что первое рациональное число меньше второго.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_LessThanOrEqual-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_LessThanOrEqual() `method`

##### Summary

Проверяет, что первое рациональное число меньше или равно второму.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_Multiply-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_Multiply() `method`

##### Summary

Умножает два рациональных числа.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_Subtraction-Study-LabWork1-Features-Task1-RationalNumber,Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_Subtraction() `method`

##### Summary

Вычитает второе рациональное число из первого.

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Features-Task1-RationalNumber-op_UnaryNegation-Study-LabWork1-Features-Task1-RationalNumber-'></a>
### op_UnaryNegation() `method`

##### Summary

Меняет знак рационального числа.

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork1-Shared-Services-RunService'></a>
## RunService `type`

##### Namespace

Study.LabWork1.Shared.Services

##### Summary

Реализация заданий Л/Р

<a name='M-Study-LabWork1-Shared-Services-RunService-RunTask1'></a>
### RunTask1() `method`

##### Summary

Задание 1

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Shared-Services-RunService-RunTask2'></a>
### RunTask2() `method`

##### Summary

Задание 2

##### Parameters

This method has no parameters.

<a name='M-Study-LabWork1-Shared-Services-RunService-RunTask3'></a>
### RunTask3() `method`

##### Summary

Задание 3

##### Parameters

This method has no parameters.
