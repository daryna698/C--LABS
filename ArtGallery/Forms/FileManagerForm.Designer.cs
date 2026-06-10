using System;

namespace ArtGallery.Forms
{
    partial class FileManagerForm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnLoadXlsx = new System.Windows.Forms.Button();
            this.btnLoadTxt = new System.Windows.Forms.Button();
            this.btnLoadXml = new System.Windows.Forms.Button();
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.btnLoadJson = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSaveXlsx = new System.Windows.Forms.Button();
            this.btnSaveTxt = new System.Windows.Forms.Button();
            this.btnSaveXml = new System.Windows.Forms.Button();
            this.btnSaveCsv = new System.Windows.Forms.Button();
            this.btnSaveJson = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnGeneratePdf = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLoadXlsx);
            this.groupBox1.Controls.Add(this.btnLoadTxt);
            this.groupBox1.Controls.Add(this.btnLoadXml);
            this.groupBox1.Controls.Add(this.btnLoadCsv);
            this.groupBox1.Controls.Add(this.btnLoadJson);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 230);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Load Artworks";
            // 
            // btnLoadXlsx
            // 
            this.btnLoadXlsx.Location = new System.Drawing.Point(6, 184);
            this.btnLoadXlsx.Name = "btnLoadXlsx";
            this.btnLoadXlsx.Size = new System.Drawing.Size(188, 33);
            this.btnLoadXlsx.TabIndex = 4;
            this.btnLoadXlsx.Text = "From XLSX...";
            this.btnLoadXlsx.UseVisualStyleBackColor = true;
            this.btnLoadXlsx.Click += new System.EventHandler(this.BtnLoadXlsx_Click);
            // 
            // btnLoadTxt
            // 
            this.btnLoadTxt.Location = new System.Drawing.Point(6, 145);
            this.btnLoadTxt.Name = "btnLoadTxt";
            this.btnLoadTxt.Size = new System.Drawing.Size(188, 33);
            this.btnLoadTxt.TabIndex = 3;
            this.btnLoadTxt.Text = "From TXT...";
            this.btnLoadTxt.UseVisualStyleBackColor = true;
            this.btnLoadTxt.Click += new System.EventHandler(this.BtnLoadTxt_Click);
            // 
            // btnLoadXml
            // 
            this.btnLoadXml.Location = new System.Drawing.Point(6, 106);
            this.btnLoadXml.Name = "btnLoadXml";
            this.btnLoadXml.Size = new System.Drawing.Size(188, 33);
            this.btnLoadXml.TabIndex = 2;
            this.btnLoadXml.Text = "From XML...";
            this.btnLoadXml.UseVisualStyleBackColor = true;
            this.btnLoadXml.Click += new System.EventHandler(this.BtnLoadXml_Click);
            // 
            // btnLoadCsv
            // 
            this.btnLoadCsv.Location = new System.Drawing.Point(6, 67);
            this.btnLoadCsv.Name = "btnLoadCsv";
            this.btnLoadCsv.Size = new System.Drawing.Size(188, 33);
            this.btnLoadCsv.TabIndex = 1;
            this.btnLoadCsv.Text = "From CSV...";
            this.btnLoadCsv.UseVisualStyleBackColor = true;
            this.btnLoadCsv.Click += new System.EventHandler(this.BtnLoadCsv_Click);
            // 
            // btnLoadJson
            // 
            this.btnLoadJson.Location = new System.Drawing.Point(6, 28);
            this.btnLoadJson.Name = "btnLoadJson";
            this.btnLoadJson.Size = new System.Drawing.Size(188, 33);
            this.btnLoadJson.TabIndex = 0;
            this.btnLoadJson.Text = "From JSON...";
            this.btnLoadJson.UseVisualStyleBackColor = true;
            this.btnLoadJson.Click += new System.EventHandler(this.BtnLoadJson_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSaveXlsx);
            this.groupBox2.Controls.Add(this.btnSaveTxt);
            this.groupBox2.Controls.Add(this.btnSaveXml);
            this.groupBox2.Controls.Add(this.btnSaveCsv);
            this.groupBox2.Controls.Add(this.btnSaveJson);
            this.groupBox2.Location = new System.Drawing.Point(218, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 230);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Save Artworks";
            // 
            // btnSaveXlsx
            // 
            this.btnSaveXlsx.Location = new System.Drawing.Point(6, 184);
            this.btnSaveXlsx.Name = "btnSaveXlsx";
            this.btnSaveXlsx.Size = new System.Drawing.Size(188, 33);
            this.btnSaveXlsx.TabIndex = 4;
            this.btnSaveXlsx.Text = "To XLSX...";
            this.btnSaveXlsx.UseVisualStyleBackColor = true;
            this.btnSaveXlsx.Click += new System.EventHandler(this.BtnSaveXlsx_Click);
            // 
            // btnSaveTxt
            // 
            this.btnSaveTxt.Location = new System.Drawing.Point(6, 145);
            this.btnSaveTxt.Name = "btnSaveTxt";
            this.btnSaveTxt.Size = new System.Drawing.Size(188, 33);
            this.btnSaveTxt.TabIndex = 3;
            this.btnSaveTxt.Text = "To TXT...";
            this.btnSaveTxt.UseVisualStyleBackColor = true;
            this.btnSaveTxt.Click += new System.EventHandler(this.BtnSaveTxt_Click);
            // 
            // btnSaveXml
            // 
            this.btnSaveXml.Location = new System.Drawing.Point(6, 106);
            this.btnSaveXml.Name = "btnSaveXml";
            this.btnSaveXml.Size = new System.Drawing.Size(188, 33);
            this.btnSaveXml.TabIndex = 2;
            this.btnSaveXml.Text = "To XML...";
            this.btnSaveXml.UseVisualStyleBackColor = true;
            this.btnSaveXml.Click += new System.EventHandler(this.BtnSaveXml_Click);
            // 
            // btnSaveCsv
            // 
            this.btnSaveCsv.Location = new System.Drawing.Point(6, 67);
            this.btnSaveCsv.Name = "btnSaveCsv";
            this.btnSaveCsv.Size = new System.Drawing.Size(188, 33);
            this.btnSaveCsv.TabIndex = 1;
            this.btnSaveCsv.Text = "To CSV...";
            this.btnSaveCsv.UseVisualStyleBackColor = true;
            this.btnSaveCsv.Click += new System.EventHandler(this.BtnSaveCsv_Click);
            // 
            // btnSaveJson
            // 
            this.btnSaveJson.Location = new System.Drawing.Point(6, 28);
            this.btnSaveJson.Name = "btnSaveJson";
            this.btnSaveJson.Size = new System.Drawing.Size(188, 33);
            this.btnSaveJson.TabIndex = 0;
            this.btnSaveJson.Text = "To JSON...";
            this.btnSaveJson.UseVisualStyleBackColor = true;
            this.btnSaveJson.Click += new System.EventHandler(this.BtnSaveJson_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnGeneratePdf);
            this.groupBox3.Location = new System.Drawing.Point(12, 248);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(406, 75);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Reports";
            // 
            // btnGeneratePdf
            // 
            this.btnGeneratePdf.Location = new System.Drawing.Point(6, 28);
            this.btnGeneratePdf.Name = "btnGeneratePdf";
            this.btnGeneratePdf.Size = new System.Drawing.Size(394, 33);
            this.btnGeneratePdf.TabIndex = 0;
            this.btnGeneratePdf.Text = "Generate Artwork Report (PDF)...";
            this.btnGeneratePdf.UseVisualStyleBackColor = true;
            this.btnGeneratePdf.Click += new System.EventHandler(this.BtnGeneratePdf_Click);
            // 
            // FileManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 333);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FileManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "File and Report Manager";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnLoadJson;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnLoadXlsx;
        private System.Windows.Forms.Button btnLoadTxt;
        private System.Windows.Forms.Button btnLoadXml;
        private System.Windows.Forms.Button btnLoadCsv;
        private System.Windows.Forms.Button btnSaveXlsx;
        private System.Windows.Forms.Button btnSaveTxt;
        private System.Windows.Forms.Button btnSaveXml;
        private System.Windows.Forms.Button btnSaveCsv;
        private System.Windows.Forms.Button btnSaveJson;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnGeneratePdf;
    }
}