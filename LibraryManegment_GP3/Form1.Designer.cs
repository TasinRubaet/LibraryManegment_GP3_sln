namespace LibraryManegment_GP3
{
    partial class frm_Login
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
            this.btn_admin_login = new System.Windows.Forms.Button();
            this.btn_member_login = new System.Windows.Forms.Button();
            this.btn_librarian_login = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_admin_login
            // 
            this.btn_admin_login.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_admin_login.Location = new System.Drawing.Point(131, 176);
            this.btn_admin_login.Name = "btn_admin_login";
            this.btn_admin_login.Size = new System.Drawing.Size(200, 64);
            this.btn_admin_login.TabIndex = 0;
            this.btn_admin_login.Text = "Librarian Login";
            this.btn_admin_login.UseVisualStyleBackColor = true;
            this.btn_admin_login.Click += new System.EventHandler(this.btn_admin_login_Click);
            // 
            // btn_member_login
            // 
            this.btn_member_login.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_member_login.Location = new System.Drawing.Point(131, 346);
            this.btn_member_login.Name = "btn_member_login";
            this.btn_member_login.Size = new System.Drawing.Size(200, 64);
            this.btn_member_login.TabIndex = 1;
            this.btn_member_login.Text = "Member Login";
            this.btn_member_login.UseVisualStyleBackColor = true;
            // 
            // btn_librarian_login
            // 
            this.btn_librarian_login.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_librarian_login.Location = new System.Drawing.Point(131, 260);
            this.btn_librarian_login.Name = "btn_librarian_login";
            this.btn_librarian_login.Size = new System.Drawing.Size(200, 64);
            this.btn_librarian_login.TabIndex = 2;
            this.btn_librarian_login.Text = "Librarian Assistant Login";
            this.btn_librarian_login.UseVisualStyleBackColor = true;
            this.btn_librarian_login.Click += new System.EventHandler(this.btn_librarian_login_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(88, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(316, 44);
            this.label1.TabIndex = 3;
            this.label1.Text = "Genarel Library";
            // 
            // frm_Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(494, 505);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_librarian_login);
            this.Controls.Add(this.btn_member_login);
            this.Controls.Add(this.btn_admin_login);
            this.Name = "frm_Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Genarel  Library";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_admin_login;
        private System.Windows.Forms.Button btn_member_login;
        private System.Windows.Forms.Button btn_librarian_login;
        private System.Windows.Forms.Label label1;
    }
}

