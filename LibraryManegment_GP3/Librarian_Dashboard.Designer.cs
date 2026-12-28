namespace LibraryManegment_GP3
{
    partial class Librarian_Dashboard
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
            this.btn_book_list = new System.Windows.Forms.Button();
            this.btn_add_book = new System.Windows.Forms.Button();
            this.btn_add_assist = new System.Windows.Forms.Button();
            this.btn_exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(231, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hello";
            // 
            // btn_book_list
            // 
            this.btn_book_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_book_list.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_book_list.Location = new System.Drawing.Point(101, 145);
            this.btn_book_list.Name = "btn_book_list";
            this.btn_book_list.Size = new System.Drawing.Size(402, 49);
            this.btn_book_list.TabIndex = 1;
            this.btn_book_list.Text = "Book List";
            this.btn_book_list.UseVisualStyleBackColor = false;
            this.btn_book_list.Click += new System.EventHandler(this.btn_book_list_Click);
            // 
            // btn_add_book
            // 
            this.btn_add_book.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_add_book.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_book.Location = new System.Drawing.Point(101, 228);
            this.btn_add_book.Name = "btn_add_book";
            this.btn_add_book.Size = new System.Drawing.Size(402, 49);
            this.btn_add_book.TabIndex = 2;
            this.btn_add_book.Text = "Add Book";
            this.btn_add_book.UseVisualStyleBackColor = false;
            this.btn_add_book.Click += new System.EventHandler(this.btn_add_book_Click);
            // 
            // btn_add_assist
            // 
            this.btn_add_assist.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_assist.Location = new System.Drawing.Point(101, 311);
            this.btn_add_assist.Name = "btn_add_assist";
            this.btn_add_assist.Size = new System.Drawing.Size(402, 49);
            this.btn_add_assist.TabIndex = 3;
            this.btn_add_assist.Text = "Add Assistent";
            this.btn_add_assist.UseVisualStyleBackColor = true;
            this.btn_add_assist.Click += new System.EventHandler(this.btn_add_assist_Click);
            // 
            // btn_exit
            // 
            this.btn_exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_exit.Location = new System.Drawing.Point(188, 419);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(217, 49);
            this.btn_exit.TabIndex = 4;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = false;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // Librarian_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(627, 531);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.btn_add_assist);
            this.Controls.Add(this.btn_add_book);
            this.Controls.Add(this.btn_book_list);
            this.Controls.Add(this.label1);
            this.Name = "Librarian_Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Librarian_Dashboard";
            this.Load += new System.EventHandler(this.Librarian_Dashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_book_list;
        private System.Windows.Forms.Button btn_add_book;
        private System.Windows.Forms.Button btn_add_assist;
        private System.Windows.Forms.Button btn_exit;
    }
}