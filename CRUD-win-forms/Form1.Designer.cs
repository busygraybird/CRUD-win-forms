namespace CRUD_win_forms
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
            studentsGridView = new DataGridView();
            label1 = new Label();
            firstName = new TextBox();
            lastName = new TextBox();
            label2 = new Label();
            serialNumber = new TextBox();
            label3 = new Label();
            label4 = new Label();
            birthDate = new DateTimePicker();
            label5 = new Label();
            saveStudentButton = new Button();
            addStudentButton = new Button();
            label6 = new Label();
            createStudentBirthDate = new DateTimePicker();
            label7 = new Label();
            createStudentLastName = new TextBox();
            label9 = new Label();
            createStudentFirstName = new TextBox();
            label10 = new Label();
            deleteButton = new Button();
            ((System.ComponentModel.ISupportInitialize)studentsGridView).BeginInit();
            SuspendLayout();
            // 
            // studentsGridView
            // 
            studentsGridView.AllowUserToAddRows = false;
            studentsGridView.AllowUserToDeleteRows = false;
            studentsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentsGridView.Location = new Point(25, 24);
            studentsGridView.Name = "studentsGridView";
            studentsGridView.ReadOnly = true;
            studentsGridView.RowHeadersWidth = 62;
            studentsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            studentsGridView.Size = new Size(617, 541);
            studentsGridView.TabIndex = 0;
            studentsGridView.CellClick += studentsGridView_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(662, 118);
            label1.Name = "label1";
            label1.Size = new Size(47, 25);
            label1.TabIndex = 1;
            label1.Text = "Имя";
            // 
            // firstName
            // 
            firstName.Location = new Point(807, 112);
            firstName.Name = "firstName";
            firstName.Size = new Size(301, 31);
            firstName.TabIndex = 2;
            // 
            // lastName
            // 
            lastName.Location = new Point(807, 149);
            lastName.Name = "lastName";
            lastName.Size = new Size(301, 31);
            lastName.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(662, 155);
            label2.Name = "label2";
            label2.Size = new Size(85, 25);
            label2.TabIndex = 3;
            label2.Text = "Фамилия";
            // 
            // serialNumber
            // 
            serialNumber.CausesValidation = false;
            serialNumber.Location = new Point(807, 75);
            serialNumber.Name = "serialNumber";
            serialNumber.ReadOnly = true;
            serialNumber.Size = new Size(301, 31);
            serialNumber.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(662, 81);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 5;
            label3.Text = "Номер";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(662, 192);
            label4.Name = "label4";
            label4.Size = new Size(137, 25);
            label4.TabIndex = 7;
            label4.Text = "Дата рождения";
            // 
            // birthDate
            // 
            birthDate.Location = new Point(807, 187);
            birthDate.Name = "birthDate";
            birthDate.Size = new Size(301, 31);
            birthDate.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(662, 24);
            label5.Name = "label5";
            label5.Size = new Size(317, 32);
            label5.TabIndex = 10;
            label5.Text = "Редактирование студента";
            // 
            // saveStudentButton
            // 
            saveStudentButton.Location = new Point(662, 243);
            saveStudentButton.Name = "saveStudentButton";
            saveStudentButton.Size = new Size(212, 34);
            saveStudentButton.TabIndex = 11;
            saveStudentButton.Text = "Сохранить изменения";
            saveStudentButton.UseVisualStyleBackColor = true;
            saveStudentButton.Click += saveStudentButton_Click;
            // 
            // addStudentButton
            // 
            addStudentButton.Location = new Point(662, 496);
            addStudentButton.Name = "addStudentButton";
            addStudentButton.Size = new Size(124, 34);
            addStudentButton.TabIndex = 21;
            addStudentButton.Text = "Добавить";
            addStudentButton.UseVisualStyleBackColor = true;
            addStudentButton.Click += addStudentButton_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(662, 317);
            label6.Name = "label6";
            label6.Size = new Size(269, 32);
            label6.TabIndex = 20;
            label6.Text = "Добавление студента";
            // 
            // createStudentBirthDate
            // 
            createStudentBirthDate.Location = new Point(807, 440);
            createStudentBirthDate.Name = "createStudentBirthDate";
            createStudentBirthDate.Size = new Size(301, 31);
            createStudentBirthDate.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(662, 445);
            label7.Name = "label7";
            label7.Size = new Size(137, 25);
            label7.TabIndex = 18;
            label7.Text = "Дата рождения";
            // 
            // createStudentLastName
            // 
            createStudentLastName.Location = new Point(807, 402);
            createStudentLastName.Name = "createStudentLastName";
            createStudentLastName.Size = new Size(301, 31);
            createStudentLastName.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(662, 408);
            label9.Name = "label9";
            label9.Size = new Size(85, 25);
            label9.TabIndex = 14;
            label9.Text = "Фамилия";
            // 
            // createStudentFirstName
            // 
            createStudentFirstName.Location = new Point(807, 365);
            createStudentFirstName.Name = "createStudentFirstName";
            createStudentFirstName.Size = new Size(301, 31);
            createStudentFirstName.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(662, 371);
            label10.Name = "label10";
            label10.Size = new Size(47, 25);
            label10.TabIndex = 12;
            label10.Text = "Имя";
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.FromArgb(225, 75, 68);
            deleteButton.ForeColor = SystemColors.ControlLightLight;
            deleteButton.Location = new Point(1198, 73);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(210, 34);
            deleteButton.TabIndex = 22;
            deleteButton.Text = "Удалить студента";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1426, 589);
            Controls.Add(deleteButton);
            Controls.Add(addStudentButton);
            Controls.Add(label6);
            Controls.Add(createStudentBirthDate);
            Controls.Add(label7);
            Controls.Add(createStudentLastName);
            Controls.Add(label9);
            Controls.Add(createStudentFirstName);
            Controls.Add(label10);
            Controls.Add(saveStudentButton);
            Controls.Add(label5);
            Controls.Add(birthDate);
            Controls.Add(label4);
            Controls.Add(serialNumber);
            Controls.Add(label3);
            Controls.Add(lastName);
            Controls.Add(label2);
            Controls.Add(firstName);
            Controls.Add(label1);
            Controls.Add(studentsGridView);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)studentsGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView studentsGridView;
        private Label label1;
        private TextBox firstName;
        private TextBox lastName;
        private Label label2;
        private TextBox serialNumber;
        private Label label3;
        private Label label4;
        private DateTimePicker birthDate;
        private Label label5;
        private Button saveStudentButton;
        private Button addStudentButton;
        private Label label6;
        private DateTimePicker createStudentBirthDate;
        private Label label7;
        private TextBox createStudentLastName;
        private Label label9;
        private TextBox createStudentFirstName;
        private Label label10;
        private Button deleteButton;
    }
}
