namespace LibraryManegment_GP3
{
    partial class Add_books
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
            this.txt_titel = new System.Windows.Forms.TextBox();
            this.txt_aut_name = new System.Windows.Forms.TextBox();
            this.txt_isbn = new System.Windows.Forms.TextBox();
            this.txt_edition = new System.Windows.Forms.TextBox();
            this.txt_addby = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.num_ava_copy = new System.Windows.Forms.NumericUpDown();
            this.lbl_title = new System.Windows.Forms.Label();
            this.lbl_aut_name = new System.Windows.Forms.Label();
            this.lbl_isbn = new System.Windows.Forms.Label();
            this.lbl_edition = new System.Windows.Forms.Label();
            this.lbl_addby = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.rb_lib = new System.Windows.Forms.RadioButton();
            this.rb_ass = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.num_ava_copy)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_titel
            // 
            this.txt_titel.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_titel.Location = new System.Drawing.Point(126, 51);
            this.txt_titel.Name = "txt_titel";
            this.txt_titel.Size = new System.Drawing.Size(434, 29);
            this.txt_titel.TabIndex = 0;
            this.txt_titel.Text = "Titel";
            this.txt_titel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_titel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_titel_MouseClick);
            // 
            // txt_aut_name
            // 
            this.txt_aut_name.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_aut_name.Location = new System.Drawing.Point(126, 104);
            this.txt_aut_name.Name = "txt_aut_name";
            this.txt_aut_name.Size = new System.Drawing.Size(434, 29);
            this.txt_aut_name.TabIndex = 1;
            this.txt_aut_name.Text = "Autor Name";
            this.txt_aut_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_aut_name.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_aut_name_MouseClick);
            // 
            // txt_isbn
            // 
            this.txt_isbn.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_isbn.Location = new System.Drawing.Point(126, 162);
            this.txt_isbn.Name = "txt_isbn";
            this.txt_isbn.Size = new System.Drawing.Size(434, 29);
            this.txt_isbn.TabIndex = 2;
            this.txt_isbn.Text = "ISBN";
            this.txt_isbn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_isbn.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_isbn_MouseClick);
            this.txt_isbn.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txt_edition
            // 
            this.txt_edition.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_edition.Location = new System.Drawing.Point(126, 219);
            this.txt_edition.Name = "txt_edition";
            this.txt_edition.Size = new System.Drawing.Size(434, 29);
            this.txt_edition.TabIndex = 3;
            this.txt_edition.Text = "Edition";
            this.txt_edition.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_edition.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_edition_MouseClick);
            // 
            // txt_addby
            // 
            this.txt_addby.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_addby.Location = new System.Drawing.Point(126, 341);
            this.txt_addby.Name = "txt_addby";
            this.txt_addby.Size = new System.Drawing.Size(434, 29);
            this.txt_addby.TabIndex = 5;
            this.txt_addby.Text = "Enter Your Id";
            this.txt_addby.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_addby.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_addby_MouseClick);
            this.txt_addby.TextChanged += new System.EventHandler(this.txt_addby_TextChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGreen;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(173, 396);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(326, 52);
            this.button1.TabIndex = 6;
            this.button1.Text = "ADD";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // num_ava_copy
            // 
            this.num_ava_copy.Location = new System.Drawing.Point(129, 274);
            this.num_ava_copy.Name = "num_ava_copy";
            this.num_ava_copy.Size = new System.Drawing.Size(431, 22);
            this.num_ava_copy.TabIndex = 8;
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.ForeColor = System.Drawing.Color.Red;
            this.lbl_title.Location = new System.Drawing.Point(135, 30);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(67, 16);
            this.lbl_title.TabIndex = 9;
            this.lbl_title.Text = "Enter Title";
            this.lbl_title.Visible = false;
            // 
            // lbl_aut_name
            // 
            this.lbl_aut_name.AutoSize = true;
            this.lbl_aut_name.ForeColor = System.Drawing.Color.Red;
            this.lbl_aut_name.Location = new System.Drawing.Point(135, 85);
            this.lbl_aut_name.Name = "lbl_aut_name";
            this.lbl_aut_name.Size = new System.Drawing.Size(119, 16);
            this.lbl_aut_name.TabIndex = 10;
            this.lbl_aut_name.Text = "Enter Author Name";
            this.lbl_aut_name.Visible = false;
            // 
            // lbl_isbn
            // 
            this.lbl_isbn.AutoSize = true;
            this.lbl_isbn.ForeColor = System.Drawing.Color.Red;
            this.lbl_isbn.Location = new System.Drawing.Point(135, 143);
            this.lbl_isbn.Name = "lbl_isbn";
            this.lbl_isbn.Size = new System.Drawing.Size(72, 16);
            this.lbl_isbn.TabIndex = 11;
            this.lbl_isbn.Text = "Enter ISBN";
            this.lbl_isbn.Visible = false;
            // 
            // lbl_edition
            // 
            this.lbl_edition.AutoSize = true;
            this.lbl_edition.ForeColor = System.Drawing.Color.Red;
            this.lbl_edition.Location = new System.Drawing.Point(135, 200);
            this.lbl_edition.Name = "lbl_edition";
            this.lbl_edition.Size = new System.Drawing.Size(82, 16);
            this.lbl_edition.TabIndex = 12;
            this.lbl_edition.Text = "Enter Edition";
            this.lbl_edition.Visible = false;
            // 
            // lbl_addby
            // 
            this.lbl_addby.AutoSize = true;
            this.lbl_addby.ForeColor = System.Drawing.Color.Red;
            this.lbl_addby.Location = new System.Drawing.Point(135, 322);
            this.lbl_addby.Name = "lbl_addby";
            this.lbl_addby.Size = new System.Drawing.Size(54, 16);
            this.lbl_addby.TabIndex = 13;
            this.lbl_addby.Text = "Enter ID";
            this.lbl_addby.Visible = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Location = new System.Drawing.Point(268, 454);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(138, 51);
            this.button2.TabIndex = 7;
            this.button2.Text = "Back";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // rb_lib
            // 
            this.rb_lib.AutoSize = true;
            this.rb_lib.Location = new System.Drawing.Point(212, 315);
            this.rb_lib.Name = "rb_lib";
            this.rb_lib.Size = new System.Drawing.Size(80, 20);
            this.rb_lib.TabIndex = 14;
            this.rb_lib.TabStop = true;
            this.rb_lib.Text = "Librarian";
            this.rb_lib.UseVisualStyleBackColor = true;
            // 
            // rb_ass
            // 
            this.rb_ass.AutoSize = true;
            this.rb_ass.Location = new System.Drawing.Point(368, 315);
            this.rb_ass.Name = "rb_ass";
            this.rb_ass.Size = new System.Drawing.Size(82, 20);
            this.rb_ass.TabIndex = 15;
            this.rb_ass.TabStop = true;
            this.rb_ass.Text = "Assistant";
            this.rb_ass.UseVisualStyleBackColor = true;
            // 
            // Add_books
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(691, 514);
            this.Controls.Add(this.rb_ass);
            this.Controls.Add(this.rb_lib);
            this.Controls.Add(this.lbl_addby);
            this.Controls.Add(this.lbl_edition);
            this.Controls.Add(this.lbl_isbn);
            this.Controls.Add(this.lbl_aut_name);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.num_ava_copy);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_addby);
            this.Controls.Add(this.txt_edition);
            this.Controls.Add(this.txt_isbn);
            this.Controls.Add(this.txt_aut_name);
            this.Controls.Add(this.txt_titel);
            this.Name = "Add_books";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add_books";
            ((System.ComponentModel.ISupportInitialize)(this.num_ava_copy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_titel;
        private System.Windows.Forms.TextBox txt_aut_name;
        private System.Windows.Forms.TextBox txt_isbn;
        private System.Windows.Forms.TextBox txt_edition;
        private System.Windows.Forms.TextBox txt_addby;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.NumericUpDown num_ava_copy;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_aut_name;
        private System.Windows.Forms.Label lbl_isbn;
        private System.Windows.Forms.Label lbl_edition;
        private System.Windows.Forms.Label lbl_addby;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.RadioButton rb_lib;
        private System.Windows.Forms.RadioButton rb_ass;
    }
}