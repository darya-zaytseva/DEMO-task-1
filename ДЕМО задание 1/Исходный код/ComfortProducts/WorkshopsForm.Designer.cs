namespace ComfortProducts
{
    partial class WorkshopsForm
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
            this.productTitleLabel = new System.Windows.Forms.Label();
            this.totalTimeLabel = new System.Windows.Forms.Label();
            this.workshopsGrid = new System.Windows.Forms.DataGridView();
            this.backButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.workshopsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // productTitleLabel
            // 
            this.productTitleLabel.Location = new System.Drawing.Point(15, 12);
            this.productTitleLabel.Name = "productTitleLabel";
            this.productTitleLabel.Size = new System.Drawing.Size(730, 30);
            this.productTitleLabel.TabIndex = 0;
            // 
            // totalTimeLabel
            // 
            this.totalTimeLabel.Location = new System.Drawing.Point(15, 48);
            this.totalTimeLabel.Name = "totalTimeLabel";
            this.totalTimeLabel.Size = new System.Drawing.Size(730, 28);
            this.totalTimeLabel.TabIndex = 1;
            // 
            // workshopsGrid
            // 
            this.workshopsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.workshopsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.workshopsGrid.Location = new System.Drawing.Point(15, 85);
            this.workshopsGrid.Name = "workshopsGrid";
            this.workshopsGrid.Size = new System.Drawing.Size(770, 340);
            this.workshopsGrid.TabIndex = 2;
            // 
            // backButton
            // 
            this.backButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.backButton.Location = new System.Drawing.Point(15, 440);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "Назад";
            this.backButton.UseVisualStyleBackColor = true;
            // 
            // WorkshopsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.workshopsGrid);
            this.Controls.Add(this.totalTimeLabel);
            this.Controls.Add(this.productTitleLabel);
            this.Name = "WorkshopsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Комфорт — Цеха для производства продукции";
            this.Load += new System.EventHandler(this.WorkshopsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.workshopsGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label productTitleLabel;
        private System.Windows.Forms.Label totalTimeLabel;
        private System.Windows.Forms.DataGridView workshopsGrid;
        private System.Windows.Forms.Button backButton;
    }
}