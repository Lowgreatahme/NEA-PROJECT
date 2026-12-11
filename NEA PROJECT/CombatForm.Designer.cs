namespace NEA_PROJECT
{
    partial class CombatForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Combat_Button = new Button();
            Magic_Button = new Button();
            Items_Button = new Button();
            Act_Button = new Button();
            Display_Panel = new Panel();
            Floor_Label = new Label();
            EnemyName_Label = new Label();
            EnemyHP_Label = new Label();
            Player_MP_Label = new Label();
            BattleLog = new RichTextBox();
            Player_HP_Label = new Label();
            MoveToolTip = new ToolTip(components);
            SuspendLayout();
            // 
            // Combat_Button
            // 
            Combat_Button.Font = new Font("Papyrus", 12F);
            Combat_Button.Location = new Point(70, 429);
            Combat_Button.Name = "Combat_Button";
            Combat_Button.Size = new Size(125, 42);
            Combat_Button.TabIndex = 0;
            Combat_Button.Text = "Fight";
            Combat_Button.UseVisualStyleBackColor = true;
            Combat_Button.Click += Combat_Button_Click;
            // 
            // Magic_Button
            // 
            Magic_Button.Font = new Font("Papyrus", 12F);
            Magic_Button.Location = new Point(261, 429);
            Magic_Button.Name = "Magic_Button";
            Magic_Button.Size = new Size(125, 42);
            Magic_Button.TabIndex = 1;
            Magic_Button.Text = "Magic";
            Magic_Button.UseVisualStyleBackColor = true;
            Magic_Button.Click += Magic_Button_Click;
            // 
            // Items_Button
            // 
            Items_Button.Font = new Font("Papyrus", 12F);
            Items_Button.Location = new Point(453, 429);
            Items_Button.Name = "Items_Button";
            Items_Button.Size = new Size(125, 42);
            Items_Button.TabIndex = 2;
            Items_Button.Text = "Items";
            Items_Button.UseVisualStyleBackColor = true;
            // 
            // Act_Button
            // 
            Act_Button.Font = new Font("Papyrus", 12F);
            Act_Button.Location = new Point(662, 429);
            Act_Button.Name = "Act_Button";
            Act_Button.Size = new Size(125, 42);
            Act_Button.TabIndex = 3;
            Act_Button.Text = "Act";
            Act_Button.UseVisualStyleBackColor = true;
            Act_Button.Click += Act_Button_Click;
            // 
            // Display_Panel
            // 
            Display_Panel.Location = new Point(70, 429);
            Display_Panel.Name = "Display_Panel";
            Display_Panel.Size = new Size(717, 71);
            Display_Panel.TabIndex = 5;
            // 
            // Floor_Label
            // 
            Floor_Label.AutoSize = true;
            Floor_Label.Font = new Font("Viner Hand ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Floor_Label.Location = new Point(730, 9);
            Floor_Label.Name = "Floor_Label";
            Floor_Label.Size = new Size(166, 32);
            Floor_Label.TabIndex = 6;
            Floor_Label.Text = "Floor 1 / BOSS: X";
            // 
            // EnemyName_Label
            // 
            EnemyName_Label.AutoSize = true;
            EnemyName_Label.Font = new Font("Ink Free", 20F);
            EnemyName_Label.Location = new Point(12, 9);
            EnemyName_Label.Name = "EnemyName_Label";
            EnemyName_Label.Size = new Size(126, 42);
            EnemyName_Label.TabIndex = 7;
            EnemyName_Label.Text = "Enemy: ";
            // 
            // EnemyHP_Label
            // 
            EnemyHP_Label.AutoSize = true;
            EnemyHP_Label.Font = new Font("Segoe UI", 14F);
            EnemyHP_Label.Location = new Point(425, 88);
            EnemyHP_Label.Name = "EnemyHP_Label";
            EnemyHP_Label.Size = new Size(156, 32);
            EnemyHP_Label.TabIndex = 8;
            EnemyHP_Label.Text = "Enemy HP:  []";
            // 
            // Player_MP_Label
            // 
            Player_MP_Label.AutoSize = true;
            Player_MP_Label.Font = new Font("Segoe UI", 14F);
            Player_MP_Label.Location = new Point(79, 118);
            Player_MP_Label.Name = "Player_MP_Label";
            Player_MP_Label.Size = new Size(153, 32);
            Player_MP_Label.TabIndex = 9;
            Player_MP_Label.Text = "Player MP:  []";
            // 
            // BattleLog
            // 
            BattleLog.Location = new Point(122, 181);
            BattleLog.Name = "BattleLog";
            BattleLog.ReadOnly = true;
            BattleLog.Size = new Size(639, 214);
            BattleLog.TabIndex = 11;
            BattleLog.TabStop = false;
            BattleLog.Text = "BattleDisplay_Label";
            // 
            // Player_HP_Label
            // 
            Player_HP_Label.AutoSize = true;
            Player_HP_Label.Font = new Font("Segoe UI", 14F);
            Player_HP_Label.Location = new Point(79, 66);
            Player_HP_Label.Name = "Player_HP_Label";
            Player_HP_Label.Size = new Size(148, 32);
            Player_HP_Label.TabIndex = 14;
            Player_HP_Label.Text = "Player HP:  []";
            // 
            // CombatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(923, 559);
            Controls.Add(Player_HP_Label);
            Controls.Add(BattleLog);
            Controls.Add(Act_Button);
            Controls.Add(Items_Button);
            Controls.Add(Player_MP_Label);
            Controls.Add(Combat_Button);
            Controls.Add(EnemyHP_Label);
            Controls.Add(Magic_Button);
            Controls.Add(EnemyName_Label);
            Controls.Add(Floor_Label);
            Controls.Add(Display_Panel);
            Name = "CombatForm";
            Text = "CombatForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Combat_Button;
        private Button Magic_Button;
        private Button Items_Button;
        private Button Act_Button;
        private Panel Display_Panel;
        private Label Floor_Label;
        private Label EnemyName_Label;
        private Label EnemyHP_Label;
        private Label Player_MP_Label;
        private RichTextBox BattleLog;
        private Label Player_HP_Label;
        private ToolTip MoveToolTip;
    }
}