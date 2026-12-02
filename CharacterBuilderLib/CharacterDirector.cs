using System;
using System.Collections.Generic;

namespace CharacterBuilderLib
{
    /// <summary>
    /// Директор (Director): керує послідовністю кроків побудови персонажа.
    /// Підтримує як покрокове виконання (для візуалізації етапів патерну), так і повну побудову одразу.
    /// </summary>
    public class CharacterDirector
    {
        private CharacterBuilder builder;

        public const int TotalSteps = 6;
        public int CurrentStep { get; private set; }
        public bool IsFinished => CurrentStep >= TotalSteps;

        public void SetBuilder(CharacterBuilder newBuilder)
        {
            builder = newBuilder ?? throw new ArgumentNullException(nameof(newBuilder));
            ResetProgress();
        }

        public void ResetProgress()
        {
            CurrentStep = 0;
        }

        /// <summary>
        /// Виконує рівно один черговий крок побудови персонажа та повертає текстовий опис виконаної дії.
        /// </summary>
        public string ExecuteNextStep(string customName)
        {
            if (builder == null)
                throw new InvalidOperationException("Спочатку призначте будівельника (SetBuilder).");

            if (IsFinished)
                return "Побудову персонажа вже повністю завершено (виконано всі 6 кроків).";

            CurrentStep++;

            string details = CurrentStep switch
            {
                1 => $"[Крок 1/{TotalSteps}] Reset() -> {builder.Reset(customName)}",
                2 => $"[Крок 2/{TotalSteps}] BuildClassAndLevel() -> {builder.BuildClassAndLevel()}",
                3 => $"[Крок 3/{TotalSteps}] BuildStats() -> {builder.BuildStats()}",
                4 => $"[Крок 4/{TotalSteps}] BuildWeapon() -> {builder.BuildWeapon()}",
                5 => $"[Крок 5/{TotalSteps}] BuildArmor() -> {builder.BuildArmor()}",
                6 => $"[Крок 6/{TotalSteps}] BuildSkills() -> {builder.BuildSkills()} (Побудову завершено!)",
                _ => string.Empty
            };

            return details;
        }

        /// <summary>
        /// Виконує усі кроки побудови повного персонажа за один виклик.
        /// </summary>
        public List<string> ConstructFullCharacter(string customName)
        {
            ResetProgress();
            var logs = new List<string>();
            while (!IsFinished)
            {
                logs.Add(ExecuteNextStep(customName));
            }
            return logs;
        }

        /// <summary>
        /// Альтернативна конфігурація Директора: створює базового персонажа без броні та спецнавичок.
        /// </summary>
        public List<string> ConstructBasicCharacter(string customName)
        {
            if (builder == null)
                throw new InvalidOperationException("Спочатку призначте будівельника (SetBuilder).");

            var logs = new List<string>
            {
                $"[Базова збірка 1/4] Reset() -> {builder.Reset(customName)}",
                $"[Базова збірка 2/4] BuildClassAndLevel() -> {builder.BuildClassAndLevel()}",
                $"[Базова збірка 3/4] BuildStats() -> {builder.BuildStats()}",
                $"[Базова збірка 4/4] BuildWeapon() -> {builder.BuildWeapon()} (Без броні та навичок)"
            };
            CurrentStep = TotalSteps;
            return logs;
        }
    }
}
