using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using WinApp = System.Windows.Forms.Application;
using WinMsg = System.Windows.Forms.MessageBox;
using MessageBoxButtons = System.Windows.Forms.MessageBoxButtons;
using MessageBoxIcon = System.Windows.Forms.MessageBoxIcon;
using MessageBoxDefaultButton = System.Windows.Forms.MessageBoxDefaultButton;
using Control = System.Windows.Forms.Control;
using Keys = System.Windows.Forms.Keys;

namespace ToolboxMenu
{
    /// <summary>
    /// Shared helpers for reading MenuConfig.xml.
    /// </summary>
    public static class ConfigLoader
    {
        public const string RunSwitch = "--run";

        public static string BasePath
        {
            get { return Path.GetDirectoryName(WinApp.ExecutablePath) + @"\"; }
        }

        public static string ConfigPath
        {
            get { return BasePath + "MenuConfig.xml"; }
        }

        public static XmlAttribute Attr(XmlNode node, string name)
        {
            if (node == null || node.Attributes == null) return null;
            return node.Attributes[name];
        }

        public static string AttrStr(XmlNode node, string name, string def)
        {
            XmlAttribute a = Attr(node, name);
            return a == null ? def : a.Value;
        }

        public static bool AttrBool01(XmlNode node, string name)
        {
            XmlAttribute a = Attr(node, name);
            if (a == null) return false;
            int v;
            return int.TryParse(a.Value.Trim(), out v) && v != 0;
        }

        public static int AttrInt(XmlNode node, string name, int def)
        {
            XmlAttribute a = Attr(node, name);
            int v;
            if (a != null && int.TryParse(a.Value.Trim(), out v)) return v;
            return def;
        }

        /// <summary>
        /// Creates config item from a non-submenu, non-separator &lt;item&gt; node.
        /// </summary>
        public static cnfItem ItemFromNode(XmlNode n, int id)
        {
            cnfItem it = new cnfItem(id,
                Convert.ToString(n.InnerText),
                AttrStr(n, "path", ""),
                AttrStr(n, "params", ""),
                AttrBool01(n, "relative"),
                AttrBool01(n, "elevated"),
                AttrStr(n, "cwd", ""));
            it.Task = Attr(n, "task") != null;
            it.Ico = AttrStr(n, "ico", "");
            return it;
        }

        public static bool IsSeparator(XmlNode n)
        {
            return Convert.ToString(n.InnerText).Trim() == "-";
        }

        /// <summary>
        /// Loads whole config (all items of all submenus) without building any UI.
        /// </summary>
        public static XmlElement LoadItems(confStore conf)
        {
            string path = ConfigPath;
            if (!File.Exists(path)) throw new FileNotFoundException("File not exists.", path);
            conf.Clear();
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            Collect(doc.DocumentElement, conf);
            return doc.DocumentElement;
        }

        private static void Collect(XmlNode parent, confStore conf)
        {
            foreach (XmlNode n in parent.ChildNodes)
            {
                if (n.NodeType != XmlNodeType.Element) continue;
                if (Attr(n, "submenu") != null)
                {
                    Collect(n, conf);
                }
                else if (!IsSeparator(n))
                {
                    conf.Add(ItemFromNode(n, conf.Counter));
                }
            }
        }
    }

    /// <summary>
    /// Starts configured programs.
    /// </summary>
    public static class ItemLauncher
    {
        public static string ResolvePath(cnfItem it)
        {
            return (it.Relative ? ConfigLoader.BasePath : "") + it.Path;
        }

        public static string ResolveWorkDir(cnfItem it)
        {
            string cwd = it.WorkDir ?? "";
            if (cwd.Length > 0 && Directory.Exists(cwd)) return cwd;
            return Path.GetDirectoryName(ResolvePath(it));
        }

