namespace LibraryManegment_GP3
{
    partial class LoginForm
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
            this.btnLoginLibrarian = new System.Windows.Forms.Button();
            this.btnLoginAssistant = new System.Windows.Forms.Button();
            this.btnLoginMember = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLoginLibrarian
            // 
            this.btnLoginLibrarian.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLoginLibrarian.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoginLibrarian.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginLibrarian.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLoginLibrarian.Location = new System.Drawing.Point(230, 231);
            this.btnLoginLibrarian.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLoginLibrarian.Name = "btnLoginLibrarian";
            this.btnLoginLibrarian.Size = new System.Drawing.Size(225, 45);
            this.btnLoginLibrarian.TabIndex = 15;
            this.btnLoginLibrarian.Text = "Login As Librarian";
            this.btnLoginLibrarian.UseVisualStyleBackColor = false;
            this.btnLoginLibrarian.Click += new System.EventHandler(this.btnLoginLibrarian_Click);
            // 
            // btnLoginAssistant
            // 
            this.btnLoginAssistant.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLoginAssistant.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoginAssistant.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginAssistant.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLoginAssistant.Location = new System.Drawing.Point(230, 327);
            this.btnLoginAssistant.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLoginAssistant.Name = "btnLoginAssistant";
            this.btnLoginAssistant.Size = new System.Drawing.Size(225, 45);
            this.btnLoginAssistant.TabIndex = 16;
            this.btnLoginAssistant.Text = "Login As Library Assistant";
            this.btnLoginAssistant.UseVisualStyleBackColor = false;
            this.btnLoginAssistant.Click += new System.EventHandler(this.btnLoginAssistant_Click);
            // 
            // btnLoginMember
            // 
            this.btnLoginMember.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLoginMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoginMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginMember.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLoginMember.Location = new System.Drawing.Point(230, 132);
            this.btnLoginMember.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLoginMember.Name = "btnLoginMember";
            this.btnLoginMember.Size = new System.Drawing.Size(225, 45);
            this.btnLoginMember.TabIndex = 17;
            this.btnLoginMember.Text = "Login As Member";
            this.btnLoginMember.UseVisualStyleBackColor = false;
            this.btnLoginMember.Click += new System.EventHandler(this.btnLoginMember_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.OrangeRed;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExit.Location = new System.Drawing.Point(563, 438);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(107, 45);
            this.btnExit.TabIndex = 22;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.SlateGray;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBack.Location = new System.Drawing.Point(22, 438);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(102, 45);
            this.btnBack.TabIndex = 23;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(696, 511);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLoginMember);
            this.Controls.Add(this.btnLoginAssistant);
            this.Controls.Add(this.btnLoginLibrarian);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login Page";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLoginLibrarian;
        private System.Windows.Forms.Button btnLoginAssistant;
        private System.Windows.Forms.Button btnLoginMember;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnBack;
    }
}