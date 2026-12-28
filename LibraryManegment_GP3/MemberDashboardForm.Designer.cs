namespace LibraryManegment_GP3
{
    partial class MemberDashboardForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.btnBorrowBooks = new System.Windows.Forms.Button();
            this.btnBookList = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(271, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hello";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(341, 118);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(0, 29);
            this.lblName.TabIndex = 1;
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // btnBorrowBooks
            // 
            this.btnBorrowBooks.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBorrowBooks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrowBooks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowBooks.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBorrowBooks.Location = new System.Drawing.Point(252, 195);
            this.btnBorrowBooks.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnBorrowBooks.Name = "btnBorrowBooks";
            this.btnBorrowBooks.Size = new System.Drawing.Size(324, 45);
            this.btnBorrowBooks.TabIndex = 22;
            this.btnBorrowBooks.Text = "Borrow Books";
            this.btnBorrowBooks.UseVisualStyleBackColor = false;
            this.btnBorrowBooks.Click += new System.EventHandler(this.btnBorrowBooks_Click);
            // 
            // btnBookList
            // 
            this.btnBookList.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBookList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookList.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBookList.Location = new System.Drawing.Point(252, 282);
            this.btnBookList.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnBookList.Name = "btnBookList";
            this.btnBookList.Size = new System.Drawing.Size(324, 45);
            this.btnBookList.TabIndex = 23;
            this.btnBookList.Text = "Book List";
            this.btnBookList.UseVisualStyleBackColor = false;
            this.btnBookList.Click += new System.EventHandler(this.btnBookList_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.OrangeRed;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExit.Location = new System.Drawing.Point(364, 438);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(107, 45);
            this.btnExit.TabIndex = 26;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // MemberDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.ClientSize = new System.Drawing.Size(842, 550);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnBookList);
            this.Controls.Add(this.btnBorrowBooks);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.label1);
            this.Name = "MemberDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Member Dashboard ";
            this.Load += new System.EventHandler(this.MemberDashboardForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnBorrowBooks;
        private System.Windows.Forms.Button btnBookList;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ColorDialog colorDialog1;
        //private System.DirectoryServices.DirectorySearcher directorySearcher1;
        //private System.DirectoryServices.DirectorySearcher directorySearcher2;
        //private System.DirectoryServices.DirectoryEntry directoryEntry1;
    }
}