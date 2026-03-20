namespace DataTelegramChats
{
    partial class _2FAForm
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
            okButton = new Button();
            cancelBut = new Button();
            label1 = new Label();
            passwordTextBox = new TextBox();
            SuspendLayout();
            // 
            // okButton
            // 
            okButton.Location = new Point(12, 150);
            okButton.Name = "okButton";
            okButton.Size = new Size(185, 23);
            okButton.TabIndex = 0;
            okButton.Text = "Вход";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelBut
            // 
            cancelBut.Location = new Point(218, 150);
            cancelBut.Name = "cancelBut";
            cancelBut.Size = new Size(102, 23);
            cancelBut.TabIndex = 1;
            cancelBut.Text = "Отмена";
            cancelBut.UseVisualStyleBackColor = true;
            cancelBut.Click += cancelBut_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(236, 30);
            label1.TabIndex = 2;
            label1.Text = "Требуется ввод пароля 2FA. \r\nВведите пароль в соответствующее поле.";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(12, 71);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Size = new Size(236, 23);
            passwordTextBox.TabIndex = 3;
            // 
            // _2FAForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(332, 179);
            Controls.Add(passwordTextBox);
            Controls.Add(label1);
            Controls.Add(cancelBut);
            Controls.Add(okButton);
            FormBorderStyle = FormBorderStyle.None;
            Name = "_2FAForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Облачный пароль";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button okButton;
        private Button cancelBut;
        private Label label1;
        private TextBox passwordTextBox;
    }
}