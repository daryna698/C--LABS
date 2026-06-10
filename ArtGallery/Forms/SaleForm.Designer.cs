using System;

namespace ArtGallery.Forms
{
    partial class SaleForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbArtwork = new System.Windows.Forms.ComboBox();
            this.txtBuyer = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.dtpSaleDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddSale = new System.Windows.Forms.Button();
            this.btnDeleteSale = new System.Windows.Forms.Button();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Оберіть товар";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ім\'я покупця ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Дата продажу";
            // 
            // cbArtwork
            // 
            this.cbArtwork.BackColor = System.Drawing.SystemColors.ControlLight;
            this.cbArtwork.FormattingEnabled = true;
            this.cbArtwork.Location = new System.Drawing.Point(122, 29);
            this.cbArtwork.Name = "cbArtwork";
            this.cbArtwork.Size = new System.Drawing.Size(235, 24);
            this.cbArtwork.TabIndex = 4;
            // 
            // txtBuyer
            // 
            this.txtBuyer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtBuyer.Location = new System.Drawing.Point(122, 101);
            this.txtBuyer.Name = "txtBuyer";
            this.txtBuyer.Size = new System.Drawing.Size(235, 22);
            this.txtBuyer.TabIndex = 5;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(579, 407);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(195, 22);
            this.txtPrice.TabIndex = 6;
            // 
            // dtpSaleDate
            // 
            this.dtpSaleDate.CalendarMonthBackground = System.Drawing.SystemColors.ControlLight;
            this.dtpSaleDate.Location = new System.Drawing.Point(122, 179);
            this.dtpSaleDate.Name = "dtpSaleDate";
            this.dtpSaleDate.Size = new System.Drawing.Size(177, 22);
            this.dtpSaleDate.TabIndex = 7;
            // 
            // btnAddSale
            // 
            this.btnAddSale.BackColor = System.Drawing.Color.PaleGreen;
            this.btnAddSale.Location = new System.Drawing.Point(255, 316);
            this.btnAddSale.Name = "btnAddSale";
            this.btnAddSale.Size = new System.Drawing.Size(139, 69);
            this.btnAddSale.TabIndex = 8;
            this.btnAddSale.Text = "Додати продаж";
            this.btnAddSale.UseVisualStyleBackColor = false;
            this.btnAddSale.Click += new System.EventHandler(this.btnAddSale_Click);
            // 
            // btnDeleteSale
            // 
            this.btnDeleteSale.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnDeleteSale.Location = new System.Drawing.Point(16, 316);
            this.btnDeleteSale.Name = "btnDeleteSale";
            this.btnDeleteSale.Size = new System.Drawing.Size(139, 69);
            this.btnDeleteSale.TabIndex = 9;
            this.btnDeleteSale.Text = "Видалити";
            this.btnDeleteSale.UseVisualStyleBackColor = false;
            this.btnDeleteSale.Click += new System.EventHandler(this.btnDeleteSale_Click);
            // 
            // dgvSales
            // 
            this.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSales.Location = new System.Drawing.Point(414, 32);
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.RowHeadersWidth = 51;
            this.dgvSales.RowTemplate.Height = 24;
            this.dgvSales.Size = new System.Drawing.Size(360, 353);
            this.dgvSales.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Location = new System.Drawing.Point(528, 413);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ціна";
            // btnAddSale
            // 
            this.btnAddSale.Click += new System.EventHandler(this.BtnAddSale_Click); // Виправлено ім'я
            // 
            // btnDeleteSale
            // 
            this.btnDeleteSale.Click += new System.EventHandler(this.BtnDeleteSale_Click); // Виправлено ім'я
            // 
            // SaleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvSales);
            this.Controls.Add(this.btnDeleteSale);
            this.Controls.Add(this.btnAddSale);
            this.Controls.Add(this.dtpSaleDate);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtBuyer);
            this.Controls.Add(this.cbArtwork);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "SaleForm";
            this.Text = "SaleForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnDeleteSale_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnAddSale_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbArtwork;
        private System.Windows.Forms.TextBox txtBuyer;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.DateTimePicker dtpSaleDate;
        private System.Windows.Forms.Button btnAddSale;
        private System.Windows.Forms.Button btnDeleteSale;
        private System.Windows.Forms.DataGridView dgvSales;
    }
}