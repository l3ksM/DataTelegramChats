namespace DataTelegramChats
{
    partial class ExportForm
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
            JSONRadioButton = new RadioButton();
            TextRadioButton = new RadioButton();
            DataBaseRadioButton = new RadioButton();
            label2 = new Label();
            limitComboBox = new ComboBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // acceptBut
            // 
            acceptBut.Location = new Point(5, 190);
            acceptBut.Name = "acceptBut";
            acceptBut.Size = new Size(312, 23);
            acceptBut.TabIndex = 0;
            acceptBut.Text = "Подтвердить";
            acceptBut.UseVisualStyleBackColor = true;
            acceptBut.Click += acceptBut_Click;
            // 
            // cancelBut
            // 
            cancelBut.Location = new Point(323, 190);
            cancelBut.Name = "cancelBut";
            cancelBut.Size = new Size(104, 23);
            cancelBut.TabIndex = 1;
            cancelBut.Text = "Отмена";
            cancelBut.UseVisualStyleBackColor = true;
            cancelBut.Click += cancelBut_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(JSONRadioButton);
            groupBox1.Controls.Add(TextRadioButton);
            groupBox1.Controls.Add(DataBaseRadioButton);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(limitComboBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(5, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(422, 172);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Информация об экспорте";
            // 
            // JSONRadioButton
            // 
            JSONRadioButton.AutoSize = true;
            JSONRadioButton.Location = new Point(345, 136);
            JSONRadioButton.Name = "JSONRadioButton";
            JSONRadioButton.Size = new Size(58, 19);
            JSONRadioButton.TabIndex = 5;
            JSONRadioButton.TabStop = true;
            JSONRadioButton.Text = "*JSON";
            JSONRadioButton.UseVisualStyleBackColor = true;
            // 
            // TextRadioButton
            // 
            TextRadioButton.AutoSize = true;
            TextRadioButton.Location = new Point(197, 136);
            TextRadioButton.Name = "TextRadioButton";
            TextRadioButton.Size = new Size(115, 19);
            TextRadioButton.TabIndex = 4;
            TextRadioButton.TabStop = true;
            TextRadioButton.Text = "Текстовый файл";
            TextRadioButton.UseVisualStyleBackColor = true;
            // 
            // DataBaseRadioButton
            // 
            DataBaseRadioButton.AutoSize = true;
            DataBaseRadioButton.Location = new Point(21, 136);
            DataBaseRadioButton.Name = "DataBaseRadioButton";
            DataBaseRadioButton.Size = new Size(137, 19);
            DataBaseRadioButton.TabIndex = 3;
            DataBaseRadioButton.TabStop = true;
            DataBaseRadioButton.Text = "База данных MS SQL";
            DataBaseRadioButton.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 100);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 2;
            label2.Text = "Формат сохранения";
            // 
            // limitComboBox
            // 
            limitComboBox.Cursor = Cursors.Hand;
            limitComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            limitComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            limitComboBox.FormattingEnabled = true;
            limitComboBox.Items.AddRange(new object[] { "50", "100", "200", "500", "1000" });
            limitComboBox.Location = new Point(13, 58);
            limitComboBox.Name = "limitComboBox";
            limitComboBox.Size = new Size(229, 29);
            limitComboBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(7, 30);
            label1.Name = "label1";
            label1.Size = new Size(376, 25);
            label1.TabIndex = 0;
            label1.Text = "Выберите сколько сообщений сохранить:";
            // 
            // ExportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(439, 225);
            Controls.Add(groupBox1);
            Controls.Add(cancelBut);
            Controls.Add(acceptBut);
            Name = "ExportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Экспорт";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button acceptBut;
        private Button cancelBut;
        private GroupBox groupBox1;
        private Label label1;
        private ComboBox limitComboBox;
        private RadioButton DataBaseRadioButton;
        private Label label2;
        private RadioButton JSONRadioButton;
        private RadioButton TextRadioButton;
    }
}