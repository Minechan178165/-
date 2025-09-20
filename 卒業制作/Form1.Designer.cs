namespace 卒業制作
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
            dataGridView1 = new DataGridView();
            button_settingFile = new Button();
            label2 = new Label();
            CSV_textBox = new TextBox();
            button_CSV = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(970, 440);
            dataGridView1.TabIndex = 0;
            // 
            // button_settingFile
            // 
            button_settingFile.Location = new Point(492, 529);
            button_settingFile.Name = "button_settingFile";
            button_settingFile.Size = new Size(255, 58);
            button_settingFile.TabIndex = 3;
            button_settingFile.Text = "設定ファイルを編集する";
            button_settingFile.UseVisualStyleBackColor = true;
            button_settingFile.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 51);
            label2.Name = "label2";
            label2.Size = new Size(278, 25);
            label2.TabIndex = 4;
            label2.Text = "編集したいCSVをドラッグアンドドロップ";
            // 
            // CSV_textBox
            // 
            CSV_textBox.AllowDrop = true;
            CSV_textBox.Location = new Point(352, 45);
            CSV_textBox.Name = "CSV_textBox";
            CSV_textBox.Size = new Size(648, 31);
            CSV_textBox.TabIndex = 5;
            // 
            // button_CSV
            // 
            button_CSV.Location = new Point(753, 529);
            button_CSV.Name = "button_CSV";
            button_CSV.Size = new Size(255, 58);
            button_CSV.TabIndex = 6;
            button_CSV.Text = "CSVを編集する";
            button_CSV.UseVisualStyleBackColor = true;
            button_CSV.Click += button_CSV_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1046, 591);
            Controls.Add(button_CSV);
            Controls.Add(CSV_textBox);
            Controls.Add(label2);
            Controls.Add(button_settingFile);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button_settingFile;
        private Label label2;
        private TextBox CSV_textBox;
        private Button button_CSV;
    }
}
