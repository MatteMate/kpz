# Tic Tac Toe

Класична гра «Хрестики-Нулики» з сучасним графічним інтерфейсом, грою проти комп'ютера з різними рівнями складності, та збереженням статистики.

## Функціональність

### Головне меню
- Почати гру
- Переглянути статистику
- Налаштування
- Вийти

### Ігровий екран
- Інтерактивне ігрове поле (3x3, 4x4, 5x5)
- Відображення ходів X та O з кольоровою індикацією
- Підсвічування виграшної комбінації
- Історія ходів в реальному часі
- Кнопки: «Нова гра», «Відмінити хід», «Налаштування», «Статистика»

### Гра проти комп'ютера
- **Easy** — комп'ютер робить випадкові ходи
- **Medium** — комп'ютер блокує виграшні ходи гравця та використовує свої шанси
- **Hard** — алгоритм Minimax з alpha-beta відсіканням для оптимальної гри

### Налаштування
- Імена гравців
- Тип 2-го гравця (людина / комп'ютер)
- Рівень складності AI
- Розмір поля
- Звук, анімації, темна тема

### Збереження даних
- JSON-файл для збереження історії ігор та статистики
- Автоматичне завантаження при запуску
- Можливість скидання статистики

## Запуск

```bash
cd Final/TicTacToe
dotnet run
```

Вимоги: .NET 8.0+ SDK, Windows (WinForms)

---

## Programming Principles

### 1. Single Responsibility Principle (SRP)
Кожен клас має єдину відповідальність:
- [`Board`](TicTacToe/Models/Board.cs) — лише логіка ігрового поля
- [`GameController`](TicTacToe/Logic/GameController.cs) — координація гри
- [`JsonStatsRepository`](TicTacToe/Data/StatsRepository.cs) — збереження даних
- [`GameForm`](TicTacToe/UI/GameForm.cs) — відображення ігрового інтерфейсу

### 2. Open/Closed Principle (OCP)
AI стратегії реалізують інтерфейс [`IAiStrategy`](TicTacToe/Patterns/Strategy/AiStrategies.cs) — можна додавати нові рівні складності без зміни існуючого коду.

### 3. Liskov Substitution Principle (LSP)
Всі AI стратегії (`EasyAiStrategy`, `MediumAiStrategy`, `HardAiStrategy`) можуть замінювати одна одну через спільний інтерфейс [`IAiStrategy`](TicTacToe/Patterns/Strategy/AiStrategies.cs).

### 4. Interface Segregation Principle (ISP)
Окремі інтерфейси для різних аспектів:
- [`IStatsRepository`](TicTacToe/Data/StatsRepository.cs) — тільки операції з даними
- [`IAiStrategy`](TicTacToe/Patterns/Strategy/AiStrategies.cs) — тільки обчислення ходу AI
- [`ICommand`](TicTacToe/Patterns/Command/MoveCommands.cs) — тільки Execute/Undo
- [`IGameObservable`](TicTacToe/Patterns/Observer/GameEvents.cs) — тільки підписка на події

### 5. Dependency Inversion Principle (DIP)
`GameController` залежить від абстракції `IStatsRepository`, а не від конкретної реалізації. Конкретна реалізація (`JsonStatsRepository`) інжектується через конструктор у [`Program.cs`](TicTacToe/Program.cs).

### 6. DRY (Don't Repeat Yourself)
Повторювана логіка створення гравців винесена у [`PlayerFactory`](TicTacToe/Patterns/Factory/PlayerFactory.cs). Створення кнопок у формах виконується через helper-методи (`CreateMenuButton`, `CreateControlButton`).

### 7. KISS (Keep It Simple, Stupid)
Прості та зрозумілі моделі даних: [`Position`](TicTacToe/Models/Enums.cs), [`Player`](TicTacToe/Models/Player.cs), [`GameRecord`](TicTacToe/Models/GameRecord.cs) — мінімум полів, максимум ясності.

### 8. YAGNI (You Aren't Gonna Need It)
Реалізований тільки необхідний функціонал. Наприклад, мережева гра та складні налаштування теми не реалізовані, оскільки не є частиною основних вимог.

---

## Design Patterns

### 1. Strategy Pattern
**Файли:** [`AiStrategies.cs`](TicTacToe/Patterns/Strategy/AiStrategies.cs)

Використовується для реалізації різних рівнів складності AI. Інтерфейс `IAiStrategy` визначає метод `GetMove()`, а конкретні стратегії (`EasyAiStrategy`, `MediumAiStrategy`, `HardAiStrategy`) реалізують різні алгоритми.

### 2. Observer Pattern
**Файли:** [`GameEvents.cs`](TicTacToe/Patterns/Observer/GameEvents.cs), [`GameController.cs`](TicTacToe/Logic/GameController.cs)

UI підписується на події (`MoveMade`, `GameOver`, `TurnChanged`, `UndoPerformed`) для оновлення інтерфейсу при зміні стану гри. Це забезпечує слабке зв'язування між логікою та UI.

### 3. Command Pattern
**Файли:** [`MoveCommands.cs`](TicTacToe/Patterns/Command/MoveCommands.cs)

Кожен хід гравця обгортається у команду `MakeMoveCommand` з методами `Execute()` та `Undo()`. `CommandHistory` зберігає стек команд для реалізації функції відміни ходу.

### 4. Singleton Pattern
**Файли:** [`GameSettings.cs`](TicTacToe/Patterns/Singleton/GameSettings.cs)

`GameSettings` забезпечує єдиний глобальний екземпляр налаштувань гри з потокобезпечною ініціалізацією через `Lazy<T>`.

### 5. Factory Pattern
**Файли:** [`PlayerFactory.cs`](TicTacToe/Patterns/Factory/PlayerFactory.cs)

`PlayerFactory` інкапсулює логіку створення гравців. `AiStrategyFactory` створює відповідну AI стратегію за рівнем складності.

---

## Refactoring Techniques

### 1. Extract Method
Великі методи розбиті на менші: `InitializeComponents()` у формах розділений на логічні блоки, `CheckResult()` використовує допоміжний `AllEqual()`.

### 2. Extract Class
Логіка гри відокремлена від UI: `Board` (модель), `GameController` (логіка), `GameForm` (UI) — замість одного монолітного класу.

### 3. Replace Conditional with Polymorphism
Замість `if-else` по типу складності AI, використовується поліморфізм через інтерфейс `IAiStrategy` та фабрику `AiStrategyFactory`.

### 4. Introduce Parameter Object
Замість передачі окремих `row` та `col`, використовується структура `Position` як єдиний параметр.

### 5. Encapsulate Field
Поля класів інкапсульовані через властивості з обмеженим доступом. Наприклад, `Board._cells` є `private`, доступ тільки через `GetCell()`/`SetCell()`.

### 6. Move Method
Логіка перевірки виграшу перенесена з контролера в клас `Board` (`CheckResult()`, `GetWinningPositions()`), де їй логічно місце.

### 7. Replace Magic Numbers with Constants
Кольори UI винесені в поля класу (`_xColor`, `_oColor`, `_winColor`), AI параметри визначені константами в `Minimax` (10 для виграшу).

### 8. Decompose Conditional
Складні умови в AI стратегіях розбиті на окремі методи: `FindWinningMove()` в `MediumAiStrategy`, `Minimax()` в `HardAiStrategy`.
