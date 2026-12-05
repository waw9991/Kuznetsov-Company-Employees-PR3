# Практическая работа. Модуль управления компаниями и сотрудниками

**Выполнил:** Кузнецов Андрей Андреевич  
**Группа:** ИПс-21  
**Дисциплина:** Поддержка и тестирование программных модулей

Решение состоит из библиотеки `libCompEmp`, тестового проекта `libCompEmp.Tests` на xUnit и консольного приложения `CEConsole`. Все проекты нацелены на .NET 9.0. Библиотека хранит компании и сотрудников в памяти, фабрика назначает идентификаторы, а репозиторий выполняет операции через общий контекст.

## Сборка и запуск

Требуются .NET 9 SDK и Windows, PowerShell или совместимая консоль.

```powershell
dotnet restore libCompEmp.sln
dotnet build libCompEmp.sln -c Release
dotnet test libCompEmp.sln -c Release
dotnet run --project src/CEConsole/CEConsole.csproj
```

Для сбора покрытия:

```powershell
dotnet test libCompEmp.sln -c Release --collect:"XPlat Code Coverage"
```

## Структура

```text
src/libCompEmp/       модели, DTO, ApplicationContext, CEFactory, IRepository, Repository
src/CEConsole/        меню, ввод, форматирование вывода и запуск приложения
tests/libCompEmp.Tests/ xUnit-тесты моделей и операций репозитория
docs/                 сопроводительная записка и иллюстрации
```

Контекст хранит данные только во время текущего запуска. После закрытия приложения компании и сотрудники не сохраняются на диск.
