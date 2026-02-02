namespace CarMaintenance
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelID = new Label();
            textBoxID = new TextBox();
            labelDate = new Label();
            textBoxDate = new TextBox();
            labelKm = new Label();
            textBoxKm = new TextBox();
            labelActivity = new Label();
            textBoxActivity = new TextBox();
            labelMaterials = new Label();
            textBoxMaterials = new TextBox();
            labelCompany = new Label();
            textBoxCompany = new TextBox();
            labelPhone = new Label();
            textBoxPhone = new TextBox();
            labelEmail = new Label();
            textBoxEmail = new TextBox();
            labelNextVisit = new Label();
            textBoxNextVisit = new TextBox();
            labelComments = new Label();
            textBoxComments = new TextBox();
            buttonNew = new Button();
            buttonSave = new Button();
            buttonDelete = new Button();
            buttonFilter = new Button();
            textBoxFilter = new TextBox();
            dataGridViewAll = new DataGridView();
            ColumnID = new DataGridViewTextBoxColumn();
            ColumnDate = new DataGridViewTextBoxColumn();
            ColumnKm = new DataGridViewTextBoxColumn();
            ColumnActivity = new DataGridViewTextBoxColumn();
            ColumnMaterials = new DataGridViewTextBoxColumn();
            ColumnCompany = new DataGridViewTextBoxColumn();
            ColumnPhone = new DataGridViewTextBoxColumn();
            ColumnEmail = new DataGridViewTextBoxColumn();
            ColumnNextVisit = new DataGridViewTextBoxColumn();
            ColumnComments = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAll).BeginInit();
            SuspendLayout();
            // 
            // labelID
            // 
            labelID.AutoSize = true;
            labelID.Location = new Point(858, 41);
            labelID.Name = "labelID";
            labelID.Size = new Size(18, 15);
            labelID.TabIndex = 0;
            labelID.Text = "ID";
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(928, 38);
            textBoxID.Margin = new Padding(3, 2, 3, 2);
            textBoxID.Name = "textBoxID";
            textBoxID.ReadOnly = true;
            textBoxID.Size = new Size(88, 23);
            textBoxID.TabIndex = 1;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(858, 71);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(31, 15);
            labelDate.TabIndex = 2;
            labelDate.Text = "Date";
            // 
            // textBoxDate
            // 
            textBoxDate.Location = new Point(928, 68);
            textBoxDate.Margin = new Padding(3, 2, 3, 2);
            textBoxDate.Name = "textBoxDate";
            textBoxDate.Size = new Size(176, 23);
            textBoxDate.TabIndex = 3;
            // 
            // labelKm
            // 
            labelKm.AutoSize = true;
            labelKm.Location = new Point(858, 101);
            labelKm.Name = "labelKm";
            labelKm.Size = new Size(63, 15);
            labelKm.TabIndex = 4;
            labelKm.Text = "Kilometers";
            // 
            // textBoxKm
            // 
            textBoxKm.Location = new Point(928, 98);
            textBoxKm.Margin = new Padding(3, 2, 3, 2);
            textBoxKm.Name = "textBoxKm";
            textBoxKm.Size = new Size(88, 23);
            textBoxKm.TabIndex = 5;
            // 
            // labelActivity
            // 
            labelActivity.AutoSize = true;
            labelActivity.Location = new Point(858, 131);
            labelActivity.Name = "labelActivity";
            labelActivity.Size = new Size(47, 15);
            labelActivity.TabIndex = 6;
            labelActivity.Text = "Activity";
            // 
            // textBoxActivity
            // 
            textBoxActivity.Location = new Point(928, 128);
            textBoxActivity.Margin = new Padding(3, 2, 3, 2);
            textBoxActivity.Name = "textBoxActivity";
            textBoxActivity.Size = new Size(176, 23);
            textBoxActivity.TabIndex = 7;
            // 
            // labelMaterials
            // 
            labelMaterials.AutoSize = true;
            labelMaterials.Location = new Point(858, 161);
            labelMaterials.Name = "labelMaterials";
            labelMaterials.Size = new Size(55, 15);
            labelMaterials.TabIndex = 8;
            labelMaterials.Text = "Materials";
            // 
            // textBoxMaterials
            // 
            textBoxMaterials.Location = new Point(928, 158);
            textBoxMaterials.Margin = new Padding(3, 2, 3, 2);
            textBoxMaterials.Multiline = true;
            textBoxMaterials.Name = "textBoxMaterials";
            textBoxMaterials.Size = new Size(219, 46);
            textBoxMaterials.TabIndex = 9;
            // 
            // labelCompany
            // 
            labelCompany.AutoSize = true;
            labelCompany.Location = new Point(858, 213);
            labelCompany.Name = "labelCompany";
            labelCompany.Size = new Size(59, 15);
            labelCompany.TabIndex = 10;
            labelCompany.Text = "Company";
            // 
            // textBoxCompany
            // 
            textBoxCompany.Location = new Point(928, 211);
            textBoxCompany.Margin = new Padding(3, 2, 3, 2);
            textBoxCompany.Name = "textBoxCompany";
            textBoxCompany.Size = new Size(176, 23);
            textBoxCompany.TabIndex = 11;
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(858, 243);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(41, 15);
            labelPhone.TabIndex = 12;
            labelPhone.Text = "Phone";
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(928, 241);
            textBoxPhone.Margin = new Padding(3, 2, 3, 2);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(132, 23);
            textBoxPhone.TabIndex = 13;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(858, 273);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(36, 15);
            labelEmail.TabIndex = 14;
            labelEmail.Text = "Email";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(928, 271);
            textBoxEmail.Margin = new Padding(3, 2, 3, 2);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(176, 23);
            textBoxEmail.TabIndex = 15;
            // 
            // labelNextVisit
            // 
            labelNextVisit.AutoSize = true;
            labelNextVisit.Location = new Point(858, 303);
            labelNextVisit.Name = "labelNextVisit";
            labelNextVisit.Size = new Size(97, 15);
            labelNextVisit.TabIndex = 16;
            labelNextVisit.Text = "Next visit (in km)";
            // 
            // textBoxNextVisit
            // 
            textBoxNextVisit.Location = new Point(964, 301);
            textBoxNextVisit.Margin = new Padding(3, 2, 3, 2);
            textBoxNextVisit.Name = "textBoxNextVisit";
            textBoxNextVisit.Size = new Size(88, 23);
            textBoxNextVisit.TabIndex = 17;
            // 
            // labelComments
            // 
            labelComments.AutoSize = true;
            labelComments.Location = new Point(858, 333);
            labelComments.Name = "labelComments";
            labelComments.Size = new Size(66, 15);
            labelComments.TabIndex = 18;
            labelComments.Text = "Comments";
            // 
            // textBoxComments
            // 
            textBoxComments.Location = new Point(928, 331);
            textBoxComments.Margin = new Padding(3, 2, 3, 2);
            textBoxComments.Multiline = true;
            textBoxComments.Name = "textBoxComments";
            textBoxComments.Size = new Size(219, 46);
            textBoxComments.TabIndex = 19;
            // 
            // buttonNew
            // 
            buttonNew.Location = new Point(858, 397);
            buttonNew.Margin = new Padding(3, 2, 3, 2);
            buttonNew.Name = "buttonNew";
            buttonNew.Size = new Size(79, 30);
            buttonNew.TabIndex = 20;
            buttonNew.Text = "New";
            buttonNew.Click += buttonNew_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(946, 397);
            buttonSave.Margin = new Padding(3, 2, 3, 2);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(79, 30);
            buttonSave.TabIndex = 21;
            buttonSave.Text = "Save";
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(1034, 397);
            buttonDelete.Margin = new Padding(3, 2, 3, 2);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(79, 30);
            buttonDelete.TabIndex = 22;
            buttonDelete.Text = "Delete";
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonFilter
            // 
            buttonFilter.Location = new Point(375, 11);
            buttonFilter.Margin = new Padding(3, 2, 3, 2);
            buttonFilter.Name = "buttonFilter";
            buttonFilter.Size = new Size(112, 22);
            buttonFilter.TabIndex = 24;
            buttonFilter.Text = "Filter by Activity";
            buttonFilter.Click += buttonFilter_Click;
            // 
            // textBoxFilter
            // 
            textBoxFilter.Location = new Point(493, 10);
            textBoxFilter.Margin = new Padding(3, 2, 3, 2);
            textBoxFilter.Name = "textBoxFilter";
            textBoxFilter.Size = new Size(132, 23);
            textBoxFilter.TabIndex = 23;
            // 
            // dataGridViewAll
            // 
            dataGridViewAll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAll.Columns.AddRange(new DataGridViewColumn[] { ColumnID, ColumnDate, ColumnKm, ColumnActivity, ColumnMaterials, ColumnCompany, ColumnPhone, ColumnEmail, ColumnNextVisit, ColumnComments });
            dataGridViewAll.Location = new Point(39, 38);
            dataGridViewAll.Margin = new Padding(3, 2, 3, 2);
            dataGridViewAll.Name = "dataGridViewAll";
            dataGridViewAll.ReadOnly = true;
            dataGridViewAll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAll.Size = new Size(778, 414);
            dataGridViewAll.TabIndex = 25;
            dataGridViewAll.RowEnter += dataGridViewAll_RowEnter;
            // 
            // ColumnID
            // 
            ColumnID.HeaderText = "ID";
            ColumnID.Name = "ColumnID";
            ColumnID.ReadOnly = true;
            // 
            // ColumnDate
            // 
            ColumnDate.HeaderText = "Date";
            ColumnDate.Name = "ColumnDate";
            ColumnDate.ReadOnly = true;
            // 
            // ColumnKm
            // 
            ColumnKm.HeaderText = "Kilometers";
            ColumnKm.Name = "ColumnKm";
            ColumnKm.ReadOnly = true;
            // 
            // ColumnActivity
            // 
            ColumnActivity.HeaderText = "Activity";
            ColumnActivity.Name = "ColumnActivity";
            ColumnActivity.ReadOnly = true;
            // 
            // ColumnMaterials
            // 
            ColumnMaterials.HeaderText = "Materials";
            ColumnMaterials.Name = "ColumnMaterials";
            ColumnMaterials.ReadOnly = true;
            // 
            // ColumnCompany
            // 
            ColumnCompany.HeaderText = "Company";
            ColumnCompany.Name = "ColumnCompany";
            ColumnCompany.ReadOnly = true;
            // 
            // ColumnPhone
            // 
            ColumnPhone.HeaderText = "Phone";
            ColumnPhone.Name = "ColumnPhone";
            ColumnPhone.ReadOnly = true;
            // 
            // ColumnEmail
            // 
            ColumnEmail.HeaderText = "Email";
            ColumnEmail.Name = "ColumnEmail";
            ColumnEmail.ReadOnly = true;
            // 
            // ColumnNextVisit
            // 
            ColumnNextVisit.HeaderText = "Next Visit (in km)";
            ColumnNextVisit.Name = "ColumnNextVisit";
            ColumnNextVisit.ReadOnly = true;
            // 
            // ColumnComments
            // 
            ColumnComments.HeaderText = "Comments";
            ColumnComments.Name = "ColumnComments";
            ColumnComments.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 487);
            Controls.Add(labelID);
            Controls.Add(textBoxID);
            Controls.Add(labelDate);
            Controls.Add(textBoxDate);
            Controls.Add(labelKm);
            Controls.Add(textBoxKm);
            Controls.Add(labelActivity);
            Controls.Add(textBoxActivity);
            Controls.Add(labelMaterials);
            Controls.Add(textBoxMaterials);
            Controls.Add(labelCompany);
            Controls.Add(textBoxCompany);
            Controls.Add(labelPhone);
            Controls.Add(textBoxPhone);
            Controls.Add(labelEmail);
            Controls.Add(textBoxEmail);
            Controls.Add(labelNextVisit);
            Controls.Add(textBoxNextVisit);
            Controls.Add(labelComments);
            Controls.Add(textBoxComments);
            Controls.Add(buttonNew);
            Controls.Add(buttonSave);
            Controls.Add(buttonDelete);
            Controls.Add(textBoxFilter);
            Controls.Add(buttonFilter);
            Controls.Add(dataGridViewAll);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Car maintenance book";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAll).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelID;
        private TextBox textBoxID;
        private Label labelDate;
        private TextBox textBoxDate;
        private Label labelKm;
        private TextBox textBoxKm;
        private Label labelActivity;
        private TextBox textBoxActivity;
        private Label labelMaterials;
        private TextBox textBoxMaterials;
        private Label labelCompany;
        private TextBox textBoxCompany;
        private Label labelPhone;
        private TextBox textBoxPhone;
        private Label labelEmail;
        private TextBox textBoxEmail;
        private Label labelNextVisit;
        private TextBox textBoxNextVisit;
        private Label labelComments;
        private TextBox textBoxComments;
        private Button buttonNew;
        private Button buttonSave;
        private Button buttonDelete;
        private TextBox textBoxFilter;
        private Button buttonFilter;
        private DataGridView dataGridViewAll;
        private DataGridViewTextBoxColumn ColumnID;
        private DataGridViewTextBoxColumn ColumnDate;
        private DataGridViewTextBoxColumn ColumnKm;
        private DataGridViewTextBoxColumn ColumnActivity;
        private DataGridViewTextBoxColumn ColumnMaterials;
        private DataGridViewTextBoxColumn ColumnCompany;
        private DataGridViewTextBoxColumn ColumnPhone;
        private DataGridViewTextBoxColumn ColumnEmail;
        private DataGridViewTextBoxColumn ColumnNextVisit;
        private DataGridViewTextBoxColumn ColumnComments;
    }
}

