namespace CorrompedorDeWord
{
    partial class CorrompedorDeWord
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
            PathWordOutput = new TextBox();
            FindPath = new Button();
            label1 = new Label();
            ConfigWord = new GroupBox();
            radioNullChar = new RadioButton();
            radioHollowWord = new RadioButton();
            radioRandomChar = new RadioButton();
            Execute = new Button();
            ConfigWord.SuspendLayout();
            SuspendLayout();
            // 
            // PathWordOutput
            // 
            PathWordOutput.Location = new Point(12, 30);
            PathWordOutput.Name = "PathWordOutput";
            PathWordOutput.Size = new Size(257, 25);
            PathWordOutput.TabIndex = 0;
            PathWordOutput.TextChanged += PathWordOutput_TextChanged;
            // 
            // FindPath
            // 
            FindPath.Location = new Point(275, 30);
            FindPath.Name = "FindPath";
            FindPath.Size = new Size(51, 25);
            FindPath.TabIndex = 1;
            FindPath.Text = "Find";
            FindPath.UseVisualStyleBackColor = true;
            FindPath.Click += FindPath_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(117, 18);
            label1.TabIndex = 2;
            label1.Text = "Path Word Output";
            // 
            // ConfigWord
            // 
            ConfigWord.Controls.Add(radioNullChar);
            ConfigWord.Controls.Add(radioHollowWord);
            ConfigWord.Controls.Add(radioRandomChar);
            ConfigWord.Location = new Point(12, 61);
            ConfigWord.Name = "ConfigWord";
            ConfigWord.Size = new Size(314, 107);
            ConfigWord.TabIndex = 4;
            ConfigWord.TabStop = false;
            ConfigWord.Text = "Config Word";
            // 
            // radioNullChar
            // 
            radioNullChar.AutoSize = true;
            radioNullChar.Checked = true;
            radioNullChar.Location = new Point(7, 80);
            radioNullChar.Name = "radioNullChar";
            radioNullChar.Size = new Size(121, 22);
            radioNullChar.TabIndex = 2;
            radioNullChar.TabStop = true;
            radioNullChar.Text = "Null Characters";
            radioNullChar.UseVisualStyleBackColor = true;
            // 
            // radioHollowWord
            // 
            radioHollowWord.AutoSize = true;
            radioHollowWord.Location = new Point(6, 52);
            radioHollowWord.Name = "radioHollowWord";
            radioHollowWord.Size = new Size(106, 22);
            radioHollowWord.TabIndex = 1;
            radioHollowWord.Text = "Hollow Word";
            radioHollowWord.UseVisualStyleBackColor = true;
            // 
            // radioRandomChar
            // 
            radioRandomChar.AutoSize = true;
            radioRandomChar.Location = new Point(6, 24);
            radioRandomChar.Name = "radioRandomChar";
            radioRandomChar.Size = new Size(142, 22);
            radioRandomChar.TabIndex = 0;
            radioRandomChar.Text = "Random Characters";
            radioRandomChar.UseVisualStyleBackColor = true;
            // 
            // Execute
            // 
            Execute.Location = new Point(12, 174);
            Execute.Name = "Execute";
            Execute.Size = new Size(314, 35);
            Execute.TabIndex = 6;
            Execute.Text = "Execute";
            Execute.UseVisualStyleBackColor = true;
            Execute.Click += Execute_Click;
            // 
            // CorrompedorDeWord
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(338, 216);
            Controls.Add(Execute);
            Controls.Add(ConfigWord);
            Controls.Add(label1);
            Controls.Add(FindPath);
            Controls.Add(PathWordOutput);
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "CorrompedorDeWord";
            ShowInTaskbar = false;
            Text = "Corrompedor de Word";
            ConfigWord.ResumeLayout(false);
            ConfigWord.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox PathWordOutput;
        private Button FindPath;
        private Label label1;
        private GroupBox ConfigWord;
        private RadioButton radioRandomChar;
        private RadioButton radioNullChar;
        private RadioButton radioHollowWord;
        private Button Execute;
    }
}
