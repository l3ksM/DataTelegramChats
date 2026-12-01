namespace DataTelegramChats
{
    partial class MainForm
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
            checkedListBox1 = new CheckedListBox();
            saveButton = new Button();
            checkedListBox2 = new CheckedListBox();
            label1 = new Label();
            label2 = new Label();
            exitBut = new Button();
            analysisBut = new Button();
            statusLabel = new Label();
            SuspendLayout();
            // 
            // checkedListBox1
            // 
            checkedListBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(12, 42);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(353, 172);
            checkedListBox1.TabIndex = 0;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(12, 220);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(776, 30);
            saveButton.TabIndex = 1;
            saveButton.Text = "Сохранить историю";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // checkedListBox2
            // 
            checkedListBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            checkedListBox2.FormattingEnabled = true;
            checkedListBox2.Location = new Point(442, 42);
            checkedListBox2.Name = "checkedListBox2";
            checkedListBox2.Size = new Size(346, 172);
            checkedListBox2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 3;
            label1.Text = "Каналы/группы";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(442, 24);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 4;
            label2.Text = "Личные сообщения";
            // 
            // exitBut
            // 
            exitBut.Location = new Point(713, 415);
            exitBut.Name = "exitBut";
            exitBut.Size = new Size(75, 23);
            exitBut.TabIndex = 5;
            exitBut.Text = "Выход";
            exitBut.UseVisualStyleBackColor = true;
            exitBut.Click += exitBut_Click;
            // 
            // analysisBut
            // 
            analysisBut.Location = new Point(12, 271);
            analysisBut.Name = "analysisBut";
            analysisBut.Size = new Size(776, 30);
            analysisBut.TabIndex = 6;
            analysisBut.Text = "Получить сводку за последние 24 часа";
            analysisBut.UseVisualStyleBackColor = true;
            analysisBut.Click += analysisBut_Click;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(12, 352);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(38, 15);
            statusLabel.TabIndex = 7;
            statusLabel.Text = "label3";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusLabel);
            Controls.Add(analysisBut);
            Controls.Add(exitBut);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(checkedListBox2);
            Controls.Add(saveButton);
            Controls.Add(checkedListBox1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DataTelegramChats";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox checkedListBox1;
        private Button saveButton;
        private CheckedListBox checkedListBox2;
        private Label label1;
        private Label label2;
        private Button exitBut;
        private Button analysisBut;
        private Label statusLabel;
    }
}