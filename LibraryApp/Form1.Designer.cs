namespace LibraryApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxGenre = new ListBox();
            listBoxAuthor = new ListBox();
            listBoxBook = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxGenre = new TextBox();
            textBoxFirstname = new TextBox();
            textBoxLastname = new TextBox();
            txtBirth = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnAddGenre = new Button();
            btnRemoveGenre = new Button();
            btnAddAuth = new Button();
            btnRemoveAuth = new Button();
            textBoxTitle = new TextBox();
            textBoxPublish = new TextBox();
            textBoxPages = new TextBox();
            comboBoxGenres = new ComboBox();
            comboBoxAuthors = new ComboBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            checkBoxAvailable = new CheckBox();
            btnAddBook = new Button();
            btnRemoveBook = new Button();
            label13 = new Label();
            textBoxIsbn = new TextBox();
            SuspendLayout();
            // 
            // listBoxGenre
            // 
            listBoxGenre.FormattingEnabled = true;
            listBoxGenre.Location = new Point(12, 36);
            listBoxGenre.Name = "listBoxGenre";
            listBoxGenre.Size = new Size(283, 124);
            listBoxGenre.TabIndex = 0;
            // 
            // listBoxAuthor
            // 
            listBoxAuthor.FormattingEnabled = true;
            listBoxAuthor.Location = new Point(338, 36);
            listBoxAuthor.Name = "listBoxAuthor";
            listBoxAuthor.Size = new Size(283, 124);
            listBoxAuthor.TabIndex = 1;
            // 
            // listBoxBook
            // 
            listBoxBook.FormattingEnabled = true;
            listBoxBook.HorizontalScrollbar = true;
            listBoxBook.Location = new Point(690, 36);
            listBoxBook.Name = "listBoxBook";
            listBoxBook.Size = new Size(356, 244);
            listBoxBook.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 3;
            label1.Text = "Genre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(338, 13);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 4;
            label2.Text = "Author";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(690, 13);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 5;
            label3.Text = "Book";
            // 
            // textBoxGenre
            // 
            textBoxGenre.Location = new Point(12, 219);
            textBoxGenre.Name = "textBoxGenre";
            textBoxGenre.Size = new Size(283, 27);
            textBoxGenre.TabIndex = 6;
            // 
            // textBoxFirstname
            // 
            textBoxFirstname.Location = new Point(338, 189);
            textBoxFirstname.Name = "textBoxFirstname";
            textBoxFirstname.Size = new Size(283, 27);
            textBoxFirstname.TabIndex = 7;
            // 
            // textBoxLastname
            // 
            textBoxLastname.Location = new Point(338, 263);
            textBoxLastname.Name = "textBoxLastname";
            textBoxLastname.Size = new Size(283, 27);
            textBoxLastname.TabIndex = 8;
            // 
            // txtBirth
            // 
            txtBirth.Location = new Point(338, 332);
            txtBirth.Name = "txtBirth";
            txtBirth.Size = new Size(283, 27);
            txtBirth.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 196);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 10;
            label4.Text = "Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(338, 166);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 11;
            label5.Text = "Firstname";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(338, 240);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 12;
            label6.Text = "Lastname";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(338, 309);
            label7.Name = "label7";
            label7.Size = new Size(40, 20);
            label7.TabIndex = 13;
            label7.Text = "Birth";
            // 
            // btnAddGenre
            // 
            btnAddGenre.Location = new Point(12, 300);
            btnAddGenre.Name = "btnAddGenre";
            btnAddGenre.Size = new Size(94, 29);
            btnAddGenre.TabIndex = 14;
            btnAddGenre.Text = "Add";
            btnAddGenre.UseVisualStyleBackColor = true;
            // 
            // btnRemoveGenre
            // 
            btnRemoveGenre.Location = new Point(201, 300);
            btnRemoveGenre.Name = "btnRemoveGenre";
            btnRemoveGenre.Size = new Size(94, 29);
            btnRemoveGenre.TabIndex = 15;
            btnRemoveGenre.Text = "Remove";
            btnRemoveGenre.UseVisualStyleBackColor = true;
            // 
            // btnAddAuth
            // 
            btnAddAuth.Location = new Point(338, 396);
            btnAddAuth.Name = "btnAddAuth";
            btnAddAuth.Size = new Size(94, 29);
            btnAddAuth.TabIndex = 16;
            btnAddAuth.Text = "Add";
            btnAddAuth.UseVisualStyleBackColor = true;
            // 
            // btnRemoveAuth
            // 
            btnRemoveAuth.Location = new Point(527, 396);
            btnRemoveAuth.Name = "btnRemoveAuth";
            btnRemoveAuth.Size = new Size(94, 29);
            btnRemoveAuth.TabIndex = 17;
            btnRemoveAuth.Text = "Remove";
            btnRemoveAuth.UseVisualStyleBackColor = true;
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(1106, 166);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(262, 27);
            textBoxTitle.TabIndex = 18;
            // 
            // textBoxPublish
            // 
            textBoxPublish.Location = new Point(1106, 233);
            textBoxPublish.Name = "textBoxPublish";
            textBoxPublish.Size = new Size(262, 27);
            textBoxPublish.TabIndex = 19;
            // 
            // textBoxPages
            // 
            textBoxPages.Location = new Point(1106, 300);
            textBoxPages.Name = "textBoxPages";
            textBoxPages.Size = new Size(262, 27);
            textBoxPages.TabIndex = 20;
            // 
            // comboBoxGenres
            // 
            comboBoxGenres.FormattingEnabled = true;
            comboBoxGenres.Location = new Point(1106, 36);
            comboBoxGenres.Name = "comboBoxGenres";
            comboBoxGenres.Size = new Size(262, 28);
            comboBoxGenres.TabIndex = 21;
            // 
            // comboBoxAuthors
            // 
            comboBoxAuthors.FormattingEnabled = true;
            comboBoxAuthors.Location = new Point(1106, 100);
            comboBoxAuthors.Name = "comboBoxAuthors";
            comboBoxAuthors.Size = new Size(262, 28);
            comboBoxAuthors.TabIndex = 22;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(1106, 13);
            label8.Name = "label8";
            label8.Size = new Size(54, 20);
            label8.TabIndex = 23;
            label8.Text = "Genres";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(1106, 77);
            label9.Name = "label9";
            label9.Size = new Size(60, 20);
            label9.TabIndex = 24;
            label9.Text = "Authors";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1106, 143);
            label10.Name = "label10";
            label10.Size = new Size(38, 20);
            label10.TabIndex = 25;
            label10.Text = "Title";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1106, 210);
            label11.Name = "label11";
            label11.Size = new Size(84, 20);
            label11.TabIndex = 26;
            label11.Text = "PublishYear";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(1106, 277);
            label12.Name = "label12";
            label12.Size = new Size(47, 20);
            label12.TabIndex = 27;
            label12.Text = "Pages";
            // 
            // checkBoxAvailable
            // 
            checkBoxAvailable.AutoSize = true;
            checkBoxAvailable.Checked = true;
            checkBoxAvailable.CheckState = CheckState.Checked;
            checkBoxAvailable.Location = new Point(1106, 431);
            checkBoxAvailable.Name = "checkBoxAvailable";
            checkBoxAvailable.Size = new Size(112, 24);
            checkBoxAvailable.TabIndex = 28;
            checkBoxAvailable.Text = "Is available?";
            checkBoxAvailable.UseVisualStyleBackColor = true;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(690, 300);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(94, 29);
            btnAddBook.TabIndex = 29;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = true;
            // 
            // btnRemoveBook
            // 
            btnRemoveBook.Location = new Point(952, 300);
            btnRemoveBook.Name = "btnRemoveBook";
            btnRemoveBook.Size = new Size(94, 29);
            btnRemoveBook.TabIndex = 30;
            btnRemoveBook.Text = "Remove";
            btnRemoveBook.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(1106, 348);
            label13.Name = "label13";
            label13.Size = new Size(41, 20);
            label13.TabIndex = 31;
            label13.Text = "ISBN";
            // 
            // textBoxIsbn
            // 
            textBoxIsbn.Location = new Point(1106, 371);
            textBoxIsbn.Name = "textBoxIsbn";
            textBoxIsbn.Size = new Size(262, 27);
            textBoxIsbn.TabIndex = 32;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1418, 505);
            Controls.Add(textBoxIsbn);
            Controls.Add(label13);
            Controls.Add(btnRemoveBook);
            Controls.Add(btnAddBook);
            Controls.Add(checkBoxAvailable);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(comboBoxAuthors);
            Controls.Add(comboBoxGenres);
            Controls.Add(textBoxPages);
            Controls.Add(textBoxPublish);
            Controls.Add(textBoxTitle);
            Controls.Add(btnRemoveAuth);
            Controls.Add(btnAddAuth);
            Controls.Add(btnRemoveGenre);
            Controls.Add(btnAddGenre);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtBirth);
            Controls.Add(textBoxLastname);
            Controls.Add(textBoxFirstname);
            Controls.Add(textBoxGenre);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listBoxBook);
            Controls.Add(listBoxAuthor);
            Controls.Add(listBoxGenre);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxGenre;
        private ListBox listBoxAuthor;
        private ListBox listBoxBook;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxGenre;
        private TextBox textBoxFirstname;
        private TextBox textBoxLastname;
        private TextBox txtBirth;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnAddGenre;
        private Button btnRemoveGenre;
        private Button btnAddAuth;
        private Button btnRemoveAuth;
        private TextBox textBoxTitle;
        private TextBox textBoxPublish;
        private TextBox textBoxPages;
        private ComboBox comboBoxGenres;
        private ComboBox comboBoxAuthors;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private CheckBox checkBoxAvailable;
        private Button btnAddBook;
        private Button btnRemoveBook;
        private Label label13;
        private TextBox textBoxIsbn;
    }
}