        /// <summary>
        /// Launches the item. Shows error message on failure.
        /// </summary>
        /// <returns>true when process was started</returns>
        public static bool Launch(cnfItem it, bool forceElevated)
        {
            string path = ResolvePath(it);
            if (!File.Exists(path))
            {
                WinMsg.Show("File not found: " + path + "\nPath: " + it.Path + "\nRelative: " + it.Relative.ToString(),
                    "Exec error: " + it.Name, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(path);
                string param = (it.Params ?? "").Trim();
                if (param.Length > 0) psi.Arguments = param;
                psi.WorkingDirectory = ResolveWorkDir(it);
                if (it.Elevated || forceElevated) psi.Verb = "runas";
                Process.Start(psi);
                return true;
            }
            catch (Exception ee)
            {
                WinMsg.Show(ee.Message, "Exec error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }

    /// <summary>
    /// Persistent list of recently launched items (MenuRecent.xml).
    /// </summary>
    public class RecentStore
    {
        private const string FileName = "MenuRecent.xml";
        private readonly List<string> keys = new List<string>();

        public IList<string> Keys { get { return keys.AsReadOnly(); } }

        private static string PrimaryPath { get { return ConfigLoader.BasePath + FileName; } }


        public static RecentStore Load()
        {
            RecentStore s = new RecentStore();
            string p = PrimaryPath;
            if (File.Exists(p))
            {
                try
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(p);
                    foreach (XmlNode n in doc.DocumentElement.ChildNodes)
                    {
                        string k = ConfigLoader.AttrStr(n, "key", "");
                        if (k.Length > 0 && !s.keys.Contains(k)) s.keys.Add(k);
                    }
                }
                catch { }
            }
            return s;
        }

        public void Touch(string key)
        {
            keys.Remove(key);
            keys.Insert(0, key);
        }

        public bool Remove(string key)
        {
            return keys.Remove(key);
        }

        public void Trim(int max)
        {
            if (max < 0) max = 0;
            if (keys.Count > max) keys.RemoveRange(max, keys.Count - max);
        }

        public void Save()
        {
            XmlDocument doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            XmlElement root = doc.CreateElement("recent");
            doc.AppendChild(root);
            foreach (string k in keys)
            {
                XmlElement e = doc.CreateElement("item");
                e.SetAttribute("key", k);
                root.AppendChild(e);
            }
            try { doc.Save(PrimaryPath); }
            catch { }
        }
    }

    /// <summary>
    /// Builds Windows 7+ taskbar Jump List: "Tasks" from config (task attribute)
    /// and a custom "Recent" category with recently launched items.
    /// </summary>
    public static class JumpListManager
    {
        public const int DefaultRecentCount = 10;

        public static int RecentCount = DefaultRecentCount;
        public static string RecentTitle = "Recent";

        /// <summary>
        /// Reads Jump List options from config root element (&lt;menu recent="10" recenttitle="Recent"&gt;).
        /// </summary>
        public static void ReadOptions(XmlNode root)
        {
            RecentCount = ConfigLoader.AttrInt(root, "recent", DefaultRecentCount);
            RecentTitle = ConfigLoader.AttrStr(root, "recenttitle", "Recent");
            if (RecentTitle.Trim().Length == 0) RecentTitle = "Recent";
        }

        private static bool Supported
        {
            get
            {
                Version v = Environment.OSVersion.Version;
                return Environment.OSVersion.Platform == PlatformID.Win32NT &&
                       (v.Major > 6 || (v.Major == 6 && v.Minor >= 1));
            }
        }

        /// <summary>
        /// Registers launch of the item in recent list and refreshes Jump List.
        /// </summary>
        public static void ItemLaunched(cnfItem it, confStore conf)
        {
            try
            {
                RecentStore rs = RecentStore.Load();
                if (RecentCount > 0) rs.Touch(it.Key);
                Apply(conf, rs);
            }
            catch { }
        }

        /// <summary>
        /// Refreshes Jump List (e.g. after config was changed).
        /// </summary>
        public static void Refresh(confStore conf)
        {
            try
            {
                Apply(conf, RecentStore.Load());
            }
            catch { }
        }

        private static void Apply(confStore conf, RecentStore rs)
        {
            if (!Supported) return;

            // drop keys of items that no longer exist in config
            foreach (string k in new List<string>(rs.Keys))
            {
                if (conf.FindByKey(k) == null) rs.Remove(k);
            }
            rs.Trim(RecentCount);

            var jl = new System.Windows.Shell.JumpList();
            jl.ShowFrequentCategory = false;
            jl.ShowRecentCategory = false;

            foreach (string k in rs.Keys)
            {
                var t = CreateTask(conf.FindByKey(k));
                t.CustomCategory = RecentTitle;
                jl.JumpItems.Add(t);
            }

            foreach (cnfItem it in conf.Items)
            {
                if (it.Task) jl.JumpItems.Add(CreateTask(it)); // no category => "Tasks"
            }

            // items removed by user from the Jump List must not come back
            jl.JumpItemsRemovedByUser += delegate(object sender, System.Windows.Shell.JumpItemsRemovedEventArgs e)
            {
                foreach (var ji in e.RemovedItems)
                {
                    var jt = ji as System.Windows.Shell.JumpTask;
                    if (jt == null || jt.CustomCategory == null) continue;
                    string key = KeyFromArgs(jt.Arguments);
                    if (key != null) rs.Remove(key);
                }
            };

            jl.Apply();
            rs.Save();
        }

        private static System.Windows.Shell.JumpTask CreateTask(cnfItem it)
        {
            var t = new System.Windows.Shell.JumpTask();
            t.Title = it.Name.Trim();
            t.Description = ItemLauncher.ResolvePath(it) +
                            (string.IsNullOrEmpty(it.Params) ? "" : " " + it.Params.Trim()) +
                            (it.Elevated ? " [admin]" : "");
            t.ApplicationPath = WinApp.ExecutablePath;
            t.Arguments = ConfigLoader.RunSwitch + " " + it.Key;
            t.WorkingDirectory = ConfigLoader.BasePath.TrimEnd('\\');
            t.IconResourcePath = IconFor(it);
            t.IconResourceIndex = 0;
            return t;
        }

        private static string IconFor(cnfItem it)
        {
            // Jump List icons must be .ico/.exe/.dll resources (png not supported)
            string ico = it.Ico ?? "";
            if (ico.Length > 0)
            {
                string icoFull = Path.IsPathRooted(ico) ? ico : ConfigLoader.BasePath + ico;
                string ext = Path.GetExtension(icoFull).ToLowerInvariant();
                if ((ext == ".ico" || ext == ".exe" || ext == ".dll") && File.Exists(icoFull)) return icoFull;
            }
            string path = ItemLauncher.ResolvePath(it);
            if (File.Exists(path) && Path.GetExtension(path).ToLowerInvariant() == ".exe") return path;
            return WinApp.ExecutablePath;
        }

        public static string KeyFromArgs(string args)
        {
            if (string.IsNullOrEmpty(args)) return null;
            string a = args.Trim();
            if (!a.StartsWith(ConfigLoader.RunSwitch + " ")) return null;
            return a.Substring(ConfigLoader.RunSwitch.Length).Trim();
        }

        /// <summary>
        /// Stable item identifier (independent of position in menu and display name).
        /// </summary>
        public static string ComputeKey(cnfItem it)
        {
            string s = (it.Relative ? "1" : "0") + "|" + (it.Path ?? "").Trim().ToLowerInvariant() + "|" +
                       (it.Params ?? "").Trim() + "|" + (it.WorkDir ?? "").Trim().ToLowerInvariant() + "|" +
                       (it.Elevated ? "1" : "0");
            using (SHA1 sha = SHA1.Create())
            {
                byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < 8; i++) sb.Append(h[i].ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Handles "ToolboxMenu.exe --run KEY" started from the Jump List.
        /// </summary>
        public static void RunFromCommandLine(string key)
        {
            confStore conf = new confStore();
            try
            {
                XmlElement root = ConfigLoader.LoadItems(conf);
                ReadOptions(root);
            }
            catch (Exception e)
            {
                WinMsg.Show(e.Message, "Config error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            cnfItem it = conf.FindByKey(key);
            if (it == null)
            {
                WinMsg.Show("This item no longer exists in MenuConfig.xml.", "Toolbox Menu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Refresh(conf);
                return;
            }
            bool forceElevated = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
            if (ItemLauncher.Launch(it, forceElevated))
            {
                ItemLaunched(it, conf);
            }
        }
    }
}
