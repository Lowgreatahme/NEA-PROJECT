namespace NEA_PROJECT
{
    partial class RunDisplay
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
            RunDisplay_Title_Label = new Label();
            Run_Info_Display_Label = new Label();
            SuspendLayout();
            // 
            // RunDisplay_Title_Label
            // 
            RunDisplay_Title_Label.AutoSize = true;
            RunDisplay_Title_Label.Font = new Font("Harrington", 20F);
            RunDisplay_Title_Label.Location = new Point(316, 36);
            RunDisplay_Title_Label.Name = "RunDisplay_Title_Label";
            RunDisplay_Title_Label.Size = new Size(161, 40);
            RunDisplay_Title_Label.TabIndex = 0;
            RunDisplay_Title_Label.Text = "THE END";
            // 
            // Run_Info_Display_Label
            // 
            Run_Info_Display_Label.AutoSize = true;
            Run_Info_Display_Label.Font = new Font("Viner Hand ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Run_Info_Display_Label.Location = new Point(154, 108);
            Run_Info_Display_Label.MaximumSize = new Size(50, 0);
            Run_Info_Display_Label.MinimumSize = new Size(500, 250);
            Run_Info_Display_Label.Name = "Run_Info_Display_Label";
            Run_Info_Display_Label.Size = new Size(500, 250);
            Run_Info_Display_Label.TabIndex = 1;
            Run_Info_Display_Label.Click += Run_Info_Display_Label_Click;
            // 
            // RunDisplay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Run_Info_Display_Label);
            Controls.Add(RunDisplay_Title_Label);
            Name = "RunDisplay";
            Text = "RunDisplay";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label RunDisplay_Title_Label;
        private Label Run_Info_Display_Label;
    }
}