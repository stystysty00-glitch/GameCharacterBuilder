using System.Collections.Generic;
using System.Text;

namespace CharacterBuilderLib
{
    /// <summary>
    /// Продукт (Product): складний об'єкт ігрового персонажа, який конструюється покроково.
    /// Містить: ім'я, клас, рівень, зброю, броню, здоров'я, ману та набір навичок.
    /// </summary>
    public class GameCharacter
    {
        public string Name { get; set; }
        public string CharacterClass { get; set; }
        public int Level { get; set; }
        public string Weapon { get; set; }
        public string Armor { get; set; }
        public int Health { get; set; }
        public int Mana { get; set; }
        public List<string> Skills { get; set; } = new List<string>();

        public string GetSkillsText()
        {
            return Skills != null && Skills.Count > 0
                ? string.Join(", ", Skills)
                : "— (ще не додано)";
        }

        public string GetCharacterCard()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Ім'я персонажа : {(string.IsNullOrWhiteSpace(Name) ? "— (ще не задано)" : Name)}");
            sb.AppendLine($"Клас           : {(string.IsNullOrWhiteSpace(CharacterClass) ? "— (ще не задано)" : CharacterClass)}");
            sb.AppendLine($"Рівень         : {(Level > 0 ? Level.ToString() : "— (ще не задано)")}");
            sb.AppendLine($"Здоров'я (HP)  : {(Health > 0 ? Health.ToString() : "— (ще не задано)")}");
            sb.AppendLine($"Мана (MP)      : {(Mana > 0 || !string.IsNullOrWhiteSpace(CharacterClass) ? Mana.ToString() : "— (ще не задано)")}");
            sb.AppendLine($"Зброя          : {(string.IsNullOrWhiteSpace(Weapon) ? "— (ще не задано)" : Weapon)}");
            sb.AppendLine($"Броня          : {(string.IsNullOrWhiteSpace(Armor) ? "— (ще не задано)" : Armor)}");
            sb.Append($"Набір навичок  : {GetSkillsText()}");
            return sb.ToString();
        }
    }
}
