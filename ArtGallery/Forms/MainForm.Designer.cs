namespace ArtGallery.Forms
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
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.btnManageArtworks = new System.Windows.Forms.Button();
            this.btnManageVisitors = new System.Windows.Forms.Button();
            this.btnManageExhibitions = new System.Windows.Forms.Button();
            this.btnManageSales = new System.Windows.Forms.Button();
            this.labelDisplaying = new System.Windows.Forms.Label();
            this.btnVirtualTour = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(12, 12);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(120, 40);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "Open File...";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.BtnOpen_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(138, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save As...";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Location = new System.Drawing.Point(264, 12);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(150, 40);
            this.btnGenerateReport.TabIndex = 2;
            this.btnGenerateReport.Text = "Generate Report...";
            this.btnGenerateReport.UseVisualStyleBackColor = true;
            this.btnGenerateReport.Click += new System.EventHandler(this.BtnGenerateReport_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(12, 87);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersWidth = 51;
            this.dataGridView.RowTemplate.Height = 24;
            this.dataGridView.Size = new System.Drawing.Size(776, 292);
            this.dataGridView.TabIndex = 3;
            // 
            // btnManageArtworks
            // 
            this.btnManageArtworks.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnManageArtworks.Location = new System.Drawing.Point(12, 385);
            this.btnManageArtworks.Name = "btnManageArtworks";
            this.btnManageArtworks.Size = new System.Drawing.Size(150, 40);
            this.btnManageArtworks.TabIndex = 4;
            this.btnManageArtworks.Text = "Manage Artworks";
            this.btnManageArtworks.UseVisualStyleBackColor = true;
            this.btnManageArtworks.Click += new System.EventHandler(this.BtnManageArtworks_Click);
            // 
            // btnManageVisitors
            // 
            this.btnManageVisitors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnManageVisitors.Location = new System.Drawing.Point(168, 385);
            this.btnManageVisitors.Name = "btnManageVisitors";
            this.btnManageVisitors.Size = new System.Drawing.Size(150, 40);
            this.btnManageVisitors.TabIndex = 5;
            this.btnManageVisitors.Text = "Manage Visitors";
            this.btnManageVisitors.UseVisualStyleBackColor = true;
            this.btnManageVisitors.Click += new System.EventHandler(this.BtnManageVisitors_Click);
            // 
            // btnManageExhibitions
            // 
            this.btnManageExhibitions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnManageExhibitions.Location = new System.Drawing.Point(324, 385);
            this.btnManageExhibitions.Name = "btnManageExhibitions";
            this.btnManageExhibitions.Size = new System.Drawing.Size(150, 40);
            this.btnManageExhibitions.TabIndex = 6;
            this.btnManageExhibitions.Text = "Manage Exhibitions";
            this.btnManageExhibitions.UseVisualStyleBackColor = true;
            this.btnManageExhibitions.Click += new System.EventHandler(this.BtnManageExhibitions_Click);
            // 
            // btnManageSales
            // 
            this.btnManageSales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnManageSales.Location = new System.Drawing.Point(480, 385);
            this.btnManageSales.Name = "btnManageSales";
            this.btnManageSales.Size = new System.Drawing.Size(150, 40);
            this.btnManageSales.TabIndex = 7;
            this.btnManageSales.Text = "Manage Sales";
            this.btnManageSales.UseVisualStyleBackColor = true;
            this.btnManageSales.Click += new System.EventHandler(this.BtnManageSales_Click);
            // 
            // labelDisplaying
            // 
            this.labelDisplaying.AutoSize = true;
            this.labelDisplaying.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDisplaying.Location = new System.Drawing.Point(12, 64);
            this.labelDisplaying.Name = "labelDisplaying";
            this.labelDisplaying.Size = new System.Drawing.Size(183, 20);
            this.labelDisplaying.TabIndex = 8;
            this.labelDisplaying.Text = "Displaying: Artworks";
            // 
            // btnVirtualTour
            // 
            this.btnVirtualTour.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVirtualTour.Location = new System.Drawing.Point(638, 385);
            this.btnVirtualTour.Name = "btnVirtualTour";
            this.btnVirtualTour.Size = new System.Drawing.Size(150, 40);
            this.btnVirtualTour.TabIndex = 9;
            this.btnVirtualTour.Text = "Virtual Tour";
            this.btnVirtualTour.UseVisualStyleBackColor = true;
            this.btnVirtualTour.Click += new System.EventHandler(this.BtnVirtualTour_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVirtualTour);
            this.Controls.Add(this.labelDisplaying);
            this.Controls.Add(this.btnManageSales);
            this.Controls.Add(this.btnManageExhibitions);
            this.Controls.Add(this.btnManageVisitors);
            this.Controls.Add(this.btnManageArtworks);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.btnGenerateReport);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnOpen);
            this.MinimumSize = new System.Drawing.Size(818, 497);
            this.Name = "MainForm";
            this.Text = "Art Gallery Manager";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Button btnManageArtworks;
        private System.Windows.Forms.Button btnManageVisitors;
        private System.Windows.Forms.Button btnManageExhibitions;
        private System.Windows.Forms.Button btnManageSales;
        private System.Windows.Forms.Label labelDisplaying;
        private System.Windows.Forms.Button btnVirtualTour;
    }
}