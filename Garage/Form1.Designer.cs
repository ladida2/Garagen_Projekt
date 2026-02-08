namespace Garage
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.userBox = new System.Windows.Forms.GroupBox();
            this.ausfahrtBox = new System.Windows.Forms.GroupBox();
            this.kennzeichenAusfahrtBox = new System.Windows.Forms.TextBox();
            this.kennzeichenAusfahrtLabel = new System.Windows.Forms.Label();
            this.ausfahrtButton = new System.Windows.Forms.Button();
            this.einfahrtBox = new System.Windows.Forms.GroupBox();
            this.motorradRadioButton = new System.Windows.Forms.RadioButton();
            this.kennzeichenEingabeBox = new System.Windows.Forms.TextBox();
            this.einfahrtButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.autoRadioButton = new System.Windows.Forms.RadioButton();
            this.adminLoginLabel = new System.Windows.Forms.Label();
            this.adminBox = new System.Windows.Forms.GroupBox();
            this.zurueckLabel = new System.Windows.Forms.Label();
            this.parkplatzBBox = new System.Windows.Forms.GroupBox();
            this.parkplatzView = new System.Windows.Forms.DataGridView();
            this.ParkIDCOl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ParkNRCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ParkEID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parkplatzBLabel = new System.Windows.Forms.Label();
            this.etagePPBLabel = new System.Windows.Forms.Label();
            this.parkplatzBox1 = new System.Windows.Forms.TextBox();
            this.parkplatzLoeschenButton = new System.Windows.Forms.Button();
            this.etagenPPBTB = new System.Windows.Forms.TextBox();
            this.parkplatzSpeichernButton = new System.Windows.Forms.Button();
            this.etagenBBox = new System.Windows.Forms.GroupBox();
            this.etagenView = new System.Windows.Forms.DataGridView();
            this.EIDCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ENRCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.etagenLoeschenButton = new System.Windows.Forms.Button();
            this.etagenBTB = new System.Windows.Forms.TextBox();
            this.etagenSpeichernButton = new System.Windows.Forms.Button();
            this.suchBox = new System.Windows.Forms.GroupBox();
            this.suchenView = new System.Windows.Forms.DataGridView();
            this.KennzeichenCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pplatzNR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.etagenNrCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.freiePlaetzeLabel = new System.Windows.Forms.Label();
            this.button13 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.tBSuche = new System.Windows.Forms.TextBox();
            this.loginBox = new System.Windows.Forms.GroupBox();
            this.passwortLabel = new System.Windows.Forms.Label();
            this.namenLabel = new System.Windows.Forms.Label();
            this.namenTB = new System.Windows.Forms.TextBox();
            this.passwortTB = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.userBox.SuspendLayout();
            this.ausfahrtBox.SuspendLayout();
            this.einfahrtBox.SuspendLayout();
            this.adminBox.SuspendLayout();
            this.parkplatzBBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.parkplatzView)).BeginInit();
            this.etagenBBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.etagenView)).BeginInit();
            this.suchBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.suchenView)).BeginInit();
            this.loginBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // userBox
            // 
            this.userBox.Controls.Add(this.ausfahrtBox);
            this.userBox.Controls.Add(this.einfahrtBox);
            this.userBox.Controls.Add(this.adminLoginLabel);
            this.userBox.Location = new System.Drawing.Point(26, 25);
            this.userBox.Name = "userBox";
            this.userBox.Size = new System.Drawing.Size(352, 634);
            this.userBox.TabIndex = 0;
            this.userBox.TabStop = false;
            this.userBox.Text = "User";
            // 
            // ausfahrtBox
            // 
            this.ausfahrtBox.Controls.Add(this.kennzeichenAusfahrtBox);
            this.ausfahrtBox.Controls.Add(this.kennzeichenAusfahrtLabel);
            this.ausfahrtBox.Controls.Add(this.ausfahrtButton);
            this.ausfahrtBox.Location = new System.Drawing.Point(71, 280);
            this.ausfahrtBox.Name = "ausfahrtBox";
            this.ausfahrtBox.Size = new System.Drawing.Size(200, 171);
            this.ausfahrtBox.TabIndex = 16;
            this.ausfahrtBox.TabStop = false;
            this.ausfahrtBox.Text = "Ausfahrt";
            // 
            // kennzeichenAusfahrtBox
            // 
            this.kennzeichenAusfahrtBox.Location = new System.Drawing.Point(37, 73);
            this.kennzeichenAusfahrtBox.Name = "kennzeichenAusfahrtBox";
            this.kennzeichenAusfahrtBox.Size = new System.Drawing.Size(100, 20);
            this.kennzeichenAusfahrtBox.TabIndex = 13;
            // 
            // kennzeichenAusfahrtLabel
            // 
            this.kennzeichenAusfahrtLabel.AutoSize = true;
            this.kennzeichenAusfahrtLabel.Location = new System.Drawing.Point(29, 41);
            this.kennzeichenAusfahrtLabel.Name = "kennzeichenAusfahrtLabel";
            this.kennzeichenAusfahrtLabel.Size = new System.Drawing.Size(140, 13);
            this.kennzeichenAusfahrtLabel.TabIndex = 14;
            this.kennzeichenAusfahrtLabel.Text = "Bitte Kennzeichen eingeben";
            // 
            // ausfahrtButton
            // 
            this.ausfahrtButton.Location = new System.Drawing.Point(52, 117);
            this.ausfahrtButton.Name = "ausfahrtButton";
            this.ausfahrtButton.Size = new System.Drawing.Size(75, 23);
            this.ausfahrtButton.TabIndex = 10;
            this.ausfahrtButton.Text = "Ausfahrt";
            this.ausfahrtButton.UseVisualStyleBackColor = true;
            this.ausfahrtButton.Click += new System.EventHandler(this.ausfahrtButton_Click_1);
            // 
            // einfahrtBox
            // 
            this.einfahrtBox.Controls.Add(this.motorradRadioButton);
            this.einfahrtBox.Controls.Add(this.kennzeichenEingabeBox);
            this.einfahrtBox.Controls.Add(this.einfahrtButton);
            this.einfahrtBox.Controls.Add(this.label1);
            this.einfahrtBox.Controls.Add(this.autoRadioButton);
            this.einfahrtBox.Location = new System.Drawing.Point(71, 29);
            this.einfahrtBox.Name = "einfahrtBox";
            this.einfahrtBox.Size = new System.Drawing.Size(200, 213);
            this.einfahrtBox.TabIndex = 15;
            this.einfahrtBox.TabStop = false;
            this.einfahrtBox.Text = "Einfahrt";
            // 
            // motorradRadioButton
            // 
            this.motorradRadioButton.AutoSize = true;
            this.motorradRadioButton.Location = new System.Drawing.Point(60, 49);
            this.motorradRadioButton.Name = "motorradRadioButton";
            this.motorradRadioButton.Size = new System.Drawing.Size(67, 17);
            this.motorradRadioButton.TabIndex = 14;
            this.motorradRadioButton.TabStop = true;
            this.motorradRadioButton.Text = "Motorrad";
            this.motorradRadioButton.UseVisualStyleBackColor = true;
            // 
            // kennzeichenEingabeBox
            // 
            this.kennzeichenEingabeBox.Location = new System.Drawing.Point(52, 125);
            this.kennzeichenEingabeBox.Name = "kennzeichenEingabeBox";
            this.kennzeichenEingabeBox.Size = new System.Drawing.Size(100, 20);
            this.kennzeichenEingabeBox.TabIndex = 11;
            // 
            // einfahrtButton
            // 
            this.einfahrtButton.Location = new System.Drawing.Point(60, 167);
            this.einfahrtButton.Name = "einfahrtButton";
            this.einfahrtButton.Size = new System.Drawing.Size(75, 23);
            this.einfahrtButton.TabIndex = 9;
            this.einfahrtButton.Text = "Einfahrt";
            this.einfahrtButton.UseVisualStyleBackColor = true;
            this.einfahrtButton.Click += new System.EventHandler(this.einfahrtButton_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Bitte Kennzeichen eingeben";
            // 
            // autoRadioButton
            // 
            this.autoRadioButton.AutoSize = true;
            this.autoRadioButton.Location = new System.Drawing.Point(60, 16);
            this.autoRadioButton.Name = "autoRadioButton";
            this.autoRadioButton.Size = new System.Drawing.Size(47, 17);
            this.autoRadioButton.TabIndex = 13;
            this.autoRadioButton.TabStop = true;
            this.autoRadioButton.Text = "Auto";
            this.autoRadioButton.UseVisualStyleBackColor = true;
            // 
            // adminLoginLabel
            // 
            this.adminLoginLabel.AutoSize = true;
            this.adminLoginLabel.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.adminLoginLabel.Location = new System.Drawing.Point(128, 506);
            this.adminLoginLabel.Name = "adminLoginLabel";
            this.adminLoginLabel.Size = new System.Drawing.Size(65, 13);
            this.adminLoginLabel.TabIndex = 2;
            this.adminLoginLabel.Text = "Admin Login";
            this.adminLoginLabel.Click += new System.EventHandler(this.adminLoginLabel_Click);
            // 
            // adminBox
            // 
            this.adminBox.Controls.Add(this.zurueckLabel);
            this.adminBox.Controls.Add(this.parkplatzBBox);
            this.adminBox.Controls.Add(this.etagenBBox);
            this.adminBox.Controls.Add(this.suchBox);
            this.adminBox.Controls.Add(this.loginBox);
            this.adminBox.Location = new System.Drawing.Point(403, 25);
            this.adminBox.Name = "adminBox";
            this.adminBox.Size = new System.Drawing.Size(375, 634);
            this.adminBox.TabIndex = 1;
            this.adminBox.TabStop = false;
            this.adminBox.Text = "Admin";
            this.adminBox.Visible = false;
            // 
            // zurueckLabel
            // 
            this.zurueckLabel.AutoSize = true;
            this.zurueckLabel.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.zurueckLabel.Location = new System.Drawing.Point(153, 618);
            this.zurueckLabel.Name = "zurueckLabel";
            this.zurueckLabel.Size = new System.Drawing.Size(41, 13);
            this.zurueckLabel.TabIndex = 2;
            this.zurueckLabel.Text = "Zurück";
            this.zurueckLabel.Click += new System.EventHandler(this.zurueckLabel_Click);
            // 
            // parkplatzBBox
            // 
            this.parkplatzBBox.Controls.Add(this.parkplatzView);
            this.parkplatzBBox.Controls.Add(this.parkplatzBLabel);
            this.parkplatzBBox.Controls.Add(this.etagePPBLabel);
            this.parkplatzBBox.Controls.Add(this.parkplatzBox1);
            this.parkplatzBBox.Controls.Add(this.parkplatzLoeschenButton);
            this.parkplatzBBox.Controls.Add(this.etagenPPBTB);
            this.parkplatzBBox.Controls.Add(this.parkplatzSpeichernButton);
            this.parkplatzBBox.Enabled = false;
            this.parkplatzBBox.Location = new System.Drawing.Point(15, 467);
            this.parkplatzBBox.Name = "parkplatzBBox";
            this.parkplatzBBox.Size = new System.Drawing.Size(354, 148);
            this.parkplatzBBox.TabIndex = 1;
            this.parkplatzBBox.TabStop = false;
            this.parkplatzBBox.Text = "Parkplätze Bearbeiten";
            // 
            // parkplatzView
            // 
            this.parkplatzView.AllowUserToAddRows = false;
            this.parkplatzView.AllowUserToDeleteRows = false;
            this.parkplatzView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.parkplatzView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.parkplatzView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ParkIDCOl,
            this.ParkNRCol,
            this.ParkEID});
            this.parkplatzView.Location = new System.Drawing.Point(171, 21);
            this.parkplatzView.Name = "parkplatzView";
            this.parkplatzView.ReadOnly = true;
            this.parkplatzView.Size = new System.Drawing.Size(177, 103);
            this.parkplatzView.TabIndex = 19;
            // 
            // ParkIDCOl
            // 
            this.ParkIDCOl.HeaderText = "ID";
            this.ParkIDCOl.Name = "ParkIDCOl";
            this.ParkIDCOl.ReadOnly = true;
            // 
            // ParkNRCol
            // 
            this.ParkNRCol.HeaderText = "NR";
            this.ParkNRCol.Name = "ParkNRCol";
            this.ParkNRCol.ReadOnly = true;
            // 
            // ParkEID
            // 
            this.ParkEID.HeaderText = "EtNR";
            this.ParkEID.Name = "ParkEID";
            this.ParkEID.ReadOnly = true;
            // 
            // parkplatzBLabel
            // 
            this.parkplatzBLabel.AutoSize = true;
            this.parkplatzBLabel.Location = new System.Drawing.Point(6, 78);
            this.parkplatzBLabel.Name = "parkplatzBLabel";
            this.parkplatzBLabel.Size = new System.Drawing.Size(54, 13);
            this.parkplatzBLabel.TabIndex = 18;
            this.parkplatzBLabel.Text = "Parkplatz ";
            // 
            // etagePPBLabel
            // 
            this.etagePPBLabel.AutoSize = true;
            this.etagePPBLabel.Location = new System.Drawing.Point(13, 33);
            this.etagePPBLabel.Name = "etagePPBLabel";
            this.etagePPBLabel.Size = new System.Drawing.Size(35, 13);
            this.etagePPBLabel.TabIndex = 17;
            this.etagePPBLabel.Text = "Etage";
            // 
            // parkplatzBox1
            // 
            this.parkplatzBox1.Location = new System.Drawing.Point(61, 75);
            this.parkplatzBox1.Name = "parkplatzBox1";
            this.parkplatzBox1.Size = new System.Drawing.Size(34, 20);
            this.parkplatzBox1.TabIndex = 12;
            // 
            // parkplatzLoeschenButton
            // 
            this.parkplatzLoeschenButton.Location = new System.Drawing.Point(90, 101);
            this.parkplatzLoeschenButton.Name = "parkplatzLoeschenButton";
            this.parkplatzLoeschenButton.Size = new System.Drawing.Size(75, 23);
            this.parkplatzLoeschenButton.TabIndex = 11;
            this.parkplatzLoeschenButton.Text = "Löschen";
            this.parkplatzLoeschenButton.UseVisualStyleBackColor = true;
            this.parkplatzLoeschenButton.Click += new System.EventHandler(this.parkplatzLoeschenButton_Click);
            // 
            // etagenPPBTB
            // 
            this.etagenPPBTB.Location = new System.Drawing.Point(61, 33);
            this.etagenPPBTB.Name = "etagenPPBTB";
            this.etagenPPBTB.Size = new System.Drawing.Size(34, 20);
            this.etagenPPBTB.TabIndex = 10;
            // 
            // parkplatzSpeichernButton
            // 
            this.parkplatzSpeichernButton.Location = new System.Drawing.Point(9, 99);
            this.parkplatzSpeichernButton.Name = "parkplatzSpeichernButton";
            this.parkplatzSpeichernButton.Size = new System.Drawing.Size(75, 23);
            this.parkplatzSpeichernButton.TabIndex = 9;
            this.parkplatzSpeichernButton.Text = "Speichern";
            this.parkplatzSpeichernButton.UseVisualStyleBackColor = true;
            this.parkplatzSpeichernButton.Click += new System.EventHandler(this.parkplatzSpeichernButton_Click);
            // 
            // etagenBBox
            // 
            this.etagenBBox.Controls.Add(this.etagenView);
            this.etagenBBox.Controls.Add(this.etagenLoeschenButton);
            this.etagenBBox.Controls.Add(this.etagenBTB);
            this.etagenBBox.Controls.Add(this.etagenSpeichernButton);
            this.etagenBBox.Enabled = false;
            this.etagenBBox.Location = new System.Drawing.Point(15, 354);
            this.etagenBBox.Name = "etagenBBox";
            this.etagenBBox.Size = new System.Drawing.Size(338, 107);
            this.etagenBBox.TabIndex = 1;
            this.etagenBBox.TabStop = false;
            this.etagenBBox.Text = "Etagen Bearbeiten";
            // 
            // etagenView
            // 
            this.etagenView.AllowUserToAddRows = false;
            this.etagenView.AllowUserToDeleteRows = false;
            this.etagenView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.etagenView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.etagenView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EIDCol,
            this.ENRCol});
            this.etagenView.Location = new System.Drawing.Point(16, 17);
            this.etagenView.Name = "etagenView";
            this.etagenView.ReadOnly = true;
            this.etagenView.Size = new System.Drawing.Size(202, 80);
            this.etagenView.TabIndex = 9;
            // 
            // EIDCol
            // 
            this.EIDCol.HeaderText = "Etagen ID";
            this.EIDCol.Name = "EIDCol";
            this.EIDCol.ReadOnly = true;
            // 
            // ENRCol
            // 
            this.ENRCol.HeaderText = "EtagenNR";
            this.ENRCol.Name = "ENRCol";
            this.ENRCol.ReadOnly = true;
            // 
            // etagenLoeschenButton
            // 
            this.etagenLoeschenButton.Location = new System.Drawing.Point(243, 74);
            this.etagenLoeschenButton.Name = "etagenLoeschenButton";
            this.etagenLoeschenButton.Size = new System.Drawing.Size(75, 23);
            this.etagenLoeschenButton.TabIndex = 8;
            this.etagenLoeschenButton.Text = "Löschen";
            this.etagenLoeschenButton.UseVisualStyleBackColor = true;
            this.etagenLoeschenButton.Click += new System.EventHandler(this.etagenLoeschenButton_Click);
            // 
            // etagenBTB
            // 
            this.etagenBTB.Location = new System.Drawing.Point(243, 17);
            this.etagenBTB.Name = "etagenBTB";
            this.etagenBTB.Size = new System.Drawing.Size(75, 20);
            this.etagenBTB.TabIndex = 7;
            // 
            // etagenSpeichernButton
            // 
            this.etagenSpeichernButton.Location = new System.Drawing.Point(243, 43);
            this.etagenSpeichernButton.Name = "etagenSpeichernButton";
            this.etagenSpeichernButton.Size = new System.Drawing.Size(75, 23);
            this.etagenSpeichernButton.TabIndex = 6;
            this.etagenSpeichernButton.Text = "Speichern";
            this.etagenSpeichernButton.UseVisualStyleBackColor = true;
            this.etagenSpeichernButton.Click += new System.EventHandler(this.etagenSpeichernButton_Click);
            // 
            // suchBox
            // 
            this.suchBox.Controls.Add(this.suchenView);
            this.suchBox.Controls.Add(this.freiePlaetzeLabel);
            this.suchBox.Controls.Add(this.button13);
            this.suchBox.Controls.Add(this.button12);
            this.suchBox.Controls.Add(this.label4);
            this.suchBox.Controls.Add(this.tBSuche);
            this.suchBox.Enabled = false;
            this.suchBox.Location = new System.Drawing.Point(15, 180);
            this.suchBox.Name = "suchBox";
            this.suchBox.Size = new System.Drawing.Size(338, 168);
            this.suchBox.TabIndex = 1;
            this.suchBox.TabStop = false;
            this.suchBox.Text = "Suchen";
            // 
            // suchenView
            // 
            this.suchenView.AllowUserToAddRows = false;
            this.suchenView.AllowUserToDeleteRows = false;
            this.suchenView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.suchenView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.suchenView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.suchenView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.KennzeichenCol,
            this.pplatzNR,
            this.etagenNrCol});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.suchenView.DefaultCellStyle = dataGridViewCellStyle5;
            this.suchenView.Location = new System.Drawing.Point(115, 19);
            this.suchenView.Name = "suchenView";
            this.suchenView.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.suchenView.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.suchenView.Size = new System.Drawing.Size(217, 72);
            this.suchenView.TabIndex = 13;
            // 
            // KennzeichenCol
            // 
            this.KennzeichenCol.HeaderText = "F-ID";
            this.KennzeichenCol.Name = "KennzeichenCol";
            this.KennzeichenCol.ReadOnly = true;
            // 
            // pplatzNR
            // 
            this.pplatzNR.HeaderText = "PPL-NR";
            this.pplatzNR.Name = "pplatzNR";
            this.pplatzNR.ReadOnly = true;
            // 
            // etagenNrCol
            // 
            this.etagenNrCol.HeaderText = "Et-NR";
            this.etagenNrCol.Name = "etagenNrCol";
            this.etagenNrCol.ReadOnly = true;
            // 
            // freiePlaetzeLabel
            // 
            this.freiePlaetzeLabel.AutoSize = true;
            this.freiePlaetzeLabel.Location = new System.Drawing.Point(207, 124);
            this.freiePlaetzeLabel.Name = "freiePlaetzeLabel";
            this.freiePlaetzeLabel.Size = new System.Drawing.Size(13, 13);
            this.freiePlaetzeLabel.TabIndex = 10;
            this.freiePlaetzeLabel.Text = "0";
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(20, 119);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(151, 23);
            this.button13.TabIndex = 12;
            this.button13.Text = "Anzahl Freier Plätze";
            this.button13.UseVisualStyleBackColor = true;
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(20, 68);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(75, 23);
            this.button12.TabIndex = 10;
            this.button12.Text = "Suchen";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(46, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Suche";
            // 
            // tBSuche
            // 
            this.tBSuche.Location = new System.Drawing.Point(9, 42);
            this.tBSuche.Name = "tBSuche";
            this.tBSuche.Size = new System.Drawing.Size(100, 20);
            this.tBSuche.TabIndex = 10;
            // 
            // loginBox
            // 
            this.loginBox.Controls.Add(this.passwortLabel);
            this.loginBox.Controls.Add(this.namenLabel);
            this.loginBox.Controls.Add(this.namenTB);
            this.loginBox.Controls.Add(this.passwortTB);
            this.loginBox.Controls.Add(this.loginButton);
            this.loginBox.Location = new System.Drawing.Point(15, 29);
            this.loginBox.Name = "loginBox";
            this.loginBox.Size = new System.Drawing.Size(338, 145);
            this.loginBox.TabIndex = 1;
            this.loginBox.TabStop = false;
            this.loginBox.Text = "Login";
            // 
            // passwortLabel
            // 
            this.passwortLabel.AutoSize = true;
            this.passwortLabel.Location = new System.Drawing.Point(6, 65);
            this.passwortLabel.Name = "passwortLabel";
            this.passwortLabel.Size = new System.Drawing.Size(50, 13);
            this.passwortLabel.TabIndex = 9;
            this.passwortLabel.Text = "Passwort";
            // 
            // namenLabel
            // 
            this.namenLabel.AutoSize = true;
            this.namenLabel.Location = new System.Drawing.Point(6, 26);
            this.namenLabel.Name = "namenLabel";
            this.namenLabel.Size = new System.Drawing.Size(35, 13);
            this.namenLabel.TabIndex = 8;
            this.namenLabel.Text = "Name";
            // 
            // namenTB
            // 
            this.namenTB.Location = new System.Drawing.Point(104, 19);
            this.namenTB.Name = "namenTB";
            this.namenTB.Size = new System.Drawing.Size(100, 20);
            this.namenTB.TabIndex = 7;
            // 
            // passwortTB
            // 
            this.passwortTB.Location = new System.Drawing.Point(104, 62);
            this.passwortTB.Name = "passwortTB";
            this.passwortTB.Size = new System.Drawing.Size(100, 20);
            this.passwortTB.TabIndex = 6;
            // 
            // loginButton
            // 
            this.loginButton.Location = new System.Drawing.Point(104, 98);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(75, 23);
            this.loginButton.TabIndex = 2;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = true;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 688);
            this.Controls.Add(this.adminBox);
            this.Controls.Add(this.userBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.userBox.ResumeLayout(false);
            this.userBox.PerformLayout();
            this.ausfahrtBox.ResumeLayout(false);
            this.ausfahrtBox.PerformLayout();
            this.einfahrtBox.ResumeLayout(false);
            this.einfahrtBox.PerformLayout();
            this.adminBox.ResumeLayout(false);
            this.adminBox.PerformLayout();
            this.parkplatzBBox.ResumeLayout(false);
            this.parkplatzBBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.parkplatzView)).EndInit();
            this.etagenBBox.ResumeLayout(false);
            this.etagenBBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.etagenView)).EndInit();
            this.suchBox.ResumeLayout(false);
            this.suchBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.suchenView)).EndInit();
            this.loginBox.ResumeLayout(false);
            this.loginBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox userBox;
        private System.Windows.Forms.Label adminLoginLabel;
        private System.Windows.Forms.GroupBox adminBox;
        private System.Windows.Forms.GroupBox parkplatzBBox;
        private System.Windows.Forms.Label parkplatzBLabel;
        private System.Windows.Forms.Label etagePPBLabel;
        private System.Windows.Forms.TextBox parkplatzBox1;
        private System.Windows.Forms.Button parkplatzLoeschenButton;
        private System.Windows.Forms.TextBox etagenPPBTB;
        private System.Windows.Forms.Button parkplatzSpeichernButton;
        private System.Windows.Forms.GroupBox etagenBBox;
        private System.Windows.Forms.Button etagenLoeschenButton;
        private System.Windows.Forms.TextBox etagenBTB;
        private System.Windows.Forms.Button etagenSpeichernButton;
        private System.Windows.Forms.GroupBox suchBox;
        private System.Windows.Forms.Label freiePlaetzeLabel;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tBSuche;
        private System.Windows.Forms.GroupBox loginBox;
        private System.Windows.Forms.Label passwortLabel;
        private System.Windows.Forms.Label namenLabel;
        private System.Windows.Forms.TextBox namenTB;
        private System.Windows.Forms.TextBox passwortTB;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Label zurueckLabel;
        private System.Windows.Forms.GroupBox ausfahrtBox;
        private System.Windows.Forms.TextBox kennzeichenAusfahrtBox;
        private System.Windows.Forms.Label kennzeichenAusfahrtLabel;
        private System.Windows.Forms.Button ausfahrtButton;
        private System.Windows.Forms.GroupBox einfahrtBox;
        private System.Windows.Forms.RadioButton motorradRadioButton;
        private System.Windows.Forms.TextBox kennzeichenEingabeBox;
        private System.Windows.Forms.Button einfahrtButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton autoRadioButton;
        private System.Windows.Forms.DataGridView etagenView;
        private System.Windows.Forms.DataGridViewTextBoxColumn EIDCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ENRCol;
        private System.Windows.Forms.DataGridView parkplatzView;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParkIDCOl;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParkNRCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParkEID;
        private System.Windows.Forms.DataGridView suchenView;
        private System.Windows.Forms.DataGridViewTextBoxColumn KennzeichenCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn pplatzNR;
        private System.Windows.Forms.DataGridViewTextBoxColumn etagenNrCol;
    }
}

