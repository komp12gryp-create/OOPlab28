namespace OOPlab27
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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            treeView1 = new TreeView();
            splitContainer2 = new SplitContainer();
            tabControl1 = new TabControl();
            tabPageContent = new TabPage();
            panelFilter = new Panel();
            labelFilterDir = new Label();
            textBoxFilterDir = new TextBox();
            labelFilterFile = new Label();
            textBoxFilterFile = new TextBox();
            buttonApplyFilter = new Button();
            listView1 = new ListView();
            columnHeaderName = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            columnHeaderModified = new ColumnHeader();
            tabPagePreview = new TabPage();
            panelPreviewButtons = new Panel();
            buttonSaveText = new Button();
            pictureBox1 = new PictureBox();
            richTextBox1 = new RichTextBox();
            tabPageSecurity = new TabPage();
            listViewSecurity = new ListView();
            columnHeaderIdentity = new ColumnHeader();
            columnHeaderRights = new ColumnHeader();
            columnHeaderAccessType = new ColumnHeader();
            groupBoxProperties = new GroupBox();
            labelProperties = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripMenuItemCreateDir = new ToolStripMenuItem();
            toolStripTextBoxDirName = new ToolStripTextBox();
            toolStripMenuItemCreateDirBtn = new ToolStripMenuItem();
            toolStripMenuItemCreateFile = new ToolStripMenuItem();
            toolStripTextBoxFileName = new ToolStripTextBox();
            toolStripMenuItemCreateFileBtn = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripMenuItemCopy = new ToolStripMenuItem();
            toolStripMenuItemMove = new ToolStripMenuItem();
            toolStripMenuItemDelete = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripMenuItemEditAttributes = new ToolStripMenuItem();
            toolStripMenuItemAttrReadOnly = new ToolStripMenuItem();
            toolStripMenuItemAttrHidden = new ToolStripMenuItem();
            toolStripMenuItemAttrArchive = new ToolStripMenuItem();
            toolStripMenuItemAttrSystem = new ToolStripMenuItem();
            toolStripMenuItemAttrSave = new ToolStripMenuItem();
            toolStripMenuItemEditText = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            toolStripMenuItemZipCompress = new ToolStripMenuItem();
            toolStripMenuItemZipExtract = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPageContent.SuspendLayout();
            panelFilter.SuspendLayout();
            tabPagePreview.SuspendLayout();
            panelPreviewButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPageSecurity.SuspendLayout();
            groupBoxProperties.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeView1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(984, 561);
            splitContainer1.SplitterDistance = 250;
            splitContainer1.TabIndex = 0;
            // 
            // treeView1
            // 
            treeView1.Dock = DockStyle.Fill;
            treeView1.Location = new Point(0, 0);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(250, 561);
            treeView1.TabIndex = 0;
            treeView1.BeforeExpand += treeView1_BeforeExpand;
            treeView1.AfterSelect += treeView1_AfterSelect;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(tabControl1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(groupBoxProperties);
            splitContainer2.Size = new Size(730, 561);
            splitContainer2.SplitterDistance = 380;
            splitContainer2.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageContent);
            tabControl1.Controls.Add(tabPagePreview);
            tabControl1.Controls.Add(tabPageSecurity);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(730, 380);
            tabControl1.TabIndex = 0;
            // 
            // tabPageContent
            // 
            tabPageContent.Controls.Add(listView1);
            tabPageContent.Controls.Add(panelFilter);
            tabPageContent.Location = new Point(4, 24);
            tabPageContent.Name = "tabPageContent";
            tabPageContent.Padding = new Padding(3);
            tabPageContent.Size = new Size(722, 352);
            tabPageContent.TabIndex = 0;
            tabPageContent.Text = "Вміст";
            tabPageContent.UseVisualStyleBackColor = true;
            // 
            // panelFilter
            // 
            panelFilter.Controls.Add(labelFilterDir);
            panelFilter.Controls.Add(textBoxFilterDir);
            panelFilter.Controls.Add(labelFilterFile);
            panelFilter.Controls.Add(textBoxFilterFile);
            panelFilter.Controls.Add(buttonApplyFilter);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(3, 3);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(716, 30);
            panelFilter.TabIndex = 0;
            // 
            // labelFilterDir
            // 
            labelFilterDir.AutoSize = true;
            labelFilterDir.Location = new Point(3, 6);
            labelFilterDir.Name = "labelFilterDir";
            labelFilterDir.Size = new Size(91, 15);
            labelFilterDir.TabIndex = 0;
            labelFilterDir.Text = "Фільтр каталогів:";
            // 
            // textBoxFilterDir
            // 
            textBoxFilterDir.Location = new Point(100, 3);
            textBoxFilterDir.Name = "textBoxFilterDir";
            textBoxFilterDir.Size = new Size(120, 23);
            textBoxFilterDir.TabIndex = 1;
            textBoxFilterDir.Text = "*";
            // 
            // labelFilterFile
            // 
            labelFilterFile.AutoSize = true;
            labelFilterFile.Location = new Point(230, 6);
            labelFilterFile.Name = "labelFilterFile";
            labelFilterFile.Size = new Size(83, 15);
            labelFilterFile.TabIndex = 2;
            labelFilterFile.Text = "Фільтр файлів:";
            // 
            // textBoxFilterFile
            // 
            textBoxFilterFile.Location = new Point(319, 3);
            textBoxFilterFile.Name = "textBoxFilterFile";
            textBoxFilterFile.Size = new Size(120, 23);
            textBoxFilterFile.TabIndex = 3;
            textBoxFilterFile.Text = "*.*";
            // 
            // buttonApplyFilter
            // 
            buttonApplyFilter.Location = new Point(450, 2);
            buttonApplyFilter.Name = "buttonApplyFilter";
            buttonApplyFilter.Size = new Size(100, 25);
            buttonApplyFilter.TabIndex = 4;
            buttonApplyFilter.Text = "Застосувати";
            buttonApplyFilter.UseVisualStyleBackColor = true;
            buttonApplyFilter.Click += buttonApplyFilter_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderType, columnHeaderSize, columnHeaderModified });
            listView1.ContextMenuStrip = contextMenuStrip1;
            listView1.Dock = DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.Location = new Point(3, 33);
            listView1.Name = "listView1";
            listView1.Size = new Size(716, 316);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            listView1.DoubleClick += listView1_DoubleClick;
            // 
            // columnHeaderName
            // 
            columnHeaderName.Text = "Ім'я";
            columnHeaderName.Width = 250;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Тип";
            columnHeaderType.Width = 100;
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Розмір";
            columnHeaderSize.Width = 100;
            // 
            // columnHeaderModified
            // 
            columnHeaderModified.Text = "Дата зміни";
            columnHeaderModified.Width = 150;
            // 
            // tabPagePreview
            // 
            tabPagePreview.Controls.Add(pictureBox1);
            tabPagePreview.Controls.Add(richTextBox1);
            tabPagePreview.Controls.Add(panelPreviewButtons);
            tabPagePreview.Location = new Point(4, 24);
            tabPagePreview.Name = "tabPagePreview";
            tabPagePreview.Padding = new Padding(3);
            tabPagePreview.Size = new Size(722, 352);
            tabPagePreview.TabIndex = 1;
            tabPagePreview.Text = "Перегляд";
            tabPagePreview.UseVisualStyleBackColor = true;
            // 
            // panelPreviewButtons
            // 
            panelPreviewButtons.Controls.Add(buttonSaveText);
            panelPreviewButtons.Dock = DockStyle.Bottom;
            panelPreviewButtons.Location = new Point(3, 319);
            panelPreviewButtons.Name = "panelPreviewButtons";
            panelPreviewButtons.Size = new Size(716, 30);
            panelPreviewButtons.TabIndex = 2;
            panelPreviewButtons.Visible = false;
            // 
            // buttonSaveText
            // 
            buttonSaveText.Location = new Point(0, 3);
            buttonSaveText.Name = "buttonSaveText";
            buttonSaveText.Size = new Size(120, 25);
            buttonSaveText.TabIndex = 0;
            buttonSaveText.Text = "Зберегти";
            buttonSaveText.UseVisualStyleBackColor = true;
            buttonSaveText.Click += buttonSaveText_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(716, 346);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(3, 3);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(716, 346);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.Visible = false;
            // 
            // tabPageSecurity
            // 
            tabPageSecurity.Controls.Add(listViewSecurity);
            tabPageSecurity.Location = new Point(4, 24);
            tabPageSecurity.Name = "tabPageSecurity";
            tabPageSecurity.Padding = new Padding(3);
            tabPageSecurity.Size = new Size(722, 352);
            tabPageSecurity.TabIndex = 2;
            tabPageSecurity.Text = "Безпека";
            tabPageSecurity.UseVisualStyleBackColor = true;
            // 
            // listViewSecurity
            // 
            listViewSecurity.Columns.AddRange(new ColumnHeader[] { columnHeaderIdentity, columnHeaderRights, columnHeaderAccessType });
            listViewSecurity.Dock = DockStyle.Fill;
            listViewSecurity.FullRowSelect = true;
            listViewSecurity.Location = new Point(3, 3);
            listViewSecurity.Name = "listViewSecurity";
            listViewSecurity.Size = new Size(716, 346);
            listViewSecurity.TabIndex = 0;
            listViewSecurity.UseCompatibleStateImageBehavior = false;
            listViewSecurity.View = View.Details;
            // 
            // columnHeaderIdentity
            // 
            columnHeaderIdentity.Text = "Користувач/Група";
            columnHeaderIdentity.Width = 250;
            // 
            // columnHeaderRights
            // 
            columnHeaderRights.Text = "Права";
            columnHeaderRights.Width = 250;
            // 
            // columnHeaderAccessType
            // 
            columnHeaderAccessType.Text = "Тип доступу";
            columnHeaderAccessType.Width = 120;
            // 
            // groupBoxProperties
            // 
            groupBoxProperties.Controls.Add(labelProperties);
            groupBoxProperties.Dock = DockStyle.Fill;
            groupBoxProperties.Location = new Point(0, 0);
            groupBoxProperties.Name = "groupBoxProperties";
            groupBoxProperties.Size = new Size(730, 177);
            groupBoxProperties.TabIndex = 0;
            groupBoxProperties.TabStop = false;
            groupBoxProperties.Text = "Властивості";
            // 
            // labelProperties
            // 
            labelProperties.Dock = DockStyle.Fill;
            labelProperties.Location = new Point(3, 19);
            labelProperties.Name = "labelProperties";
            labelProperties.Padding = new Padding(5);
            labelProperties.Size = new Size(724, 155);
            labelProperties.TabIndex = 0;
            labelProperties.Text = "";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItemCreateDir, toolStripMenuItemCreateFile, toolStripSeparator1, toolStripMenuItemCopy, toolStripMenuItemMove, toolStripMenuItemDelete, toolStripSeparator2, toolStripMenuItemEditAttributes, toolStripMenuItemEditText, toolStripSeparator3, toolStripMenuItemZipCompress, toolStripMenuItemZipExtract });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(210, 220);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // toolStripMenuItemCreateDir
            // 
            toolStripMenuItemCreateDir.DropDownItems.AddRange(new ToolStripItem[] { toolStripTextBoxDirName, toolStripMenuItemCreateDirBtn });
            toolStripMenuItemCreateDir.Name = "toolStripMenuItemCreateDir";
            toolStripMenuItemCreateDir.Size = new Size(209, 22);
            toolStripMenuItemCreateDir.Text = "Створити каталог";
            // 
            // toolStripTextBoxDirName
            // 
            toolStripTextBoxDirName.Name = "toolStripTextBoxDirName";
            toolStripTextBoxDirName.Size = new Size(100, 23);
            toolStripTextBoxDirName.Text = "";
            // 
            // toolStripMenuItemCreateDirBtn
            // 
            toolStripMenuItemCreateDirBtn.Name = "toolStripMenuItemCreateDirBtn";
            toolStripMenuItemCreateDirBtn.Size = new Size(160, 22);
            toolStripMenuItemCreateDirBtn.Text = "Створити";
            toolStripMenuItemCreateDirBtn.Click += toolStripMenuItemCreateDirBtn_Click;
            // 
            // toolStripMenuItemCreateFile
            // 
            toolStripMenuItemCreateFile.DropDownItems.AddRange(new ToolStripItem[] { toolStripTextBoxFileName, toolStripMenuItemCreateFileBtn });
            toolStripMenuItemCreateFile.Name = "toolStripMenuItemCreateFile";
            toolStripMenuItemCreateFile.Size = new Size(209, 22);
            toolStripMenuItemCreateFile.Text = "Створити файл";
            // 
            // toolStripTextBoxFileName
            // 
            toolStripTextBoxFileName.Name = "toolStripTextBoxFileName";
            toolStripTextBoxFileName.Size = new Size(100, 23);
            toolStripTextBoxFileName.Text = "";
            // 
            // toolStripMenuItemCreateFileBtn
            // 
            toolStripMenuItemCreateFileBtn.Name = "toolStripMenuItemCreateFileBtn";
            toolStripMenuItemCreateFileBtn.Size = new Size(160, 22);
            toolStripMenuItemCreateFileBtn.Text = "Створити";
            toolStripMenuItemCreateFileBtn.Click += toolStripMenuItemCreateFileBtn_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(206, 6);
            // 
            // toolStripMenuItemCopy
            // 
            toolStripMenuItemCopy.Name = "toolStripMenuItemCopy";
            toolStripMenuItemCopy.Size = new Size(209, 22);
            toolStripMenuItemCopy.Text = "Копіювати...";
            toolStripMenuItemCopy.Click += toolStripMenuItemCopy_Click;
            // 
            // toolStripMenuItemMove
            // 
            toolStripMenuItemMove.Name = "toolStripMenuItemMove";
            toolStripMenuItemMove.Size = new Size(209, 22);
            toolStripMenuItemMove.Text = "Перемістити...";
            toolStripMenuItemMove.Click += toolStripMenuItemMove_Click;
            // 
            // toolStripMenuItemDelete
            // 
            toolStripMenuItemDelete.Name = "toolStripMenuItemDelete";
            toolStripMenuItemDelete.Size = new Size(209, 22);
            toolStripMenuItemDelete.Text = "Видалити";
            toolStripMenuItemDelete.Click += toolStripMenuItemDelete_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(206, 6);
            // 
            // toolStripMenuItemEditAttributes
            // 
            toolStripMenuItemEditAttributes.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAttrReadOnly, toolStripMenuItemAttrHidden, toolStripMenuItemAttrArchive, toolStripMenuItemAttrSystem, toolStripMenuItemAttrSave });
            toolStripMenuItemEditAttributes.Name = "toolStripMenuItemEditAttributes";
            toolStripMenuItemEditAttributes.Size = new Size(209, 22);
            toolStripMenuItemEditAttributes.Text = "Редагувати атрибути";
            toolStripMenuItemEditAttributes.DropDownOpening += toolStripMenuItemEditAttributes_DropDownOpening;
            // 
            // toolStripMenuItemAttrReadOnly
            // 
            toolStripMenuItemAttrReadOnly.CheckOnClick = true;
            toolStripMenuItemAttrReadOnly.Name = "toolStripMenuItemAttrReadOnly";
            toolStripMenuItemAttrReadOnly.Size = new Size(160, 22);
            toolStripMenuItemAttrReadOnly.Text = "Тільки для читання";
            // 
            // toolStripMenuItemAttrHidden
            // 
            toolStripMenuItemAttrHidden.CheckOnClick = true;
            toolStripMenuItemAttrHidden.Name = "toolStripMenuItemAttrHidden";
            toolStripMenuItemAttrHidden.Size = new Size(160, 22);
            toolStripMenuItemAttrHidden.Text = "Прихований";
            // 
            // toolStripMenuItemAttrArchive
            // 
            toolStripMenuItemAttrArchive.CheckOnClick = true;
            toolStripMenuItemAttrArchive.Name = "toolStripMenuItemAttrArchive";
            toolStripMenuItemAttrArchive.Size = new Size(160, 22);
            toolStripMenuItemAttrArchive.Text = "Архівний";
            // 
            // toolStripMenuItemAttrSystem
            // 
            toolStripMenuItemAttrSystem.CheckOnClick = true;
            toolStripMenuItemAttrSystem.Name = "toolStripMenuItemAttrSystem";
            toolStripMenuItemAttrSystem.Size = new Size(160, 22);
            toolStripMenuItemAttrSystem.Text = "Системний";
            // 
            // toolStripMenuItemAttrSave
            // 
            toolStripMenuItemAttrSave.Name = "toolStripMenuItemAttrSave";
            toolStripMenuItemAttrSave.Size = new Size(160, 22);
            toolStripMenuItemAttrSave.Text = "Зберегти";
            toolStripMenuItemAttrSave.Click += toolStripMenuItemAttrSave_Click;
            // 
            // toolStripMenuItemEditText
            // 
            toolStripMenuItemEditText.Name = "toolStripMenuItemEditText";
            toolStripMenuItemEditText.Size = new Size(209, 22);
            toolStripMenuItemEditText.Text = "Редагувати текстовий файл";
            toolStripMenuItemEditText.Click += toolStripMenuItemEditText_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(206, 6);
            // 
            // toolStripMenuItemZipCompress
            // 
            toolStripMenuItemZipCompress.Name = "toolStripMenuItemZipCompress";
            toolStripMenuItemZipCompress.Size = new Size(209, 22);
            toolStripMenuItemZipCompress.Text = "Архівувати в ZIP...";
            toolStripMenuItemZipCompress.Click += toolStripMenuItemZipCompress_Click;
            // 
            // toolStripMenuItemZipExtract
            // 
            toolStripMenuItemZipExtract.Name = "toolStripMenuItemZipExtract";
            toolStripMenuItemZipExtract.Size = new Size(209, 22);
            toolStripMenuItemZipExtract.Text = "Розпакувати ZIP...";
            toolStripMenuItemZipExtract.Click += toolStripMenuItemZipExtract_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "Файловий менеджер";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPageContent.ResumeLayout(false);
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            tabPagePreview.ResumeLayout(false);
            panelPreviewButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPageSecurity.ResumeLayout(false);
            groupBoxProperties.ResumeLayout(false);
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView treeView1;
        private SplitContainer splitContainer2;
        private TabControl tabControl1;
        private TabPage tabPageContent;
        private Panel panelFilter;
        private Label labelFilterDir;
        private TextBox textBoxFilterDir;
        private Label labelFilterFile;
        private TextBox textBoxFilterFile;
        private Button buttonApplyFilter;
        private ListView listView1;
        private ColumnHeader columnHeaderName;
        private ColumnHeader columnHeaderType;
        private ColumnHeader columnHeaderSize;
        private ColumnHeader columnHeaderModified;
        private TabPage tabPagePreview;
        private Panel panelPreviewButtons;
        private Button buttonSaveText;
        private PictureBox pictureBox1;
        private RichTextBox richTextBox1;
        private TabPage tabPageSecurity;
        private ListView listViewSecurity;
        private ColumnHeader columnHeaderIdentity;
        private ColumnHeader columnHeaderRights;
        private ColumnHeader columnHeaderAccessType;
        private GroupBox groupBoxProperties;
        private Label labelProperties;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem toolStripMenuItemCreateDir;
        private ToolStripTextBox toolStripTextBoxDirName;
        private ToolStripMenuItem toolStripMenuItemCreateDirBtn;
        private ToolStripMenuItem toolStripMenuItemCreateFile;
        private ToolStripTextBox toolStripTextBoxFileName;
        private ToolStripMenuItem toolStripMenuItemCreateFileBtn;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem toolStripMenuItemCopy;
        private ToolStripMenuItem toolStripMenuItemMove;
        private ToolStripMenuItem toolStripMenuItemDelete;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem toolStripMenuItemEditAttributes;
        private ToolStripMenuItem toolStripMenuItemAttrReadOnly;
        private ToolStripMenuItem toolStripMenuItemAttrHidden;
        private ToolStripMenuItem toolStripMenuItemAttrArchive;
        private ToolStripMenuItem toolStripMenuItemAttrSystem;
        private ToolStripMenuItem toolStripMenuItemAttrSave;
        private ToolStripMenuItem toolStripMenuItemEditText;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem toolStripMenuItemZipCompress;
        private ToolStripMenuItem toolStripMenuItemZipExtract;
    }
}
