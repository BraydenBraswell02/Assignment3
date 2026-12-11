namespace Assignment3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PlayerNames = new ComboBox();
            SecondTeamListBox = new ListBox();
            FirstTeamListBox = new ListBox();
            RestartButton = new Button();
            SecondTeamAddButton = new Button();
            FirstTeamRemoveButton = new Button();
            SecondTeamRemoveButton = new Button();
            FirstTeamAddButton = new Button();
            PlayerNamesLabel = new Label();
            FirstTeamLabel = new Label();
            SecondTeamLabel = new Label();
            SuspendLayout();
            // 
            // PlayerNames
            // 
            PlayerNames.DropDownStyle = ComboBoxStyle.Simple;
            PlayerNames.FormattingEnabled = true;
            PlayerNames.Location = new Point(155, 92);
            PlayerNames.Name = "PlayerNames";
            PlayerNames.Size = new Size(157, 150);
            PlayerNames.TabIndex = 0;
            PlayerNames.SelectedIndexChanged += PlayerNames_SelectedIndexChanged;
            PlayerNames.KeyDown += PlayerNames_KeyDown;
            // 
            // SecondTeamListBox
            // 
            SecondTeamListBox.FormattingEnabled = true;
            SecondTeamListBox.Location = new Point(278, 328);
            SecondTeamListBox.Name = "SecondTeamListBox";
            SecondTeamListBox.Size = new Size(120, 94);
            SecondTeamListBox.TabIndex = 1;
            // 
            // FirstTeamListBox
            // 
            FirstTeamListBox.FormattingEnabled = true;
            FirstTeamListBox.Location = new Point(66, 328);
            FirstTeamListBox.Name = "FirstTeamListBox";
            FirstTeamListBox.Size = new Size(120, 94);
            FirstTeamListBox.TabIndex = 2;
            // 
            // RestartButton
            // 
            RestartButton.Location = new Point(196, 247);
            RestartButton.Name = "RestartButton";
            RestartButton.Size = new Size(75, 23);
            RestartButton.TabIndex = 3;
            RestartButton.Text = "Restart";
            RestartButton.UseVisualStyleBackColor = true;
            RestartButton.Click += RestartButton_Click;
            // 
            // SecondTeamAddButton
            // 
            SecondTeamAddButton.Location = new Point(305, 428);
            SecondTeamAddButton.Name = "SecondTeamAddButton";
            SecondTeamAddButton.Size = new Size(75, 23);
            SecondTeamAddButton.TabIndex = 4;
            SecondTeamAddButton.Text = "Add";
            SecondTeamAddButton.UseVisualStyleBackColor = true;
            SecondTeamAddButton.Click += SecondTeamAddButton_Click;
            // 
            // FirstTeamRemoveButton
            // 
            FirstTeamRemoveButton.Location = new Point(88, 457);
            FirstTeamRemoveButton.Name = "FirstTeamRemoveButton";
            FirstTeamRemoveButton.Size = new Size(75, 23);
            FirstTeamRemoveButton.TabIndex = 5;
            FirstTeamRemoveButton.Text = "Remove";
            FirstTeamRemoveButton.UseVisualStyleBackColor = true;
            FirstTeamRemoveButton.Click += FirstTeamRemoveButton_Click;
            // 
            // SecondTeamRemoveButton
            // 
            SecondTeamRemoveButton.Location = new Point(305, 457);
            SecondTeamRemoveButton.Name = "SecondTeamRemoveButton";
            SecondTeamRemoveButton.Size = new Size(75, 23);
            SecondTeamRemoveButton.TabIndex = 6;
            SecondTeamRemoveButton.Text = "Remove";
            SecondTeamRemoveButton.UseVisualStyleBackColor = true;
            SecondTeamRemoveButton.Click += SecondTeamRemoveButton_Click;
            // 
            // FirstTeamAddButton
            // 
            FirstTeamAddButton.Location = new Point(88, 428);
            FirstTeamAddButton.Name = "FirstTeamAddButton";
            FirstTeamAddButton.Size = new Size(75, 23);
            FirstTeamAddButton.TabIndex = 7;
            FirstTeamAddButton.Text = "Add";
            FirstTeamAddButton.UseVisualStyleBackColor = true;
            FirstTeamAddButton.Click += FirstTeamAddButton_Click;
            // 
            // PlayerNamesLabel
            // 
            PlayerNamesLabel.AutoSize = true;
            PlayerNamesLabel.Location = new Point(196, 74);
            PlayerNamesLabel.Name = "PlayerNamesLabel";
            PlayerNamesLabel.Size = new Size(79, 15);
            PlayerNamesLabel.TabIndex = 8;
            PlayerNamesLabel.Text = "Player Names";
            // 
            // FirstTeamLabel
            // 
            FirstTeamLabel.AutoSize = true;
            FirstTeamLabel.Location = new Point(103, 310);
            FirstTeamLabel.Name = "FirstTeamLabel";
            FirstTeamLabel.Size = new Size(60, 15);
            FirstTeamLabel.TabIndex = 9;
            FirstTeamLabel.Text = "First Team";
            // 
            // SecondTeamLabel
            // 
            SecondTeamLabel.AutoSize = true;
            SecondTeamLabel.Location = new Point(305, 310);
            SecondTeamLabel.Name = "SecondTeamLabel";
            SecondTeamLabel.Size = new Size(77, 15);
            SecondTeamLabel.TabIndex = 10;
            SecondTeamLabel.Text = "Second Team";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 561);
            Controls.Add(SecondTeamLabel);
            Controls.Add(FirstTeamLabel);
            Controls.Add(PlayerNamesLabel);
            Controls.Add(FirstTeamAddButton);
            Controls.Add(SecondTeamRemoveButton);
            Controls.Add(FirstTeamRemoveButton);
            Controls.Add(SecondTeamAddButton);
            Controls.Add(RestartButton);
            Controls.Add(FirstTeamListBox);
            Controls.Add(SecondTeamListBox);
            Controls.Add(PlayerNames);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox PlayerNames;
        private ListBox SecondTeamListBox;
        private ListBox FirstTeamListBox;
        private Button RestartButton;
        private Button SecondTeamAddButton;
        private Button FirstTeamRemoveButton;
        private Button SecondTeamRemoveButton;
        private Button FirstTeamAddButton;
        private Label PlayerNamesLabel;
        private Label FirstTeamLabel;
        private Label SecondTeamLabel;
    }
}
