namespace SCCRecordsManagementSystem
{
    partial class Obligations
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
            this.lblUnpaidPointsTitle = new System.Windows.Forms.Label();
            this.lblUnpaidPoints = new System.Windows.Forms.Label();
            this.pnlUnpaidPoints = new System.Windows.Forms.Panel();
            this.lblListInfo = new System.Windows.Forms.Label();
            this.lblNoRecord = new System.Windows.Forms.Label();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnDeductPoints = new System.Windows.Forms.Button();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.nudPoints = new System.Windows.Forms.NumericUpDown();
            this.lblPoints = new System.Windows.Forms.Label();
            this.lblSelectedStudent = new System.Windows.Forms.Label();
            this.cmbBalanceFilter = new System.Windows.Forms.ComboBox();
            this.lblShow = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnObliLogout = new System.Windows.Forms.Button();
            this.btnObliDash = new System.Windows.Forms.Button();
            this.btnObliRules = new System.Windows.Forms.Button();
            this.btnObliObligation = new System.Windows.Forms.Button();
            this.btnObliReport = new System.Windows.Forms.Button();
            this.btnObliAttendance = new System.Windows.Forms.Button();
            this.btnObliEvent = new System.Windows.Forms.Button();
            this.btnObliFace = new System.Windows.Forms.Button();
            this.btnObliOfficer = new System.Windows.Forms.Button();
            this.btnObliStudent = new System.Windows.Forms.Button();
            this.btnObliDept = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnClearObligation = new System.Windows.Forms.Button();
            this.btnAddObligation = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchObli = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnShowAllRecord = new System.Windows.Forms.Button();
            this.cmbYearLevelObli = new System.Windows.Forms.ComboBox();
            this.cmbDepartmentObli = new System.Windows.Forms.ComboBox();
            this.lblYearLevel = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.dtgObligation = new System.Windows.Forms.DataGridView();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.pnlTotalEvent = new System.Windows.Forms.Panel();
            this.lblTotalEvent = new System.Windows.Forms.Label();
            this.lblTotalEventTitle = new System.Windows.Forms.Label();
            this.pnlWithoutAbsence = new System.Windows.Forms.Panel();
            this.lblWithoutAbsence = new System.Windows.Forms.Label();
            this.lblWithoutAbsenceTitle = new System.Windows.Forms.Label();
            this.pnlWithAbsence = new System.Windows.Forms.Panel();
            this.lblWithAbsence = new System.Windows.Forms.Label();
            this.lblWithAbsenceTitle = new System.Windows.Forms.Label();
            this.pnlTotalStudents = new System.Windows.Forms.Panel();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.lblTotalStudentsTitle = new System.Windows.Forms.Label();
            this.pnlUnpaidPoints.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPoints)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgObligation)).BeginInit();
            this.panel6.SuspendLayout();
            this.pnlTotalEvent.SuspendLayout();
            this.pnlWithoutAbsence.SuspendLayout();
            this.pnlWithAbsence.SuspendLayout();
            this.pnlTotalStudents.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUnpaidPointsTitle
            // 
            this.lblUnpaidPointsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblUnpaidPointsTitle.Font = new System.Drawing.Font("Cambria", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnpaidPointsTitle.Location = new System.Drawing.Point(0, 10);
            this.lblUnpaidPointsTitle.Name = "lblUnpaidPointsTitle";
            this.lblUnpaidPointsTitle.Size = new System.Drawing.Size(176, 20);
            this.lblUnpaidPointsTitle.TabIndex = 0;
            this.lblUnpaidPointsTitle.Text = "Unpaid Points";
            this.lblUnpaidPointsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUnpaidPoints
            // 
            this.lblUnpaidPoints.BackColor = System.Drawing.Color.Transparent;
            this.lblUnpaidPoints.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnpaidPoints.ForeColor = System.Drawing.Color.Firebrick;
            this.lblUnpaidPoints.Location = new System.Drawing.Point(0, 40);
            this.lblUnpaidPoints.Name = "lblUnpaidPoints";
            this.lblUnpaidPoints.Size = new System.Drawing.Size(176, 40);
            this.lblUnpaidPoints.TabIndex = 0;
            this.lblUnpaidPoints.Text = "0";
            this.lblUnpaidPoints.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlUnpaidPoints
            // 
            this.pnlUnpaidPoints.BackColor = System.Drawing.Color.PowderBlue;
            this.pnlUnpaidPoints.Controls.Add(this.lblUnpaidPointsTitle);
            this.pnlUnpaidPoints.Controls.Add(this.lblUnpaidPoints);
            this.pnlUnpaidPoints.Location = new System.Drawing.Point(774, 47);
            this.pnlUnpaidPoints.Name = "pnlUnpaidPoints";
            this.pnlUnpaidPoints.Size = new System.Drawing.Size(176, 96);
            this.pnlUnpaidPoints.TabIndex = 0;
            // 
            // lblListInfo
            // 
            this.lblListInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblListInfo.Font = new System.Drawing.Font("Cambria", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(29)))), ((int)(((byte)(57)))));
            this.lblListInfo.Location = new System.Drawing.Point(480, 12);
            this.lblListInfo.Name = "lblListInfo";
            this.lblListInfo.Size = new System.Drawing.Size(470, 20);
            this.lblListInfo.TabIndex = 0;
            this.lblListInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNoRecord
            // 
            this.lblNoRecord.BackColor = System.Drawing.Color.White;
            this.lblNoRecord.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoRecord.ForeColor = System.Drawing.Color.DimGray;
            this.lblNoRecord.Location = new System.Drawing.Point(560, 310);
            this.lblNoRecord.Name = "lblNoRecord";
            this.lblNoRecord.Size = new System.Drawing.Size(520, 40);
            this.lblNoRecord.TabIndex = 0;
            this.lblNoRecord.Text = "No students found.";
            this.lblNoRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoRecord.Visible = false;
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.BackColor = System.Drawing.Color.White;
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(29)))), ((int)(((byte)(57)))));
            this.btnViewDetails.Location = new System.Drawing.Point(360, 104);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(112, 42);
            this.btnViewDetails.TabIndex = 0;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // btnDeductPoints
            // 
            this.btnDeductPoints.BackColor = System.Drawing.Color.White;
            this.btnDeductPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeductPoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeductPoints.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeductPoints.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnDeductPoints.Location = new System.Drawing.Point(128, 104);
            this.btnDeductPoints.Name = "btnDeductPoints";
            this.btnDeductPoints.Size = new System.Drawing.Size(110, 42);
            this.btnDeductPoints.TabIndex = 0;
            this.btnDeductPoints.Text = "Deduct Points";
            this.btnDeductPoints.UseVisualStyleBackColor = false;
            this.btnDeductPoints.Click += new System.EventHandler(this.btnDeductPoints_Click);
            // 
            // txtReason
            // 
            this.txtReason.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReason.Location = new System.Drawing.Point(210, 71);
            this.txtReason.MaxLength = 255;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(262, 25);
            this.txtReason.TabIndex = 2;
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.BackColor = System.Drawing.Color.Transparent;
            this.lblReason.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReason.Location = new System.Drawing.Point(145, 74);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(66, 17);
            this.lblReason.TabIndex = 0;
            this.lblReason.Text = "Reason :";
            // 
            // nudPoints
            // 
            this.nudPoints.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudPoints.Location = new System.Drawing.Point(70, 71);
            this.nudPoints.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPoints.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPoints.Name = "nudPoints";
            this.nudPoints.Size = new System.Drawing.Size(65, 25);
            this.nudPoints.TabIndex = 1;
            this.nudPoints.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.BackColor = System.Drawing.Color.Transparent;
            this.lblPoints.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPoints.Location = new System.Drawing.Point(12, 74);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(59, 17);
            this.lblPoints.TabIndex = 0;
            this.lblPoints.Text = "Points :";
            // 
            // lblSelectedStudent
            // 
            this.lblSelectedStudent.AutoEllipsis = true;
            this.lblSelectedStudent.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedStudent.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(29)))), ((int)(((byte)(57)))));
            this.lblSelectedStudent.Location = new System.Drawing.Point(12, 42);
            this.lblSelectedStudent.Name = "lblSelectedStudent";
            this.lblSelectedStudent.Size = new System.Drawing.Size(460, 20);
            this.lblSelectedStudent.TabIndex = 0;
            this.lblSelectedStudent.Text = "Select a student from the list.";
            // 
            // cmbBalanceFilter
            // 
            this.cmbBalanceFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBalanceFilter.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBalanceFilter.FormattingEnabled = true;
            this.cmbBalanceFilter.Items.AddRange(new object[] {
            "All Students",
            "With Balance",
            "Cleared (0 Balance)",
            "With Absences",
            "No Absences"});
            this.cmbBalanceFilter.Location = new System.Drawing.Point(20, 88);
            this.cmbBalanceFilter.Name = "cmbBalanceFilter";
            this.cmbBalanceFilter.Size = new System.Drawing.Size(210, 25);
            this.cmbBalanceFilter.TabIndex = 0;
            this.cmbBalanceFilter.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblShow
            // 
            this.lblShow.AutoSize = true;
            this.lblShow.BackColor = System.Drawing.Color.Transparent;
            this.lblShow.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShow.Location = new System.Drawing.Point(20, 68);
            this.lblShow.Name = "lblShow";
            this.lblShow.Size = new System.Drawing.Size(53, 17);
            this.lblShow.TabIndex = 0;
            this.lblShow.Text = "Show :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(29)))), ((int)(((byte)(57)))));
            this.panel1.BackgroundImage = global::SCCRecordsManagementSystem.Properties.Resources._904439575_1911191946735306_1039497458727327980_n1;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnObliLogout);
            this.panel1.Controls.Add(this.btnObliDash);
            this.panel1.Controls.Add(this.btnObliRules);
            this.panel1.Controls.Add(this.btnObliObligation);
            this.panel1.Controls.Add(this.btnObliReport);
            this.panel1.Controls.Add(this.btnObliAttendance);
            this.panel1.Controls.Add(this.btnObliEvent);
            this.panel1.Controls.Add(this.btnObliFace);
            this.panel1.Controls.Add(this.btnObliOfficer);
            this.panel1.Controls.Add(this.btnObliStudent);
            this.panel1.Controls.Add(this.btnObliDept);
            this.panel1.Location = new System.Drawing.Point(-2, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(331, 626);
            this.panel1.TabIndex = 27;
            // 
            // btnObliLogout
            // 
            this.btnObliLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnObliLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliLogout.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObliLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnObliLogout.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_log_out_24__2_;
            this.btnObliLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliLogout.Location = new System.Drawing.Point(22, 560);
            this.btnObliLogout.Name = "btnObliLogout";
            this.btnObliLogout.Size = new System.Drawing.Size(277, 38);
            this.btnObliLogout.TabIndex = 11;
            this.btnObliLogout.Text = "   LogOut";
            this.btnObliLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliLogout.UseVisualStyleBackColor = false;
            this.btnObliLogout.Click += new System.EventHandler(this.btnObliLogout_Click);
            // 
            // btnObliDash
            // 
            this.btnObliDash.BackColor = System.Drawing.Color.Transparent;
            this.btnObliDash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliDash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliDash.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliDash.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliDash.Image = global::SCCRecordsManagementSystem.Properties.Resources.house__1_;
            this.btnObliDash.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliDash.Location = new System.Drawing.Point(22, 123);
            this.btnObliDash.Name = "btnObliDash";
            this.btnObliDash.Size = new System.Drawing.Size(277, 36);
            this.btnObliDash.TabIndex = 1;
            this.btnObliDash.Text = "   Dashboard";
            this.btnObliDash.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliDash.UseVisualStyleBackColor = false;
            this.btnObliDash.Click += new System.EventHandler(this.btnObliDash_Click);
            // 
            // btnObliRules
            // 
            this.btnObliRules.BackColor = System.Drawing.Color.Transparent;
            this.btnObliRules.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliRules.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliRules.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliRules.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_rules_book_24;
            this.btnObliRules.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliRules.Location = new System.Drawing.Point(22, 465);
            this.btnObliRules.Name = "btnObliRules";
            this.btnObliRules.Size = new System.Drawing.Size(277, 36);
            this.btnObliRules.TabIndex = 10;
            this.btnObliRules.Text = "   Rules and Permission";
            this.btnObliRules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliRules.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliRules.UseVisualStyleBackColor = false;
            this.btnObliRules.Click += new System.EventHandler(this.btnObliRules_Click);
            // 
            // btnObliObligation
            // 
            this.btnObliObligation.BackColor = System.Drawing.Color.Transparent;
            this.btnObliObligation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliObligation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliObligation.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliObligation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliObligation.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_user_24;
            this.btnObliObligation.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliObligation.Location = new System.Drawing.Point(22, 427);
            this.btnObliObligation.Name = "btnObliObligation";
            this.btnObliObligation.Size = new System.Drawing.Size(277, 36);
            this.btnObliObligation.TabIndex = 9;
            this.btnObliObligation.Text = "   Obligations";
            this.btnObliObligation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliObligation.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliObligation.UseVisualStyleBackColor = false;
            this.btnObliObligation.Click += new System.EventHandler(this.btnObliObligation_Click);
            // 
            // btnObliReport
            // 
            this.btnObliReport.BackColor = System.Drawing.Color.Transparent;
            this.btnObliReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliReport.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliReport.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliReport.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_analysis_24;
            this.btnObliReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliReport.Location = new System.Drawing.Point(22, 389);
            this.btnObliReport.Name = "btnObliReport";
            this.btnObliReport.Size = new System.Drawing.Size(277, 36);
            this.btnObliReport.TabIndex = 8;
            this.btnObliReport.Text = "   Reports and Analysis";
            this.btnObliReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliReport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliReport.UseVisualStyleBackColor = false;
            this.btnObliReport.Click += new System.EventHandler(this.btnObliReport_Click);
            // 
            // btnObliAttendance
            // 
            this.btnObliAttendance.BackColor = System.Drawing.Color.Transparent;
            this.btnObliAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliAttendance.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliAttendance.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliAttendance.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_pass_fail_24;
            this.btnObliAttendance.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliAttendance.Location = new System.Drawing.Point(22, 351);
            this.btnObliAttendance.Name = "btnObliAttendance";
            this.btnObliAttendance.Size = new System.Drawing.Size(277, 36);
            this.btnObliAttendance.TabIndex = 7;
            this.btnObliAttendance.Text = "   Attendance Monitoring";
            this.btnObliAttendance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliAttendance.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliAttendance.UseVisualStyleBackColor = false;
            this.btnObliAttendance.Click += new System.EventHandler(this.btnObliAttendance_Click);
            // 
            // btnObliEvent
            // 
            this.btnObliEvent.BackColor = System.Drawing.Color.Transparent;
            this.btnObliEvent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliEvent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliEvent.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliEvent.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliEvent.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_event_accepted_tentatively_24;
            this.btnObliEvent.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliEvent.Location = new System.Drawing.Point(22, 313);
            this.btnObliEvent.Name = "btnObliEvent";
            this.btnObliEvent.Size = new System.Drawing.Size(277, 36);
            this.btnObliEvent.TabIndex = 6;
            this.btnObliEvent.Text = "   Event Management";
            this.btnObliEvent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliEvent.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliEvent.UseVisualStyleBackColor = false;
            this.btnObliEvent.Click += new System.EventHandler(this.btnObliEvent_Click);
            // 
            // btnObliFace
            // 
            this.btnObliFace.BackColor = System.Drawing.Color.Transparent;
            this.btnObliFace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliFace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliFace.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliFace.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliFace.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_facial_recognition_24;
            this.btnObliFace.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliFace.Location = new System.Drawing.Point(22, 275);
            this.btnObliFace.Name = "btnObliFace";
            this.btnObliFace.Size = new System.Drawing.Size(277, 36);
            this.btnObliFace.TabIndex = 5;
            this.btnObliFace.Text = "   Face Recognition";
            this.btnObliFace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliFace.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliFace.UseVisualStyleBackColor = false;
            this.btnObliFace.Click += new System.EventHandler(this.btnObliFace_Click);
            // 
            // btnObliOfficer
            // 
            this.btnObliOfficer.BackColor = System.Drawing.Color.Transparent;
            this.btnObliOfficer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliOfficer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliOfficer.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliOfficer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliOfficer.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_management_24;
            this.btnObliOfficer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliOfficer.Location = new System.Drawing.Point(22, 237);
            this.btnObliOfficer.Name = "btnObliOfficer";
            this.btnObliOfficer.Size = new System.Drawing.Size(277, 36);
            this.btnObliOfficer.TabIndex = 4;
            this.btnObliOfficer.Text = "   Officer Records";
            this.btnObliOfficer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliOfficer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliOfficer.UseVisualStyleBackColor = false;
            this.btnObliOfficer.Click += new System.EventHandler(this.btnObliOfficer_Click);
            // 
            // btnObliStudent
            // 
            this.btnObliStudent.BackColor = System.Drawing.Color.Transparent;
            this.btnObliStudent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliStudent.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliStudent.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliStudent.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_what_i_do_241;
            this.btnObliStudent.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliStudent.Location = new System.Drawing.Point(22, 199);
            this.btnObliStudent.Name = "btnObliStudent";
            this.btnObliStudent.Size = new System.Drawing.Size(277, 36);
            this.btnObliStudent.TabIndex = 3;
            this.btnObliStudent.Text = "   Student Records";
            this.btnObliStudent.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliStudent.UseVisualStyleBackColor = false;
            this.btnObliStudent.Click += new System.EventHandler(this.btnObliStudent_Click);
            // 
            // btnObliDept
            // 
            this.btnObliDept.BackColor = System.Drawing.Color.Transparent;
            this.btnObliDept.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObliDept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObliDept.Font = new System.Drawing.Font("Cambria", 11F, System.Drawing.FontStyle.Bold);
            this.btnObliDept.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnObliDept.Image = global::SCCRecordsManagementSystem.Properties.Resources.icons8_building_24__1_;
            this.btnObliDept.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliDept.Location = new System.Drawing.Point(22, 161);
            this.btnObliDept.Name = "btnObliDept";
            this.btnObliDept.Size = new System.Drawing.Size(277, 36);
            this.btnObliDept.TabIndex = 2;
            this.btnObliDept.Text = "   Departments";
            this.btnObliDept.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnObliDept.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnObliDept.UseVisualStyleBackColor = false;
            this.btnObliDept.Click += new System.EventHandler(this.btnObliDept_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(118)))), ((int)(((byte)(159)))));
            this.panel2.Controls.Add(this.lblTitle);
            this.panel2.Location = new System.Drawing.Point(327, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(984, 48);
            this.panel2.TabIndex = 28;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.GhostWhite;
            this.lblTitle.Location = new System.Drawing.Point(31, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(133, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Obligations";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightBlue;
            this.panel4.Controls.Add(this.btnViewDetails);
            this.panel4.Controls.Add(this.btnDeductPoints);
            this.panel4.Controls.Add(this.txtReason);
            this.panel4.Controls.Add(this.lblReason);
            this.panel4.Controls.Add(this.nudPoints);
            this.panel4.Controls.Add(this.lblPoints);
            this.panel4.Controls.Add(this.lblSelectedStudent);
            this.panel4.Controls.Add(this.btnClearObligation);
            this.panel4.Controls.Add(this.btnAddObligation);
            this.panel4.Controls.Add(this.lblSearch);
            this.panel4.Controls.Add(this.txtSearchObli);
            this.panel4.Font = new System.Drawing.Font("Cambria", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel4.Location = new System.Drawing.Point(815, 54);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(486, 157);
            this.panel4.TabIndex = 30;
            // 
            // btnClearObligation
            // 
            this.btnClearObligation.BackColor = System.Drawing.Color.White;
            this.btnClearObligation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearObligation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearObligation.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearObligation.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnClearObligation.Location = new System.Drawing.Point(244, 104);
            this.btnClearObligation.Name = "btnClearObligation";
            this.btnClearObligation.Size = new System.Drawing.Size(110, 42);
            this.btnClearObligation.TabIndex = 42;
            this.btnClearObligation.Text = "Clear to 0";
            this.btnClearObligation.UseVisualStyleBackColor = false;
            this.btnClearObligation.Click += new System.EventHandler(this.btnClearObligation_Click);
            // 
            // btnAddObligation
            // 
            this.btnAddObligation.BackColor = System.Drawing.Color.White;
            this.btnAddObligation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddObligation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddObligation.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddObligation.ForeColor = System.Drawing.Color.Firebrick;
            this.btnAddObligation.Location = new System.Drawing.Point(12, 104);
            this.btnAddObligation.Name = "btnAddObligation";
            this.btnAddObligation.Size = new System.Drawing.Size(110, 42);
            this.btnAddObligation.TabIndex = 41;
            this.btnAddObligation.Text = "Add Points";
            this.btnAddObligation.UseVisualStyleBackColor = false;
            this.btnAddObligation.Click += new System.EventHandler(this.btnAddObligation_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
            this.lblSearch.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.Color.Black;
            this.lblSearch.Location = new System.Drawing.Point(12, 13);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(62, 17);
            this.lblSearch.TabIndex = 40;
            this.lblSearch.Text = "Search :";
            // 
            // txtSearchObli
            // 
            this.txtSearchObli.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchObli.Location = new System.Drawing.Point(80, 10);
            this.txtSearchObli.MaxLength = 60;
            this.txtSearchObli.Name = "txtSearchObli";
            this.txtSearchObli.Size = new System.Drawing.Size(392, 25);
            this.txtSearchObli.TabIndex = 0;
            this.txtSearchObli.TextChanged += new System.EventHandler(this.filter_Changed);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightBlue;
            this.panel3.Controls.Add(this.cmbBalanceFilter);
            this.panel3.Controls.Add(this.lblShow);
            this.panel3.Controls.Add(this.btnShowAllRecord);
            this.panel3.Controls.Add(this.cmbYearLevelObli);
            this.panel3.Controls.Add(this.cmbDepartmentObli);
            this.panel3.Controls.Add(this.lblYearLevel);
            this.panel3.Controls.Add(this.lblDepartment);
            this.panel3.Font = new System.Drawing.Font("Cambria", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(335, 54);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(481, 157);
            this.panel3.TabIndex = 31;
            // 
            // btnShowAllRecord
            // 
            this.btnShowAllRecord.BackColor = System.Drawing.Color.White;
            this.btnShowAllRecord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAllRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAllRecord.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(29)))), ((int)(((byte)(57)))));
            this.btnShowAllRecord.Location = new System.Drawing.Point(250, 80);
            this.btnShowAllRecord.Name = "btnShowAllRecord";
            this.btnShowAllRecord.Size = new System.Drawing.Size(210, 40);
            this.btnShowAllRecord.TabIndex = 4;
            this.btnShowAllRecord.Text = "Show All Records";
            this.btnShowAllRecord.UseVisualStyleBackColor = false;
            this.btnShowAllRecord.Click += new System.EventHandler(this.btnShowAllRecord_Click);
            // 
            // cmbYearLevelObli
            // 
            this.cmbYearLevelObli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYearLevelObli.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbYearLevelObli.FormattingEnabled = true;
            this.cmbYearLevelObli.Items.AddRange(new object[] {
            "All Year Levels",
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year"});
            this.cmbYearLevelObli.Location = new System.Drawing.Point(250, 32);
            this.cmbYearLevelObli.Name = "cmbYearLevelObli";
            this.cmbYearLevelObli.Size = new System.Drawing.Size(210, 25);
            this.cmbYearLevelObli.TabIndex = 3;
            this.cmbYearLevelObli.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // cmbDepartmentObli
            // 
            this.cmbDepartmentObli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartmentObli.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartmentObli.FormattingEnabled = true;
            this.cmbDepartmentObli.Location = new System.Drawing.Point(20, 32);
            this.cmbDepartmentObli.Name = "cmbDepartmentObli";
            this.cmbDepartmentObli.Size = new System.Drawing.Size(210, 25);
            this.cmbDepartmentObli.TabIndex = 2;
            this.cmbDepartmentObli.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblYearLevel
            // 
            this.lblYearLevel.AutoSize = true;
            this.lblYearLevel.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYearLevel.Location = new System.Drawing.Point(250, 12);
            this.lblYearLevel.Name = "lblYearLevel";
            this.lblYearLevel.Size = new System.Drawing.Size(86, 17);
            this.lblYearLevel.TabIndex = 1;
            this.lblYearLevel.Text = "Year Level :";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.Location = new System.Drawing.Point(20, 12);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(98, 17);
            this.lblDepartment.TabIndex = 0;
            this.lblDepartment.Text = "Department :";
            // 
            // dtgObligation
            // 
            this.dtgObligation.AllowUserToAddRows = false;
            this.dtgObligation.AllowUserToDeleteRows = false;
            this.dtgObligation.AllowUserToResizeRows = false;
            this.dtgObligation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgObligation.BackgroundColor = System.Drawing.Color.LightBlue;
            this.dtgObligation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgObligation.GridColor = System.Drawing.Color.PowderBlue;
            this.dtgObligation.Location = new System.Drawing.Point(335, 217);
            this.dtgObligation.MultiSelect = false;
            this.dtgObligation.Name = "dtgObligation";
            this.dtgObligation.ReadOnly = true;
            this.dtgObligation.RowHeadersVisible = false;
            this.dtgObligation.RowHeadersWidth = 51;
            this.dtgObligation.RowTemplate.Height = 24;
            this.dtgObligation.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgObligation.Size = new System.Drawing.Size(965, 229);
            this.dtgObligation.TabIndex = 32;
            this.dtgObligation.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgObligation_CellDoubleClick);
            this.dtgObligation.SelectionChanged += new System.EventHandler(this.dtgObligation_SelectionChanged);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(216)))), ((int)(((byte)(233)))));
            this.panel6.Controls.Add(this.pnlUnpaidPoints);
            this.panel6.Controls.Add(this.lblListInfo);
            this.panel6.Controls.Add(this.lblSummaryTitle);
            this.panel6.Controls.Add(this.pnlTotalEvent);
            this.panel6.Controls.Add(this.pnlWithoutAbsence);
            this.panel6.Controls.Add(this.pnlWithAbsence);
            this.panel6.Controls.Add(this.pnlTotalStudents);
            this.panel6.Location = new System.Drawing.Point(335, 452);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(966, 157);
            this.panel6.TabIndex = 32;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryTitle.Location = new System.Drawing.Point(19, 10);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(469, 23);
            this.lblSummaryTitle.TabIndex = 2;
            this.lblSummaryTitle.Text = "Obligation Summary (10 points for every absence)";
            // 
            // pnlTotalEvent
            // 
            this.pnlTotalEvent.BackColor = System.Drawing.Color.PowderBlue;
            this.pnlTotalEvent.Controls.Add(this.lblTotalEvent);
            this.pnlTotalEvent.Controls.Add(this.lblTotalEventTitle);
            this.pnlTotalEvent.Location = new System.Drawing.Point(586, 47);
            this.pnlTotalEvent.Name = "pnlTotalEvent";
            this.pnlTotalEvent.Size = new System.Drawing.Size(176, 96);
            this.pnlTotalEvent.TabIndex = 1;
            // 
            // lblTotalEvent
            // 
            this.lblTotalEvent.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEvent.Location = new System.Drawing.Point(0, 40);
            this.lblTotalEvent.Name = "lblTotalEvent";
            this.lblTotalEvent.Size = new System.Drawing.Size(176, 40);
            this.lblTotalEvent.TabIndex = 5;
            this.lblTotalEvent.Text = "0";
            this.lblTotalEvent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalEventTitle
            // 
            this.lblTotalEventTitle.Font = new System.Drawing.Font("Cambria", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEventTitle.Location = new System.Drawing.Point(0, 10);
            this.lblTotalEventTitle.Name = "lblTotalEventTitle";
            this.lblTotalEventTitle.Size = new System.Drawing.Size(176, 20);
            this.lblTotalEventTitle.TabIndex = 2;
            this.lblTotalEventTitle.Text = "Total Events";
            this.lblTotalEventTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlWithoutAbsence
            // 
            this.pnlWithoutAbsence.BackColor = System.Drawing.Color.PowderBlue;
            this.pnlWithoutAbsence.Controls.Add(this.lblWithoutAbsence);
            this.pnlWithoutAbsence.Controls.Add(this.lblWithoutAbsenceTitle);
            this.pnlWithoutAbsence.Location = new System.Drawing.Point(398, 47);
            this.pnlWithoutAbsence.Name = "pnlWithoutAbsence";
            this.pnlWithoutAbsence.Size = new System.Drawing.Size(176, 96);
            this.pnlWithoutAbsence.TabIndex = 1;
            // 
            // lblWithoutAbsence
            // 
            this.lblWithoutAbsence.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWithoutAbsence.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblWithoutAbsence.Location = new System.Drawing.Point(0, 40);
            this.lblWithoutAbsence.Name = "lblWithoutAbsence";
            this.lblWithoutAbsence.Size = new System.Drawing.Size(176, 40);
            this.lblWithoutAbsence.TabIndex = 4;
            this.lblWithoutAbsence.Text = "0";
            this.lblWithoutAbsence.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWithoutAbsenceTitle
            // 
            this.lblWithoutAbsenceTitle.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWithoutAbsenceTitle.Location = new System.Drawing.Point(0, 10);
            this.lblWithoutAbsenceTitle.Name = "lblWithoutAbsenceTitle";
            this.lblWithoutAbsenceTitle.Size = new System.Drawing.Size(176, 20);
            this.lblWithoutAbsenceTitle.TabIndex = 2;
            this.lblWithoutAbsenceTitle.Text = "Students without Absence";
            this.lblWithoutAbsenceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlWithAbsence
            // 
            this.pnlWithAbsence.BackColor = System.Drawing.Color.PowderBlue;
            this.pnlWithAbsence.Controls.Add(this.lblWithAbsence);
            this.pnlWithAbsence.Controls.Add(this.lblWithAbsenceTitle);
            this.pnlWithAbsence.Location = new System.Drawing.Point(210, 47);
            this.pnlWithAbsence.Name = "pnlWithAbsence";
            this.pnlWithAbsence.Size = new System.Drawing.Size(176, 96);
            this.pnlWithAbsence.TabIndex = 1;
            // 
            // lblWithAbsence
            // 
            this.lblWithAbsence.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWithAbsence.ForeColor = System.Drawing.Color.Firebrick;
            this.lblWithAbsence.Location = new System.Drawing.Point(0, 40);
            this.lblWithAbsence.Name = "lblWithAbsence";
            this.lblWithAbsence.Size = new System.Drawing.Size(176, 40);
            this.lblWithAbsence.TabIndex = 3;
            this.lblWithAbsence.Text = "0";
            this.lblWithAbsence.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWithAbsenceTitle
            // 
            this.lblWithAbsenceTitle.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWithAbsenceTitle.Location = new System.Drawing.Point(0, 10);
            this.lblWithAbsenceTitle.Name = "lblWithAbsenceTitle";
            this.lblWithAbsenceTitle.Size = new System.Drawing.Size(176, 20);
            this.lblWithAbsenceTitle.TabIndex = 2;
            this.lblWithAbsenceTitle.Text = "Students with Absence";
            this.lblWithAbsenceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalStudents
            // 
            this.pnlTotalStudents.BackColor = System.Drawing.Color.PowderBlue;
            this.pnlTotalStudents.Controls.Add(this.lblTotalStudents);
            this.pnlTotalStudents.Controls.Add(this.lblTotalStudentsTitle);
            this.pnlTotalStudents.Location = new System.Drawing.Point(22, 47);
            this.pnlTotalStudents.Name = "pnlTotalStudents";
            this.pnlTotalStudents.Size = new System.Drawing.Size(176, 96);
            this.pnlTotalStudents.TabIndex = 0;
            // 
            // lblTotalStudents
            // 
            this.lblTotalStudents.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStudents.Location = new System.Drawing.Point(0, 40);
            this.lblTotalStudents.Name = "lblTotalStudents";
            this.lblTotalStudents.Size = new System.Drawing.Size(176, 40);
            this.lblTotalStudents.TabIndex = 2;
            this.lblTotalStudents.Text = "0";
            this.lblTotalStudents.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalStudentsTitle
            // 
            this.lblTotalStudentsTitle.Font = new System.Drawing.Font("Cambria", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStudentsTitle.Location = new System.Drawing.Point(0, 10);
            this.lblTotalStudentsTitle.Name = "lblTotalStudentsTitle";
            this.lblTotalStudentsTitle.Size = new System.Drawing.Size(176, 20);
            this.lblTotalStudentsTitle.TabIndex = 1;
            this.lblTotalStudentsTitle.Text = "Total Students";
            this.lblTotalStudentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Obligations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(1305, 619);
            this.Controls.Add(this.lblNoRecord);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.dtgObligation);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Obligations";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCC Records Management System - Obligations";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Obligations_FormClosed);
            this.Load += new System.EventHandler(this.Obligations_Load);
            this.pnlUnpaidPoints.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudPoints)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgObligation)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.pnlTotalEvent.ResumeLayout(false);
            this.pnlWithoutAbsence.ResumeLayout(false);
            this.pnlWithAbsence.ResumeLayout(false);
            this.pnlTotalStudents.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblUnpaidPointsTitle;
        private System.Windows.Forms.Label lblUnpaidPoints;
        private System.Windows.Forms.Panel pnlUnpaidPoints;
        private System.Windows.Forms.Label lblListInfo;
        private System.Windows.Forms.Label lblNoRecord;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnDeductPoints;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.NumericUpDown nudPoints;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.Label lblSelectedStudent;
        private System.Windows.Forms.ComboBox cmbBalanceFilter;
        private System.Windows.Forms.Label lblShow;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnObliLogout;
        private System.Windows.Forms.Button btnObliDash;
        private System.Windows.Forms.Button btnObliRules;
        private System.Windows.Forms.Button btnObliObligation;
        private System.Windows.Forms.Button btnObliReport;
        private System.Windows.Forms.Button btnObliAttendance;
        private System.Windows.Forms.Button btnObliEvent;
        private System.Windows.Forms.Button btnObliFace;
        private System.Windows.Forms.Button btnObliOfficer;
        private System.Windows.Forms.Button btnObliStudent;
        private System.Windows.Forms.Button btnObliDept;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dtgObligation;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.ComboBox cmbYearLevelObli;
        private System.Windows.Forms.ComboBox cmbDepartmentObli;
        private System.Windows.Forms.Label lblYearLevel;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtSearchObli;
        private System.Windows.Forms.Button btnShowAllRecord;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Panel pnlTotalEvent;
        private System.Windows.Forms.Panel pnlWithoutAbsence;
        private System.Windows.Forms.Panel pnlWithAbsence;
        private System.Windows.Forms.Panel pnlTotalStudents;
        private System.Windows.Forms.Label lblTotalStudentsTitle;
        private System.Windows.Forms.Label lblTotalEventTitle;
        private System.Windows.Forms.Label lblWithoutAbsenceTitle;
        private System.Windows.Forms.Label lblWithAbsenceTitle;
        private System.Windows.Forms.Label lblTotalStudents;
        private System.Windows.Forms.Label lblTotalEvent;
        private System.Windows.Forms.Label lblWithoutAbsence;
        private System.Windows.Forms.Label lblWithAbsence;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnClearObligation;
        private System.Windows.Forms.Button btnAddObligation;
    }
}