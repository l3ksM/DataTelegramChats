namespace DataTelegramChats
{
    partial class AuthorizationForm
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
            CodeButton = new Button();
            NumberTextBox1 = new TextBox();
            CodeTextBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            EntryButton = new Button();
            SuspendLayout();
            // 
            // CodeButton
            // 
            CodeButton.Location = new Point(190, 37);
            CodeButton.Name = "CodeButton";
            CodeButton.Size = new Size(108, 26);
            CodeButton.TabIndex = 0;
            CodeButton.Text = "Получить код";
            CodeButton.UseVisualStyleBackColor = true;
            CodeButton.Click += CodeButton_Click;
            // 
            // NumberTextBox1
            // 
            NumberTextBox1.Cursor = Cursors.IBeam;
            NumberTextBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NumberTextBox1.Location = new Point(12, 30);
            NumberTextBox1.Name = "NumberTextBox1";
            NumberTextBox1.Size = new Size(163, 33);
            NumberTextBox1.TabIndex = 1;
            // 
            // CodeTextBox2
            // 
            CodeTextBox2.Enabled = false;
            CodeTextBox2.Location = new Point(12, 104);
            CodeTextBox2.Name = "CodeTextBox2";
            CodeTextBox2.Size = new Size(163, 23);
            CodeTextBox2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 3;
            label1.Text = "Номер телефона";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 86);
            label2.Name = "label2";
            label2.Size = new Size(27, 15);
            label2.TabIndex = 4;
            label2.Text = "Код";
            // 
            // EntryButton
            // 
            EntryButton.Enabled = false;
            EntryButton.Location = new Point(35, 133);
            EntryButton.Name = "EntryButton";
            EntryButton.Size = new Size(108, 26);
            EntryButton.TabIndex = 5;
            EntryButton.Text = "Войти";
            EntryButton.UseVisualStyleBackColor = true;
            EntryButton.Click += EntryButton_Click;
            // 
            // AuthorizationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(317, 180);
            Controls.Add(EntryButton);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CodeTextBox2);
            Controls.Add(NumberTextBox1);
            Controls.Add(CodeButton);
            Name = "AuthorizationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DataTelegramChats";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CodeButton;
        private TextBox NumberTextBox1;
        private TextBox CodeTextBox2;
        private Label label1;
        private Label label2;
        private Button EntryButton;
    }
}