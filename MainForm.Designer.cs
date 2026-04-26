namespace JuliaFractalExplorer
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
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.tableControls = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpColors = new System.Windows.Forms.GroupBox();
            this.flpPresets = new System.Windows.Forms.FlowLayoutPanel();
            this.grpIterations = new System.Windows.Forms.GroupBox();
            this.lblIterations = new System.Windows.Forms.Label();
            this.trkIterations = new System.Windows.Forms.TrackBar();
            this.grpParams = new System.Windows.Forms.GroupBox();
            this.nudCI = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudCR = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.nudGridCols = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudGridRows = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblZoom = new System.Windows.Forms.Label();
            this.tableMain.SuspendLayout();
            this.tableControls.SuspendLayout();
            this.grpColors.SuspendLayout();
            this.grpIterations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkIterations)).BeginInit();
            this.grpParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCR)).BeginInit();
            this.grpType.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGridCols)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGridRows)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableMain.Controls.Add(this.panelMain, 0, 0);
            this.tableMain.Controls.Add(this.tableControls, 1, 0);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 1;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1264, 781);
            this.tableMain.TabIndex = 0;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Black;
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(3, 3);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(942, 775);
            this.panelMain.TabIndex = 0;
            // 
            // tableControls
            // 
            this.tableControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.tableControls.ColumnCount = 1;
            this.tableControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableControls.Controls.Add(this.lblTitle, 0, 0);
            this.tableControls.Controls.Add(this.grpColors, 0, 1);
            this.tableControls.Controls.Add(this.grpIterations, 0, 2);
            this.tableControls.Controls.Add(this.grpParams, 0, 3);
            this.tableControls.Controls.Add(this.grpType, 0, 4);
            this.tableControls.Controls.Add(this.pnlGrid, 0, 5);
            this.tableControls.Controls.Add(this.pnlBottom, 0, 6);
            this.tableControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableControls.Location = new System.Drawing.Point(951, 3);
            this.tableControls.Name = "tableControls";
            this.tableControls.RowCount = 7;
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableControls.Size = new System.Drawing.Size(310, 775);
            this.tableControls.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.lblTitle.Location = new System.Drawing.Point(3, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(304, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Julia Fractal Explorer";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpColors
            // 
            this.grpColors.BackColor = System.Drawing.Color.Transparent;
            this.grpColors.Controls.Add(this.flpPresets);
            this.grpColors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpColors.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpColors.ForeColor = System.Drawing.Color.LightGray;
            this.grpColors.Location = new System.Drawing.Point(3, 51);
            this.grpColors.Name = "grpColors";
            this.grpColors.Size = new System.Drawing.Size(304, 169);
            this.grpColors.TabIndex = 1;
            this.grpColors.TabStop = false;
            this.grpColors.Text = "Paleta de culori";
            // 
            // flpPresets
            // 
            this.flpPresets.AutoScroll = true;
            this.flpPresets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPresets.Location = new System.Drawing.Point(3, 19);
            this.flpPresets.Name = "flpPresets";
            this.flpPresets.Size = new System.Drawing.Size(298, 147);
            this.flpPresets.TabIndex = 0;
            // 
            // grpIterations
            // 
            this.grpIterations.BackColor = System.Drawing.Color.Transparent;
            this.grpIterations.Controls.Add(this.lblIterations);
            this.grpIterations.Controls.Add(this.trkIterations);
            this.grpIterations.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpIterations.ForeColor = System.Drawing.Color.LightGray;
            this.grpIterations.Location = new System.Drawing.Point(3, 226);
            this.grpIterations.Name = "grpIterations";
            this.grpIterations.Size = new System.Drawing.Size(200, 89);
            this.grpIterations.TabIndex = 2;
            this.grpIterations.TabStop = false;
            this.grpIterations.Text = "Iteratii";
            // 
            // lblIterations
            // 
            this.lblIterations.Location = new System.Drawing.Point(2, 14);
            this.lblIterations.Name = "lblIterations";
            this.lblIterations.Size = new System.Drawing.Size(194, 18);
            this.lblIterations.TabIndex = 1;
            this.lblIterations.Text = "Iteratii: 256";
            this.lblIterations.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trkIterations
            // 
            this.trkIterations.Location = new System.Drawing.Point(5, 35);
            this.trkIterations.Maximum = 1024;
            this.trkIterations.Minimum = 64;
            this.trkIterations.Name = "trkIterations";
            this.trkIterations.Size = new System.Drawing.Size(190, 45);
            this.trkIterations.SmallChange = 32;
            this.trkIterations.TabIndex = 0;
            this.trkIterations.TickFrequency = 64;
            this.trkIterations.Value = 256;
            // 
            // grpParams
            // 
            this.grpParams.BackColor = System.Drawing.Color.Transparent;
            this.grpParams.Controls.Add(this.nudCI);
            this.grpParams.Controls.Add(this.label2);
            this.grpParams.Controls.Add(this.nudCR);
            this.grpParams.Controls.Add(this.label1);
            this.grpParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpParams.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpParams.ForeColor = System.Drawing.Color.LightGray;
            this.grpParams.Location = new System.Drawing.Point(3, 321);
            this.grpParams.Name = "grpParams";
            this.grpParams.Size = new System.Drawing.Size(304, 104);
            this.grpParams.TabIndex = 3;
            this.grpParams.TabStop = false;
            this.grpParams.Text = "Constanta C";
            // 
            // nudCI
            // 
            this.nudCI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.nudCI.DecimalPlaces = 5;
            this.nudCI.ForeColor = System.Drawing.Color.White;
            this.nudCI.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudCI.Location = new System.Drawing.Point(85, 54);
            this.nudCI.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudCI.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            -2147483648});
            this.nudCI.Name = "nudCI";
            this.nudCI.Size = new System.Drawing.Size(120, 23);
            this.nudCI.TabIndex = 3;
            this.nudCI.Value = new decimal(new int[] {
            27015,
            0,
            0,
            327680});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Imag (CI): ";
            // 
            // nudCR
            // 
            this.nudCR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.nudCR.DecimalPlaces = 5;
            this.nudCR.ForeColor = System.Drawing.Color.White;
            this.nudCR.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudCR.Location = new System.Drawing.Point(85, 22);
            this.nudCR.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudCR.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            -2147483648});
            this.nudCR.Name = "nudCR";
            this.nudCR.Size = new System.Drawing.Size(120, 23);
            this.nudCR.TabIndex = 1;
            this.nudCR.Value = new decimal(new int[] {
            7,
            0,
            0,
            -2147418112});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Real (CR): ";
            // 
            // grpType
            // 
            this.grpType.BackColor = System.Drawing.Color.Transparent;
            this.grpType.Controls.Add(this.cmbType);
            this.grpType.Controls.Add(this.label3);
            this.grpType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpType.ForeColor = System.Drawing.Color.LightGray;
            this.grpType.Location = new System.Drawing.Point(3, 431);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(304, 64);
            this.grpType.TabIndex = 4;
            this.grpType.TabStop = false;
            this.grpType.Text = "Tip fractal";
            // 
            // cmbType
            // 
            this.cmbType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.ForeColor = System.Drawing.Color.White;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "Single Julia",
            "Multiple Julia"});
            this.cmbType.Location = new System.Drawing.Point(55, 23);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(150, 23);
            this.cmbType.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mod: ";
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.Transparent;
            this.pnlGrid.Controls.Add(this.nudGridCols);
            this.pnlGrid.Controls.Add(this.label5);
            this.pnlGrid.Controls.Add(this.nudGridRows);
            this.pnlGrid.Controls.Add(this.label4);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(3, 501);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(304, 64);
            this.pnlGrid.TabIndex = 5;
            this.pnlGrid.Visible = false;
            // 
            // nudGridCols
            // 
            this.nudGridCols.Location = new System.Drawing.Point(75, 40);
            this.nudGridCols.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudGridCols.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudGridCols.Name = "nudGridCols";
            this.nudGridCols.Size = new System.Drawing.Size(50, 20);
            this.nudGridCols.TabIndex = 3;
            this.nudGridCols.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudGridCols.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.LightGray;
            this.label5.Location = new System.Drawing.Point(8, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Coloane: ";
            // 
            // nudGridRows
            // 
            this.nudGridRows.Location = new System.Drawing.Point(75, 10);
            this.nudGridRows.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudGridRows.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudGridRows.Name = "nudGridRows";
            this.nudGridRows.Size = new System.Drawing.Size(50, 20);
            this.nudGridRows.TabIndex = 1;
            this.nudGridRows.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudGridRows.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.LightGray;
            this.label4.Location = new System.Drawing.Point(8, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Randuri: ";
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.Transparent;
            this.pnlBottom.Controls.Add(this.btnSave);
            this.pnlBottom.Controls.Add(this.btnReset);
            this.pnlBottom.Controls.Add(this.lblHint);
            this.pnlBottom.Controls.Add(this.lblZoom);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(3, 571);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(304, 201);
            this.pnlBottom.TabIndex = 6;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(0, 75);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(304, 34);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Salveaza PNG";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(0, 41);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(304, 34);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Reset Zoom ";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(0, 15);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(137, 26);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Click stanga = zoom in\r\nClick dreapta = zoom out\r\n";
            // 
            // lblZoom
            // 
            this.lblZoom.AutoSize = true;
            this.lblZoom.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblZoom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblZoom.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.lblZoom.Location = new System.Drawing.Point(0, 0);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(59, 15);
            this.lblZoom.TabIndex = 0;
            this.lblZoom.Text = "Zoom: 1x";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1264, 781);
            this.Controls.Add(this.tableMain);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Julia Fractal Explorer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tableMain.ResumeLayout(false);
            this.tableControls.ResumeLayout(false);
            this.tableControls.PerformLayout();
            this.grpColors.ResumeLayout(false);
            this.grpIterations.ResumeLayout(false);
            this.grpIterations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkIterations)).EndInit();
            this.grpParams.ResumeLayout(false);
            this.grpParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCR)).EndInit();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGridCols)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGridRows)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.TableLayoutPanel tableControls;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpColors;
        private System.Windows.Forms.FlowLayoutPanel flpPresets;
        private System.Windows.Forms.GroupBox grpIterations;
        private System.Windows.Forms.TrackBar trkIterations;
        private System.Windows.Forms.Label lblIterations;
        private System.Windows.Forms.GroupBox grpParams;
        private System.Windows.Forms.NumericUpDown nudCI;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudCR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.NumericUpDown nudGridCols;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudGridRows;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.Button btnSave;
    }
}

