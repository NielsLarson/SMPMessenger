namespace SMPServer
{
    partial class UserManagementForm
    {
        /// <summary>
        /// Required variable for designer support
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources in use
        /// </summary>
        /// <param name="disposing">true if resources need to be cleaned, false otherwise</param>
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
        /// Required method for designer support -- do not modify
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxUserList = new System.Windows.Forms.TextBox();
            this.radioButtonUserIdsOnly = new System.Windows.Forms.RadioButton();
            this.radioButtonUserIdsAndPasswords = new System.Windows.Forms.RadioButton();
            this.buttonShowRegistrations = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxUserList
            // 
            this.textBoxUserList.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxUserList.Location = new System.Drawing.Point(20, 20);
            this.textBoxUserList.Multiline = true;
            this.textBoxUserList.Name = "textBoxUserList";
            this.textBoxUserList.ReadOnly = true;
            this.textBoxUserList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxUserList.Size = new System.Drawing.Size(600, 380);
            this.textBoxUserList.TabIndex = 0;
            // 
            // radioButtonUserIdsOnly
            // 
            this.radioButtonUserIdsOnly.AutoSize = true;
            this.radioButtonUserIdsOnly.Checked = true;
            this.radioButtonUserIdsOnly.Location = new System.Drawing.Point(125, 420);
            this.radioButtonUserIdsOnly.Name = "radioButtonUserIdsOnly";
            this.radioButtonUserIdsOnly.Size = new System.Drawing.Size(66, 17);
            this.radioButtonUserIdsOnly.TabIndex = 1;
            this.radioButtonUserIdsOnly.TabStop = true;
            this.radioButtonUserIdsOnly.Text = "User IDs";
            this.radioButtonUserIdsOnly.UseVisualStyleBackColor = true;
            // 
            // radioButtonUserIdsAndPasswords
            // 
            this.radioButtonUserIdsAndPasswords.AutoSize = true;
            this.radioButtonUserIdsAndPasswords.Location = new System.Drawing.Point(330, 420);
            this.radioButtonUserIdsAndPasswords.Name = "radioButtonUserIdsAndPasswords";
            this.radioButtonUserIdsAndPasswords.Size = new System.Drawing.Size(140, 17);
            this.radioButtonUserIdsAndPasswords.TabIndex = 2;
            this.radioButtonUserIdsAndPasswords.Text = "User IDs and Passwords";
            this.radioButtonUserIdsAndPasswords.UseVisualStyleBackColor = true;
            // 
            // buttonShowRegistrations
            // 
            this.buttonShowRegistrations.Location = new System.Drawing.Point(170, 455);
            this.buttonShowRegistrations.Name = "buttonShowRegistrations";
            this.buttonShowRegistrations.Size = new System.Drawing.Size(300, 35);
            this.buttonShowRegistrations.TabIndex = 3;
            this.buttonShowRegistrations.Text = "Show Registrations";
            this.buttonShowRegistrations.UseVisualStyleBackColor = true;
            this.buttonShowRegistrations.Click += new System.EventHandler(this.buttonShowRegistrations_Click);
            // 
            // UserManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(644, 511);
            this.Controls.Add(this.buttonShowRegistrations);
            this.Controls.Add(this.radioButtonUserIdsAndPasswords);
            this.Controls.Add(this.radioButtonUserIdsOnly);
            this.Controls.Add(this.textBoxUserList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registrations";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxUserList;
        private System.Windows.Forms.RadioButton radioButtonUserIdsOnly;
        private System.Windows.Forms.RadioButton radioButtonUserIdsAndPasswords;
        private System.Windows.Forms.Button buttonShowRegistrations;
    }
}
