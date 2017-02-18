namespace KELE
{
    partial class Form_SectionDistance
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
            this.button_Ok = new System.Windows.Forms.Button();
            this.numericUpDown_Section = new System.Windows.Forms.NumericUpDown();
            this.button_Cancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Section)).BeginInit();
            this.SuspendLayout();
            // 
            // button_Ok
            // 
            this.button_Ok.Location = new System.Drawing.Point(12, 44);
            this.button_Ok.Name = "button_Ok";
            this.button_Ok.Size = new System.Drawing.Size(60, 30);
            this.button_Ok.TabIndex = 0;
            this.button_Ok.Text = "Ok";
            this.button_Ok.UseVisualStyleBackColor = true;
            this.button_Ok.Click += new System.EventHandler(this.button_Ok_Click);
            // 
            // numericUpDown_Section
            // 
            this.numericUpDown_Section.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.numericUpDown_Section.Location = new System.Drawing.Point(12, 12);
            this.numericUpDown_Section.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown_Section.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_Section.Name = "numericUpDown_Section";
            this.numericUpDown_Section.Size = new System.Drawing.Size(126, 26);
            this.numericUpDown_Section.TabIndex = 1;
            this.numericUpDown_Section.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // button_Cancel
            // 
            this.button_Cancel.Location = new System.Drawing.Point(78, 44);
            this.button_Cancel.Name = "button_Cancel";
            this.button_Cancel.Size = new System.Drawing.Size(60, 30);
            this.button_Cancel.TabIndex = 2;
            this.button_Cancel.Text = "Mégsem";
            this.button_Cancel.UseVisualStyleBackColor = true;
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // Form_SectionDistance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(148, 81);
            this.Controls.Add(this.button_Cancel);
            this.Controls.Add(this.numericUpDown_Section);
            this.Controls.Add(this.button_Ok);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form_SectionDistance";
            this.ShowInTaskbar = false;
            this.Text = "Szelvényezési távolság";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Section)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button_Ok;
        private System.Windows.Forms.NumericUpDown numericUpDown_Section;
        private System.Windows.Forms.Button button_Cancel;
    }
}