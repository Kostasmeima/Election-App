namespace AirMonitors
{
    partial class FormsBasedUI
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
            this.configBtn = new System.Windows.Forms.Button();
            this.RunProducerConsumerBtn = new System.Windows.Forms.Button();
            this.progressLbl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.locationsListBox = new System.Windows.Forms.ListBox();
            this.locationBtn = new System.Windows.Forms.Button();
            this.readingsBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.reportLbl = new System.Windows.Forms.Label();
            this.detailsListBox = new System.Windows.Forms.ListBox();
            this.totalParticulatesByLocationListBox = new System.Windows.Forms.ListBox();
            this.totalParticulatesByDateListBox = new System.Windows.Forms.ListBox();
            this.highestParticulateLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // configBtn
            // 
            this.configBtn.Location = new System.Drawing.Point(25, 22);
            this.configBtn.Margin = new System.Windows.Forms.Padding(2);
            this.configBtn.Name = "configBtn";
            this.configBtn.Size = new System.Drawing.Size(191, 32);
            this.configBtn.TabIndex = 0;
            this.configBtn.Text = "Create Config Data";
            this.configBtn.UseVisualStyleBackColor = true;
            this.configBtn.Click += new System.EventHandler(this.configBtn_Click);
            // 
            // RunProducerConsumerBtn
            // 
            this.RunProducerConsumerBtn.Enabled = false;
            this.RunProducerConsumerBtn.Location = new System.Drawing.Point(25, 73);
            this.RunProducerConsumerBtn.Margin = new System.Windows.Forms.Padding(2);
            this.RunProducerConsumerBtn.Name = "RunProducerConsumerBtn";
            this.RunProducerConsumerBtn.Size = new System.Drawing.Size(191, 29);
            this.RunProducerConsumerBtn.TabIndex = 1;
            this.RunProducerConsumerBtn.Text = "Load Location Data";
            this.RunProducerConsumerBtn.UseVisualStyleBackColor = true;
            this.RunProducerConsumerBtn.Click += new System.EventHandler(this.RunProducerConsumerBtn_Click);
            // 
            // progressLbl
            // 
            this.progressLbl.AutoSize = true;
            this.progressLbl.Location = new System.Drawing.Point(288, 22);
            this.progressLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.progressLbl.Name = "progressLbl";
            this.progressLbl.Size = new System.Drawing.Size(73, 13);
            this.progressLbl.TabIndex = 2;
            this.progressLbl.Text = "Awaiting Data";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(235, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Status:";
            // 
            // locationsListBox
            // 
            this.locationsListBox.FormattingEnabled = true;
            this.locationsListBox.Location = new System.Drawing.Point(248, 94);
            this.locationsListBox.Margin = new System.Windows.Forms.Padding(2);
            this.locationsListBox.Name = "locationsListBox";
            this.locationsListBox.Size = new System.Drawing.Size(249, 186);
            this.locationsListBox.TabIndex = 4;
            this.locationsListBox.SelectedIndexChanged += new System.EventHandler(this.locationsListBox_SelectedIndexChanged);

            // 
            // locationBtn
            // 
            this.locationBtn.Enabled = true;
            this.locationBtn.Location = new System.Drawing.Point(25, 127);
            this.locationBtn.Margin = new System.Windows.Forms.Padding(2);
            this.locationBtn.Name = "locationBtn";
            this.locationBtn.Size = new System.Drawing.Size(135, 32);
            this.locationBtn.TabIndex = 5;
            this.locationBtn.Text = "Display Locations";
            this.locationBtn.UseVisualStyleBackColor = true;
            this.locationBtn.Click += new System.EventHandler(this.locationBtn_Click);
            // 
            // readingsBtn
            // 
            this.readingsBtn.Enabled = true;
            this.readingsBtn.Location = new System.Drawing.Point(25, 177);
            this.readingsBtn.Margin = new System.Windows.Forms.Padding(2);
            this.readingsBtn.Name = "readingsBtn";
            this.readingsBtn.Size = new System.Drawing.Size(135, 32);
            this.readingsBtn.TabIndex = 6;
            this.readingsBtn.Text = "Display Sensor Readings";
            this.readingsBtn.UseVisualStyleBackColor = true;
            this.readingsBtn.Click += new System.EventHandler(this.readingsBtn_Click);

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(248, 73);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Locations";
            // 
            // reportLbl
            // 
            this.reportLbl.AutoSize = true;
            this.reportLbl.Location = new System.Drawing.Point(375, 73);
            this.reportLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.reportLbl.Name = "reportLbl";
            this.reportLbl.Size = new System.Drawing.Size(0, 13);
            this.reportLbl.TabIndex = 8;
            // 
            // detailsListBox
            // 
            this.detailsListBox.FormattingEnabled = true;
            this.detailsListBox.Location = new System.Drawing.Point(499, 94);
            this.detailsListBox.Margin = new System.Windows.Forms.Padding(2);
            this.detailsListBox.Name = "detailsListBox";
            this.detailsListBox.Size = new System.Drawing.Size(246, 186);
            this.detailsListBox.TabIndex = 9;
            // 
            // totalParticulatesByLocationListBox
            // 
            this.totalParticulatesByLocationListBox.FormattingEnabled = true;
            this.totalParticulatesByLocationListBox.Location = new System.Drawing.Point(747, 94);
            this.totalParticulatesByLocationListBox.Margin = new System.Windows.Forms.Padding(2);
            this.totalParticulatesByLocationListBox.Name = "totalParticulatesByLocationListBox";
            this.totalParticulatesByLocationListBox.Size = new System.Drawing.Size(214, 186);
            this.totalParticulatesByLocationListBox.TabIndex = 10;
            // 
            // totalParticulatesByDateListBox
            // 
            this.totalParticulatesByDateListBox.FormattingEnabled = true;
            this.totalParticulatesByDateListBox.Location = new System.Drawing.Point(747, 294);
            this.totalParticulatesByDateListBox.Name = "totalParticulatesByDateListBox";
            this.totalParticulatesByDateListBox.Size = new System.Drawing.Size(214, 186);
            this.totalParticulatesByDateListBox.TabIndex = 11;
            // 
            // highestParticulateLabel
            // 
            this.highestParticulateLabel.AutoSize = true;
            this.highestParticulateLabel.Location = new System.Drawing.Point(263, 371);
            this.highestParticulateLabel.Name = "highestParticulateLabel";
            this.highestParticulateLabel.Size = new System.Drawing.Size(84, 13);
            this.highestParticulateLabel.TabIndex = 12;
            this.highestParticulateLabel.Text = "Highest Record:";
            // 
            // FormsBasedUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 519);
            this.Controls.Add(this.highestParticulateLabel);
            this.Controls.Add(this.totalParticulatesByDateListBox);
            this.Controls.Add(this.totalParticulatesByLocationListBox);
            this.Controls.Add(this.detailsListBox);
            this.Controls.Add(this.reportLbl);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.readingsBtn);
            this.Controls.Add(this.locationBtn);
            this.Controls.Add(this.locationsListBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressLbl);
            this.Controls.Add(this.RunProducerConsumerBtn);
            this.Controls.Add(this.configBtn);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormsBasedUI";
            this.Text = "Election GUI";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button configBtn;
        private System.Windows.Forms.Button RunProducerConsumerBtn;
        private System.Windows.Forms.Label progressLbl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox locationsListBox;
        private System.Windows.Forms.Button locationBtn;
        private System.Windows.Forms.Button readingsBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label reportLbl;
        private System.Windows.Forms.ListBox detailsListBox;
        private System.Windows.Forms.ListBox totalParticulatesByLocationListBox;
        private System.Windows.Forms.ListBox totalParticulatesByDateListBox;
        private System.Windows.Forms.Label highestParticulateLabel;
    }
}

