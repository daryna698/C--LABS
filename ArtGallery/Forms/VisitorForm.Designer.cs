using System.Drawing;
using System.Windows.Forms;

namespace ArtGallery.Forms
{
    partial class VisitorForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtFeedback = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.dtpVisitDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddVisitor = new System.Windows.Forms.Button();
            this.dgvVisitors = new System.Windows.Forms.DataGridView();
            this.btnDeleteVisitor = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitors)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ім\'я ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Email";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Дата візиту";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 228);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Відгук";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtName.Location = new System.Drawing.Point(100, 45);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(253, 22);
            this.txtName.TabIndex = 4;
            // 
            // txtFeedback
            // 
            this.txtFeedback.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtFeedback.Location = new System.Drawing.Point(87, 228);
            this.txtFeedback.Name = "txtFeedback";
            this.txtFeedback.Size = new System.Drawing.Size(266, 22);
            this.txtFeedback.TabIndex = 5;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtEmail.Location = new System.Drawing.Point(100, 107);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(253, 22);
            this.txtEmail.TabIndex = 6;
            // 
            // dtpVisitDate
            // 
            this.dtpVisitDate.CalendarMonthBackground = System.Drawing.SystemColors.ControlLight;
            this.dtpVisitDate.Location = new System.Drawing.Point(136, 167);
            this.dtpVisitDate.Name = "dtpVisitDate";
            this.dtpVisitDate.Size = new System.Drawing.Size(200, 22);
            this.dtpVisitDate.TabIndex = 7;
            // 
            // btnAddVisitor
            // 
            this.btnAddVisitor.BackColor = System.Drawing.Color.PaleGreen;
            this.btnAddVisitor.Location = new System.Drawing.Point(12, 334);
            this.btnAddVisitor.Name = "btnAddVisitor";
            this.btnAddVisitor.Size = new System.Drawing.Size(158, 73);
            this.btnAddVisitor.TabIndex = 8;
            this.btnAddVisitor.Text = "Додати";
            this.btnAddVisitor.UseVisualStyleBackColor = false;
            this.btnAddVisitor.Click += new System.EventHandler(this.btnAddVisitor_Click);
            // 
            // dgvVisitors
            // 
            this.dgvVisitors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVisitors.Location = new System.Drawing.Point(402, 29);
            this.dgvVisitors.Name = "dgvVisitors";
            this.dgvVisitors.RowHeadersWidth = 51;
            this.dgvVisitors.RowTemplate.Height = 24;
            this.dgvVisitors.Size = new System.Drawing.Size(357, 386);
            this.dgvVisitors.TabIndex = 9;
            // 
            // btnDeleteVisitor
            // 
            this.btnDeleteVisitor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteVisitor.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnDeleteVisitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteVisitor.Location = new System.Drawing.Point(195, 347);
            this.btnDeleteVisitor.Name = "btnDeleteVisitor";
            this.btnDeleteVisitor.Size = new System.Drawing.Size(158, 60);
            this.btnDeleteVisitor.TabIndex = 10;
            this.btnDeleteVisitor.Text = "Видалити";
            this.btnDeleteVisitor.UseVisualStyleBackColor = false;
            // 
            // VisitorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ArtGallery.Properties.Resources.Без_названия__3_;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDeleteVisitor);
            this.Controls.Add(this.dgvVisitors);
            this.Controls.Add(this.btnAddVisitor);
            this.Controls.Add(this.dtpVisitDate);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtFeedback);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "VisitorForm";
            this.Text = "VisitorForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtFeedback;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.DateTimePicker dtpVisitDate;
        private System.Windows.Forms.Button btnAddVisitor;
        private System.Windows.Forms.DataGridView dgvVisitors;
        private System.Windows.Forms.Button btnDeleteVisitor;
    }
}