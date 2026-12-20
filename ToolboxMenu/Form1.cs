using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Xml;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace ToolboxMenu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //private ContextMenu cm = new ContextMenu();
        private ContextMenuStrip cm = new ContextMenuStrip();
        private confStore conf = new confStore();
        private ImageList icoList = new ImageList();
        // load menu :)
        private bool DontCloseApp = false;

        private Timer timCloseDelay = new Timer();


        private void logToFile(string text)
        {

        }

        private XmlAttribute FindAttribute(string name, XmlNode node)
        {
            for (int i = 0; i < node.Attributes.Count; i++)
            {
                if (node.Attributes[i].Name == name)
                {
                    return node.Attributes[i];
                }
            }
            return null;
        }


        //private void BuildSubmenu(XmlNode parent, MenuItem parentMenu)
        private void BuildSubmenu(XmlNode parent, ToolStripMenuItem parentMenu)
        {
            foreach (XmlNode n in parent)
            {
                if (n.NodeType != XmlNodeType.Element) continue; // skip comments etc.
                XmlAttribute a;
                // chekc if this is a submenu
                if ((a = FindAttribute("submenu", n)) != null)
                {
                    // this have subnodes, add menuitem and run search for subnodes
                    //MenuItem mi = new MenuItem();
                    ToolStripMenuItem mi = new ToolStripMenuItem();
                    string name = Convert.ToString(((a = FindAttribute("text", n)) == null ? "-err:" + parent.NamespaceURI + "-" : a.Value));
                    mi.Text = name;
                    //mi.AutoSize = false;
                    //mi.Height = 35;
                    // do we have ico attribute ?
                    XmlAttribute ico = FindAttribute("ico", n);
                    if (ico != null)
                    {
                        try
                        {
                            string icoPath = ico.Value;
                            Image img = Image.FromFile(icoPath);
                            mi.Image = img;
                        }
                        catch { }
                    }

                    if (parentMenu == null)
                    {
                        //cm.MenuItems.Add(mi);
                        cm.Items.Add(mi);
                    }
                    else
                    {
                        //parentMenu.MenuItems.Add(mi);
                        parentMenu.DropDownItems.Add(mi);
                    }
                    // scan subnode
                    BuildSubmenu(n, mi);
                }
                else
                {
                    // Normal menu item (or separator)
                    //MenuItem mi = new MenuItem();
                    string path = Convert.ToString(((a = FindAttribute("path", n)) == null ? "" : a.Value));
                    string name = Convert.ToString(n.InnerText);
                    // add an separator
                    if (name.Trim() == "-")
                    {
                        ToolStripSeparator mi = new ToolStripSeparator();
                        //mi.Tag = new int();
                        //mi.Tag = conf.Counter;
                        //mi.Click += new EventHandler(ContexMenuItem_Click);
                        //if (mi.Text != "-") mi.Click += new EventHandler(mi_Click);
                        //conf.Add(conf.Counter, name, path, rel);
                        if (parentMenu == null)
                        {
                            //cm.MenuItems.Add(mi);
                            cm.Items.Add(mi);
                        }
                        else
                        {
                            //parentMenu.MenuItems.Add(mi);
                            parentMenu.DropDownItems.Add(mi);
                        }
                    }
                        // or add an geniue menu item :)
                    else
                    {
                        var mi = new ToolStripMenuItem();
                        mi.Text = name;
                        mi.Tag = new int();
                        mi.Tag = conf.Counter;
                        XmlAttribute noIco = FindAttribute("noico", n);
                        bool noIcon = false;
                        if (noIco != null) {
                            noIcon = true;
                        }
                        XmlAttribute xicoPath = FindAttribute("ico", n);
                        string icoPath = (xicoPath != null ? Convert.ToString(xicoPath.Value) : "");
                        if (!noIcon)
                        {
                            try
                            {
                                // pull icon from app
                                if (icoPath == "")
                                {
                                    Icon ico = Icon.ExtractAssociatedIcon(path);
                                    icoList.Images.Add(conf.Counter.ToString(), ico);
                                    mi.Image = icoList.Images[conf.Counter.ToString()];
                                }
                                else
                                {
                                    Image img = Image.FromFile(icoPath);
                                    icoList.Images.Add(conf.Counter.ToString(), img);
                                    mi.Image = icoList.Images[conf.Counter.ToString()];
                                }
                            }
                            catch { }
                        }
                        //mi.Click += new EventHandler(ContexMenuItem_Click);
                        //if (mi.Text != "-") mi.Click += new EventHandler(mi_Click);
                        mi.Click += new EventHandler(mi_Click);
                        conf.Add(ConfigLoader.ItemFromNode(n, conf.Counter));
                        if (parentMenu == null)
                        {
                            //cm.MenuItems.Add(mi);
                            cm.Items.Add(mi);
                        }
                        else
                        {
                            //parentMenu.MenuItems.Add(mi);
                            parentMenu.DropDownItems.Add(mi);
                        }
                    } // end if (menuItem/Separator)
                } // end if-else (submenu/item)
            }
            // add close menuitem
            {
                //MenuItem mi = new MenuItem();
                //MenuItem mis = new MenuItem();
                ToolStripMenuItem mi = new ToolStripMenuItem();
                //ToolStripMenuItem mis = new ToolStripMenuItem();
                var mis = new ToolStripSeparator();
                //mis.Text = "-";
                

                mi.Text = "Close";
                mi.Tag = new int();
                mi.Tag = -1;
                mi.Image = ToolboxMenu.Properties.Resources.ico_exit;
                //mi.Click += new EventHandler(ContexMenuItem_Click);
                mi.Click += new EventHandler(mi_Click);
                if (parentMenu == null)
                {
                    //cm.MenuItems.Add(mis);
                    cm.Items.Add(mis);
                    //cm.MenuItems.Add(mi);
                    cm.Items.Add(mi);
                }
                else
                {
                    //parentMenu.MenuItems.Add(mis);
                    //parentMenu.MenuItems.Add(mi);
                    parentMenu.DropDownItems.Add(mis);
                    parentMenu.DropDownItems.Add(mi);
                }
            }
        }

        void mi_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                try
                {
                    DontCloseApp = true; // preven from closing app
                    //MenuItem mi = (MenuItem)sender;
                    ToolStripMenuItem mi = (ToolStripMenuItem)sender;
                    //MessageBox.Show(mi.Text+" ["+mi.Tag.ToString()+"]");
                    if ((int)mi.Tag == -1)
                    {
                        this.Close();
                        return;
                    }
                    cnfItem it = conf[(int)mi.Tag];
                    //MessageBox.Show("Program: " + it.Name + "\n" + "Path: " + it.Path);
                    string basePath = Path.GetDirectoryName(Application.ExecutablePath) + @"\";
                    string path = "";
                    string param = it.Params.Trim();
                    bool elevated = it.Elevated;
                    if (Control.ModifierKeys == Keys.Shift)
                    {
                        elevated = true;
                    }
                    string cwd = it.WorkDir;
                    if (it.Relative) path = basePath;
                    path += it.Path;
                    bool pathOK = File.Exists(path);
                    bool cwdOK = (Directory.Exists(cwd) && cwd.Length > 0);
                    string cwd2 = "";
                    if (cwd.Length > 0)
                    {
                        if (Directory.Exists(cwd))
                        {
                            cwd2 = cwd;
                        }
                        else
                        {
                            cwd2 = Path.GetDirectoryName(path);
                        }
                    }
                    else
                    {
                        cwd2 = Path.GetDirectoryName(path);
                    }

                    if (MessageBox.Show(
                        "Title: " + it.Name + Environment.NewLine +
                        "Base path: " + basePath + Environment.NewLine +
                        "Path: " + it.Path + Environment.NewLine +
                        "Run path: " + path + Environment.NewLine +
                        "Relative path: " + (it.Relative ? "Yes '" + it.Path + "'" : "No") + Environment.NewLine +
                        "Params: " + param + Environment.NewLine +
                        "Elevated: " + (elevated ? "Yes" : "No") + Environment.NewLine +
                        "Working directory: " + (cwdOK ? "Set ('" + cwd + "') " : "Not set, default ") + "'" + cwd2 + "'" + Environment.NewLine +
                        "Jump List task: " + (it.Task ? "Yes" : "No") + Environment.NewLine +
                        "Key: " + it.Key + Environment.NewLine,
                        "Item info: " + it.Id.ToString(),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        ) == DialogResult.OK)
                    {
                        // do nothing
                        DontCloseApp = false;
                        timCloseDelay.Enabled = true;
                    }


                }
                catch (Exception eee)
                {
                    MessageBox.Show(eee.Message, "Info error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    
                    //MenuItem mi = (MenuItem)sender;
                    ToolStripMenuItem mi = (ToolStripMenuItem)sender;
                    //MessageBox.Show(mi.Text+" ["+mi.Tag.ToString()+"]");
                    if ((int)mi.Tag == -1)
                    {
                        this.Close();
                        return;
                    }
                    cnfItem it = conf[(int)mi.Tag];
                    bool forceElevated = (Control.ModifierKeys == Keys.Shift);
                    if (!File.Exists(ItemLauncher.ResolvePath(it)))
                    {
                        timCloseDelay.Enabled = false;
                    }
                    if (ItemLauncher.Launch(it, forceElevated))
                    {
                        // add to "Recent" in taskbar Jump List
                        JumpListManager.ItemLaunched(it, conf);
                    }
                }
                catch
                {
                }
                this.Close();
            }
        }

        private void BuildMenu()
        {
            string path;
            XmlDocument doc;
            XmlElement root;
            // build path
            path = Path.GetDirectoryName(Application.ExecutablePath)+@"\MenuConfig.xml";
            if (!File.Exists(path)) throw new FileNotFoundException("File not exists.", path);
            conf.Clear();
            // load config file
            doc = new XmlDocument();
            doc.Load(path);
            root = doc.DocumentElement;
            // try setup icon size
            try
            {
                XmlAttribute icosz = FindAttribute("iconsize", root);
                if (icosz != null)
                {
                    int sz = Convert.ToInt32(icosz.Value);
                    icoList.ImageSize = new Size(sz, sz);
                    cm.ImageScalingSize = new System.Drawing.Size(sz, sz);
                }
            }
            catch { }
            JumpListManager.ReadOptions(root);
            BuildSubmenu(root, null);
        }

        private void ToolStrip_Closed(Object sender, ToolStripDropDownClosedEventArgs e)
        {
            //if (!noCloseOnMenu) 
            //this.Close();
            if (!DontCloseApp)
            {
                timCloseDelay.Enabled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            //this.Close();
            //this.WindowState = FormWindowState.Minimized;
        }

        private void Form1_MouseLeave(object sender, EventArgs e)
        {
            if (!DontCloseApp)
                this.Close();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // config timerDelay
            timCloseDelay.Interval = 1000;
            timCloseDelay.Enabled = false;
            timCloseDelay.Tick += new EventHandler(timCloseDelay_Tick);
            // menu
            icoList.ImageSize = new Size(24,24);
            Point pos = new Point(), pos2 = new Point();
            pos = this.PointToScreen(Cursor.Position);
            pos2 = this.PointToScreen(this.Location);
            cm.Closed += new ToolStripDropDownClosedEventHandler(ToolStrip_Closed);
            cm.ImageScalingSize = new System.Drawing.Size(24, 24);

            //cm.PreviewKeyDown += new PreviewKeyDownEventHandler(Cm_PreviewKeyDown);
            //cm.KeyDown += Cm_KeyDown;
            

            // build menu :)
            BuildMenu();
            //MessageBox.Show("Cursor: " + pos.ToString() + "\n" + "Form: " + pos2.ToString());
            cm.Show(this, new Point(Cursor.Position.X - this.Location.X, Cursor.Position.Y - this.Location.Y - 25));
            // refresh Jump List (Tasks from config) after menu is visible
            this.BeginInvoke(new MethodInvoker(delegate { JumpListManager.Refresh(conf); }));
        }
      


        void timCloseDelay_Tick(object sender, EventArgs e)
        {
            if (!DontCloseApp)
                this.Close();
        }
    }

    public class cnfItem
    {
        private int id;
        private string name;
        private string path;
        private bool elevated = false;
        private bool relative = false;
        private string param;
        private string workDir;

        public int Id { get { return id; } set { id = value; } }
        public string Name { get { return name; } set { name = value; } }
        public string Path { get { return path; } set { path = value; } }
        public bool Relative { get { return relative; } set { relative = value; } }
        public bool Elevated {  get { return elevated; } set { elevated = value; } }
        public string Params {  get { return param; } set { param = value; } }
        public string WorkDir {  get { return workDir; } set { workDir = value; } }
        /// <summary>Item is pinned as Jump List task (attribute "task")</summary>
        public bool Task { get; set; }
        /// <summary>Icon path from config (attribute "ico")</summary>
        public string Ico { get; set; }
        /// <summary>Stable item identifier used by Jump List</summary>
        public string Key { get { return JumpListManager.ComputeKey(this); } }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="_id">Item Id</param>
        /// <param name="_name">Item Name</param>
        /// <param name="_path">Path</param>
        /// <param name="_relative">Using relative</param>
        public cnfItem(int _id, string _name, string _path, bool _relative = false)
        {
            id = _id;
            name = _name;
            path = _path;
            relative = _relative;
            elevated = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_id">Item Id</param>
        /// <param name="_name">Item Name</param>
        /// <param name="_path">Path</param>
        /// <param name="_relative">Using relative</param>
        /// <param name="_elevated">Progrm require elevated privileges</param>
        public cnfItem(int _id, string _name, string _path, bool _relative = false, bool _elevated = false)
        {
            id = _id;
            name = _name;
            path = _path;
            relative = _relative;
            elevated = _elevated;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_id">Item Id</param>
        /// <param name="_name">Item Name</param>
        /// <param name="_path">Path</param>
        /// <param name="_param">Parameters for programm</param>
        /// <param name="_relative">Using relative</param>
        /// <param name="_elevated">Progrm require elevated privileges</param>
        public cnfItem(int _id, string _name, string _path, string _param, bool _relative = false, bool _elevated = false)
        {
            id = _id;
            name = _name;
            path = _path;
            param = _param;
            relative = _relative;
            elevated = _elevated;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_id">Item Id</param>
        /// <param name="_name">Item Name</param>
        /// <param name="_path">Path</param>
        /// <param name="_param">Parameters for programm</param>
        /// <param name="_relative">Using relative</param>
        /// <param name="_elevated">Progrm require elevated privileges</param>
        /// <param name="_cwd">Working directory</param>
        public cnfItem(int _id, string _name, string _path, string _param, bool _relative = false, bool _elevated = false, string _cwd = "")
        {
            id = _id;
            name = _name;
            path = _path;
            param = _param;
            relative = _relative;
            elevated = _elevated;
            workDir = _cwd;
        }

        /// <summary>
        /// Empty constructor
        /// </summary>
        public cnfItem()
        {
            id = 0;
            name = "";
            path = "";
            relative = false;
            elevated = false;
        }
    }
    public class confStore
    {
        private List<cnfItem> list = new List<cnfItem>();
        private int counter;

        public int Count { get { return list.Count; } }
        /// <summary>
        /// Contains next-Id value
        /// </summary>
        public int Counter { get { return counter; } }

        public void Add(int id, string name, string path, bool relative)
        {
            list.Add(new cnfItem(id, name, path, relative));
            counter++;
        }

        public void Add(int id, string name, string path, bool relative, bool elevated)
        {
            list.Add(new cnfItem(id, name, path, relative, elevated));
            counter++;
        }

        public void Add(int id, string name, string path, string param, bool relative, bool elevated)
        {
            list.Add(new cnfItem(id, name, path, param, relative, elevated));
            counter++;
        }

        public void Add(int id, string name, string path, string param, bool relative, bool elevated, string cwd)
        {
            list.Add(new cnfItem(id, name, path, param, relative, elevated, cwd));
            counter++;
        }

        public void Add(cnfItem item)
        {
            list.Add(item);
            counter++;
        }

        public IEnumerable<cnfItem> Items { get { return list; } }

        /// <summary>
        /// Returns first item with given key or null.
        /// </summary>
        public cnfItem FindByKey(string key)
        {
            foreach (cnfItem it in list)
            {
                if (it.Key == key) return it;
            }
            return null;
        }

        public cnfItem this[int id]
        {
            get
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id == id) return list[i];
                }
                throw new ArgumentOutOfRangeException("id", "This is no valid id");
            }
        }

        /*public cnfItem this[int idx]
        {
            get
            {
                if (idx >= list.Count) throw new IndexOutOfRangeException("Index=" + idx.ToString());
                return list[idx];
            }
        }*/

        public void Clear()
        {
            list.Clear();
            counter = 1;
        }

        public confStore()
        {
            counter = 1;
            Clear();
        }
    }

}
