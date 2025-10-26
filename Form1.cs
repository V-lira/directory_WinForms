using Microsoft.Web.WebView2.Core;
namespace WinFormsApp16

{
    public partial class Form1 : Form
    {
        private SplitContainer container;
        private PictureBox pictureBox;
        private RichTextBox textBox;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        public Form1()
        {
            InitializeComponent();
            container = new SplitContainer()
            {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 200,
            };
            this.Controls.Add(container);
            TreeView treev = new TreeView();
            treev.Dock = DockStyle.Fill;
            container.Panel1.Controls.Add(treev);

            pictureBox = new PictureBox()
            {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false,
            };
            textBox = new RichTextBox()
            {
            Dock= DockStyle.Fill,
            Visible= false,
            ReadOnly = true,
            WordWrap = true,
            };
            webView = new Microsoft.Web.WebView2.WinForms.WebView2()
            {
                Dock = DockStyle.Fill,
                Visible = false,
            };
            container.Panel2.Controls.Add(pictureBox);
            container.Panel2.Controls.Add(textBox);
            container.Panel2.Controls.Add(webView);


            foreach (var drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name) { Tag = drive.RootDirectory };
                node.Nodes.Add("...");
                treev.Nodes.Add(node);
            }
            treev.BeforeExpand += tree_BeforeExpand;
            treev.BeforeSelect += treev_BeforeSelect;

        }

        private async void treev_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            foreach (Control element in container.Panel2.Controls)
            {
                element.Visible = false;
            }
            if (e.Node.Tag is FileInfo file)
            {
                string ext = file.Extension.ToLower();
                if (ext == ".png" || ext == ".jpg" || ext == ".bmp" || ext == ".gif")
                    try
                    {
                        pictureBox.Image = System.Drawing.Image.FromFile(file.FullName);
                        pictureBox.Visible = true;
                    }
                    catch
                    {
                        MessageBox.Show("error with format!!!");
                    }
                else
                {
                    if (ext == ".log" || ext == ".txt" || ext == ".cs" || ext == ".json" || ext == ".rtf")
                    {
                        try
                        {
                            textBox.Text = File.ReadAllText(file.FullName);
                            textBox.Visible = true;
                        }
                        catch
                        {
                            MessageBox.Show("error with format!!!");
                        }
                    }
                    else
                    {
                        if (ext == ".pdf")
                            try
                            {
                                await webView.EnsureCoreWebView2Async();
                                webView.Source = new Uri(file.FullName);
                                webView.Visible = true;
                            }
                            catch
                            {
                                MessageBox.Show("error with loading...");
                            }
                        else
                        {
                            MessageBox.Show("format is not supported");
                        }
                    }
                }
            }
        }
        private void tree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            if ((node.Nodes[0].Text == "...") && (node.Nodes.Count == 1))
            {
                node.Nodes.Clear();
                DirectoryInfo dir = null;
                try
                {
                    dir = (DirectoryInfo)node.Tag;
                }
                catch { return; 
                }
                foreach (var sdir in dir.GetDirectories())
                {
                    try
                    {
                        TreeNode dnode = new TreeNode(sdir.Name) { Tag = sdir };
                        if (sdir.GetDirectories().Length > 0)
                        {
                            dnode.Nodes.Add("...");
                        }
                        node.Nodes.Add(dnode);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        node.Nodes.Add(new TreeNode("access denied!"));
                    }
                }
                foreach (var fl in dir.GetFiles())
                {
                    try
                    {
                        TreeNode fnode = new TreeNode(fl.Name) { Tag = fl };
                        node.Nodes.Add(fnode);
                    }
                    catch
                    {
                        node.Nodes.Add(new TreeNode("access denied")); 
                    }
                }
            }
        
    }
    }
}
