<a name='assembly'></a>
# Study.LabWork1

## Contents

- [ConsoleLogger](#T-Study-LabWork1-Features-Task2-Loggers-ConsoleLogger 'Study.LabWork1.Features.Task2.Loggers.ConsoleLogger')
  - [Log()](#M-Study-LabWork1-Features-Task2-Loggers-ConsoleLogger-Log-System-String- 'Study.LabWork1.Features.Task2.Loggers.ConsoleLogger.Log(System.String)')
- [FileLogger](#T-Study-LabWork1-Features-Task2-Loggers-FileLogger 'Study.LabWork1.Features.Task2.Loggers.FileLogger')
  - [#ctor(filePath)](#M-Study-LabWork1-Features-Task2-Loggers-FileLogger-#ctor-System-String- 'Study.LabWork1.Features.Task2.Loggers.FileLogger.#ctor(System.String)')
  - [FilePath](#P-Study-LabWork1-Features-Task2-Loggers-FileLogger-FilePath 'Study.LabWork1.Features.Task2.Loggers.FileLogger.FilePath')
  - [Log()](#M-Study-LabWork1-Features-Task2-Loggers-FileLogger-Log-System-String- 'Study.LabWork1.Features.Task2.Loggers.FileLogger.Log(System.String)')
- [ILogger](#T-Study-LabWork1-Features-Task2-Abstractions-ILogger 'Study.LabWork1.Features.Task2.Abstractions.ILogger')
  - [Log(message)](#M-Study-LabWork1-Features-Task2-Abstractions-ILogger-Log-System-String- 'Study.LabWork1.Features.Task2.Abstractions.ILogger.Log(System.String)')
- [IRunService](#T-Study-LabWork1-Shared-Abstractions-IRunService 'Study.LabWork1.Shared.Abstractions.IRunService')
  - [RunTask1()](#M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask1 'Study.LabWork1.Shared.Abstractions.IRunService.RunTask1')
  - [RunTask2()](#M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask2 'Study.LabWork1.Shared.Abstractions.IRunService.RunTask2')
  - [RunTask3()](#M-Study-LabWork1-Shared-Abstractions-IRunService-RunTask3 'Study.LabWork1.Shared.Abstractions.IRunService.RunTask3')
- [LoggerFactory](#T-Study-LabWork1-Features-Task2-LoggerFactory 'Study.LabWork1.Features.Task2.LoggerFactory')
  - [CreateLogger(loggerType,destination)](#M-Study-LabWork1-Features-Task2-LoggerFactory-CreateLogger-Study-LabWork1-Features-Task2-LoggerType,System-String- 'Study.LabWork1.Features.Task2.LoggerFactory.CreateLogger(Study.LabWork1.Features.Task2.LoggerType,System.String)')
- [LoggerType](#T-Study-LabWork1-Features-Task2-LoggerType 'Study.LabWork1.Features.Task2.LoggerType')
  - [Console](#F-Study-LabWork1-Features-Task2-LoggerType-Console 'Study.LabWork1.Features.Task2.LoggerType.Console')
  - [File](#F-Study-LabWork1-Features-Task2-LoggerType-File 'Study.LabWork1.Features.Task2.LoggerType.File')
  - [RemoteServer](#F-Study-LabWork1-Features-Task2-LoggerType-RemoteServer 'Study.LabWork1.Features.Task2.LoggerType.RemoteServer')
- [Program](#T-Study-LabWork1-Program 'Study.LabWork1.Program')
  - [RunTaskNumber](#F-Study-LabWork1-Program-RunTaskNumber 'Study.LabWork1.Program.RunTaskNumber')
  - [Main()](#M-Study-LabWork1-Program-Main 'Study.LabWork1.Program.Main')
- [RemoteServerLogger](#T-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger 'Study.LabWork1.Features.Task2.Loggers.RemoteServerLogger')
  - [#ctor(serverUrl)](#M-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-#ctor-System-String- 'Study.LabWork1.Features.Task2.Loggers.RemoteServerLogger.#ctor(System.String)')
  - [SentMessages](#P-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-SentMessages 'Study.LabWork1.Features.Task2.Loggers.RemoteServerLogger.SentMessages')
  - [ServerUrl](#P-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-ServerUrl 'Study.LabWork1.Features.Task2.Loggers.RemoteServerLogger.ServerUrl')
  - [Log()](#M-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-Log-System-String- 'Study.LabWork1.Features.Task2.Loggers.RemoteServerLogger.Log(System.String)')
- [RunService](#T-Study-LabWork1-Shared-Services-RunService 'Study.LabWork1.Shared.Services.RunService')
  - [RunTask1()](#M-Study-LabWork1-Shared-Services-RunService-RunTask1 'Study.LabWork1.Shared.Services.RunService.RunTask1')
  - [RunTask2()](#M-Study-LabWork1-Shared-Services-RunService-RunTask2 'Study.LabWork1.Shared.Services.RunService.RunTask2')
  - [RunTask3()](#M-Study-LabWork1-Shared-Services-RunService-RunTask3 'Study.LabWork1.Shared.Services.RunService.RunTask3')

<a name='T-Study-LabWork1-Features-Task2-Loggers-ConsoleLogger'></a>
## ConsoleLogger `type`

##### Namespace

Study.LabWork1.Features.Task2.Loggers

##### Summary

Логгер для записи сообщений в консоль.

<a name='M-Study-LabWork1-Features-Task2-Loggers-ConsoleLogger-Log-System-String-'></a>
### Log() `method`

##### Summary

*Inherit from parent.*

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork1-Features-Task2-Loggers-FileLogger'></a>
## FileLogger `type`

##### Namespace

Study.LabWork1.Features.Task2.Loggers

##### Summary

Логгер для записи сообщений в файл.

<a name='M-Study-LabWork1-Features-Task2-Loggers-FileLogger-#ctor-System-String-'></a>
### #ctor(filePath) `constructor`

##### Summary

Создаёт файловый логгер.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| filePath | [System.String](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.String 'System.String') | Путь к файлу логов. |

<a name='P-Study-LabWork1-Features-Task2-Loggers-FileLogger-FilePath'></a>
### FilePath `property`

##### Summary

Путь к файлу логов.

<a name='M-Study-LabWork1-Features-Task2-Loggers-FileLogger-Log-System-String-'></a>
### Log() `method`

##### Summary

*Inherit from parent.*

##### Parameters

This method has no parameters.

<a name='T-Study-LabWork1-Features-Task2-Abstractions-ILogger'></a>
## ILogger `type`

##### Namespace

Study.LabWork1.Features.Task2.Abstractions

##### Summary

Общий интерфейс логгера.

<a name='M-Study-LabWork1-Features-Task2-Abstractions-ILogger-Log-System-String-'></a>
### Log(message) `method`

##### Summary

Записывает сообщение в лог.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| message | [System.String](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.String 'System.String') | Сообщение для записи. |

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

<a name='T-Study-LabWork1-Features-Task2-LoggerFactory'></a>
## LoggerFactory `type`

##### Namespace

Study.LabWork1.Features.Task2

##### Summary

Фабрика для создания логгеров разных типов.

<a name='M-Study-LabWork1-Features-Task2-LoggerFactory-CreateLogger-Study-LabWork1-Features-Task2-LoggerType,System-String-'></a>
### CreateLogger(loggerType,destination) `method`

##### Summary

Создаёт логгер выбранного типа.

##### Returns

Экземпляр логгера.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| loggerType | [Study.LabWork1.Features.Task2.LoggerType](#T-Study-LabWork1-Features-Task2-LoggerType 'Study.LabWork1.Features.Task2.LoggerType') | Тип логгера. |
| destination | [System.String](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.String 'System.String') | Путь к файлу или адрес сервера для логгеров, которым нужен получатель. |

<a name='T-Study-LabWork1-Features-Task2-LoggerType'></a>
## LoggerType `type`

##### Namespace

Study.LabWork1.Features.Task2

##### Summary

Тип доступного логгера.

<a name='F-Study-LabWork1-Features-Task2-LoggerType-Console'></a>
### Console `constants`

##### Summary

Логгер для записи в консоль.

<a name='F-Study-LabWork1-Features-Task2-LoggerType-File'></a>
### File `constants`

##### Summary

Логгер для записи в файл.

<a name='F-Study-LabWork1-Features-Task2-LoggerType-RemoteServer'></a>
### RemoteServer `constants`

##### Summary

Логгер для отправки на удалённый сервер.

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

<a name='T-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger'></a>
## RemoteServerLogger `type`

##### Namespace

Study.LabWork1.Features.Task2.Loggers

##### Summary

Логгер, имитирующий отправку сообщений на удалённый сервер.

<a name='M-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-#ctor-System-String-'></a>
### #ctor(serverUrl) `constructor`

##### Summary

Создаёт логгер удалённого сервера.

##### Parameters

| Name | Type | Description |
| ---- | ---- | ----------- |
| serverUrl | [System.String](http://msdn.microsoft.com/query/dev14.query?appId=Dev14IDEF1&l=EN-US&k=k:System.String 'System.String') | Адрес удалённого сервера. |

<a name='P-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-SentMessages'></a>
### SentMessages `property`

##### Summary

Отправленные сообщения.

<a name='P-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-ServerUrl'></a>
### ServerUrl `property`

##### Summary

Адрес удалённого сервера.

<a name='M-Study-LabWork1-Features-Task2-Loggers-RemoteServerLogger-Log-System-String-'></a>
### Log() `method`

##### Summary

*Inherit from parent.*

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
