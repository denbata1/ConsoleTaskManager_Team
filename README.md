# Console Task Manager (Екипен проект по Софтуерно инженерство)

Този проект покрива изискванията от заданието **"Console Task Manager (Работа по двама с GitHub)"**. fileciteturn0file0

## 👥 Екип и разпределение
- **Ученик A: Венелин**
  - Логика на задачите (TaskService)
  - Работа със списъци и валидация (частично)
- **Ученик B: Денислав**
  - Потребителски интерфейс (ConsoleUI)
  - Меню, визуализация, цветове
  - Работа с файл (FileStorage)

> Забележка: Има коментари в кода **[VENELIN]** и **[DENISLAV]** за яснота кой какво е правил.

## ✅ Функционалности
- ➕ Добавяне на задача (по подразбиране незавършена)
- 📋 Показване на всички задачи (номер, име, статус)
- ✅ Маркиране като завършена
- 🗑 Изтриване по номер
- 💾 Запис/зареждане от файл `tasks.txt`
- 🎨 Цветен интерфейс (жълто меню, зелено завършени, червено незавършени)
- 🔤 Сортиране:
  - по име (A–Z)
  - по статус (незавършени първо)

## 🧱 Технологии
- C# Console App
- .NET Framework **4.8**
- Visual Studio / MSBuild

## ▶ Стартиране
1. Отворете `ConsoleTaskManager_Team.sln` във Visual Studio.
2. Run / Start.

При първо стартиране `tasks.txt` ще се създаде автоматично в папката на програмата.

## 🧑‍💻 GitHub workflow (задължително)
1. Създайте repo и качете проекта (initial commit).
2. Всеки ученик работи в собствен branch:
   - `feature-venelin`
   - `feature-denislav`
3. Всеки прави минимум 3 commit-а (смислени съобщения).
4. Създайте Pull Request към `main`.
5. Другият прави review (коментар/одобрение).
6. Merge след approval.

### Примерни commit съобщения
**Венелин**
- `Add TaskService with add/complete/delete operations`
- `Implement sorting logic (by name, by status)`
- `Add validation helpers for task selection`

**Денислав**
- `Create ConsoleUI menu with colored output`
- `Implement file storage load/save to tasks.txt`
- `Wire Program entry point and UI loop`

## 📁 Структура
- `Models/TaskItem.cs`
- `Services/TaskService.cs`
- `Persistence/FileStorage.cs`
- `UI/ConsoleUI.cs`
- `Program.cs`
