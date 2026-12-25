namespace LibraryManegment_GP3
{
    partial class Assistant_Dashboard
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
            this.btn_add_book = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_update_book = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_add_book
            // 
            this.btn_add_book.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btn_add_book.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_book.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_add_book.Location = new System.Drawing.Point(118, 181);
            this.btn_add_book.Name = "btn_add_book";
            this.btn_add_book.Size = new System.Drawing.Size(250, 69);
            this.btn_add_book.TabIndex = 0;
            this.btn_add_book.Text = "Add Books";
            this.btn_add_book.UseVisualStyleBackColor = false;
            this.btn_add_book.Click += new System.EventHandler(this.btn_add_book_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Monotype Corsiva", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(162, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome";
            // 
            // btn_update_book
            // 
            this.btn_update_book.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btn_update_book.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update_book.Location = new System.Drawing.Point(118, 272);
            this.btn_update_book.Name = "btn_update_book";
            this.btn_update_book.Size = new System.Drawing.Size(250, 69);
            this.btn_update_book.TabIndex = 2;
            this.btn_update_book.Text = "Update Books";
            this.btn_update_book.UseVisualStyleBackColor = false;
            // 
            // Assistant_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 505);
            this.Controls.Add(this.btn_update_book);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_add_book);
            this.Name = "Assistant_Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Assistant_Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_add_book;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_update_book;
    }
}