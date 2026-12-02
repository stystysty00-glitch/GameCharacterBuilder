namespace CharacterBuilderLib
{
    /// <summary>
    /// Абстрактний будівельник (Builder): визначає кроки створення ігрового персонажа.
    /// </summary>
    public abstract class CharacterBuilder
    {
        protected GameCharacter character;
        public string BuilderTitle { get; protected set; }

        public virtual string Reset(string customName)
        {
            character = new GameCharacter();
            character.Name = string.IsNullOrWhiteSpace(customName) ? GetDefaultName() : customName.Trim();
            return $"Створено новий об'єкт GameCharacter. Задано ім'я: «{character.Name}».";
        }

        protected abstract string GetDefaultName();

        public abstract string BuildClassAndLevel();
        public abstract string BuildStats();
        public abstract string BuildWeapon();
        public abstract string BuildArmor();
        public abstract string BuildSkills();

        public GameCharacter GetCharacter()
        {
            return character;
        }
    }
}
