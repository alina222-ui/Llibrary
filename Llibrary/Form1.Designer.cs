namespace Llibrary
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
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            menuStrip2 = new MenuStrip();
            фильтрыToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            всеToolStripMenuItem = new ToolStripMenuItem();
            наРукахToolStripMenuItem = new ToolStripMenuItem();
            свободныеToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            textTitle = new TextBox();
            label2 = new Label();
            textAuthor = new TextBox();
            buttonAdd = new Button();
            radioButtonAll = new RadioButton();
            radioButtonIssued = new RadioButton();
            radioButtonFree = new RadioButton();
            listViewBooks = new ListView();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 57);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 0;
            label1.Text = "Название книги";
            // 
            // menuStrip1
            // 
            menuStrip1.Location = new Point(0, 24);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            menuStrip2.Items.AddRange(new ToolStripItem[] { фильтрыToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(800, 24);
            menuStrip2.TabIndex = 2;
            menuStrip2.Text = "menuStrip2";
            // 
            // фильтрыToolStripMenuItem
            // 
            фильтрыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { всеToolStripMenuItem, наРукахToolStripMenuItem, свободныеToolStripMenuItem });
            фильтрыToolStripMenuItem.Name = "фильтрыToolStripMenuItem";
            фильтрыToolStripMenuItem.Size = new Size(69, 20);
            фильтрыToolStripMenuItem.Text = "Фильтры";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // всеToolStripMenuItem
            // 
            всеToolStripMenuItem.Name = "всеToolStripMenuItem";
            всеToolStripMenuItem.Size = new Size(180, 22);
            всеToolStripMenuItem.Text = "Все";
            // 
            // наРукахToolStripMenuItem
            // 
            наРукахToolStripMenuItem.Name = "наРукахToolStripMenuItem";
            наРукахToolStripMenuItem.Size = new Size(180, 22);
            наРукахToolStripMenuItem.Text = "На руках";
            // 
            // свободныеToolStripMenuItem
            // 
            свободныеToolStripMenuItem.Name = "свободныеToolStripMenuItem";
            свободныеToolStripMenuItem.Size = new Size(180, 22);
            свободныеToolStripMenuItem.Text = "Свободные";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(180, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // textTitle
            // 
            textTitle.Location = new Point(12, 75);
            textTitle.Name = "textTitle";
            textTitle.Size = new Size(155, 23);
            textTitle.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(180, 57);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 4;
            label2.Text = "Автор:";
            // 
            // textAuthor
            // 
            textAuthor.Location = new Point(180, 75);
            textAuthor.Name = "textAuthor";
            textAuthor.Size = new Size(172, 23);
            textAuthor.TabIndex = 5;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(384, 75);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(105, 23);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // radioButtonAll
            // 
            radioButtonAll.AutoSize = true;
            radioButtonAll.Location = new Point(12, 104);
            radioButtonAll.Name = "radioButtonAll";
            radioButtonAll.Size = new Size(44, 19);
            radioButtonAll.TabIndex = 7;
            radioButtonAll.TabStop = true;
            radioButtonAll.Text = "Все";
            radioButtonAll.UseVisualStyleBackColor = true;
            // 
            // radioButtonIssued
            // 
            radioButtonIssued.AutoSize = true;
            radioButtonIssued.Location = new Point(93, 104);
            radioButtonIssued.Name = "radioButtonIssued";
            radioButtonIssued.Size = new Size(74, 19);
            radioButtonIssued.TabIndex = 8;
            radioButtonIssued.TabStop = true;
            radioButtonIssued.Text = "На руках";
            radioButtonIssued.UseVisualStyleBackColor = true;
            // 
            // radioButtonFree
            // 
            radioButtonFree.AutoSize = true;
            radioButtonFree.Location = new Point(197, 104);
            radioButtonFree.Name = "radioButtonFree";
            radioButtonFree.Size = new Size(88, 19);
            radioButtonFree.TabIndex = 9;
            radioButtonFree.TabStop = true;
            radioButtonFree.Text = "Свободные";
            radioButtonFree.UseVisualStyleBackColor = true;
            // 
            // listViewBooks
            // 
            listViewBooks.Location = new Point(12, 129);
            listViewBooks.Name = "listViewBooks";
            listViewBooks.Size = new Size(489, 288);
            listViewBooks.TabIndex = 10;
            listViewBooks.UseCompatibleStateImageBehavior = false;
            listViewBooks.View = View.Details;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listViewBooks);
            Controls.Add(radioButtonFree);
            Controls.Add(radioButtonIssued);
            Controls.Add(radioButtonAll);
            Controls.Add(buttonAdd);
            Controls.Add(textAuthor);
            Controls.Add(label2);
            Controls.Add(textTitle);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(menuStrip2);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Библиотека";
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private MenuStrip menuStrip1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem фильтрыToolStripMenuItem;
        private ToolStripMenuItem всеToolStripMenuItem;
        private ToolStripMenuItem наРукахToolStripMenuItem;
        private ToolStripMenuItem свободныеToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private TextBox textTitle;
        private Label label2;
        private TextBox textAuthor;
        private Button buttonAdd;
        private RadioButton radioButtonAll;
        private RadioButton radioButtonIssued;
        private RadioButton radioButtonFree;
        private ListView listViewBooks;
    }
}
