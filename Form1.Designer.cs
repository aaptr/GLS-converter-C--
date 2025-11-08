namespace GLC_converter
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
            label1 = new Label();
            label2 = new Label();
            txtInputFile = new TextBox();
            txtOutputFolder = new TextBox();
            btnSelectInput = new Button();
            btnSelectOutput = new Button();
            btnStart = new Button();
            btnShowFile = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(50, 50);
            label1.Margin = new Padding(3);
            label1.Name = "label1";
            label1.Size = new Size(141, 19);
            label1.TabIndex = 0;
            label1.Text = "Исходный CSV файл:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(50, 101);
            label2.Name = "label2";
            label2.Size = new Size(170, 20);
            label2.TabIndex = 1;
            label2.Text = "Папка для сохранения:";
            // 
            // txtInputFile
            // 
            txtInputFile.Font = new Font("Segoe UI", 11F);
            txtInputFile.Location = new Point(250, 42);
            txtInputFile.Name = "txtInputFile";
            txtInputFile.ReadOnly = true;
            txtInputFile.Size = new Size(350, 27);
            txtInputFile.TabIndex = 2;
            // 
            // txtOutputFolder
            // 
            txtOutputFolder.Font = new Font("Segoe UI", 11F);
            txtOutputFolder.Location = new Point(250, 94);
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.Size = new Size(350, 27);
            txtOutputFolder.TabIndex = 3;
            // 
            // btnSelectInput
            // 
            btnSelectInput.Font = new Font("Segoe UI", 11F);
            btnSelectInput.Location = new Point(606, 42);
            btnSelectInput.Name = "btnSelectInput";
            btnSelectInput.Size = new Size(100, 27);
            btnSelectInput.TabIndex = 4;
            btnSelectInput.Text = "Выбрать...";
            btnSelectInput.UseVisualStyleBackColor = true;
            btnSelectInput.Click += btnSelectInput_Click;
            // 
            // btnSelectOutput
            // 
            btnSelectOutput.Font = new Font("Segoe UI", 11F);
            btnSelectOutput.Location = new Point(606, 94);
            btnSelectOutput.Name = "btnSelectOutput";
            btnSelectOutput.Size = new Size(100, 27);
            btnSelectOutput.TabIndex = 5;
            btnSelectOutput.Text = "Выбрать...";
            btnSelectOutput.UseVisualStyleBackColor = true;
            btnSelectOutput.Click += btnSelectOutput_Click;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Green;
            btnStart.FlatAppearance.BorderColor = Color.Green;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnStart.ForeColor = Color.White;
            btnStart.ImageAlign = ContentAlignment.MiddleRight;
            btnStart.Location = new Point(50, 176);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(656, 40);
            btnStart.TabIndex = 6;
            btnStart.Text = "Старт";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnShowFile
            // 
            btnShowFile.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnShowFile.Location = new Point(50, 234);
            btnShowFile.Name = "btnShowFile";
            btnShowFile.Size = new Size(656, 40);
            btnShowFile.TabIndex = 7;
            btnShowFile.Text = "Показать файл";
            btnShowFile.UseVisualStyleBackColor = true;
            btnShowFile.Visible = false;
            btnShowFile.Click += btnShowFile_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(771, 305);
            Controls.Add(btnShowFile);
            Controls.Add(btnStart);
            Controls.Add(btnSelectOutput);
            Controls.Add(btnSelectInput);
            Controls.Add(txtOutputFolder);
            Controls.Add(txtInputFile);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "GLC csv --->xlsx converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtInputFile;
        private TextBox txtOutputFolder;
        private Button btnSelectInput;
        private Button btnSelectOutput;
        private Button btnStart;
        private Button btnShowFile;
    }
}
