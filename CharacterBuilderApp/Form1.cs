using System;
using System.Windows.Forms;
using CharacterBuilderLib;

namespace CharacterBuilderApp
{
    public partial class Form1 : Form
    {
        private readonly CharacterDirector director = new CharacterDirector();
        private CharacterBuilder activeBuilder;

        private static readonly string[] StepDescriptions =
        {
            "1. Reset() — створення об'єкта GameCharacter та встановлення імені",
            "2. BuildClassAndLevel() — встановлення класу та рівня персонажа",
            "3. BuildStats() — розрахунок здоров'я (HP) та мани (MP)",
            "4. BuildWeapon() — екіпірування основної зброї",
            "5. BuildArmor() — екіпірування захисної броні",
            "6. BuildSkills() — додавання набору спеціальних навичок"
        };

        public Form1()
        {
            InitializeComponent();
            SelectBuilderFromRadio();
        }

        private CharacterBuilder CreateSelectedBuilder()
        {
            if (rbMage.Checked) return new MageBuilder();
            if (rbArcher.Checked) return new ArcherBuilder();
            return new WarriorBuilder();
        }

        private void SelectBuilderFromRadio()
        {
            stepTimer.Stop();
            activeBuilder = CreateSelectedBuilder();
            director.SetBuilder(activeBuilder);

            lblActiveBuilder.Text = $"Активний будівельник: {activeBuilder.BuilderTitle}";
            UpdateStepVisuals();
            AppendLog($"--- Обрано {activeBuilder.BuilderTitle}. Готово до покрокової побудови. ---");
        }

        private void UpdateStepVisuals()
        {
            int step = director.CurrentStep;
            prgSteps.Value = step;
            lblStepProgress.Text = $"Виконано кроків: {step} із {CharacterDirector.TotalSteps}";

            lstSteps.Items.Clear();
            for (int i = 0; i < StepDescriptions.Length; i++)
            {
                int stepNumber = i + 1;
                string prefix = stepNumber < step
                    ? "[Виконано] "
                    : (stepNumber == step ? ">> [Щойно] " : "[Очікує]   ");
                lstSteps.Items.Add(prefix + StepDescriptions[i]);
            }

            if (step > 0 && step <= lstSteps.Items.Count)
            {
                lstSteps.SelectedIndex = step - 1;
            }

            GameCharacter currentCharacter = activeBuilder?.GetCharacter();
            if (currentCharacter == null || step == 0)
            {
                txtCharacterCard.Text = "Об'єкт GameCharacter ще не створено.\r\nНатисніть «Наступний крок», щоб розпочати покрокову побудову.";
            }
            else
            {
                txtCharacterCard.Text = currentCharacter.GetCharacterCard();
            }

            btnNextStep.Enabled = !director.IsFinished;
        }

        private void AppendLog(string message)
        {
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.ScrollToCaret();
        }

        private void rbBuilder_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                SelectBuilderFromRadio();
            }
        }

        private void btnNextStep_Click(object sender, EventArgs e)
        {
            if (director.IsFinished) return;

            string stepLog = director.ExecuteNextStep(txtCustomName.Text);
            AppendLog(stepLog);
            UpdateStepVisuals();
        }

        private void btnAutoStep_Click(object sender, EventArgs e)
        {
            if (director.IsFinished)
            {
                SelectBuilderFromRadio();
            }

            AppendLog("Запущено автоматичне покрокове виконання (таймер 650 мс)...");
            stepTimer.Start();
        }

        private void stepTimer_Tick(object sender, EventArgs e)
        {
            if (director.IsFinished)
            {
                stepTimer.Stop();
                return;
            }

            string stepLog = director.ExecuteNextStep(txtCustomName.Text);
            AppendLog(stepLog);
            UpdateStepVisuals();

            if (director.IsFinished)
            {
                stepTimer.Stop();
            }
        }

        private void btnBuildFull_Click(object sender, EventArgs e)
        {
            stepTimer.Stop();
            activeBuilder = CreateSelectedBuilder();
            director.SetBuilder(activeBuilder);

            AppendLog($"=== Повна побудова через CharacterDirector ({activeBuilder.BuilderTitle}) ===");
            foreach (string logLine in director.ConstructFullCharacter(txtCustomName.Text))
            {
                AppendLog(logLine);
            }
            UpdateStepVisuals();
        }

        private void btnBuildBasic_Click(object sender, EventArgs e)
        {
            stepTimer.Stop();
            activeBuilder = CreateSelectedBuilder();
            director.SetBuilder(activeBuilder);

            AppendLog($"=== Скорочена побудова через CharacterDirector ({activeBuilder.BuilderTitle}) ===");
            foreach (string logLine in director.ConstructBasicCharacter(txtCustomName.Text))
            {
                AppendLog(logLine);
            }
            UpdateStepVisuals();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            SelectBuilderFromRadio();
        }
    }
}
