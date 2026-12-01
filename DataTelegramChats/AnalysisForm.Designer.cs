namespace DataTelegramChats
{
    partial class AnalysisForm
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
            acceptBut = new Button();
            cancelBut = new Button();
            groupBox1 = new GroupBox();
            checkedListBox1 = new CheckedListBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // acceptBut
            // 
            acceptBut.Location = new Point(12, 288);
            acceptBut.Name = "acceptBut";
            acceptBut.Size = new Size(312, 23);
            acceptBut.TabIndex = 0;
            acceptBut.Text = "Подтвердить";
            acceptBut.UseVisualStyleBackColor = true;
            acceptBut.Click += acceptBut_Click;
            // 
            // cancelBut
            // 
            cancelBut.Location = new Point(330, 288);
            cancelBut.Name = "cancelBut";
            cancelBut.Size = new Size(104, 23);
            cancelBut.TabIndex = 1;
            cancelBut.Text = "Отмена";
            cancelBut.UseVisualStyleBackColor = true;
            cancelBut.Click += cancelBut_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkedListBox1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(417, 270);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Выберите куда отправить сводку:";
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(6, 22);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(405, 238);
            checkedListBox1.TabIndex = 0;
            // 
            // AnalysisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(441, 320);
            Controls.Add(groupBox1);
            Controls.Add(cancelBut);
            Controls.Add(acceptBut);
            Name = "AnalysisForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Формирование сводки";
            Load += AnalysisForm_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button acceptBut;
        private Button cancelBut;
        private GroupBox groupBox1;
        private CheckedListBox checkedListBox1;
    }
}