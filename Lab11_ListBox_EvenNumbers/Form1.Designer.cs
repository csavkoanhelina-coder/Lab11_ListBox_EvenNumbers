namespace Lab11_ListBox_EvenNumbers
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
            groupBoxList = new GroupBox();
            listBoxNumbers = new ListBox();
            buttonCalculate = new Button();
            groupBoxResult = new GroupBox();
            labelResult = new Label();
            labelInfo = new Label();
            groupBoxList.SuspendLayout();
            groupBoxResult.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxList
            // 
            groupBoxList.Controls.Add(listBoxNumbers);
            groupBoxList.Location = new Point(20, 20);
            groupBoxList.Name = "groupBoxList";
            groupBoxList.Size = new Size(250, 200);
            groupBoxList.TabIndex = 0;
            groupBoxList.TabStop = false;
            groupBoxList.Text = "Виберіть рядок з числами:";
            // 
            // listBoxNumbers
            // 
            listBoxNumbers.FormattingEnabled = true;
            listBoxNumbers.Items.AddRange(new object[] { "12 5 8 23 44 7 16 9", "2 4 6 8 10 11 13 15", "1 3 5 7 9 11 13", "100 200 300 400 500", "10 20 30 40 50 51 52" });
            listBoxNumbers.Location = new Point(10, 25);
            listBoxNumbers.Name = "listBoxNumbers";
            listBoxNumbers.Size = new Size(150, 104);
            listBoxNumbers.TabIndex = 0;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(20, 240);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(250, 40);
            buttonCalculate.TabIndex = 1;
            buttonCalculate.Text = "Підрахувати парні числа";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // groupBoxResult
            // 
            groupBoxResult.Controls.Add(labelResult);
            groupBoxResult.Location = new Point(20, 300);
            groupBoxResult.Name = "groupBoxResult";
            groupBoxResult.Size = new Size(250, 80);
            groupBoxResult.TabIndex = 2;
            groupBoxResult.TabStop = false;
            groupBoxResult.Text = "Результат:";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.BorderStyle = BorderStyle.FixedSingle;
            labelResult.Location = new Point(10, 25);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(147, 22);
            labelResult.TabIndex = 0;
            labelResult.Text = "(тут буде результат)";
            labelResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(300, 30);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(238, 40);
            labelInfo.TabIndex = 3;
            labelInfo.Text = "Оберіть рядок зі списку ліворуч, \r\nнатисніть кнопку";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 403);
            Controls.Add(labelInfo);
            Controls.Add(groupBoxResult);
            Controls.Add(buttonCalculate);
            Controls.Add(groupBoxList);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лаб. роб. №11. Підрахунок парних чисел";
            groupBoxList.ResumeLayout(false);
            groupBoxResult.ResumeLayout(false);
            groupBoxResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxList;
        private ListBox listBoxNumbers;
        private Button buttonCalculate;
        private GroupBox groupBoxResult;
        private Label labelResult;
        private Label labelInfo;
    }
}
