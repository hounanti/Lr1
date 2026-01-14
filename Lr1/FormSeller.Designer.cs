namespace Lr1
{
    partial class FormSeller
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
            this.buttonBack = new System.Windows.Forms.Button();
            this.pictureBox_Seller = new System.Windows.Forms.PictureBox();
            this.labelNames_seller = new System.Windows.Forms.Label();
            this.labelRole_seller = new System.Windows.Forms.Label();
            this.label_seller = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Seller)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonBack
            // 
            this.buttonBack.Location = new System.Drawing.Point(32, 36);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(75, 23);
            this.buttonBack.TabIndex = 0;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // pictureBox_Seller
            // 
            this.pictureBox_Seller.Location = new System.Drawing.Point(383, 36);
            this.pictureBox_Seller.Name = "pictureBox_Seller";
            this.pictureBox_Seller.Size = new System.Drawing.Size(103, 86);
            this.pictureBox_Seller.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Seller.TabIndex = 1;
            this.pictureBox_Seller.TabStop = false;
            // 
            // labelNames_seller
            // 
            this.labelNames_seller.AutoSize = true;
            this.labelNames_seller.Location = new System.Drawing.Point(32, 135);
            this.labelNames_seller.Name = "labelNames_seller";
            this.labelNames_seller.Size = new System.Drawing.Size(62, 13);
            this.labelNames_seller.TabIndex = 2;
            this.labelNames_seller.Text = "labelNames";
            // 
            // labelRole_seller
            // 
            this.labelRole_seller.AutoSize = true;
            this.labelRole_seller.Location = new System.Drawing.Point(32, 173);
            this.labelRole_seller.Name = "labelRole_seller";
            this.labelRole_seller.Size = new System.Drawing.Size(51, 13);
            this.labelRole_seller.TabIndex = 3;
            this.labelRole_seller.Text = "labelRole";
            // 
            // label_seller
            // 
            this.label_seller.AutoSize = true;
            this.label_seller.Location = new System.Drawing.Point(161, 85);
            this.label_seller.Name = "label_seller";
            this.label_seller.Size = new System.Drawing.Size(97, 13);
            this.label_seller.TabIndex = 4;
            this.label_seller.Text = "Форма Продавца";
            // 
            // FormSeller
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 216);
            this.Controls.Add(this.label_seller);
            this.Controls.Add(this.labelRole_seller);
            this.Controls.Add(this.labelNames_seller);
            this.Controls.Add(this.pictureBox_Seller);
            this.Controls.Add(this.buttonBack);
            this.Name = "FormSeller";
            this.Text = "FormSeller";
            this.Load += new System.EventHandler(this.FormParent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Seller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.PictureBox pictureBox_Seller;
        private System.Windows.Forms.Label labelNames_seller;
        private System.Windows.Forms.Label labelRole_seller;
        private System.Windows.Forms.Label label_seller;
    }
}