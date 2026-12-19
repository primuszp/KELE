namespace Kele
{
	partial class MainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose( bool disposing )
		{
			if ( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.fGraph = new ZedGraph.ZedGraphControl();
            this.sStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripContainer = new System.Windows.Forms.ToolStripContainer();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.label1 = new System.Windows.Forms.Label();
            this.listBox = new System.Windows.Forms.ListBox();
            this.tStrip = new System.Windows.Forms.ToolStrip();
            this.tSB_Start = new System.Windows.Forms.ToolStripButton();
            this.tSB_Stop = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tSB_Felvesz = new System.Windows.Forms.ToolStripButton();
            this.tSB_Torles = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tSTB_Section = new System.Windows.Forms.ToolStripTextBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer_Start = new System.Windows.Forms.Timer(this.components);
            this.tSB_p = new System.Windows.Forms.ToolStripButton();
            this.tSB_m = new System.Windows.Forms.ToolStripButton();
            this.toolStripContainer.BottomToolStripPanel.SuspendLayout();
            this.toolStripContainer.ContentPanel.SuspendLayout();
            this.toolStripContainer.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer.SuspendLayout();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.tStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // fGraph
            // 
            this.fGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fGraph.CausesValidation = false;
            this.fGraph.Cursor = System.Windows.Forms.Cursors.Default;
            this.fGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fGraph.EditButtons = System.Windows.Forms.MouseButtons.None;
            this.fGraph.IsEnableHPan = false;
            this.fGraph.IsEnableHZoom = false;
            this.fGraph.IsEnableVPan = false;
            this.fGraph.IsEnableVZoom = false;
            this.fGraph.IsEnableWheelZoom = false;
            this.fGraph.IsPrintFillPage = false;
            this.fGraph.IsPrintKeepAspectRatio = false;
            this.fGraph.IsPrintScaleAll = false;
            this.fGraph.IsShowContextMenu = false;
            this.fGraph.IsShowCopyMessage = false;
            this.fGraph.Location = new System.Drawing.Point(0, 0);
            this.fGraph.Name = "fGraph";
            this.fGraph.PanButtons = System.Windows.Forms.MouseButtons.None;
            this.fGraph.PanButtons2 = System.Windows.Forms.MouseButtons.None;
            this.fGraph.PanModifierKeys = System.Windows.Forms.Keys.None;
            this.fGraph.ScrollGrace = 0;
            this.fGraph.ScrollMaxX = 0;
            this.fGraph.ScrollMaxY = 0;
            this.fGraph.ScrollMaxY2 = 0;
            this.fGraph.ScrollMinX = 0;
            this.fGraph.ScrollMinY = 0;
            this.fGraph.ScrollMinY2 = 0;
            this.fGraph.SelectButtons = System.Windows.Forms.MouseButtons.None;
            this.fGraph.Size = new System.Drawing.Size(564, 377);
            this.fGraph.TabIndex = 0;
            this.fGraph.ZoomButtons = System.Windows.Forms.MouseButtons.None;
            this.fGraph.ZoomStepFraction = 0;
            // 
            // sStrip
            // 
            this.sStrip.AllowMerge = false;
            this.sStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.sStrip.Enabled = false;
            this.sStrip.Location = new System.Drawing.Point(0, 0);
            this.sStrip.Name = "sStrip";
            this.sStrip.Size = new System.Drawing.Size(794, 22);
            this.sStrip.TabIndex = 3;
            this.sStrip.Text = "statusStrip1";
            // 
            // toolStripContainer
            // 
            // 
            // toolStripContainer.BottomToolStripPanel
            // 
            this.toolStripContainer.BottomToolStripPanel.Controls.Add(this.sStrip);
            // 
            // toolStripContainer.ContentPanel
            // 
            this.toolStripContainer.ContentPanel.Controls.Add(this.splitContainer);
            this.toolStripContainer.ContentPanel.Size = new System.Drawing.Size(794, 379);
            this.toolStripContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer.Name = "toolStripContainer";
            this.toolStripContainer.Size = new System.Drawing.Size(794, 426);
            this.toolStripContainer.TabIndex = 4;
            this.toolStripContainer.Text = "toolStripContainer1";
            // 
            // toolStripContainer.TopToolStripPanel
            // 
            this.toolStripContainer.TopToolStripPanel.Controls.Add(this.tStrip);
            // 
            // splitContainer
            // 
            this.splitContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.label1);
            this.splitContainer.Panel1.Controls.Add(this.fGraph);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.listBox);
            this.splitContainer.Size = new System.Drawing.Size(794, 379);
            this.splitContainer.SplitterDistance = 566;
            this.splitContainer.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(462, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // listBox
            // 
            this.listBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox.FormattingEnabled = true;
            this.listBox.Location = new System.Drawing.Point(0, 0);
            this.listBox.Name = "listBox";
            this.listBox.ScrollAlwaysVisible = true;
            this.listBox.Size = new System.Drawing.Size(222, 368);
            this.listBox.TabIndex = 0;
            // 
            // tStrip
            // 
            this.tStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.tStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tSB_Start,
            this.tSB_Stop,
            this.toolStripSeparator1,
            this.tSB_Felvesz,
            this.tSB_Torles,
            this.toolStripLabel1,
            this.tSTB_Section,
            this.tSB_p,
            this.tSB_m});
            this.tStrip.Location = new System.Drawing.Point(0, 0);
            this.tStrip.Name = "tStrip";
            this.tStrip.Size = new System.Drawing.Size(794, 25);
            this.tStrip.Stretch = true;
            this.tStrip.TabIndex = 1;
            this.tStrip.Text = "toolStrip1";
            // 
            // tSB_Start
            // 
            this.tSB_Start.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSB_Start.Image = global::ZGControlTest.Properties.Resources.play;
            this.tSB_Start.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_Start.Name = "tSB_Start";
            this.tSB_Start.Size = new System.Drawing.Size(23, 22);
            this.tSB_Start.Text = "Start";
            this.tSB_Start.Click += new System.EventHandler(this.tSB_Start_Click);
            // 
            // tSB_Stop
            // 
            this.tSB_Stop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSB_Stop.Image = global::ZGControlTest.Properties.Resources.stop;
            this.tSB_Stop.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_Stop.Name = "tSB_Stop";
            this.tSB_Stop.Size = new System.Drawing.Size(23, 22);
            this.tSB_Stop.Text = "Stop";
            this.tSB_Stop.Click += new System.EventHandler(this.tSB_Stop_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tSB_Felvesz
            // 
            this.tSB_Felvesz.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSB_Felvesz.Image = global::ZGControlTest.Properties.Resources.plussz;
            this.tSB_Felvesz.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_Felvesz.Name = "tSB_Felvesz";
            this.tSB_Felvesz.Size = new System.Drawing.Size(23, 22);
            this.tSB_Felvesz.Text = "Felvesz";
            this.tSB_Felvesz.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tSB_Torles
            // 
            this.tSB_Torles.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSB_Torles.Image = global::ZGControlTest.Properties.Resources.torles;
            this.tSB_Torles.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_Torles.Name = "tSB_Torles";
            this.tSB_Torles.Size = new System.Drawing.Size(23, 22);
            this.tSB_Torles.Text = "Töröl";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(55, 22);
            this.toolStripLabel1.Text = "Szelvény:";
            // 
            // tSTB_Section
            // 
            this.tSTB_Section.BackColor = System.Drawing.Color.Black;
            this.tSTB_Section.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tSTB_Section.Name = "tSTB_Section";
            this.tSTB_Section.Size = new System.Drawing.Size(100, 25);
            // 
            // serialPort1
            // 
            this.serialPort1.PortName = "COM2";
            this.serialPort1.ReadBufferSize = 10;
            this.serialPort1.ReceivedBytesThreshold = 10;
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // timer1
            // 
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer_Start
            // 
            this.timer_Start.Interval = 2000;
            this.timer_Start.Tick += new System.EventHandler(this.timer_Start_Tick);
            // 
            // tSB_p
            // 
            this.tSB_p.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tSB_p.Image = ((System.Drawing.Image)(resources.GetObject("tSB_p.Image")));
            this.tSB_p.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_p.Name = "tSB_p";
            this.tSB_p.Size = new System.Drawing.Size(23, 22);
            this.tSB_p.Text = "+";
            this.tSB_p.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.tSB_p.Click += new System.EventHandler(this.tSB_p_Click);
            // 
            // tSB_m
            // 
            this.tSB_m.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tSB_m.Image = ((System.Drawing.Image)(resources.GetObject("tSB_m.Image")));
            this.tSB_m.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_m.Name = "tSB_m";
            this.tSB_m.Size = new System.Drawing.Size(23, 22);
            this.tSB_m.Text = "-";
            this.tSB_m.Click += new System.EventHandler(this.tSB_m_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(794, 426);
            this.Controls.Add(this.toolStripContainer);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KELE v0.1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.toolStripContainer.BottomToolStripPanel.ResumeLayout(false);
            this.toolStripContainer.BottomToolStripPanel.PerformLayout();
            this.toolStripContainer.ContentPanel.ResumeLayout(false);
            this.toolStripContainer.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer.TopToolStripPanel.PerformLayout();
            this.toolStripContainer.ResumeLayout(false);
            this.toolStripContainer.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.ResumeLayout(false);
            this.tStrip.ResumeLayout(false);
            this.tStrip.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        private ZedGraph.ZedGraphControl fGraph;
        private System.Windows.Forms.StatusStrip sStrip;
        private System.Windows.Forms.ToolStripContainer toolStripContainer;
        private System.Windows.Forms.ToolStrip tStrip;
        private System.Windows.Forms.ToolStripButton tSB_Torles;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripTextBox tSTB_Section;
        private System.Windows.Forms.ToolStripButton tSB_Felvesz;
        private System.Windows.Forms.ToolStripButton tSB_Start;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tSB_Stop;
        public System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer_Start;
        private System.Windows.Forms.ToolStripButton tSB_p;
        private System.Windows.Forms.ToolStripButton tSB_m;
	}
}

