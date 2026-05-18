using System.IO;
using System.IO.Compression;
using System.Security.AccessControl;
using System.Security.Principal;

namespace OOPlab27
{
    public partial class Form1 : Form
    {
        private string currentEditingFilePath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDrives();
        }

        private void LoadDrives()
        {
            treeView1.Nodes.Clear();
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive;
                if (drive.IsReady)
                {
                    node.Nodes.Add("");
                }
                treeView1.Nodes.Add(node);
            }
        }

        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            node.Nodes.Clear();

            string path = GetNodePath(node);

            try
            {
                string filterDir = textBoxFilterDir.Text.Trim();
                if (string.IsNullOrEmpty(filterDir)) filterDir = "*";

                string[] dirs = Directory.GetDirectories(path, filterDir);
                foreach (string dir in dirs)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    TreeNode childNode = new TreeNode(dirInfo.Name);
                    childNode.Tag = dirInfo;
                    try
                    {
                        if (dirInfo.GetDirectories().Length > 0 || dirInfo.GetFiles().Length > 0)
                        {
                            childNode.Nodes.Add("");
                        }
                    }
                    catch
                    {
                        childNode.Nodes.Add("");
                    }
                    node.Nodes.Add(childNode);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Доступ до каталогу заборонено.", "Помилка доступу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            string path = GetNodePath(node);

            if (node.Tag is DriveInfo drive)
            {
                ShowDriveProperties(drive);
            }
            else if (node.Tag is DirectoryInfo dirInfo)
            {
                ShowDirectoryProperties(dirInfo);
            }

            LoadDirectoryContent(path);
        }

        private string GetNodePath(TreeNode node)
        {
            if (node.Tag is DriveInfo drive)
            {
                return drive.Name;
            }
            else if (node.Tag is DirectoryInfo dirInfo)
            {
                return dirInfo.FullName;
            }
            return node.FullPath;
        }

        private string GetCurrentDirectoryPath()
        {
            TreeNode selectedNode = treeView1.SelectedNode;
            if (selectedNode != null)
                return GetNodePath(selectedNode);
            return "";
        }

        private void LoadDirectoryContent(string path)
        {
            listView1.Items.Clear();

            try
            {
                string filterDir = textBoxFilterDir.Text.Trim();
                if (string.IsNullOrEmpty(filterDir)) filterDir = "*";

                string filterFile = textBoxFilterFile.Text.Trim();
                if (string.IsNullOrEmpty(filterFile)) filterFile = "*.*";

                string[] dirs = Directory.GetDirectories(path, filterDir);
                foreach (string dir in dirs)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(dirInfo.Name);
                    item.SubItems.Add("Каталог");
                    item.SubItems.Add("");
                    item.SubItems.Add(dirInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.Tag = dirInfo;
                    listView1.Items.Add(item);
                }

                string[] files = Directory.GetFiles(path, filterFile);
                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    ListViewItem item = new ListViewItem(fileInfo.Name);
                    item.SubItems.Add(fileInfo.Extension);
                    item.SubItems.Add(FormatFileSize(fileInfo.Length));
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.Tag = fileInfo;
                    listView1.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Доступ до каталогу заборонено.", "Помилка доступу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return bytes + " Б";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("F1") + " КБ";
            if (bytes < 1024 * 1024 * 1024) return (bytes / (1024.0 * 1024)).ToString("F1") + " МБ";
            return (bytes / (1024.0 * 1024 * 1024)).ToString("F1") + " ГБ";
        }

        private void ShowDriveProperties(DriveInfo drive)
        {
            string info = "";
            info += $"Назва диску: {drive.Name}\r\n";
            info += $"Тип диску: {drive.DriveType}\r\n";
            if (drive.IsReady)
            {
                info += $"Файлова система: {drive.DriveFormat}\r\n";
                info += $"Мітка тома: {drive.VolumeLabel}\r\n";
                info += $"Загальний розмір: {FormatFileSize(drive.TotalSize)}\r\n";
                info += $"Вільний простір: {FormatFileSize(drive.TotalFreeSpace)}\r\n";
                info += $"Доступний простір: {FormatFileSize(drive.AvailableFreeSpace)}\r\n";
                info += $"Кореневий каталог: {drive.RootDirectory}\r\n";
            }
            else
            {
                info += "Диск не готовий.\r\n";
            }
            labelProperties.Text = info;
            groupBoxProperties.Text = "Властивості диску";
        }

        private void ShowDirectoryProperties(DirectoryInfo dirInfo)
        {
            string info = "";
            info += $"Назва: {dirInfo.Name}\r\n";
            info += $"Повний шлях: {dirInfo.FullName}\r\n";
            info += $"Час створення: {dirInfo.CreationTime}\r\n";
            info += $"Час останнього доступу: {dirInfo.LastAccessTime}\r\n";
            info += $"Час останньої зміни: {dirInfo.LastWriteTime}\r\n";
            info += $"Батьківський каталог: {dirInfo.Parent}\r\n";
            info += $"Кореневий каталог: {dirInfo.Root}\r\n";
            info += $"Атрибути: {dirInfo.Attributes}\r\n";
            labelProperties.Text = info;
            groupBoxProperties.Text = "Властивості каталогу";
        }

        private void ShowFileProperties(FileInfo fileInfo)
        {
            string info = "";
            info += $"Назва: {fileInfo.Name}\r\n";
            info += $"Повний шлях: {fileInfo.FullName}\r\n";
            info += $"Розширення: {fileInfo.Extension}\r\n";
            info += $"Розмір: {FormatFileSize(fileInfo.Length)}\r\n";
            info += $"Час створення: {fileInfo.CreationTime}\r\n";
            info += $"Час останнього доступу: {fileInfo.LastAccessTime}\r\n";
            info += $"Час останньої зміни: {fileInfo.LastWriteTime}\r\n";
            info += $"Каталог: {fileInfo.DirectoryName}\r\n";
            info += $"Атрибути: {fileInfo.Attributes}\r\n";
            info += $"Тільки для читання: {fileInfo.IsReadOnly}\r\n";
            labelProperties.Text = info;
            groupBoxProperties.Text = "Властивості файлу";
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem selected = listView1.SelectedItems[0];

            if (selected.Tag is DirectoryInfo dirInfo)
            {
                ShowDirectoryProperties(dirInfo);
                ShowSecurityInfo(dirInfo.FullName, false);
                ClearPreview();
            }
            else if (selected.Tag is FileInfo fileInfo)
            {
                ShowFileProperties(fileInfo);
                ShowSecurityInfo(fileInfo.FullName, true);
                ShowPreview(fileInfo);
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem selected = listView1.SelectedItems[0];

            if (selected.Tag is DirectoryInfo dirInfo)
            {
                TreeNode currentNode = treeView1.SelectedNode;
                if (currentNode != null)
                {
                    currentNode.Expand();
                    foreach (TreeNode child in currentNode.Nodes)
                    {
                        if (child.Text == dirInfo.Name)
                        {
                            treeView1.SelectedNode = child;
                            break;
                        }
                    }
                }
            }
        }

        private void ShowPreview(FileInfo fileInfo)
        {
            string ext = fileInfo.Extension.ToLower();
            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".ico", ".tiff", ".webp" };
            string[] textExtensions = { ".txt", ".cs", ".xml", ".json", ".html", ".css", ".js", ".log", ".csv", ".md", ".ini", ".cfg", ".config" };

            if (Array.IndexOf(imageExtensions, ext) >= 0)
            {
                ShowImagePreview(fileInfo.FullName);
            }
            else if (Array.IndexOf(textExtensions, ext) >= 0)
            {
                ShowTextPreview(fileInfo.FullName);
            }
            else
            {
                ClearPreview();
            }
        }

        private void ShowImagePreview(string path)
        {
            try
            {
                richTextBox1.Visible = false;
                panelPreviewButtons.Visible = false;
                pictureBox1.Visible = true;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    pictureBox1.Image?.Dispose();
                    pictureBox1.Image = Image.FromStream(fs);
                }
                tabControl1.SelectedTab = tabPagePreview;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження зображення: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowTextPreview(string path)
        {
            try
            {
                pictureBox1.Visible = false;
                richTextBox1.Visible = true;
                richTextBox1.ReadOnly = true;
                panelPreviewButtons.Visible = false;
                richTextBox1.Text = File.ReadAllText(path);
                tabControl1.SelectedTab = tabPagePreview;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка читання файлу: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPreview()
        {
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;
            pictureBox1.Visible = false;
            richTextBox1.Text = "";
            richTextBox1.Visible = false;
            panelPreviewButtons.Visible = false;
            currentEditingFilePath = "";
        }

        private void ShowSecurityInfo(string path, bool isFile)
        {
            listViewSecurity.Items.Clear();

            try
            {
                FileSystemSecurity security;

                if (isFile)
                {
                    FileInfo fi = new FileInfo(path);
                    security = fi.GetAccessControl();
                }
                else
                {
                    DirectoryInfo di = new DirectoryInfo(path);
                    security = di.GetAccessControl();
                }

                AuthorizationRuleCollection rules = security.GetAccessRules(true, true, typeof(NTAccount));

                foreach (FileSystemAccessRule rule in rules)
                {
                    ListViewItem item = new ListViewItem(rule.IdentityReference.ToString());
                    item.SubItems.Add(rule.FileSystemRights.ToString());
                    item.SubItems.Add(rule.AccessControlType.ToString());
                    listViewSecurity.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                ListViewItem item = new ListViewItem("Доступ заборонено");
                item.SubItems.Add("");
                item.SubItems.Add("");
                listViewSecurity.Items.Add(item);
            }
            catch (Exception ex)
            {
                ListViewItem item = new ListViewItem("Помилка: " + ex.Message);
                item.SubItems.Add("");
                item.SubItems.Add("");
                listViewSecurity.Items.Add(item);
            }
        }

        private void buttonApplyFilter_Click(object sender, EventArgs e)
        {
            string path = GetCurrentDirectoryPath();
            if (!string.IsNullOrEmpty(path))
                LoadDirectoryContent(path);
        }

        private void RefreshCurrentDirectory()
        {
            string path = GetCurrentDirectoryPath();
            if (!string.IsNullOrEmpty(path))
                LoadDirectoryContent(path);
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool hasSelection = listView1.SelectedItems.Count > 0;
            bool isFile = hasSelection && listView1.SelectedItems[0].Tag is FileInfo;
            bool isDir = hasSelection && listView1.SelectedItems[0].Tag is DirectoryInfo;
            bool isZip = isFile && ((FileInfo)listView1.SelectedItems[0].Tag).Extension.ToLower() == ".zip";

            toolStripMenuItemCreateDir.Enabled = !string.IsNullOrEmpty(GetCurrentDirectoryPath());
            toolStripMenuItemCreateFile.Enabled = !string.IsNullOrEmpty(GetCurrentDirectoryPath());
            toolStripMenuItemCopy.Enabled = hasSelection;
            toolStripMenuItemMove.Enabled = hasSelection;
            toolStripMenuItemDelete.Enabled = hasSelection;
            toolStripMenuItemEditAttributes.Enabled = hasSelection;
            toolStripMenuItemEditText.Enabled = isFile;
            toolStripMenuItemZipCompress.Enabled = hasSelection;
            toolStripMenuItemZipExtract.Enabled = isZip;
        }

        private void toolStripMenuItemCreateDirBtn_Click(object sender, EventArgs e)
        {
            string currentPath = GetCurrentDirectoryPath();
            if (string.IsNullOrEmpty(currentPath)) return;

            string name = toolStripTextBoxDirName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            try
            {
                string newPath = Path.Combine(currentPath, name);
                DirectoryInfo dirInfo = new DirectoryInfo(newPath);
                if (!dirInfo.Exists)
                {
                    dirInfo.Create();
                    RefreshCurrentDirectory();
                }
                else
                {
                    MessageBox.Show("Каталог з такою назвою вже існує.", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            toolStripTextBoxDirName.Text = "";
            contextMenuStrip1.Close();
        }

        private void toolStripMenuItemCreateFileBtn_Click(object sender, EventArgs e)
        {
            string currentPath = GetCurrentDirectoryPath();
            if (string.IsNullOrEmpty(currentPath)) return;

            string name = toolStripTextBoxFileName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            try
            {
                string newPath = Path.Combine(currentPath, name);
                FileInfo fileInfo = new FileInfo(newPath);
                if (!fileInfo.Exists)
                {
                    fileInfo.Create().Close();
                    RefreshCurrentDirectory();
                }
                else
                {
                    MessageBox.Show("Файл з такою назвою вже існує.", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            toolStripTextBoxFileName.Text = "";
            contextMenuStrip1.Close();
        }

        private void toolStripMenuItemCopy_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Виберіть каталог для копіювання";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    if (selected.Tag is FileInfo fileInfo)
                    {
                        string destPath = Path.Combine(fbd.SelectedPath, fileInfo.Name);
                        fileInfo.CopyTo(destPath, true);
                        MessageBox.Show("Файл скопійовано.", "Успіх",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (selected.Tag is DirectoryInfo dirInfo)
                    {
                        string destPath = Path.Combine(fbd.SelectedPath, dirInfo.Name);
                        CopyDirectory(dirInfo.FullName, destPath);
                        MessageBox.Show("Каталог скопійовано.", "Успіх",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            DirectoryInfo dir = new DirectoryInfo(sourceDir);
            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            foreach (FileInfo file in dir.GetFiles())
                file.CopyTo(Path.Combine(destDir, file.Name), true);

            foreach (DirectoryInfo subDir in dir.GetDirectories())
                CopyDirectory(subDir.FullName, Path.Combine(destDir, subDir.Name));
        }

        private void toolStripMenuItemMove_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Виберіть каталог для переміщення";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    if (selected.Tag is FileInfo fileInfo)
                    {
                        string destPath = Path.Combine(fbd.SelectedPath, fileInfo.Name);
                        fileInfo.MoveTo(destPath, true);
                    }
                    else if (selected.Tag is DirectoryInfo dirInfo)
                    {
                        string destPath = Path.Combine(fbd.SelectedPath, dirInfo.Name);
                        if (!Directory.Exists(destPath))
                        {
                            dirInfo.MoveTo(destPath);
                        }
                        else
                        {
                            MessageBox.Show("Каталог з такою назвою вже існує.", "Помилка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    RefreshCurrentDirectory();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripMenuItemDelete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];

            string name = selected.Text;
            DialogResult result = MessageBox.Show($"Ви дійсно хочете видалити \"{name}\"?",
                "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                if (selected.Tag is FileInfo fileInfo)
                {
                    if (fileInfo.Exists) fileInfo.Delete();
                }
                else if (selected.Tag is DirectoryInfo dirInfo)
                {
                    if (dirInfo.Exists) dirInfo.Delete(true);
                }
                RefreshCurrentDirectory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItemEditAttributes_DropDownOpening(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];

            FileAttributes currentAttrs;

            if (selected.Tag is FileInfo fileInfo)
                currentAttrs = fileInfo.Attributes;
            else if (selected.Tag is DirectoryInfo dirInfo)
                currentAttrs = dirInfo.Attributes;
            else return;

            toolStripMenuItemAttrReadOnly.Checked = (currentAttrs & FileAttributes.ReadOnly) != 0;
            toolStripMenuItemAttrHidden.Checked = (currentAttrs & FileAttributes.Hidden) != 0;
            toolStripMenuItemAttrArchive.Checked = (currentAttrs & FileAttributes.Archive) != 0;
            toolStripMenuItemAttrSystem.Checked = (currentAttrs & FileAttributes.System) != 0;
        }

        private void toolStripMenuItemAttrSave_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];

            string path;
            FileAttributes currentAttrs;

            if (selected.Tag is FileInfo fileInfo)
            {
                path = fileInfo.FullName;
                currentAttrs = fileInfo.Attributes;
            }
            else if (selected.Tag is DirectoryInfo dirInfo)
            {
                path = dirInfo.FullName;
                currentAttrs = dirInfo.Attributes;
            }
            else return;

            try
            {
                FileAttributes newAttrs = currentAttrs;
                newAttrs = SetAttribute(newAttrs, FileAttributes.ReadOnly, toolStripMenuItemAttrReadOnly.Checked);
                newAttrs = SetAttribute(newAttrs, FileAttributes.Hidden, toolStripMenuItemAttrHidden.Checked);
                newAttrs = SetAttribute(newAttrs, FileAttributes.Archive, toolStripMenuItemAttrArchive.Checked);
                newAttrs = SetAttribute(newAttrs, FileAttributes.System, toolStripMenuItemAttrSystem.Checked);
                File.SetAttributes(path, newAttrs);
                contextMenuStrip1.Close();
                RefreshCurrentDirectory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private FileAttributes SetAttribute(FileAttributes attrs, FileAttributes flag, bool set)
        {
            if (set)
                return attrs | flag;
            else
                return attrs & ~flag;
        }

        private void toolStripMenuItemEditText_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];
            if (selected.Tag is not FileInfo fileInfo) return;

            try
            {
                pictureBox1.Visible = false;
                richTextBox1.Visible = true;
                richTextBox1.ReadOnly = false;
                richTextBox1.Text = File.ReadAllText(fileInfo.FullName);
                currentEditingFilePath = fileInfo.FullName;
                panelPreviewButtons.Visible = true;
                tabControl1.SelectedTab = tabPagePreview;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка читання файлу: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveText_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentEditingFilePath)) return;

            try
            {
                File.WriteAllText(currentEditingFilePath, richTextBox1.Text);
                MessageBox.Show("Файл збережено.", "Успіх",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                richTextBox1.ReadOnly = true;
                panelPreviewButtons.Visible = false;
                currentEditingFilePath = "";
                RefreshCurrentDirectory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження файлу: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItemZipCompress_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ZIP архів|*.zip";
                sfd.Title = "Зберегти архів як";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    if (File.Exists(sfd.FileName))
                    {
                        File.Delete(sfd.FileName);
                    }
                    if (selected.Tag is DirectoryInfo dirInfo)
                    {
                        ZipFile.CreateFromDirectory(dirInfo.FullName, sfd.FileName);
                    }
                    else if (selected.Tag is FileInfo fileInfo)
                    {
                        using (ZipArchive archive = ZipFile.Open(sfd.FileName, ZipArchiveMode.Create))
                        {
                            archive.CreateEntryFromFile(fileInfo.FullName, fileInfo.Name);
                        }
                    }
                    MessageBox.Show("Архів створено.", "Успіх",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshCurrentDirectory();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripMenuItemZipExtract_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            ListViewItem selected = listView1.SelectedItems[0];
            if (selected.Tag is not FileInfo fileInfo) return;

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Виберіть каталог для розпакування";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ZipFile.ExtractToDirectory(fileInfo.FullName, fbd.SelectedPath, true);
                    MessageBox.Show("Архів розпаковано.", "Успіх",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshCurrentDirectory();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
