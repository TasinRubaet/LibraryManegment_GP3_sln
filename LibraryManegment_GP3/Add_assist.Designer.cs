namespace LibraryManegment_GP3
{
    partial class Add_assist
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
            this.lbl_pass_err = new System.Windows.Forms.Label();
            this.lbl_uname_err = new System.Windows.Forms.Label();
            this.btn_back = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.txt_pass_ass = new System.Windows.Forms.TextBox();
            this.txt_uname_ass = new System.Windows.Forms.TextBox();
            this.txt_id_ass = new System.Windows.Forms.TextBox();
            this.lbl_id_err = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_pass_err
            // 
            this.lbl_pass_err.AutoSize = true;
            this.lbl_pass_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_pass_err.Location = new System.Drawing.Point(102, 238);
            this.lbl_pass_err.Name = "lbl_pass_err";
            this.lbl_pass_err.Size = new System.Drawing.Size(101, 16);
            this.lbl_pass_err.TabIndex = 12;
            this.lbl_pass_err.Text = "Enter Password";
            this.lbl_pass_err.Visible = false;
            // 
            // lbl_uname_err
            // 
            this.lbl_uname_err.AutoSize = true;
            this.lbl_uname_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_uname_err.Location = new System.Drawing.Point(99, 129);
            this.lbl_uname_err.Name = "lbl_uname_err";
            this.lbl_uname_err.Size = new System.Drawing.Size(107, 16);
            this.lbl_uname_err.TabIndex = 11;
            this.lbl_uname_err.Text = "Enter UserName";
            this.lbl_uname_err.Visible = false;
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_back.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_back.Location = new System.Drawing.Point(177, 381);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(129, 43);
            this.btn_back.TabIndex = 10;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.SystemColors.Info;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(102, 310);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(294, 43);
            this.btn_add.TabIndex = 9;
            this.btn_add.Text = "Add Assistant";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // txt_pass_ass
            // 
            this.txt_pass_ass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pass_ass.Location = new System.Drawing.Point(102, 256);
            this.txt_pass_ass.Name = "txt_pass_ass";
            this.txt_pass_ass.Size = new System.Drawing.Size(294, 28);
            this.txt_pass_ass.TabIndex = 8;
            this.txt_pass_ass.Text = "Password";
            this.txt_pass_ass.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_pass_ass_MouseClick);
            // 
            // txt_uname_ass
            // 
            this.txt_uname_ass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_uname_ass.Location = new System.Drawing.Point(102, 148);
            this.txt_uname_ass.Name = "txt_uname_ass";
            this.txt_uname_ass.Size = new System.Drawing.Size(294, 28);
            this.txt_uname_ass.TabIndex = 7;
            this.txt_uname_ass.Text = "Enter Username";
            this.txt_uname_ass.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_uname_ass_MouseClick);
            // 
            // txt_id_ass
            // 
            this.txt_id_ass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_id_ass.Location = new System.Drawing.Point(102, 203);
            this.txt_id_ass.Name = "txt_id_ass";
            this.txt_id_ass.Size = new System.Drawing.Size(294, 28);
            this.txt_id_ass.TabIndex = 13;
            this.txt_id_ass.Text = "Enter Your ID";
            this.txt_id_ass.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_id_ass_MouseClick);
            // 
            // lbl_id_err
            // 
            this.lbl_id_err.AutoSize = true;
            this.lbl_id_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_id_err.Location = new System.Drawing.Point(99, 184);
            this.lbl_id_err.Name = "lbl_id_err";
            this.lbl_id_err.Size = new System.Drawing.Size(85, 16);
            this.lbl_id_err.TabIndex = 14;
            this.lbl_id_err.Text = "Enter Your ID";
            this.lbl_id_err.Visible = false;
            // 
            // Add_assist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(494, 505);
            this.Controls.Add(this.lbl_id_err);
            this.Controls.Add(this.txt_id_ass);
            this.Controls.Add(this.lbl_pass_err);
            this.Controls.Add(this.lbl_uname_err);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.txt_pass_ass);
            this.Controls.Add(this.txt_uname_ass);
            this.Name = "Add_assist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add assistent";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_pass_err;
        private System.Windows.Forms.Label lbl_uname_err;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.TextBox txt_pass_ass;
        private System.Windows.Forms.TextBox txt_uname_ass;
        private System.Windows.Forms.TextBox txt_id_ass;
        private System.Windows.Forms.Label lbl_id_err;
    }
}