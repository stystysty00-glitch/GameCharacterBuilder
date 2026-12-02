# Створення персонажа гри — Патерн проєктування «Будівельник» (Builder, C# / .NET)

Навчальний проєкт мовою **C#**, який демонструє реалізацію породжувального патерну **«Будівельник» (Builder)** із наочною **покроковою візуалізацією** процесу конструювання складного об'єкта — ігрового персонажа (`GameCharacter`).

Класи патерну організовані в окрему DLL-бібліотеку **`CharacterBuilderLib`**, а візуальний інтерфейс реалізовано на стандартних елементах **Windows Forms (`CharacterBuilderApp`)**.

---

## Діаграма класів UML

![Діаграма класів патерну Будівельник](Діаграма_класів_Будівельник.png)

---

## Архітектура патерну (`CharacterBuilderLib.dll`)

1. **`GameCharacter` (`Product`)** — складний об'єкт персонажа гри, який містить:
   - `Name` (ім'я);
   - `CharacterClass` (клас: Воїн, Маг, Лучник);
   - `Level` (рівень);
   - `Weapon` (зброя);
   - `Armor` (броня);
   - `Health` (здоров'я);
   - `Mana` (мана);
   - `Skills` (набір навичок).
2. **`CharacterBuilder` (`Builder`)** — абстрактний клас будівельника з методами етапів побудови:
   - `Reset(customName)` -> `BuildClassAndLevel()` -> `BuildStats()` -> `BuildWeapon()` -> `BuildArmor()` -> `BuildSkills()` -> `GetCharacter()`.
3. **`WarriorBuilder`, `MageBuilder`, `ArcherBuilder` (`ConcreteBuilder`)** — конкретні будівельники, що налаштовують характеристики, екіпірування та навички для відповідного класу героя.
4. **`CharacterDirector` (`Director`)** — керує порядком виклику кроків побудови: підтримує покрокове виконання (`ExecuteNextStep`), повну збірку (`ConstructFullCharacter`) та базову збірку без броні й навичок (`ConstructBasicCharacter`).

---

## Як запустити проєкт

```bash
dotnet build GameCharacterBuilder.sln
dotnet run --project CharacterBuilderApp/CharacterBuilderApp.csproj
```
