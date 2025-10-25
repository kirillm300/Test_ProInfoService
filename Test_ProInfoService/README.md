# Test_ProInfoService

Консольное приложение на **C# (.NET 8)** для проверки доступности веб-сайтов и MS SQL Server.  
Результаты сохраняются в файл (`JSON` или `XML`), а настройки — в конфигурационном файле `appsettings.json`.

---

## 🚀 Возможности

- ✅ Проверка доступности сайтов (HTTP-запрос)
- ✅ Проверка подключения к MS SQL Server
- ✅ Сохранение результатов в JSON-файл
- ✅ Расширяемая архитектура (`ICheck` → можно легко добавить новые проверки)
- ✅ Настройки выполняются **без изменения кода** (в `appsettings.json`)

---

## 🧱 Структура проекта

```
HealthCheckApp/
│
├── Program.cs
├── ICheck.cs
├── CheckResult.cs
├── URLCheck.cs
├── DbConnectionCheck.cs
├── appsettings.json
└── Test_ProInfoService.csproj
```

---

## ⚙️ Конфигурация (`appsettings.json`)

Файл `appsettings.json` хранит список сайтов, SQL-подключений и имя файла для вывода:

```json
{
  "Checks": {
    "WebSites": [
      "https://ya.ru",
    ],
    "SqlConnections": [
      "Server=DESKTOP-N8H84S5\\SQLEXPRESS;Database=TestHealthCheckDB;Trusted_Connection=True;TrustServerCertificate=True;"
    ]
  },
  "OutputFile": "check_result.json"
}
```

---

## 🔑 Подключение к MS SQL Server

### 🟢 Вариант 1 — Windows Authentication (по умолчанию)

Если в SQL Server используется проверка подлинности Windows,  
то используется подобная строка подключения:

```json
"Server=DESKTOP-N8H84S5\\SQLEXPRESS;Database=TestHealthCheckDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

- Приложение подключается под текущим Windows-пользователем.  
- Работает, если вы можете открыть базу через SSMS без логина и пароля.

---

### 🔵 Вариант 2 — SQL Server Authentication

Если включён вход по логину `sa` (или другому пользователю),  
используется подобная строка:

```json
"Server=DESKTOP-N8H84S5\\SQLEXPRESS;Database=TestHealthCheckDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
```

> ⚠️ В JSON двойной `\\` обязателен.  
> При использовании SQL Server Express сервер чаще всего называется `localhost\\SQLEXPRESS` или `(localdb)\\MSSQLLocalDB`.

---

## 🧰 Установка и запуск

### 1. Клонировать или распаковать проект
```bash
git clone https://github.com/yourusername/HealthCheckApp.git
cd HealthCheckApp
```

или просто распаковать архив с исходниками.

---

### 2. Установить зависимости (NuGet)
```bash
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.FileExtensions
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package System.Data.SqlClient
```

---

### 3. Собрать и запустить приложение
```bash
dotnet build
dotnet run
```

---

## 🧾 Пример вывода

```
WebSite: https://ya.ru - ✅ OK (StatusCode: 200)
SQL: Server=DESKTOP-N8H84S5\SQLEXPRESS;Database=TestHealthCheckDB;Trusted_Connection=True;TrustServerCertificate=True; - ✅ OK (Connection successful)

Результаты сохранены в check_result.json
```

---

## 📂 Пример `check_result.json`

```json
[
  {
    "Name": "WebSite: https://ya.ru",
    "Success": true,
    "Message": "StatusCode: 200",
    "CheckedAt": "2025-10-23T11:42:18.131Z"
  },
  {
    "Name": "SQL: Server=DESKTOP-N8H84S5\\SQLEXPRESS;Database=TestHealthCheckDB;",
    "Success": true,
    "Message": "Connection successful",
    "CheckedAt": "2025-10-23T11:42:20.305Z"
  }
]
```

---

## 🔧 Расширение функциональности

Архитектура построена по принципу **OCP (Open/Closed Principle)**.  
Чтобы добавить новую проверку (например, доступность TCP-порта или файла):

1. Создайте новый класс, реализующий интерфейс `ICheck`.
2. Добавьте новую проверку в `Program.cs`.
3. Добавьте параметры в `appsettings.json`.

Пример:
```csharp
public class FileExistsCheck : ICheck { ... }
```

---

## 🧩 Системные требования

- .NET 8 SDK  
- SQL Server (Express / Developer / LocalDB)  
- Windows 10+ или любая ОС, где доступен .NET 8

---

## 🧑‍💻 Автор

Матченя Кирилл Александрович
**Test_ProInfoService** — тестовое задание на C# (.NET)  
Разработано для демонстрации навыков работы с конфигурацией, сетевыми запросами и подключением к MS SQL Server.

---

**💬 Примечание:**  
Если при запуске возникает ошибка подключения к базе данных, проверьте:
- что служба SQL Server запущена;
- что имя сервера указано верно (`localhost`, `DESKTOP-...\\SQLEXPRESS`, `(localdb)\\MSSQLLocalDB`);
- и что выбран правильный тип аутентификации (Windows или SQL).
