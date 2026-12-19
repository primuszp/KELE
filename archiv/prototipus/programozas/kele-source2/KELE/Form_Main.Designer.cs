namespace KELE
{
    partial class Form_Main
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Main));
            this.imageList_Main = new System.Windows.Forms.ImageList(this.components);
            this.tabPage_Measurement = new System.Windows.Forms.TabPage();
            this.graph_Section = new ZedGraph.ZedGraphControl();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel_Inclinometer = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel_X = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel_Laser = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel_SerialString = new System.Windows.Forms.ToolStripLabel();
            this.progressBar_Scan = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStrip_Measurement = new System.Windows.Forms.ToolStrip();
            this.toolStripButton_Section_New = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Section_Delete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton_PreviousSection = new System.Windows.Forms.ToolStripButton();
            this.toolStripComboBox_Section = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton_ChangeSection = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_NextSection = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton_MoveToStart = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Measure_Scan = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Measure_Ok = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Measure_Cancel = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tabPage_Settings = new System.Windows.Forms.TabPage();
            this.toolStrip_Seetings_Measurement = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel4 = new System.Windows.Forms.ToolStripLabel();
            this.TextBox_RoadName = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton_SectionDistance = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStrip_Serial = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton_RefreshPorts = new System.Windows.Forms.ToolStripButton();
            this.toolStripComboBox_COMPorts = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripComboBox_BaudRate = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton_Connect = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStrip_Project = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton_Project_New = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton__Project_Open = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Project_Save = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_Project_SaveAs = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.tabControl_Main = new System.Windows.Forms.TabControl();
            this.serialPort_Main = new System.IO.Ports.SerialPort(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer_Measurement = new System.Windows.Forms.Timer(this.components);
            this.timer_SerialReader = new System.Windows.Forms.Timer(this.components);
            this.tabPage_Measurement.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.toolStrip_Measurement.SuspendLayout();
            this.tabPage_Settings.SuspendLayout();
            this.toolStrip_Seetings_Measurement.SuspendLayout();
            this.toolStrip_Serial.SuspendLayout();
            this.toolStrip_Project.SuspendLayout();
            this.tabControl_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList_Main
            // 
            this.imageList_Main.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList_Main.ImageStream")));
            this.imageList_Main.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList_Main.Images.SetKeyName(0, "Settings_16.png");
            this.imageList_Main.Images.SetKeyName(1, "Measurement_16.png");
            // 
            // tabPage_Measurement
            // 
            this.tabPage_Measurement.Controls.Add(this.graph_Section);
            this.tabPage_Measurement.Controls.Add(this.toolStrip1);
            this.tabPage_Measurement.Controls.Add(this.toolStrip_Measurement);
            this.tabPage_Measurement.ImageKey = "Measurement_16.png";
            this.tabPage_Measurement.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Measurement.Name = "tabPage_Measurement";
            this.tabPage_Measurement.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Measurement.Size = new System.Drawing.Size(792, 451);
            this.tabPage_Measurement.TabIndex = 0;
            this.tabPage_Measurement.Text = "Mérés";
            this.tabPage_Measurement.UseVisualStyleBackColor = true;
            // 
            // graph_Section
            // 
            this.graph_Section.Dock = System.Windows.Forms.DockStyle.Fill;
            this.graph_Section.Location = new System.Drawing.Point(3, 74);
            this.graph_Section.Margin = new System.Windows.Forms.Padding(4);
            this.graph_Section.Name = "graph_Section";
            this.graph_Section.ScrollGrace = 0;
            this.graph_Section.ScrollMaxX = 0;
            this.graph_Section.ScrollMaxY = 0;
            this.graph_Section.ScrollMaxY2 = 0;
            this.graph_Section.ScrollMinX = 0;
            this.graph_Section.ScrollMinY = 0;
            this.graph_Section.ScrollMinY2 = 0;
            this.graph_Section.Size = new System.Drawing.Size(786, 374);
            this.graph_Section.TabIndex = 9;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel_Inclinometer,
            this.toolStripLabel_X,
            this.toolStripLabel_Laser,
            this.toolStripSeparator12,
            this.toolStripLabel_SerialString,
            this.progressBar_Scan});
            this.toolStrip1.Location = new System.Drawing.Point(3, 49);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(786, 25);
            this.toolStrip1.Stretch = true;
            this.toolStrip1.TabIndex = 8;
            this.toolStrip1.Tag = "Section_Delete";
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel_Inclinometer
            // 
            this.toolStripLabel_Inclinometer.AutoSize = false;
            this.toolStripLabel_Inclinometer.Name = "toolStripLabel_Inclinometer";
            this.toolStripLabel_Inclinometer.Size = new System.Drawing.Size(100, 22);
            this.toolStripLabel_Inclinometer.Text = "Dőlés: 0000";
            this.toolStripLabel_Inclinometer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripLabel_X
            // 
            this.toolStripLabel_X.AutoSize = false;
            this.toolStripLabel_X.Name = "toolStripLabel_X";
            this.toolStripLabel_X.Size = new System.Drawing.Size(80, 22);
            this.toolStripLabel_X.Text = "X:";
            this.toolStripLabel_X.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripLabel_Laser
            // 
            this.toolStripLabel_Laser.AutoSize = false;
            this.toolStripLabel_Laser.Name = "toolStripLabel_Laser";
            this.toolStripLabel_Laser.Size = new System.Drawing.Size(100, 22);
            this.toolStripLabel_Laser.Text = "DZ:";
            this.toolStripLabel_Laser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripSeparator12
            // 
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            this.toolStripSeparator12.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLabel_SerialString
            // 
            this.toolStripLabel_SerialString.AutoSize = false;
            this.toolStripLabel_SerialString.Name = "toolStripLabel_SerialString";
            this.toolStripLabel_SerialString.Size = new System.Drawing.Size(120, 22);
            // 
            // progressBar_Scan
            // 
            this.progressBar_Scan.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.progressBar_Scan.Maximum = 30;
            this.progressBar_Scan.Name = "progressBar_Scan";
            this.progressBar_Scan.Size = new System.Drawing.Size(120, 43);
            this.progressBar_Scan.Step = 1;
            this.progressBar_Scan.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar_Scan.Visible = false;
            // 
            // toolStrip_Measurement
            // 
            this.toolStrip_Measurement.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip_Measurement.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip_Measurement.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip_Measurement.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton_Section_New,
            this.toolStripButton_Section_Delete,
            this.toolStripSeparator3,
            this.toolStripButton_PreviousSection,
            this.toolStripComboBox_Section,
            this.toolStripButton_ChangeSection,
            this.toolStripButton_NextSection,
            this.toolStripSeparator2,
            this.toolStripButton_MoveToStart,
            this.toolStripButton_Measure_Scan,
            this.toolStripButton_Measure_Ok,
            this.toolStripButton_Measure_Cancel,
            this.toolStripSeparator4});
            this.toolStrip_Measurement.Location = new System.Drawing.Point(3, 3);
            this.toolStrip_Measurement.Name = "toolStrip_Measurement";
            this.toolStrip_Measurement.Size = new System.Drawing.Size(786, 46);
            this.toolStrip_Measurement.Stretch = true;
            this.toolStrip_Measurement.TabIndex = 6;
            this.toolStrip_Measurement.Tag = "Section_Delete";
            this.toolStrip_Measurement.Text = "toolStrip1";
            // 
            // toolStripButton_Section_New
            // 
            this.toolStripButton_Section_New.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Section_New.Image")));
            this.toolStripButton_Section_New.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Section_New.Name = "toolStripButton_Section_New";
            this.toolStripButton_Section_New.Size = new System.Drawing.Size(69, 43);
            this.toolStripButton_Section_New.Tag = "Section_New";
            this.toolStripButton_Section_New.Text = "Új szelvény";
            this.toolStripButton_Section_New.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Section_New.Click += new System.EventHandler(this.toolStripButton_Section_New_Click);
            // 
            // toolStripButton_Section_Delete
            // 
            this.toolStripButton_Section_Delete.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Section_Delete.Image")));
            this.toolStripButton_Section_Delete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Section_Delete.Name = "toolStripButton_Section_Delete";
            this.toolStripButton_Section_Delete.Size = new System.Drawing.Size(39, 43);
            this.toolStripButton_Section_Delete.Tag = "Section_Delete";
            this.toolStripButton_Section_Delete.Text = "Töröl";
            this.toolStripButton_Section_Delete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 46);
            // 
            // toolStripButton_PreviousSection
            // 
            this.toolStripButton_PreviousSection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton_PreviousSection.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_PreviousSection.Image")));
            this.toolStripButton_PreviousSection.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_PreviousSection.Name = "toolStripButton_PreviousSection";
            this.toolStripButton_PreviousSection.Size = new System.Drawing.Size(28, 43);
            this.toolStripButton_PreviousSection.Tag = "Section_Previous";
            this.toolStripButton_PreviousSection.Text = "Előző keresztszelvény";
            // 
            // toolStripComboBox_Section
            // 
            this.toolStripComboBox_Section.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.toolStripComboBox_Section.ForeColor = System.Drawing.Color.Red;
            this.toolStripComboBox_Section.Name = "toolStripComboBox_Section";
            this.toolStripComboBox_Section.Size = new System.Drawing.Size(121, 46);
            // 
            // toolStripButton_ChangeSection
            // 
            this.toolStripButton_ChangeSection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton_ChangeSection.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_ChangeSection.Image")));
            this.toolStripButton_ChangeSection.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_ChangeSection.Name = "toolStripButton_ChangeSection";
            this.toolStripButton_ChangeSection.Size = new System.Drawing.Size(91, 43);
            this.toolStripButton_ChangeSection.Text = "Szelvényérték...";
            this.toolStripButton_ChangeSection.Click += new System.EventHandler(this.toolStripButton_ChangeSection_Click);
            // 
            // toolStripButton_NextSection
            // 
            this.toolStripButton_NextSection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton_NextSection.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_NextSection.Image")));
            this.toolStripButton_NextSection.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_NextSection.Name = "toolStripButton_NextSection";
            this.toolStripButton_NextSection.Size = new System.Drawing.Size(28, 43);
            this.toolStripButton_NextSection.Tag = "Section_Next";
            this.toolStripButton_NextSection.Text = "Következő keresztszelvény";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 46);
            // 
            // toolStripButton_MoveToStart
            // 
            this.toolStripButton_MoveToStart.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_MoveToStart.Image")));
            this.toolStripButton_MoveToStart.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_MoveToStart.Name = "toolStripButton_MoveToStart";
            this.toolStripButton_MoveToStart.Size = new System.Drawing.Size(84, 43);
            this.toolStripButton_MoveToStart.Text = "Kezdő pozíció";
            this.toolStripButton_MoveToStart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_MoveToStart.Click += new System.EventHandler(this.toolStripButton_MoveToStart_Click);
            // 
            // toolStripButton_Measure_Scan
            // 
            this.toolStripButton_Measure_Scan.CheckOnClick = true;
            this.toolStripButton_Measure_Scan.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Measure_Scan.Image")));
            this.toolStripButton_Measure_Scan.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Measure_Scan.Name = "toolStripButton_Measure_Scan";
            this.toolStripButton_Measure_Scan.Size = new System.Drawing.Size(87, 43);
            this.toolStripButton_Measure_Scan.Tag = "Measure_Scan";
            this.toolStripButton_Measure_Scan.Text = "Mérés indítása";
            this.toolStripButton_Measure_Scan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Measure_Scan.Click += new System.EventHandler(this.toolStripButton_Measure_Scan_Click);
            // 
            // toolStripButton_Measure_Ok
            // 
            this.toolStripButton_Measure_Ok.Enabled = false;
            this.toolStripButton_Measure_Ok.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Measure_Ok.Image")));
            this.toolStripButton_Measure_Ok.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Measure_Ok.Name = "toolStripButton_Measure_Ok";
            this.toolStripButton_Measure_Ok.Size = new System.Drawing.Size(91, 43);
            this.toolStripButton_Measure_Ok.Tag = "Measure_Ok";
            this.toolStripButton_Measure_Ok.Text = "Mérés mentése";
            this.toolStripButton_Measure_Ok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Measure_Ok.Click += new System.EventHandler(this.toolStripButton_Measure_Ok_Click);
            // 
            // toolStripButton_Measure_Cancel
            // 
            this.toolStripButton_Measure_Cancel.Enabled = false;
            this.toolStripButton_Measure_Cancel.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Measure_Cancel.Image")));
            this.toolStripButton_Measure_Cancel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Measure_Cancel.Name = "toolStripButton_Measure_Cancel";
            this.toolStripButton_Measure_Cancel.Size = new System.Drawing.Size(88, 43);
            this.toolStripButton_Measure_Cancel.Text = "Mérés elvetése";
            this.toolStripButton_Measure_Cancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Measure_Cancel.Click += new System.EventHandler(this.toolStripButton_Measure_Cancel_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 46);
            // 
            // tabPage_Settings
            // 
            this.tabPage_Settings.Controls.Add(this.toolStrip_Seetings_Measurement);
            this.tabPage_Settings.Controls.Add(this.toolStrip_Serial);
            this.tabPage_Settings.Controls.Add(this.toolStrip_Project);
            this.tabPage_Settings.ImageKey = "Settings_16.png";
            this.tabPage_Settings.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Settings.Name = "tabPage_Settings";
            this.tabPage_Settings.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Settings.Size = new System.Drawing.Size(792, 451);
            this.tabPage_Settings.TabIndex = 1;
            this.tabPage_Settings.Text = "Beállítások";
            this.tabPage_Settings.UseVisualStyleBackColor = true;
            this.tabPage_Settings.Enter += new System.EventHandler(this.tabPage_Settings_Enter);
            // 
            // toolStrip_Seetings_Measurement
            // 
            this.toolStrip_Seetings_Measurement.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip_Seetings_Measurement.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip_Seetings_Measurement.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip_Seetings_Measurement.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel3,
            this.toolStripSeparator8,
            this.toolStripLabel4,
            this.TextBox_RoadName,
            this.toolStripSeparator9,
            this.toolStripButton_SectionDistance,
            this.toolStripSeparator10});
            this.toolStrip_Seetings_Measurement.Location = new System.Drawing.Point(3, 95);
            this.toolStrip_Seetings_Measurement.Name = "toolStrip_Seetings_Measurement";
            this.toolStrip_Seetings_Measurement.Size = new System.Drawing.Size(786, 31);
            this.toolStrip_Seetings_Measurement.Stretch = true;
            this.toolStrip_Seetings_Measurement.TabIndex = 8;
            this.toolStrip_Seetings_Measurement.Text = "toolStrip1";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.AutoSize = false;
            this.toolStripLabel3.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.Size = new System.Drawing.Size(130, 28);
            this.toolStripLabel3.Text = "Mérés";
            this.toolStripLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripLabel4
            // 
            this.toolStripLabel4.Name = "toolStripLabel4";
            this.toolStripLabel4.Size = new System.Drawing.Size(50, 28);
            this.toolStripLabel4.Text = "Út neve:";
            // 
            // TextBox_RoadName
            // 
            this.TextBox_RoadName.AutoSize = false;
            this.TextBox_RoadName.Name = "TextBox_RoadName";
            this.TextBox_RoadName.Size = new System.Drawing.Size(120, 31);
            this.TextBox_RoadName.TextChanged += new System.EventHandler(this.TextBox_RoadName_TextChanged);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripButton_SectionDistance
            // 
            this.toolStripButton_SectionDistance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton_SectionDistance.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_SectionDistance.Image")));
            this.toolStripButton_SectionDistance.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_SectionDistance.Name = "toolStripButton_SectionDistance";
            this.toolStripButton_SectionDistance.Size = new System.Drawing.Size(104, 28);
            this.toolStripButton_SectionDistance.Text = "Szelvénytáv: 25 m";
            this.toolStripButton_SectionDistance.ToolTipText = "Szelvénytáv megadása";
            this.toolStripButton_SectionDistance.Click += new System.EventHandler(this.toolStripButton_SectionDistance_Click);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStrip_Serial
            // 
            this.toolStrip_Serial.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip_Serial.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip_Serial.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip_Serial.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel2,
            this.toolStripSeparator6,
            this.toolStripButton_RefreshPorts,
            this.toolStripComboBox_COMPorts,
            this.toolStripSeparator11,
            this.toolStripComboBox_BaudRate,
            this.toolStripButton_Connect,
            this.toolStripSeparator1});
            this.toolStrip_Serial.Location = new System.Drawing.Point(3, 49);
            this.toolStrip_Serial.Name = "toolStrip_Serial";
            this.toolStrip_Serial.Size = new System.Drawing.Size(786, 46);
            this.toolStrip_Serial.Stretch = true;
            this.toolStrip_Serial.TabIndex = 7;
            this.toolStrip_Serial.Text = "toolStrip1";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.AutoSize = false;
            this.toolStripLabel2.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(130, 28);
            this.toolStripLabel2.Text = "Kommunikáció";
            this.toolStripLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 46);
            // 
            // toolStripButton_RefreshPorts
            // 
            this.toolStripButton_RefreshPorts.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_RefreshPorts.Image")));
            this.toolStripButton_RefreshPorts.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_RefreshPorts.Name = "toolStripButton_RefreshPorts";
            this.toolStripButton_RefreshPorts.Size = new System.Drawing.Size(86, 43);
            this.toolStripButton_RefreshPorts.Tag = "RefreshPorts";
            this.toolStripButton_RefreshPorts.Text = "COM Portok...";
            this.toolStripButton_RefreshPorts.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_RefreshPorts.Click += new System.EventHandler(this.toolStripButton_Command);
            // 
            // toolStripComboBox_COMPorts
            // 
            this.toolStripComboBox_COMPorts.AutoSize = false;
            this.toolStripComboBox_COMPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toolStripComboBox_COMPorts.Margin = new System.Windows.Forms.Padding(0);
            this.toolStripComboBox_COMPorts.Name = "toolStripComboBox_COMPorts";
            this.toolStripComboBox_COMPorts.Size = new System.Drawing.Size(100, 23);
            this.toolStripComboBox_COMPorts.Tag = "ComboBox_COMPorts";
            this.toolStripComboBox_COMPorts.ToolTipText = "COM port";
            // 
            // toolStripSeparator11
            // 
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new System.Drawing.Size(6, 46);
            // 
            // toolStripComboBox_BaudRate
            // 
            this.toolStripComboBox_BaudRate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.toolStripComboBox_BaudRate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.toolStripComboBox_BaudRate.AutoSize = false;
            this.toolStripComboBox_BaudRate.DropDownWidth = 100;
            this.toolStripComboBox_BaudRate.Name = "toolStripComboBox_BaudRate";
            this.toolStripComboBox_BaudRate.Size = new System.Drawing.Size(100, 23);
            this.toolStripComboBox_BaudRate.Tag = "ComboBox_BaudRate";
            this.toolStripComboBox_BaudRate.ToolTipText = "Baud Rate";
            this.toolStripComboBox_BaudRate.SelectedIndexChanged += new System.EventHandler(this.toolStripComboBox_BaudRate_SelectedIndexChanged);
            this.toolStripComboBox_BaudRate.TextUpdate += new System.EventHandler(this.toolStripComboBox_BaudRate_TextUpdate);
            this.toolStripComboBox_BaudRate.Leave += new System.EventHandler(this.toolStripComboBox_BaudRate_Leave);
            // 
            // toolStripButton_Connect
            // 
            this.toolStripButton_Connect.AutoSize = false;
            this.toolStripButton_Connect.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Connect.Image")));
            this.toolStripButton_Connect.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Connect.Name = "toolStripButton_Connect";
            this.toolStripButton_Connect.Size = new System.Drawing.Size(80, 43);
            this.toolStripButton_Connect.Tag = "Connect";
            this.toolStripButton_Connect.Text = "Csatlakozás";
            this.toolStripButton_Connect.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Connect.Click += new System.EventHandler(this.toolStripButton_Connect_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 46);
            // 
            // toolStrip_Project
            // 
            this.toolStrip_Project.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip_Project.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip_Project.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip_Project.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.toolStripSeparator5,
            this.toolStripButton_Project_New,
            this.toolStripButton__Project_Open,
            this.toolStripButton_Project_Save,
            this.toolStripButton_Project_SaveAs,
            this.toolStripSeparator7});
            this.toolStrip_Project.Location = new System.Drawing.Point(3, 3);
            this.toolStrip_Project.Name = "toolStrip_Project";
            this.toolStrip_Project.Size = new System.Drawing.Size(786, 46);
            this.toolStrip_Project.Stretch = true;
            this.toolStrip_Project.TabIndex = 5;
            this.toolStrip_Project.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.AutoSize = false;
            this.toolStripLabel1.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(130, 28);
            this.toolStripLabel1.Text = "Project";
            this.toolStripLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 46);
            // 
            // toolStripButton_Project_New
            // 
            this.toolStripButton_Project_New.AutoSize = false;
            this.toolStripButton_Project_New.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Project_New.Image")));
            this.toolStripButton_Project_New.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Project_New.Name = "toolStripButton_Project_New";
            this.toolStripButton_Project_New.Size = new System.Drawing.Size(60, 43);
            this.toolStripButton_Project_New.Tag = "Project_New";
            this.toolStripButton_Project_New.Text = "Új";
            this.toolStripButton_Project_New.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // toolStripButton__Project_Open
            // 
            this.toolStripButton__Project_Open.AutoSize = false;
            this.toolStripButton__Project_Open.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton__Project_Open.Image")));
            this.toolStripButton__Project_Open.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.toolStripButton__Project_Open.Name = "toolStripButton__Project_Open";
            this.toolStripButton__Project_Open.Size = new System.Drawing.Size(60, 43);
            this.toolStripButton__Project_Open.Tag = "Project_Open";
            this.toolStripButton__Project_Open.Text = "Megnyit";
            this.toolStripButton__Project_Open.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton__Project_Open.Click += new System.EventHandler(this.toolStripButton__Project_Open_Click);
            // 
            // toolStripButton_Project_Save
            // 
            this.toolStripButton_Project_Save.AutoSize = false;
            this.toolStripButton_Project_Save.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Project_Save.Image")));
            this.toolStripButton_Project_Save.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Project_Save.Name = "toolStripButton_Project_Save";
            this.toolStripButton_Project_Save.Size = new System.Drawing.Size(60, 43);
            this.toolStripButton_Project_Save.Tag = "Project_Save";
            this.toolStripButton_Project_Save.Text = "Ment";
            this.toolStripButton_Project_Save.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Project_Save.Click += new System.EventHandler(this.toolStripButton_Project_Save_Click);
            // 
            // toolStripButton_Project_SaveAs
            // 
            this.toolStripButton_Project_SaveAs.AutoSize = false;
            this.toolStripButton_Project_SaveAs.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_Project_SaveAs.Image")));
            this.toolStripButton_Project_SaveAs.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_Project_SaveAs.Name = "toolStripButton_Project_SaveAs";
            this.toolStripButton_Project_SaveAs.Size = new System.Drawing.Size(60, 43);
            this.toolStripButton_Project_SaveAs.Tag = "Project_SaveAs";
            this.toolStripButton_Project_SaveAs.Text = "Ment...";
            this.toolStripButton_Project_SaveAs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton_Project_SaveAs.ToolTipText = "Mentés másként";
            this.toolStripButton_Project_SaveAs.Click += new System.EventHandler(this.toolStripButton_Project_SaveAs_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 46);
            // 
            // tabControl_Main
            // 
            this.tabControl_Main.Controls.Add(this.tabPage_Settings);
            this.tabControl_Main.Controls.Add(this.tabPage_Measurement);
            this.tabControl_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Main.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.tabControl_Main.ImageList = this.imageList_Main;
            this.tabControl_Main.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Main.Name = "tabControl_Main";
            this.tabControl_Main.SelectedIndex = 0;
            this.tabControl_Main.Size = new System.Drawing.Size(800, 480);
            this.tabControl_Main.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.tabControl_Main.TabIndex = 2;
            // 
            // serialPort_Main
            // 
            this.serialPort_Main.BaudRate = 19200;
            this.serialPort_Main.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort_Main_DataReceived);
            // 
            // timer_Measurement
            // 
            this.timer_Measurement.Interval = 1000;
            this.timer_Measurement.Tick += new System.EventHandler(this.timer_Measurement_Tick);
            // 
            // timer_SerialReader
            // 
            this.timer_SerialReader.Enabled = true;
            this.timer_SerialReader.Tick += new System.EventHandler(this.timer_SerialReader_Tick);
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.tabControl_Main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KELE v1.1";
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.tabPage_Measurement.ResumeLayout(false);
            this.tabPage_Measurement.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.toolStrip_Measurement.ResumeLayout(false);
            this.toolStrip_Measurement.PerformLayout();
            this.tabPage_Settings.ResumeLayout(false);
            this.tabPage_Settings.PerformLayout();
            this.toolStrip_Seetings_Measurement.ResumeLayout(false);
            this.toolStrip_Seetings_Measurement.PerformLayout();
            this.toolStrip_Serial.ResumeLayout(false);
            this.toolStrip_Serial.PerformLayout();
            this.toolStrip_Project.ResumeLayout(false);
            this.toolStrip_Project.PerformLayout();
            this.tabControl_Main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageList_Main;
        private System.Windows.Forms.TabPage tabPage_Measurement;
        private System.Windows.Forms.TabPage tabPage_Settings;
        private System.Windows.Forms.ToolStrip toolStrip_Project;
        private System.Windows.Forms.ToolStripButton toolStripButton_Project_New;
        private System.Windows.Forms.ToolStripButton toolStripButton__Project_Open;
        private System.Windows.Forms.ToolStripButton toolStripButton_Project_Save;
        private System.Windows.Forms.TabControl tabControl_Main;
        private System.Windows.Forms.ToolStrip toolStrip_Measurement;
        private System.Windows.Forms.ToolStripButton toolStripButton_Section_New;
        private System.Windows.Forms.ToolStripButton toolStripButton_PreviousSection;
        private System.Windows.Forms.ToolStripButton toolStripButton_NextSection;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButton_Section_Delete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButton_Measure_Scan;
        private System.Windows.Forms.ToolStripButton toolStripButton_Measure_Ok;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox_Section;
        private System.Windows.Forms.ToolStrip toolStrip_Serial;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox_COMPorts;
        private System.Windows.Forms.ToolStripButton toolStripButton_Connect;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.IO.Ports.SerialPort serialPort_Main;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox_BaudRate;
        private System.Windows.Forms.ToolStripButton toolStripButton_Measure_Cancel;
        private System.Windows.Forms.ToolStripButton toolStripButton_Project_SaveAs;
        private System.Windows.Forms.ToolStrip toolStrip_Seetings_Measurement;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel toolStripLabel4;
        private System.Windows.Forms.ToolStripTextBox TextBox_RoadName;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripButton toolStripButton_SectionDistance;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ToolStripButton toolStripButton_RefreshPorts;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel_Inclinometer;
        private System.Windows.Forms.ToolStripLabel toolStripLabel_X;
        private System.Windows.Forms.ToolStripLabel toolStripLabel_Laser;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private System.Windows.Forms.Timer timer_Measurement;
        private ZedGraph.ZedGraphControl graph_Section;
        private System.Windows.Forms.ToolStripButton toolStripButton_MoveToStart;
        private System.Windows.Forms.ToolStripLabel toolStripLabel_SerialString;
        private System.Windows.Forms.Timer timer_SerialReader;
        private System.Windows.Forms.ToolStripProgressBar progressBar_Scan;
        private System.Windows.Forms.ToolStripButton toolStripButton_ChangeSection;
    }
}

