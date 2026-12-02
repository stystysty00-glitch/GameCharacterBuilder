namespace CharacterBuilderApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpControls;
        private System.Windows.Forms.Label lblNamePrompt;
        private System.Windows.Forms.TextBox txtCustomName;
        private System.Windows.Forms.Label lblChooseBuilder;
        private System.Windows.Forms.RadioButton rbWarrior;
        private System.Windows.Forms.RadioButton rbMage;
        private System.Windows.Forms.RadioButton rbArcher;
        private System.Windows.Forms.Button btnNextStep;
        private System.Windows.Forms.Button btnAutoStep;
        private System.Windows.Forms.Button btnBuildFull;
        private System.Windows.Forms.Button btnBuildBasic;
        private System.Windows.Forms.Button btnReset;

        private System.Windows.Forms.GroupBox grpSteps;
        private System.Windows.Forms.Label lblActiveBuilder;
        private System.Windows.Forms.Label lblStepProgress;
        private System.Windows.Forms.ProgressBar prgSteps;
        private System.Windows.Forms.ListBox lstSteps;

        private System.Windows.Forms.GroupBox grpCharacterState;
        private System.Windows.Forms.TextBox txtCharacterCard;

        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.TextBox txtLog;

        private System.Windows.Forms.Timer stepTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpControls = new System.Windows.Forms.GroupBox();
            this.lblNamePrompt = new System.Windows.Forms.Label();
            this.txtCustomName = new System.Windows.Forms.TextBox();
            this.lblChooseBuilder = new System.Windows.Forms.Label();
            this.rbWarrior = new System.Windows.Forms.RadioButton();
            this.rbMage = new System.Windows.Forms.RadioButton();
            this.rbArcher = new System.Windows.Forms.RadioButton();
            this.btnNextStep = new System.Windows.Forms.Button();
            this.btnAutoStep = new System.Windows.Forms.Button();
            this.btnBuildFull = new System.Windows.Forms.Button();
            this.btnBuildBasic = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpSteps = new System.Windows.Forms.GroupBox();
            this.lblActiveBuilder = new System.Windows.Forms.Label();
            this.lblStepProgress = new System.Windows.Forms.Label();
            this.prgSteps = new System.Windows.Forms.ProgressBar();
            this.lstSteps = new System.Windows.Forms.ListBox();
            this.grpCharacterState = new System.Windows.Forms.GroupBox();
            this.txtCharacterCard = new System.Windows.Forms.TextBox();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.stepTimer = new System.Windows.Forms.Timer(this.components);
            this.grpControls.SuspendLayout();
            this.grpSteps.SuspendLayout();
            this.grpCharacterState.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            // grpControls
            this.grpControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.grpControls.Controls.Add(this.btnReset);
            this.grpControls.Controls.Add(this.btnBuildBasic);
            this.grpControls.Controls.Add(this.btnBuildFull);
            this.grpControls.Controls.Add(this.btnAutoStep);
            this.grpControls.Controls.Add(this.btnNextStep);
            this.grpControls.Controls.Add(this.rbArcher);
            this.grpControls.Controls.Add(this.rbMage);
            this.grpControls.Controls.Add(this.rbWarrior);
            this.grpControls.Controls.Add(this.lblChooseBuilder);
            this.grpControls.Controls.Add(this.txtCustomName);
            this.grpControls.Controls.Add(this.lblNamePrompt);
            this.grpControls.Location = new System.Drawing.Point(12, 12);
            this.grpControls.Name = "grpControls";
            this.grpControls.Size = new System.Drawing.Size(275, 536);
            this.grpControls.TabIndex = 0;
            this.grpControls.TabStop = false;
            this.grpControls.Text = "Керування Директором та Будівельником";

            // lblNamePrompt
            this.lblNamePrompt.AutoSize = true;
            this.lblNamePrompt.Location = new System.Drawing.Point(14, 28);
            this.lblNamePrompt.Size = new System.Drawing.Size(186, 15);
            this.lblNamePrompt.Text = "Ім'я персонажа (необов'язково):";

            // txtCustomName
            this.txtCustomName.Location = new System.Drawing.Point(14, 48);
            this.txtCustomName.PlaceholderText = "За замовчуванням від класу";
            this.txtCustomName.Size = new System.Drawing.Size(246, 23);
            this.txtCustomName.TabIndex = 0;

            // lblChooseBuilder
            this.lblChooseBuilder.AutoSize = true;
            this.lblChooseBuilder.Location = new System.Drawing.Point(14, 86);
            this.lblChooseBuilder.Size = new System.Drawing.Size(185, 15);
            this.lblChooseBuilder.Text = "Оберіть конкретний Builder:";

            // rbWarrior
            this.rbWarrior.AutoSize = true;
            this.rbWarrior.Checked = true;
            this.rbWarrior.Location = new System.Drawing.Point(16, 110);
            this.rbWarrior.Size = new System.Drawing.Size(175, 19);
            this.rbWarrior.TabIndex = 1;
            this.rbWarrior.TabStop = true;
            this.rbWarrior.Text = "1. Воїн (WarriorBuilder)";
            this.rbWarrior.UseVisualStyleBackColor = true;
            this.rbWarrior.CheckedChanged += new System.EventHandler(this.rbBuilder_CheckedChanged);

            // rbMage
            this.rbMage.AutoSize = true;
            this.rbMage.Location = new System.Drawing.Point(16, 136);
            this.rbMage.Size = new System.Drawing.Size(166, 19);
            this.rbMage.TabIndex = 2;
            this.rbMage.Text = "2. Маг (MageBuilder)";
            this.rbMage.UseVisualStyleBackColor = true;
            this.rbMage.CheckedChanged += new System.EventHandler(this.rbBuilder_CheckedChanged);

            // rbArcher
            this.rbArcher.AutoSize = true;
            this.rbArcher.Location = new System.Drawing.Point(16, 162);
            this.rbArcher.Size = new System.Drawing.Size(188, 19);
            this.rbArcher.TabIndex = 3;
            this.rbArcher.Text = "3. Лучник (ArcherBuilder)";
            this.rbArcher.UseVisualStyleBackColor = true;
            this.rbArcher.CheckedChanged += new System.EventHandler(this.rbBuilder_CheckedChanged);

            // btnNextStep
            this.btnNextStep.Location = new System.Drawing.Point(14, 206);
            this.btnNextStep.Size = new System.Drawing.Size(246, 36);
            this.btnNextStep.TabIndex = 4;
            this.btnNextStep.Text = "Наступний крок побудови (+1 крок)";
            this.btnNextStep.UseVisualStyleBackColor = true;
            this.btnNextStep.Click += new System.EventHandler(this.btnNextStep_Click);

            // btnAutoStep
            this.btnAutoStep.Location = new System.Drawing.Point(14, 250);
            this.btnAutoStep.Size = new System.Drawing.Size(246, 34);
            this.btnAutoStep.TabIndex = 5;
            this.btnAutoStep.Text = "Автопокрокове виконання (таймер)";
            this.btnAutoStep.UseVisualStyleBackColor = true;
            this.btnAutoStep.Click += new System.EventHandler(this.btnAutoStep_Click);

            // btnBuildFull
            this.btnBuildFull.Location = new System.Drawing.Point(14, 306);
            this.btnBuildFull.Size = new System.Drawing.Size(246, 34);
            this.btnBuildFull.TabIndex = 6;
            this.btnBuildFull.Text = "Побудувати одразу (усі 6 кроків)";
            this.btnBuildFull.UseVisualStyleBackColor = true;
            this.btnBuildFull.Click += new System.EventHandler(this.btnBuildFull_Click);

            // btnBuildBasic
            this.btnBuildBasic.Location = new System.Drawing.Point(14, 348);
            this.btnBuildBasic.Size = new System.Drawing.Size(246, 34);
            this.btnBuildBasic.TabIndex = 7;
            this.btnBuildBasic.Text = "Базова збірка (без броні й навичок)";
            this.btnBuildBasic.UseVisualStyleBackColor = true;
            this.btnBuildBasic.Click += new System.EventHandler(this.btnBuildBasic_Click);

            // btnReset
            this.btnReset.Location = new System.Drawing.Point(14, 404);
            this.btnReset.Size = new System.Drawing.Size(246, 32);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Скинути побудову (Крок 0)";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // grpSteps
            this.grpSteps.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSteps.Controls.Add(this.lstSteps);
            this.grpSteps.Controls.Add(this.prgSteps);
            this.grpSteps.Controls.Add(this.lblStepProgress);
            this.grpSteps.Controls.Add(this.lblActiveBuilder);
            this.grpSteps.Location = new System.Drawing.Point(295, 12);
            this.grpSteps.Size = new System.Drawing.Size(653, 195);
            this.grpSteps.TabIndex = 1;
            this.grpSteps.TabStop = false;
            this.grpSteps.Text = "Покрокове виконання патерну Будівельник (Director -> Builder)";

            // lblActiveBuilder
            this.lblActiveBuilder.AutoSize = true;
            this.lblActiveBuilder.Location = new System.Drawing.Point(14, 24);
            this.lblActiveBuilder.Size = new System.Drawing.Size(160, 15);
            this.lblActiveBuilder.Text = "Активний будівельник:";

            // lblStepProgress
            this.lblStepProgress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStepProgress.Location = new System.Drawing.Point(445, 24);
            this.lblStepProgress.Size = new System.Drawing.Size(194, 15);
            this.lblStepProgress.Text = "Виконано кроків: 0 із 6";
            this.lblStepProgress.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // prgSteps
            this.prgSteps.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.prgSteps.Location = new System.Drawing.Point(14, 46);
            this.prgSteps.Maximum = 6;
            this.prgSteps.Size = new System.Drawing.Size(625, 20);
            this.prgSteps.Step = 1;

            // lstSteps
            this.lstSteps.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lstSteps.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstSteps.FormattingEnabled = true;
            this.lstSteps.ItemHeight = 14;
            this.lstSteps.Location = new System.Drawing.Point(14, 74);
            this.lstSteps.Size = new System.Drawing.Size(625, 102);
            this.lstSteps.TabIndex = 0;

            // grpCharacterState
            this.grpCharacterState.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCharacterState.Controls.Add(this.txtCharacterCard);
            this.grpCharacterState.Location = new System.Drawing.Point(295, 214);
            this.grpCharacterState.Size = new System.Drawing.Size(653, 168);
            this.grpCharacterState.TabIndex = 2;
            this.grpCharacterState.TabStop = false;
            this.grpCharacterState.Text = "Поточний стан об'єкта персонажа (GameCharacter)";

            // txtCharacterCard
            this.txtCharacterCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCharacterCard.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtCharacterCard.Location = new System.Drawing.Point(14, 24);
            this.txtCharacterCard.Multiline = true;
            this.txtCharacterCard.ReadOnly = true;
            this.txtCharacterCard.Size = new System.Drawing.Size(625, 132);
            this.txtCharacterCard.TabIndex = 0;

            // grpLog
            this.grpLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Location = new System.Drawing.Point(295, 389);
            this.grpLog.Size = new System.Drawing.Size(653, 159);
            this.grpLog.TabIndex = 3;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Журнал викликів методів патерну";

            // txtLog
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.Location = new System.Drawing.Point(14, 24);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(625, 123);
            this.txtLog.TabIndex = 0;

            // stepTimer
            this.stepTimer.Interval = 650;
            this.stepTimer.Tick += new System.EventHandler(this.stepTimer_Tick);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 560);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpCharacterState);
            this.Controls.Add(this.grpSteps);
            this.Controls.Add(this.grpControls);
            this.MinimumSize = new System.Drawing.Size(920, 560);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Створення персонажа гри — Патерн «Будівельник» (Builder)";
            this.grpControls.ResumeLayout(false);
            this.grpControls.PerformLayout();
            this.grpSteps.ResumeLayout(false);
            this.grpSteps.PerformLayout();
            this.grpCharacterState.ResumeLayout(false);
            this.grpCharacterState.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
