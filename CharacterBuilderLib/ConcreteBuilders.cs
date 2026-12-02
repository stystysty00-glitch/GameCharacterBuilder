using System.Collections.Generic;

namespace CharacterBuilderLib
{
    /// <summary>
    /// Конкретний будівельник 1: створює персонажа класу Воїн.
    /// </summary>
    public class WarriorBuilder : CharacterBuilder
    {
        public WarriorBuilder()
        {
            BuilderTitle = "Будівельник Воїна (WarriorBuilder)";
        }

        protected override string GetDefaultName() => "Торвальд";

        public override string BuildClassAndLevel()
        {
            character.CharacterClass = "Воїн";
            character.Level = 10;
            return $"Задано клас «{character.CharacterClass}» та початковий рівень {character.Level}.";
        }

        public override string BuildStats()
        {
            character.Health = 260;
            character.Mana = 40;
            return $"Розраховано характеристики: Здоров'я = {character.Health}, Мана = {character.Mana}.";
        }

        public override string BuildWeapon()
        {
            character.Weapon = "Дворучний сталевий меч";
            return $"Екіпіровано зброю: «{character.Weapon}».";
        }

        public override string BuildArmor()
        {
            character.Armor = "Важкі латні обладунки";
            return $"Екіпіровано броню: «{character.Armor}».";
        }

        public override string BuildSkills()
        {
            character.Skills = new List<string>
            {
                "Потужний випад",
                "Захисна стійка",
                "Бойовий клич"
            };
            return $"Додано набір навичок: {character.GetSkillsText()}.";
        }
    }

    /// <summary>
    /// Конкретний будівельник 2: створює персонажа класу Маг.
    /// </summary>
    public class MageBuilder : CharacterBuilder
    {
        public MageBuilder()
        {
            BuilderTitle = "Будівельник Мага (MageBuilder)";
        }

        protected override string GetDefaultName() => "Еліандра";

        public override string BuildClassAndLevel()
        {
            character.CharacterClass = "Маг";
            character.Level = 10;
            return $"Задано клас «{character.CharacterClass}» та початковий рівень {character.Level}.";
        }

        public override string BuildStats()
        {
            character.Health = 115;
            character.Mana = 320;
            return $"Розраховано характеристики: Здоров'я = {character.Health}, Мана = {character.Mana}.";
        }

        public override string BuildWeapon()
        {
            character.Weapon = "Кристалічний посох архімага";
            return $"Екіпіровано зброю: «{character.Weapon}».";
        }

        public override string BuildArmor()
        {
            character.Armor = "Мантія зоряного ткача";
            return $"Екіпіровано броню: «{character.Armor}».";
        }

        public override string BuildSkills()
        {
            character.Skills = new List<string>
            {
                "Вогняна куля",
                "Крижаний бар'єр",
                "Телепортація"
            };
            return $"Додано набір навичок: {character.GetSkillsText()}.";
        }
    }

    /// <summary>
    /// Конкретний будівельник 3: створює персонажа класу Лучник.
    /// </summary>
    public class ArcherBuilder : CharacterBuilder
    {
        public ArcherBuilder()
        {
            BuilderTitle = "Будівельник Лучника (ArcherBuilder)";
        }

        protected override string GetDefaultName() => "Леголас";

        public override string BuildClassAndLevel()
        {
            character.CharacterClass = "Лучник";
            character.Level = 10;
            return $"Задано клас «{character.CharacterClass}» та початковий рівень {character.Level}.";
        }

        public override string BuildStats()
        {
            character.Health = 170;
            character.Mana = 120;
            return $"Розраховано характеристики: Здоров'я = {character.Health}, Мана = {character.Mana}.";
        }

        public override string BuildWeapon()
        {
            character.Weapon = "Ельфійський композитний лук";
            return $"Екіпіровано зброю: «{character.Weapon}».";
        }

        public override string BuildArmor()
        {
            character.Armor = "Легка шкіряна кіраса";
            return $"Екіпіровано броню: «{character.Armor}».";
        }

        public override string BuildSkills()
        {
            character.Skills = new List<string>
            {
                "Прицільний постріл",
                "Злива стріл",
                "Маскування в тіні"
            };
            return $"Додано набір навичок: {character.GetSkillsText()}.";
        }
    }
}
