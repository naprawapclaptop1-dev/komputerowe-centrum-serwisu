using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using System.Management;
using System.Runtime.InteropServices;
using System.Globalization;
using System.Net;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace NaprawaPC.WindowsSwitcher
{

    internal class RadioStation
    {
        public string Uuid;
        public string Name;
        public string Url;
        public string ResolvedUrl;
        public string FallbackUrl;
        public string Website;
        public string Country;
        public string CountryCode;
        public string Language;
        public string Tags;
        public string Codec;
        public int Bitrate;
        public bool LastCheckOk;
        public bool Hls;
        public int ClickCount;
        public override string ToString()
        {
            string place = String.IsNullOrWhiteSpace(Country) ? "Świat" : Country;
            string format = String.IsNullOrWhiteSpace(Codec) ? "stream" : Codec;
            string rate = Bitrate > 0 ? " " + Bitrate.ToString() + " kbps" : "";
            string state = LastCheckOk ? " ✓" : "";
            return (Name ?? Url ?? "Radio") + "  |  " + place + "  |  " + format + rate + state;
        }
    }

    internal class RadioCatalogResult
    {
        public List<RadioStation> Stations = new List<RadioStation>();
        public string ApiHost = "";
        public int Offset;
    }

    internal class RadioDirectoryLists
    {
        public List<string> Countries = new List<string>();
        public List<string> Languages = new List<string>();
        public List<string> Tags = new List<string>();
    }

    internal class HardwareSnapshot
    {
        public double[] readings194={-1,-1,-1,-1};
        public string Cpu = "Niedostępne";
        public string Cores = "Niedostępne";
        public string CpuLoad = "Niedostępne";
        public string Ram = "Niedostępne";
        public string Gpu = "Niedostępne";
        public string Vram = "Niedostępne";
        public string GpuDetails = "Brak szczegółów adapterów graficznych.";
        public string GpuPhysicalStatus = "Niepotwierdzony";
        public string CpuTemperature = "Brak odczytu czujnika";
        public string Bios = "Niedostępne";
        public string Board = "Niedostępne";
        public string Disks = "Niedostępne";
        public string Drives = "Niedostępne";
        public string DriveSummary = "Niedostępne";
        public string Tpm = "Niedostępne";
        public string Firmware = "Niedostępne";
        public string SecureBoot = "Niedostępne";
    }


    internal class NotificationRecord
    {
        public DateTime When;
        public string Level;
        public string Title;
        public string Message;
    }

    internal class DiskHealthSnapshot
    {
        public string Report = "";
        public List<string> Disks = new List<string>();
        public int DiskCount;
        public bool SmartAvailable;
    }

    internal class PerformanceSnapshot
    {
        public string Report;
        public float CpuPercent;
        public float RamPercent;
        public bool CpuKnown;
        public bool RamKnown;
        public float GpuPercent;
        public bool GpuKnown;
        public string GpuSource = "Niedostępne";
        public double GpuDedicatedMemoryMb;
        public double GpuSharedMemoryMb;
        public bool GpuMemoryKnown;
        public double DiskReadMbPerSec;
        public double DiskWriteMbPerSec;
        public bool DiskIoKnown;
    }

    internal class BackupRoot
    {
        public string Source;
        public string Relative;
    }

    internal class BackupResult
    {
        public readonly XmlDocument Inventory = new XmlDocument();
        public string Folder;
        public string Manifest;
        public bool FileComplete;
        public bool ImageComplete;
        public int Copied;
        public int Errors;
        public string ImageTarget;
        public string Summary;
    }


    internal class NeonCardPanel : Panel
    {
        private Color topColor;
        private Color bottomColor;
        private Color accentColor;
        public Color SurfaceColor { get { return SurfaceColorAt(Height/2); } }
        public string InterfaceStyle = "PROFESJONALNY";
        public Color SurfaceColorAt(int childY)
        {
            return bottomColor;
        }
        public NeonCardPanel(Color top, Color bottom, Color accent)
        {
            topColor=top;bottomColor=bottom;accentColor=accent;
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);
            DoubleBuffered=true;ResizeRedraw=true;
        }
        public void SetColors(Color top,Color bottom,Color accent)
        {topColor=top;bottomColor=bottom;accentColor=accent;Invalidate();}
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(bottomColor);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen divider = new Pen(topColor))
                e.Graphics.DrawLine(divider, 0, Height-1, Width, Height-1);
            using (SolidBrush marker = new SolidBrush(accentColor))
                e.Graphics.FillRectangle(marker, 0, 10, 4, Math.Min(26, Height));
        }
    }

    internal static class NavIconRenderer
    {
        public static Bitmap Create(string key, Color color, int size, bool badge)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                float s = size / 24.0F;
                g.ScaleTransform(s, s);
                if (badge)
                {
                    using (SolidBrush bg = new SolidBrush(Color.FromArgb(48, 15, 83, 119)))
                        g.FillEllipse(bg, 1, 1, 22, 22);
                    using (Pen ring = new Pen(Color.FromArgb(95, color), 0.8F))
                        g.DrawEllipse(ring, 1.4F, 1.4F, 21.2F, 21.2F);
                }
                using (Pen p = new Pen(color, 1.75F))
                using (Pen thin = new Pen(color, 1.15F))
                using (SolidBrush fill = new SolidBrush(color))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    thin.StartCap = LineCap.Round; thin.EndCap = LineCap.Round;
                    string k = ResolveKind(key);
                    if (k == "grid")
                    {
                        g.DrawRectangle(p, 5, 5, 5, 5); g.DrawRectangle(p, 14, 5, 5, 5);
                        g.DrawRectangle(p, 5, 14, 5, 5); g.DrawRectangle(p, 14, 14, 5, 5);
                    }
                    else if (k == "arrows")
                    {
                        g.DrawLine(p, 4, 8, 18, 8); g.DrawLine(p, 14, 4, 18, 8); g.DrawLine(p, 14, 12, 18, 8);
                        g.DrawLine(p, 20, 16, 6, 16); g.DrawLine(p, 10, 12, 6, 16); g.DrawLine(p, 10, 20, 6, 16);
                    }
                    else if (k == "backup" || k == "database")
                    {
                        g.DrawEllipse(p, 5, 4, 14, 5); g.DrawLine(p, 5, 6, 5, 17); g.DrawLine(p, 19, 6, 19, 17);
                        g.DrawArc(p, 5, 14, 14, 5, 0, 180); g.DrawArc(p, 5, 8, 14, 5, 0, 180);
                    }
                    else if (k == "restore")
                    {
                        g.DrawArc(p, 4, 4, 16, 16, 42, 290); g.DrawLine(p, 4, 4, 4, 10); g.DrawLine(p, 4, 4, 10, 4);
                        g.DrawLine(thin, 12, 7, 12, 13); g.DrawLine(thin, 12, 13, 16, 16);
                    }
                    else if (k == "file" || k == "list")
                    {
                        g.DrawRectangle(p, 6, 3, 12, 18); g.DrawLine(thin, 9, 8, 15, 8);
                        g.DrawLine(thin, 9, 12, 15, 12); g.DrawLine(thin, 9, 16, 14, 16);
                    }
                    else if (k == "gauge")
                    {
                        g.DrawArc(p, 4, 4, 16, 16, 180, 180); g.DrawLine(p, 5, 13, 19, 13);
                        g.DrawLine(p, 12, 13, 16, 8); g.FillEllipse(fill, 10.5F, 11.5F, 3, 3);
                    }
                    else if (k == "shield")
                    {
                        PointF[] a = new PointF[]{new PointF(12,3),new PointF(19,6),new PointF(18,14),new PointF(12,21),new PointF(6,14),new PointF(5,6)};
                        g.DrawPolygon(p,a); g.DrawLine(p,8,12,11,15); g.DrawLine(p,11,15,16,9);
                    }
                    else if (k == "chip")
                    {
                        g.DrawRectangle(p, 7, 7, 10, 10); g.DrawRectangle(thin, 10, 10, 4, 4);
                        for(int i=0;i<4;i++){int v=8+i*3;g.DrawLine(thin,v,3,v,7);g.DrawLine(thin,v,17,v,21);g.DrawLine(thin,3,v,7,v);g.DrawLine(thin,17,v,21,v);}
                    }
                    else if (k == "drive")
                    {
                        g.DrawRectangle(p, 4, 5, 16, 14); g.DrawLine(thin, 6, 14, 18, 14);
                        g.FillEllipse(fill, 7, 16, 2, 2); g.FillEllipse(fill, 11, 16, 2, 2);
                    }
                    else if (k == "tools")
                    {
                        g.DrawLine(p, 6, 18, 16, 8); g.DrawEllipse(p, 3.5F, 15.5F, 5, 5);
                        g.DrawArc(p, 13, 3, 8, 8, 205, 215); g.DrawLine(p, 15, 8, 19, 4);
                    }
                    else if (k == "sliders")
                    {
                        g.DrawLine(p, 5, 6, 19, 6); g.DrawLine(p, 5, 12, 19, 12); g.DrawLine(p, 5, 18, 19, 18);
                        g.FillEllipse(fill, 8, 4, 4, 4); g.FillEllipse(fill, 14, 10, 4, 4); g.FillEllipse(fill, 9, 16, 4, 4);
                    }
                    else if (k == "usb")
                    {
                        g.DrawLine(p, 12, 20, 12, 5); g.DrawLine(p, 12, 10, 6, 6); g.DrawLine(p, 12, 14, 18, 10);
                        g.DrawRectangle(p, 9, 2, 6, 4); g.DrawEllipse(p, 4, 4, 4, 4); g.DrawRectangle(p, 16, 8, 4, 4);
                    }
                    else if (k == "network")
                    {
                        g.DrawEllipse(p, 3, 3, 18, 18); g.DrawEllipse(thin, 8, 3, 8, 18);
                        g.DrawLine(thin, 4, 9, 20, 9); g.DrawLine(thin, 4, 15, 20, 15);
                    }
                    else if (k == "music")
                    {
                        g.DrawLine(p, 14, 4, 14, 17); g.DrawLine(p, 14, 4, 20, 3); g.DrawLine(p, 20, 3, 20, 15);
                        g.FillEllipse(fill, 7, 15, 7, 5); g.FillEllipse(fill, 13, 13, 7, 5);
                    }
                    else if (k == "chart")
                    {
                        g.DrawLine(p, 4, 20, 4, 4); g.DrawLine(p, 4, 20, 21, 20);
                        g.DrawRectangle(p, 7, 12, 3, 8); g.DrawRectangle(p, 12, 8, 3, 12); g.DrawRectangle(p, 17, 5, 3, 15);
                    }
                    else if (k == "briefcase")
                    {
                        g.DrawRectangle(p, 3, 8, 18, 12); g.DrawLine(p, 9, 8, 9, 5); g.DrawLine(p, 9, 5, 15, 5); g.DrawLine(p, 15, 5, 15, 8);
                        g.DrawLine(thin, 3, 13, 21, 13); g.DrawRectangle(thin, 10, 11, 4, 4);
                    }
                    else if (k == "key")
                    {
                        g.DrawEllipse(p, 3, 6, 9, 9); g.DrawLine(p, 11, 13, 20, 20); g.DrawLine(p, 16, 16, 18, 14); g.DrawLine(p, 18, 18, 20, 16);
                    }
                    else if (k == "memory")
                    {
                        g.DrawRectangle(p, 3, 7, 18, 10); for(int i=0;i<4;i++)g.DrawRectangle(thin,5+i*4,9,3,5);
                        for(int i=0;i<6;i++)g.DrawLine(thin,5+i*2.5F,17,5+i*2.5F,20);
                    }
                    else if (k == "heart")
                    {
                        GraphicsPath hp = new GraphicsPath(); hp.AddBezier(12,20,2,13,3,5,8,5); hp.AddBezier(8,5,11,5,12,8,12,8); hp.AddBezier(12,8,14,3,21,5,21,10); hp.AddBezier(21,10,21,14,16,18,12,20); g.DrawPath(p,hp); hp.Dispose();
                    }
                    else if (k == "check")
                    {
                        g.DrawEllipse(p, 3, 3, 18, 18); g.DrawLine(p, 7, 12, 10, 15); g.DrawLine(p, 10, 15, 17, 8);
                    }
                    else if (k == "bell")
                    {
                        g.DrawArc(p, 6, 4, 12, 14, 180, 180); g.DrawLine(p, 6, 10, 6, 16);
                        g.DrawLine(p, 18, 10, 18, 16); g.DrawLine(p, 4, 17, 20, 17);
                        g.DrawArc(p, 9, 16, 6, 5, 0, 180); g.FillEllipse(fill, 10.5F, 2, 3, 3);
                    }
                    else if (k == "calendar")
                    {
                        g.DrawRectangle(p, 4, 5, 16, 15); g.DrawLine(p, 4, 9, 20, 9);
                        g.DrawLine(p, 8, 3, 8, 7); g.DrawLine(p, 16, 3, 16, 7);
                        g.DrawRectangle(thin, 7, 12, 3, 3); g.DrawRectangle(thin, 13, 12, 3, 3);
                    }
                    else if (k == "brain")
                    {
                        g.DrawArc(p, 4, 5, 8, 8, 180, 180); g.DrawArc(p, 12, 5, 8, 8, 180, 180);
                        g.DrawArc(p, 3, 9, 9, 10, 90, 180); g.DrawArc(p, 12, 9, 9, 10, 270, 180);
                        g.DrawLine(p, 12, 4, 12, 20); g.DrawLine(thin, 6, 9, 10, 12); g.DrawLine(thin, 18, 9, 14, 12);
                    }
                    else
                    {
                        g.DrawEllipse(p, 4, 4, 16, 16); g.DrawLine(p, 12, 7, 12, 13); g.FillEllipse(fill, 11, 16, 2, 2);
                    }
                }
            }
            return bmp;
        }

        private static string ResolveKind(string key)
        {
            string k=(key??"").ToLowerInvariant();
            if(k.Contains("migration intelligence"))return "arrows";
            if(k.Contains("backup recovery"))return "backup";
            if(k.Contains("hardware intelligence"))return "chip";
            if(k.Contains("compatibility db"))return "sliders";
            if(k.Contains("universal boot"))return "restore";
            if(k.Contains("driver download"))return "chip";
            if(k.Contains("report designer"))return "file";
            if(k.Contains("operation recovery"))return "restore";
            if(k.Contains("pulpit"))return "grid";
            if(k.Contains("migrac")||k.Contains("transfer")||k.Contains("rollback"))return k.Contains("rollback")?"restore":"arrows";
            if(k.Contains("kopia")||k.Contains("backup")||k.Contains("obraz systemu"))return "backup";
            if(k.Contains("przywr")||k.Contains("rescue"))return "restore";
            if(k.Contains("katalog")||k.Contains("raport")||k.Contains("dziennik")||k.Contains("zdarze")||k.Contains("task"))return "file";
            if(k.Contains("diagnost")||k.Contains("benchmark"))return "gauge";
            if(k.Contains("obej")||k.Contains("security")||k.Contains("integrity")||k.Contains("integral")||k.Contains("alert"))return "shield";
            if(k.Contains("sterown")||k.Contains("driver")||k.Contains("hardware")||k.Contains("sprzęt"))return "chip";
            if(k.Contains("dysk")||k.Contains("nvme")||k.Contains("ssd")||k.Contains("partition")||k.Contains("partycj"))return "drive";
            if(k.Contains("narzęd")||k.Contains("napraw")||k.Contains("tools")||k.Contains("offline"))return "tools";
            if(k.Contains("tryb")||k.Contains("kanał")||k.Contains("update"))return "sliders";
            if(k.Contains("usb"))return "usb";
            if(k.Contains("sieć")||k.Contains("network"))return "network";
            if(k.Contains("radio"))return "music";
            if(k.Contains("performance")||k.Contains("wydajno")||k.Contains("cpu"))return "chart";
            if(k.Contains("serwis"))return "briefcase";
            if(k.Contains("licenc"))return "key";
            if(k.Contains("ram")||k.Contains("pamięci"))return "memory";
            if(k.Contains("zdrow"))return "heart";
            if(k.Contains("notification")||k.Contains("powiadom"))return "bell";
            if(k.Contains("scheduler")||k.Contains("harmon"))return "calendar";
            if(k.Contains("assistant")||k.Contains("asystent"))return "brain";
            if(k.Contains("wi-fi")||k.Contains("wifi"))return "network";
            if(k.Contains("file recovery")||k.Contains("odzyskiwanie plik"))return "restore";
            if(k.Contains("repository")||k.Contains("archiwum sterownik"))return "chip";
            if(k.Contains("compatibility")||k.Contains("zgodność aplik"))return "sliders";
            if(k.Contains("build manager")||k.Contains("budowan"))return "tools";
            if(k.Contains("quality")||k.Contains("jakoś"))return "check";
            if(k.Contains("konfigur")||k.Contains("ustaw"))return "sliders";
            return "file";
        }
    }

    internal class PremiumButton : Button
    {
        public Color AccentColor = Color.FromArgb(0,174,239);
        public string InterfaceStyle = "PROFESJONALNY";
        private bool hover = false;
        public Color TileColor=Color.Empty;
        public PremiumButton()
        {
            FlatStyle=FlatStyle.Flat; FlatAppearance.BorderSize=0; UseVisualStyleBackColor=false;
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
            Cursor=Cursors.Hand;
        }
        protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
        protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
        protected override void OnEnabledChanged(EventArgs e){Invalidate();base.OnEnabledChanged(e);}
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            NeonCardPanel parentCard=Parent as NeonCardPanel;
            Color clearColor=parentCard!=null?parentCard.SurfaceColorAt(Top+Height/2):(Parent==null?BackColor:Parent.BackColor);
            using(SolidBrush clearBrush=new SolidBrush(Color.FromArgb(255,clearColor.R,clearColor.G,clearColor.B)))g.FillRectangle(clearBrush,ClientRectangle);
            Rectangle r=ClientRectangle;r.Inflate(-1,-1);if(r.Width<4||r.Height<4)return;
            bool primary = Enabled && Name == "RestorePrimary";
            Color fill = primary ? AccentColor : Color.FromArgb(48,55,70);
            if(!TileColor.IsEmpty)fill=TileColor;
            if (!Enabled) fill = Color.FromArgb(44,46,54);
            else if (hover) fill = ControlPaint.Light(fill, 0.14F);
            using (SolidBrush brush = new SolidBrush(fill)) g.FillRectangle(brush,r);
            using (Pen edge = new Pen(hover && Enabled ? AccentColor : Color.FromArgb(86,94,113)))
                g.DrawRectangle(edge,r);
            Rectangle textRect=r;
            if(Image!=null){int img=Math.Min(TileColor.IsEmpty?20:32,Math.Min(r.Height-8,Image.Width));Rectangle ir=new Rectangle(r.Left+10,r.Top+(r.Height-img)/2,img,img);g.DrawImage(Image,ir);textRect=new Rectangle(r.Left+img+16,r.Top,r.Width-img-20,r.Height);}
            TextRenderer.DrawText(g,PolishDisplayText(Text),Font,textRect,primary?Color.FromArgb(15,19,27):Enabled?ForeColor:Color.FromArgb(169,184,198),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|(TileColor.IsEmpty?(TextFormatFlags)0:TextFormatFlags.WordBreak));
            if(Focused)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(r,-5,-5));
        }
        private string PolishDisplayText(string value)
        {
            if(value==null)return "";
            return value.Replace("NEXUS ULTIMATE","CENTRUM MIGRACJI I NAPRAW")
                .Replace("NEXUS FUTURE","FUTURYSTYCZNY").Replace("NEXUS PRO GLASS","SZKLANY")
                .Replace("QUALITY CONTROL","KONTROLA JAKOŚCI").Replace("BUILD MANAGER","MENEDŻER KOMPILACJI")
                .Replace("MIGRATION","MIGRACJA").Replace("BACKUP","KOPIA ZAPASOWA").Replace("RESTORE","PRZYWRACANIE")
                .Replace("DASHBOARD","PULPIT").Replace("SETTINGS","USTAWIENIA").Replace("REPORTS","RAPORTY")
                .Replace("TOOLS","NARZĘDZIA").Replace("DIAGNOSTICS","DIAGNOSTYKA").Replace("INSTALLATION","INSTALACJA");
        }
    }

    internal class Theme
    {
        public string Name;
        public Color Back;
        public Color Panel;
        public Color Accent;
        public Color Text;
        public Theme(string n, string b, string p, string a, string t)
        {
            Name=n; Back=ColorTranslator.FromHtml(b); Panel=ColorTranslator.FromHtml(p);
            Accent=ColorTranslator.FromHtml(a); Text=ColorTranslator.FromHtml(t);
        }
    }

    internal partial class MainForm : Form
    {
        private readonly Color baseBack = Color.FromArgb(2,8,19);
        private readonly Color panelBack = Color.FromArgb(8,26,48);
        private readonly Color accent = Color.FromArgb(0,212,255);
        private Panel sidebar, header, content;
        private FlowLayoutPanel navFlow;
        private TextBox navSearchBox; private Label matches195;
        private Dictionary<string,Label> navSectionLabels = new Dictionary<string,Label>();
        private HashSet<ComboBox> styledComboBoxes = new HashSet<ComboBox>();
        private Label pageTitle, backupStateLabel, migrationResultLabel, topStatusLabel;
        private Label headerClockLabel;
        private PictureBox migrationArtPicture;
        private System.Windows.Forms.Timer headerClockTimer;
        private TextBox logBox, backupPathBox, restorePathBox, restoreTargetBox, setupPathBox, win11BypassReportBox, catalogImageInfoBox;
        private ComboBox migrationEditionBox, migrationArchBox, migrationLanguageBox, installationModeBox, catalogLanguageBox, usbDriveBox;
        private Label isoStatusLabel, catalogStatusLabel, migrationReleaseLabel;
        private string selectedIso = "";
        private string activityLogPath = "";
        private BackgroundWorker isoHashWorker;
        private string lastIsoHash = "";
        private ComboBox targetBox, windowsChannelBox, programChannelBox, themeBox, restoreModeBox, catalogFamilyBox, catalogReleaseBox, catalogEditionBox, catalogArchBox, win11BypassMethodBox;
        private CheckBox backupRoamingCheck, verifyHashCheck, overwriteCheck, backupDiskConfirmCheck, backupBrowserCheck;
        private Button scanButton, launchButton, backupButton, restoreButton;
        private List<Button> navButtons = new List<Button>();
        private List<string> logHistory = new List<string>();
        private string activePage = "Pulpit";
        private ProgressBar progress;
        private BackgroundWorker worker;
        private string selectedSetup = "";
        private string lastManifest = "";
        private string currentTheme = "GRANATOWY";
        private string currentInterfaceStyle = "PROFESJONALNY";
        private ComboBox interfaceStyleBox;
        private string savedProgramChannel = "Stable / wersja normalna";
        private string savedWindowsChannel = "Stable / normalny";
        private string savedTarget = "Windows 11";
        private string savedEdition = "Zachowaj obecną edycję";
        private string savedArchitecture = "Zachowaj obecną architekturę";
        private string savedLanguage = "Taki sam jak obecny";
        private string savedInstallMode = "Aktualizacja — zachowaj aplikacje i pliki";
        private string savedIsoPath = "";
        private string savedRelease = "Nie wybrano — użyj ISO / katalogu";
        private string dataRoot;
        private string configPath;
        private readonly List<string> recentTools = new List<string>();
        private readonly List<string> pinnedTools = new List<string>();
        private ComboBox recentPicker, pinnedPicker;
        private Label operationSummary;
        private string operationDetail = "", operationError = "";
        private string savedLastPage = "Pulpit";
        private int savedWindowWidth = 1600;
        private int savedWindowHeight = 1000;
        private int savedWindowX = -1;
        private int savedWindowY = -1;
        private bool savedWindowMaximized = true;
        private string configLoadStatus = "Konfiguracja domyślna";
        private bool isCapturingWindowState = false;
        private static readonly object xmlPersistenceLock = new object();
        private bool portableMode;
        private bool scanPassed = false;
        private string scannedSetup = "";
        private string scannedTarget = "";
        private bool isBusy = false;
        private List<string> customRoots = new List<string>();

        private float layoutScale = 1.0F;
        private float layoutScaleY = 1.0F;
        private System.Windows.Forms.Timer dashboardTimer;
        private BackgroundWorker dashboardWorker;
        private bool riskAccepted = false;
        private DateTime dashboardLastStart = DateTime.MinValue;
        private bool dashboardTimeoutReported = false;
        private NotifyIcon appTrayIcon;
        private ContextMenuStrip appTrayMenu;
        private bool isExitingFromTray = false;
        private PremiumButton radioBubbleButton;
        private Form radioBubbleWindow;
        private readonly Dictionary<Control,Rectangle> radioLayoutBaseBounds = new Dictionary<Control,Rectangle>();
        private readonly Dictionary<Control,float> radioLayoutBaseFonts = new Dictionary<Control,float>();
        private readonly Dictionary<Control,Font> radioLayoutGeneratedFonts = new Dictionary<Control,Font>();
        private readonly Size radioLayoutReferenceClientSize = new Size(620,700);
        private bool radioLayoutCaptured = false;
        private ComboBox radioStationSelector;
        private TextBox radioStationNameInput, radioStreamUrlInput;
        private Label radioStatusLabel;
        private TrackBar radioVolumeControl;
        private object radioWmpPlayer;
        private System.Windows.Forms.Timer radioStateTimer;
        private List<RadioStation> radioStations = new List<RadioStation>();
        private string radioStationsPath = "";
        private bool radioClosingForShutdown = false;
        private TextBox radioWorldSearchBox;
        private ComboBox radioCountryFilter, radioLanguageFilter, radioGenreFilter, radioCodecFilter;
        private CheckBox radioHideBrokenCheck;
        private ListBox radioWorldResults;
        private Label radioCatalogStatusLabel;
        private Button radioSearchButton, radioMoreButton, radioFavoriteButton;
        private BackgroundWorker radioCatalogWorker, radioDirectoryWorker, radioProbeWorker;
        private List<RadioStation> radioCatalogStations = new List<RadioStation>();
        private int radioCatalogOffset = 0;
        private int radioCatalogLastCount = 0;
        private bool radioCatalogReloadPending = false;
        private string radioCatalogApiHost = "https://all.api.radio-browser.info";
        private string radioCatalogCachePath = "";
        private string radioSelectedUuid = "";
        private DateTime radioPlayStart = DateTime.MinValue;
        private bool radioPlayWasStarted = false;
        private bool radioFallbackAttempted = false;
        private string radioLastPlayingUrl = "";
        private Process radioExternalProcess;

        private Label dashCpuLabel, dashRamLabel, dashGpuLabel, dashStorageLabel, dashSensorLabel;
        private Label dashFirmwareLabel, dashUpdatedLabel;
        private ToolTip dashboardMetricTip;
        private TextBox diskHealthReportBox;
        private ListBox diskHealthList;
        private BackgroundWorker diskHealthWorker;
        private BackgroundWorker hardwareMonitorWorker;

        private string notificationsPath = "";
        private string backupSchedulePath = "";
        private string compatibilityDbPath = "";
        private List<NotificationRecord> notificationHistory = new List<NotificationRecord>();
        private TextBox notificationReportBox;
        private TextBox assistantReportBox;
        private ComboBox assistantSymptomBox;
        private CheckBox schedulerEnabledCheck, schedulerPhysicalConfirmCheck;
        private TextBox schedulerTargetBox;
        private ComboBox schedulerFrequencyBox;
        private DateTimePicker schedulerTimePicker;
        private Label schedulerStatusLabel;
        private System.Windows.Forms.Timer schedulerTimer;
        private bool schedulerEnabled = false;
        private bool schedulerPhysicalConfirmed = false;
        private string schedulerTarget = "";
        private string schedulerFrequency = "Codziennie";
        private DateTime schedulerNextRun = DateTime.MinValue;
        private DateTime schedulerLastRun = DateTime.MinValue;
        private System.Windows.Forms.Timer performanceTimer;
        private BackgroundWorker performanceWorker;
        private Panel performanceGraphPanel;
        private Label performanceLiveStatusLabel;
        private List<float> performanceCpuHistory = new List<float>();
        private List<float> performanceRamHistory = new List<float>();
        private List<float> performanceGpuHistory = new List<float>();
        private float lastPerformanceCpu = 0;
        private float lastPerformanceRam = 0;



        private readonly Theme[] themes = new Theme[] {
            new Theme("GRANATOWY","#191C24","#262B36","#00BCEB","#F2FAFF"),
            new Theme("TURKUSOWY","#191C24","#262B36","#00D5C7","#F0FCFF"),
            new Theme("FIOLETOWY","#191C24","#262B36","#9A83FF","#F7F4FF"),
            new Theme("SZMARAGDOWY","#191C24","#262B36","#19C98D","#EDFFF8"),
            new Theme("LODOWY","#191C24","#262B36","#60CFEA","#F6FCFF"),
            new Theme("GRAFITOWY","#191C24","#262B36","#4CC8F4","#F0F8FF"),
            new Theme("BURSZTYNOWY","#191C24","#262B36","#FFC04F","#FFF9EF"),
            new Theme("RUBINOWY","#191C24","#262B36","#FF668A","#FFF3F6"),
            new Theme("SŁONECZNY","#191C24","#262B36","#F4D35E","#FFFCED"),
            new Theme("OCEANICZNY","#191C24","#262B36","#31C6D8","#F0FCFF")
        };

        public MainForm()
        {
            Text = "KOMPUTEROWE CENTRUM SERWISU";
            try
            {
                System.Drawing.Icon exeIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (exeIcon != null) this.Icon = exeIcon;
            }
            catch { this.Icon = System.Drawing.SystemIcons.Application; }
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1024,680);
            Size = new Size(1380,900);
            Font = new Font("Segoe UI",9F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            WindowState = FormWindowState.Maximized;

            string exeFolder = Path.GetDirectoryName(Application.ExecutablePath);
            portableMode = !String.IsNullOrEmpty(exeFolder) &&
                           File.Exists(Path.Combine(exeFolder,"portable.mode"));
            if (portableMode)
            {
                // Portable build keeps settings, logs and reports beside the EXE.
                dataRoot = Path.Combine(exeFolder,"Data");
                configPath = Path.Combine(dataRoot,"Config","settings.xml");
            }
            else
            {
                // Installed build keeps user settings and shared data in Windows profiles.
                string common = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                if (String.IsNullOrEmpty(common)) common = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                dataRoot = Path.Combine(common,"NaprawaPC","WindowsVersionSwitcher");
                configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"NaprawaPC","WindowsVersionSwitcher","settings.xml");
            }
            activityLogPath = Path.Combine(dataRoot,"Logs","activity.log");
            radioStationsPath = Path.Combine(dataRoot,"Radio","stations.xml");
            radioCatalogCachePath = Path.Combine(dataRoot,"Radio","world-catalog-cache.xml");
            notificationsPath = Path.Combine(dataRoot,"Notifications","history.xml");
            backupSchedulePath = Path.Combine(dataRoot,"BackupScheduler","schedule.xml");
            compatibilityDbPath = Path.Combine(dataRoot,"CompatibilityDB","records.xml");
            Directory.CreateDirectory(Path.GetDirectoryName(compatibilityDbPath));
            Directory.CreateDirectory(Path.GetDirectoryName(activityLogPath));
            Directory.CreateDirectory(dataRoot);
            Directory.CreateDirectory(Path.GetDirectoryName(configPath));

            try{int percent;if(Int32.TryParse(File.ReadAllText(Pref217("skala")),out percent)&&percent>=100&&percent<=200&&percent%25==0)zoom217=percent/100f;}catch(IOException){}catch(UnauthorizedAccessException){}
            LoadConfig();
            LoadPersistentLog();
            LoadNotifications();
            LoadBackupSchedule();
            selectedIso = savedIsoPath;
            BuildShell();
            ApplySavedWindowState();
            InitializeTrayIcon();
            ShowPage(IsKnownPageId(savedLastPage) ? savedLastPage : "Pulpit");
            LoadLastBackup();
            Shown += delegate {
                if (!ShowRiskDisclaimer())
                {
                    AppendLog("Użytkownik nie zaakceptował ostrzeżenia o odpowiedzialności. Program zostaje zamknięty.");
                    Close();
                    return;
                }
                riskAccepted = true;
                InitializeBackupSchedulerTimer();
                NotifyUser("INFO","KOMPUTEROWE CENTRUM SERWISU uruchomione","Tryb: "+(portableMode?"PORTABLE":"INSTALACJA")+" | "+GetOsCaption(),false);
                float targetScale = CalculateLayoutScale();
                float targetScaleY = CalculateLayoutScaleY();
                if (Math.Abs(targetScale - layoutScale) > 0.08F || Math.Abs(targetScaleY - layoutScaleY) > 0.08F)
                {
                    layoutScale = targetScale;
                    layoutScaleY = targetScaleY;
                    while(content.Controls.Count>0)content.Controls[0].Dispose();
                    content.Controls.Clear();
                    ShowPage(activePage);
                }
                else if (activePage == "Pulpit")
                {
                    StartDashboardMonitor();
                }
                InitializeGlobalUpdateService();
            };
            AppendLog("KOMPUTEROWE CENTRUM SERWISU uruchomione. Tryb: " + (portableMode ? "PORTABLE" : "INSTALACJA"));
            AppendLog("System: " + GetOsCaption() + " | Build: " + GetBuild() + " | Architektura: " + GetArchitecture());
            AppendLog("Tryb: ochrona danych — wymagany backup plików oraz pełny obraz systemu przed aktualizacją.");
            FormClosing += delegate(object sender,FormClosingEventArgs e) {
                try { CaptureWindowStateForConfig(); SaveConfig(); }
                catch(Exception ex) { AppendLog("Nie udało się zapisać konfiguracji przy zamykaniu: "+ex.Message); }
            };
            FormClosed += delegate {
                radioClosingForShutdown=true;
                try { if(appTrayIcon!=null){appTrayIcon.Visible=false;appTrayIcon.Dispose();appTrayIcon=null;} } catch {}
                try { if(appTrayMenu!=null){appTrayMenu.Dispose();appTrayMenu=null;} } catch {}
                try { if(dashboardTimer!=null){dashboardTimer.Stop();dashboardTimer.Dispose();} } catch {}
                try { if(schedulerTimer!=null){schedulerTimer.Stop();schedulerTimer.Dispose();} } catch {}
                try { if(updaterAutoTimer!=null){updaterAutoTimer.Stop();updaterAutoTimer.Dispose();updaterAutoTimer=null;} } catch {}
                try { if(performanceTimer!=null){performanceTimer.Stop();performanceTimer.Dispose();} } catch {}
                try { if(headerClockTimer!=null){headerClockTimer.Stop();headerClockTimer.Dispose();} } catch {}
                try { if(migrationArtPicture!=null && migrationArtPicture.Image!=null){migrationArtPicture.Image.Dispose();migrationArtPicture.Image=null;} } catch {}

                try { if(radioStateTimer!=null){radioStateTimer.Stop();radioStateTimer.Dispose();} } catch {}
                try { StopRadioPlayback(false); } catch {}
                try { ReleaseRadioPlayer(); } catch {}
                try { if(radioExternalProcess!=null && !radioExternalProcess.HasExited)radioExternalProcess.Kill(); } catch {}
                try { if(radioBubbleWindow!=null && !radioBubbleWindow.IsDisposed) radioBubbleWindow.Dispose(); } catch {}
            };
        }



        private void InitializeTrayIcon()
        {
            try
            {
                appTrayMenu=new ContextMenuStrip();
                ToolStripMenuItem openItem=new ToolStripMenuItem("Otwórz KOMPUTEROWE CENTRUM SERWISU");
                openItem.Click+=delegate{RestoreMainWindow();};
                ToolStripMenuItem radioItem=new ToolStripMenuItem("Radio Online");
                radioItem.Click+=delegate{RestoreMainWindow();ToggleRadioBubble();};
                ToolStripMenuItem exitItem=new ToolStripMenuItem("Zakończ program");
                exitItem.Click+=delegate{isExitingFromTray=true;Close();};
                ToolStripMenuItem notificationsItem=new ToolStripMenuItem("Centrum powiadomień");
                notificationsItem.Click+=delegate{RestoreMainWindow();ShowPage("Powiadomienia PRO");};
                ToolStripMenuItem updatesItem=new ToolStripMenuItem("Aktualizacje globalne");
                updatesItem.Click+=delegate{RestoreMainWindow();ShowPage("Aktualizator PRO");};
                ToolStripMenuItem schedulerItem=new ToolStripMenuItem("Harmonogram kopii");
                schedulerItem.Click+=delegate{RestoreMainWindow();ShowPage("Backup Scheduler PRO");};
                appTrayMenu.Items.Add(openItem);
                appTrayMenu.Items.Add(radioItem);
                appTrayMenu.Items.Add(notificationsItem);
                appTrayMenu.Items.Add(updatesItem);
                appTrayMenu.Items.Add(schedulerItem);
                appTrayMenu.Items.Add(new ToolStripSeparator());
                appTrayMenu.Items.Add(exitItem);

                appTrayIcon=new NotifyIcon();
                appTrayIcon.Icon=this.Icon==null?System.Drawing.SystemIcons.Application:(System.Drawing.Icon)this.Icon.Clone();
                appTrayIcon.Text="KOMPUTEROWE CENTRUM SERWISU";
                appTrayIcon.ContextMenuStrip=appTrayMenu;
                appTrayIcon.Visible=true;
                appTrayIcon.DoubleClick+=delegate{RestoreMainWindow();};
            }
            catch(Exception ex)
            {
                AppendLog("Tray icon initialization failed: "+ex.Message);
            }
        }

        private void RestoreMainWindow()
        {
            try
            {
                if(!Visible)Show();
                if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;
                Activate();BringToFront();
            }
            catch(Exception ex){AppendLog("Restore main window failed: "+ex.Message);}
        }

        private bool IsAllowedRadioUrl(string value, out Uri uri)
        {
            uri=null;
            if(String.IsNullOrWhiteSpace(value))return false;
            if(!Uri.TryCreate(value.Trim(),UriKind.Absolute,out uri))return false;
            return uri.Scheme.Equals("http",StringComparison.OrdinalIgnoreCase) ||
                   uri.Scheme.Equals("https",StringComparison.OrdinalIgnoreCase);
        }

        private void LoadRadioStations()
        {
            radioStations.Clear();
            try
            {
                string dir=Path.GetDirectoryName(radioStationsPath);
                if(!Directory.Exists(dir))Directory.CreateDirectory(dir);
                if(File.Exists(radioStationsPath))
                {
                    XmlDocument d=new XmlDocument();d.XmlResolver=null;d.Load(radioStationsPath);
                    foreach(XmlNode n in d.SelectNodes("/RadioStations/Station"))
                    {
                        string name=n.Attributes["name"]==null?"":n.Attributes["name"].Value;
                        string url=n.Attributes["url"]==null?"":n.Attributes["url"].Value;
                        string site=n.Attributes["website"]==null?"":n.Attributes["website"].Value;
                        Uri u;
                        if(!String.IsNullOrWhiteSpace(name)&&IsAllowedRadioUrl(url,out u))
                        {
                            RadioStation s=new RadioStation();
                            s.Name=name;s.Url=url;s.Website=site;
                            s.Uuid=XmlAttr(n,"uuid");s.ResolvedUrl=XmlAttr(n,"resolvedUrl");s.FallbackUrl=XmlAttr(n,"fallbackUrl");
                            s.Country=XmlAttr(n,"country");s.CountryCode=XmlAttr(n,"countryCode");
                            s.Language=XmlAttr(n,"language");s.Tags=XmlAttr(n,"tags");s.Codec=XmlAttr(n,"codec");
                            Int32.TryParse(XmlAttr(n,"bitrate"),out s.Bitrate);
                            Int32.TryParse(XmlAttr(n,"clickCount"),out s.ClickCount);
                            s.LastCheckOk=XmlAttr(n,"lastCheckOk")=="1";
                            s.Hls=XmlAttr(n,"hls")=="1";
                            radioStations.Add(s);
                        }
                    }
                }
            }
            catch(Exception ex){AppendLog("Radio station list load error: "+ex.Message);}

            // Merge the known official station into old user profiles; Polish live catalog is loaded by default.
            AddDefaultRadioFavorite("Radio 357 — oficjalny strumień","https://stream.radio357.pl","https://radio357.pl/");
            AddDefaultRadioFavorite("Radio 357 — zapasowy strumień","http://live.r357.eu","https://radio357.pl/");
            foreach(RadioStation station in radioStations)
            {
                if(String.Equals(station.Url,"https://stream.radio357.pl",StringComparison.OrdinalIgnoreCase))station.FallbackUrl="http://live.r357.eu";
                else if(String.Equals(station.Url,"http://live.r357.eu",StringComparison.OrdinalIgnoreCase))station.FallbackUrl="https://stream.radio357.pl";
            }
            SaveRadioStations();
        }

        private string XmlAttr(XmlNode n,string name)
        {
            return n.Attributes[name]==null?"":n.Attributes[name].Value;
        }

        private void AddDefaultRadioFavorite(string name,string url,string website)
        {
            foreach(RadioStation s in radioStations)
                if(String.Equals(s.Url,url,StringComparison.OrdinalIgnoreCase) || String.Equals(s.Name,name,StringComparison.OrdinalIgnoreCase))return;
            radioStations.Add(new RadioStation{Name=name,Url=url,ResolvedUrl=url,Website=website,Country="Polska",CountryCode="PL",Codec="AUTO"});
        }

        private void SaveRadioStations()
        {
            try
            {
                string dir=Path.GetDirectoryName(radioStationsPath);if(!Directory.Exists(dir))Directory.CreateDirectory(dir);
                XmlDocument d=new XmlDocument();XmlElement root=d.CreateElement("RadioStations");
                root.SetAttribute("updated",DateTime.Now.ToString("o"));d.AppendChild(root);
                foreach(RadioStation s in radioStations)
                {
                    XmlElement e=d.CreateElement("Station");
                    e.SetAttribute("name",s.Name??"");e.SetAttribute("url",s.Url??"");e.SetAttribute("website",s.Website??"");
                    e.SetAttribute("uuid",s.Uuid??"");e.SetAttribute("resolvedUrl",s.ResolvedUrl??"");e.SetAttribute("fallbackUrl",s.FallbackUrl??"");
                    e.SetAttribute("country",s.Country??"");e.SetAttribute("countryCode",s.CountryCode??"");
                    e.SetAttribute("language",s.Language??"");e.SetAttribute("tags",s.Tags??"");e.SetAttribute("codec",s.Codec??"");
                    e.SetAttribute("bitrate",s.Bitrate.ToString(CultureInfo.InvariantCulture));
                    e.SetAttribute("clickCount",s.ClickCount.ToString(CultureInfo.InvariantCulture));
                    e.SetAttribute("lastCheckOk",s.LastCheckOk?"1":"0");e.SetAttribute("hls",s.Hls?"1":"0");
                    root.AppendChild(e);
                }
                SaveXmlSafely(d,radioStationsPath,6);
            }
            catch(Exception ex){AppendLog("Radio station list save error: "+ex.Message);}
        }

        private void ReturnToMainDashboardFromRadio()
        {
            try
            {
                RestoreMainWindow();
                ShowPage("Pulpit");
                if(radioBubbleWindow!=null && !radioBubbleWindow.IsDisposed && radioBubbleWindow.Visible)
                    radioBubbleWindow.Hide();
                Activate();
                BringToFront();
            }
            catch(Exception ex){AppendLog("Nie udało się wrócić z radia do pulpitu: "+ex.Message);}
        }

        private void ToggleRadioBubble()
        {
            if(radioBubbleWindow!=null && !radioBubbleWindow.IsDisposed)
            {
                if(radioBubbleWindow.Visible){radioBubbleWindow.Hide();return;}
                radioBubbleWindow.Show();radioBubbleWindow.BringToFront();return;
            }
            BuildRadioBubbleWindow();
            radioBubbleWindow.Show();
            radioBubbleWindow.BringToFront();
        }

        private Button RadioButton(Form f,string text,int x,int y,int w,EventHandler handler)
        {
            PremiumButton b=new PremiumButton();b.Text=text;b.Location=new Point(x,y);b.Size=new Size(w,34);
            b.AccentColor=Color.FromArgb(16,174,226);b.ForeColor=Color.White;b.Font=new Font("Segoe UI",8.3F,FontStyle.Bold);
            b.Click+=handler;f.Controls.Add(b);return b;
        }

        private Label RadioLabel(Form f,string text,int x,int y,int w,int h,bool bold)
        {
            Label l=new Label();l.Text=text;l.Location=new Point(x,y);l.Size=new Size(w,h);
            l.ForeColor=bold?Color.FromArgb(70,218,255):Color.FromArgb(210,231,245);l.Font=new Font("Segoe UI",8.5F,bold?FontStyle.Bold:FontStyle.Regular);
            l.AutoEllipsis=true;f.Controls.Add(l);return l;
        }


        private void CaptureRadioLayoutTree(Control parent)
        {
            foreach(Control child in parent.Controls)
            {
                radioLayoutBaseBounds[child]=child.Bounds;
                radioLayoutBaseFonts[child]=child.Font==null?8.5F:child.Font.Size;
                CaptureRadioLayoutTree(child);
            }
        }

        private void ApplyRadioBubbleLayout()
        {
            if(radioBubbleWindow==null || radioBubbleWindow.IsDisposed || !radioLayoutCaptured)return;
            float sx=(float)radioBubbleWindow.ClientSize.Width/(float)radioLayoutReferenceClientSize.Width;
            float sy=(float)radioBubbleWindow.ClientSize.Height/(float)radioLayoutReferenceClientSize.Height;
            sx=Math.Max(1.0F,Math.Min(1.8F,sx));
            sy=Math.Max(1.0F,Math.Min(1.5F,sy));
            float fontScale=Math.Min(1.30F,Math.Max(1.0F,(sx+sy)/2.0F));
            foreach(KeyValuePair<Control,Rectangle> item in radioLayoutBaseBounds)
            {
                Control c=item.Key;
                if(c==null || c.IsDisposed)continue;
                Rectangle b=item.Value;
                c.Bounds=new Rectangle((int)Math.Round(b.X*sx),(int)Math.Round(b.Y*sy),
                    Math.Max(24,(int)Math.Round(b.Width*sx)),Math.Max(18,(int)Math.Round(b.Height*sy)));
                float baseSize=radioLayoutBaseFonts.ContainsKey(c)?radioLayoutBaseFonts[c]:8.5F;
                float targetSize=Math.Max(7.5F,Math.Min(17.0F,baseSize*fontScale));
                Font prior=null;
                radioLayoutGeneratedFonts.TryGetValue(c,out prior);
                if(prior==null || Math.Abs(prior.Size-targetSize)>0.25F)
                {
                    Font source=c.Font;
                    Font replacement=new Font(source.FontFamily,targetSize,source.Style,source.Unit);
                    c.Font=replacement;
                    if(prior!=null)prior.Dispose();
                    radioLayoutGeneratedFonts[c]=replacement;
                }
            }
            radioBubbleWindow.PerformLayout();
            radioBubbleWindow.Invalidate(true);
        }

        private void ApplyDarkRadioComboTheme(ComboBox box)
        {
            if(box==null)return;
            box.BackColor=Color.FromArgb(5,15,29);
            box.ForeColor=Color.FromArgb(226,240,249);
            box.FlatStyle=FlatStyle.Flat;
            box.DrawMode=DrawMode.OwnerDrawFixed;
            box.ItemHeight=22;
            box.DrawItem+=delegate(object sender,DrawItemEventArgs e)
            {
                if(e.Index<0)return;
                ComboBox current=(ComboBox)sender;
                bool selected=(e.State & DrawItemState.Selected)==DrawItemState.Selected;
                Color back=selected?Color.FromArgb(18,78,106):Color.FromArgb(5,15,29);
                Color fore=selected?Color.White:Color.FromArgb(220,237,247);
                using(SolidBrush brush=new SolidBrush(back))e.Graphics.FillRectangle(brush,e.Bounds);
                string value=Convert.ToString(current.Items[e.Index]);
                TextRenderer.DrawText(e.Graphics,value,e.Font,e.Bounds,fore,
                    TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
                if((e.State & DrawItemState.Focus)==DrawItemState.Focus)e.DrawFocusRectangle();
            };
        }

        private void ApplyDarkRadioComboThemes()
        {
            ApplyDarkRadioComboTheme(radioStationSelector);
            ApplyDarkRadioComboTheme(radioCountryFilter);
            ApplyDarkRadioComboTheme(radioLanguageFilter);
            ApplyDarkRadioComboTheme(radioGenreFilter);
            ApplyDarkRadioComboTheme(radioCodecFilter);
        }

        private void DisposeRadioLayoutFonts()
        {
            foreach(Font f in radioLayoutGeneratedFonts.Values)try{f.Dispose();}catch{}
            radioLayoutGeneratedFonts.Clear();
        }

        private void BuildRadioBubbleWindow()
        {
            LoadRadioStations();
            radioBubbleWindow=new Form();
            try { if(this.Icon!=null) radioBubbleWindow.Icon=(System.Drawing.Icon)this.Icon.Clone(); } catch {}
            radioBubbleWindow.Text="KOMPUTEROWE CENTRUM SERWISU — RADIO ONLINE POLSKA & ŚWIAT";
            radioBubbleWindow.FormBorderStyle=FormBorderStyle.Sizable;
            radioBubbleWindow.StartPosition=FormStartPosition.Manual;
            radioBubbleWindow.ClientSize=new Size(620,700);
            radioBubbleWindow.MinimumSize=new Size(640,740);
            radioBubbleWindow.BackColor=Color.FromArgb(2,8,19);radioBubbleWindow.ForeColor=Color.FromArgb(241,250,255);radioBubbleWindow.Font=new Font("Segoe UI",8.5F);
            radioBubbleWindow.ShowInTaskbar=true;radioBubbleWindow.TopMost=false;
            radioBubbleWindow.AutoScroll=false;
            radioBubbleWindow.KeyPreview=true;
            radioBubbleWindow.KeyDown+=delegate(object sender,KeyEventArgs e){
                if(e.KeyCode==Keys.Escape || (e.Control && e.KeyCode==Keys.Home))
                {
                    e.Handled=true;e.SuppressKeyPress=true;
                    ReturnToMainDashboardFromRadio();
                }
            };
            Rectangle area=Screen.FromControl(this).WorkingArea;

            Panel head=new NeonCardPanel(Color.FromArgb(10,42,70),Color.FromArgb(5,18,34),Color.FromArgb(24,197,244));head.Location=new Point(0,0);head.Size=new Size(620,62);head.BackColor=Color.FromArgb(6,22,42);radioBubbleWindow.Controls.Add(head);
            Label title=new Label();title.Text="♫  RADIO ONLINE — POLSKA & ŚWIAT";title.Font=new Font("Segoe UI",13F,FontStyle.Bold);
            title.ForeColor=Color.FromArgb(61,220,255);title.Location=new Point(18,8);title.Size=new Size(440,29);head.Controls.Add(title);
            Label subtitle=new Label();subtitle.Text="START: POLSKIE RADIO • ZMIEŃ KRAJ, ABY PRZEGLĄDAĆ ŚWIAT";subtitle.Font=new Font("Segoe UI",7F,FontStyle.Bold);
            subtitle.ForeColor=Color.FromArgb(150,185,210);subtitle.Location=new Point(20,39);subtitle.Size=new Size(420,17);head.Controls.Add(subtitle);
            Button radioHome=RadioButton(radioBubbleWindow,"⌂  PULPIT",465,12,140,delegate{ReturnToMainDashboardFromRadio();});
            radioHome.Font=new Font("Segoe UI",8F,FontStyle.Bold);
            ToolTip radioHomeTip=new ToolTip();radioHomeTip.SetToolTip(radioHome,"Zamknij widok radia i wróć do głównego pulpitu");

            RadioLabel(radioBubbleWindow,"SZYBKI WYBÓR — POLSKIE STACJE, KATALOG I ULUBIONE",16,67,580,18,true);
            radioStationSelector=new ComboBox();radioStationSelector.DropDownStyle=ComboBoxStyle.DropDownList;
            radioStationSelector.Location=new Point(16,88);radioStationSelector.Size=new Size(580,27);
            radioStationSelector.BackColor=Color.FromArgb(31,35,45);radioStationSelector.ForeColor=Color.White;
            radioBubbleWindow.Controls.Add(radioStationSelector);
            foreach(RadioStation s in radioStations)radioStationSelector.Items.Add(s);
            if(radioStationSelector.Items.Count>0)radioStationSelector.SelectedIndex=0;

            RadioLabel(radioBubbleWindow,"WYSZUKAJ STACJE — POLSKA JEST DOMYŚLNA, KRAJ MOŻESZ ZMIENIĆ",16,122,580,18,true);
            radioWorldSearchBox=new TextBox();radioWorldSearchBox.Location=new Point(16,144);radioWorldSearchBox.Size=new Size(260,27);
            radioWorldSearchBox.BackColor=Color.FromArgb(31,35,45);radioWorldSearchBox.ForeColor=Color.White;
            radioWorldSearchBox.Text="";radioWorldSearchBox.TextChanged+=delegate{};radioBubbleWindow.Controls.Add(radioWorldSearchBox);
            radioSearchButton=RadioButton(radioBubbleWindow,"SZUKAJ",286,142,92,delegate{LoadRadioCatalog(false);});
            RadioButton(radioBubbleWindow,"POLSKA • START",386,142,105,delegate{radioCountryFilter.Text="Polska";radioLanguageFilter.Text="polish";radioWorldSearchBox.Text="";LoadRadioCatalog(false);});
            RadioButton(radioBubbleWindow,"ŚWIAT",497,142,99,delegate{radioCountryFilter.Text="Cały świat";radioLanguageFilter.Text="Wszystkie języki";radioWorldSearchBox.Text="";LoadRadioCatalog(false);});

            RadioLabel(radioBubbleWindow,"KRAJ",16,177,150,16,true);
            radioCountryFilter=new ComboBox();radioCountryFilter.DropDownStyle=ComboBoxStyle.DropDown;
            radioCountryFilter.Location=new Point(16,195);radioCountryFilter.Size=new Size(170,24);
            radioCountryFilter.BackColor=Color.FromArgb(31,35,45);radioCountryFilter.ForeColor=Color.White;
            radioCountryFilter.Items.Add("Polska");radioCountryFilter.Items.Add("Cały świat");radioCountryFilter.Items.Add("Wszystkie kraje");radioCountryFilter.Text="Polska";radioBubbleWindow.Controls.Add(radioCountryFilter);
            radioCountryFilter.SelectionChangeCommitted+=delegate{LoadRadioCatalog(false);};
            RadioLabel(radioBubbleWindow,"JĘZYK",198,177,150,16,true);
            radioLanguageFilter=new ComboBox();radioLanguageFilter.DropDownStyle=ComboBoxStyle.DropDown;
            radioLanguageFilter.Location=new Point(198,195);radioLanguageFilter.Size=new Size(170,24);
            radioLanguageFilter.BackColor=Color.FromArgb(31,35,45);radioLanguageFilter.ForeColor=Color.White;
            radioLanguageFilter.Items.Add("Wszystkie języki");radioLanguageFilter.Items.Add("polish");radioLanguageFilter.Text="polish";radioBubbleWindow.Controls.Add(radioLanguageFilter);
            RadioLabel(radioBubbleWindow,"GATUNEK / TAG",380,177,170,16,true);
            radioGenreFilter=new ComboBox();radioGenreFilter.DropDownStyle=ComboBoxStyle.DropDown;
            radioGenreFilter.Location=new Point(380,195);radioGenreFilter.Size=new Size(171,24);
            radioGenreFilter.BackColor=Color.FromArgb(31,35,45);radioGenreFilter.ForeColor=Color.White;
            radioGenreFilter.Items.Add("Wszystkie gatunki");radioGenreFilter.Text="Wszystkie gatunki";radioBubbleWindow.Controls.Add(radioGenreFilter);

            RadioLabel(radioBubbleWindow,"KODEK",16,226,110,16,true);
            radioCodecFilter=new ComboBox();radioCodecFilter.DropDownStyle=ComboBoxStyle.DropDownList;
            radioCodecFilter.Location=new Point(16,244);radioCodecFilter.Size=new Size(135,24);
            radioCodecFilter.BackColor=Color.FromArgb(31,35,45);radioCodecFilter.ForeColor=Color.White;
            radioCodecFilter.Items.AddRange(new object[]{"MP3 (polecany)","Wszystkie","AAC","AAC+","OGG","OPUS","FLAC"});radioCodecFilter.SelectedIndex=1;
            radioBubbleWindow.Controls.Add(radioCodecFilter);
            radioHideBrokenCheck=new CheckBox();radioHideBrokenCheck.Text="Tylko działające wg katalogu";
            radioHideBrokenCheck.Location=new Point(165,244);radioHideBrokenCheck.Size=new Size(225,24);radioHideBrokenCheck.Checked=true;
            radioHideBrokenCheck.ForeColor=Color.FromArgb(220,239,251);radioHideBrokenCheck.BackColor=Color.Transparent;radioBubbleWindow.Controls.Add(radioHideBrokenCheck);
            RadioButton(radioBubbleWindow,"ODŚWIEŻ KATALOG",398,241,153,delegate{LoadRadioCatalog(false);});

            radioWorldResults=new ListBox();radioWorldResults.Location=new Point(16,276);radioWorldResults.Size=new Size(580,150);
            radioWorldResults.BackColor=Color.FromArgb(31,35,45);radioWorldResults.ForeColor=Color.FromArgb(225,243,255);
            radioWorldResults.BorderStyle=BorderStyle.FixedSingle;radioWorldResults.HorizontalScrollbar=true;
            radioBubbleWindow.Controls.Add(radioWorldResults);
            radioWorldResults.DoubleClick+=delegate{UseSelectedWorldStation();};
            radioCatalogStatusLabel=RadioLabel(radioBubbleWindow,"START: pobieranie polskich stacji radiowych...",16,429,580,20,false);
            radioFavoriteButton=RadioButton(radioBubbleWindow,"WYBIERZ / DODAJ DO ULUBIONYCH",16,453,260,delegate{UseSelectedWorldStation();SaveSelectedWorldFavorite();});
            radioMoreButton=RadioButton(radioBubbleWindow,"NASTĘPNE 50",286,453,140,delegate{LoadRadioCatalog(true);});
            RadioButton(radioBubbleWindow,"TESTUJ DOSTĘPNOŚĆ",434,453,162,delegate{ProbeSelectedRadio();});

            RadioLabel(radioBubbleWindow,"NAZWA STACJI",16,493,180,16,true);
            radioStationNameInput=new TextBox();radioStationNameInput.Location=new Point(16,511);radioStationNameInput.Size=new Size(180,26);
            radioStationNameInput.BackColor=Color.FromArgb(31,35,45);radioStationNameInput.ForeColor=Color.White;radioBubbleWindow.Controls.Add(radioStationNameInput);
            RadioLabel(radioBubbleWindow,"ADRES STRUMIENIA HTTP / HTTPS",207,493,390,16,true);
            radioStreamUrlInput=new TextBox();radioStreamUrlInput.Location=new Point(207,511);radioStreamUrlInput.Size=new Size(389,26);
            radioStreamUrlInput.BackColor=Color.FromArgb(31,35,45);radioStreamUrlInput.ForeColor=Color.White;radioBubbleWindow.Controls.Add(radioStreamUrlInput);
            radioStreamUrlInput.TextChanged+=delegate{if(!radioStreamUrlInput.Focused) return;radioSelectedUuid="";};

            RadioButton(radioBubbleWindow,"▶ ODTWARZAJ",16,548,125,delegate{StartRadioPlayback();});
            RadioButton(radioBubbleWindow,"Ⅱ PAUZA",149,548,92,delegate{PauseRadioPlayback();});
            RadioButton(radioBubbleWindow,"■ STOP",249,548,82,delegate{StopRadioPlayback(true);});
            RadioButton(radioBubbleWindow,"ZAPISZ STACJĘ",340,548,120,delegate{SaveCurrentRadioStation();});
            RadioButton(radioBubbleWindow,"W VLC",468,548,128,delegate{OpenRadioInVlc();});

            RadioLabel(radioBubbleWindow,"GŁOŚNOŚĆ",16,592,80,18,true);
            radioVolumeControl=new TrackBar();radioVolumeControl.Location=new Point(95,580);radioVolumeControl.Size=new Size(280,42);
            radioVolumeControl.Minimum=0;radioVolumeControl.Maximum=100;radioVolumeControl.TickFrequency=10;radioVolumeControl.Value=65;
            radioVolumeControl.ValueChanged+=delegate{SetRadioVolume(radioVolumeControl.Value);};radioBubbleWindow.Controls.Add(radioVolumeControl);
            RadioButton(radioBubbleWindow,"OTWÓRZ STRONĘ",390,589,206,delegate{OpenSelectedRadioWebsite();});
            RadioButton(radioBubbleWindow,"USUŃ ULUBIONĄ",16,634,180,delegate{RemoveRadioStation();});
            radioStatusLabel=RadioLabel(radioBubbleWindow,"STATUS: ładowanie polskich rozgłośni...",207,638,389,20,true);

            ApplyDarkRadioComboThemes();

            // Zapisz układ bazowy, a następnie dopasuj go do obszaru roboczego monitora.
            CaptureRadioLayoutTree(radioBubbleWindow);
            radioLayoutCaptured=true;
            radioBubbleWindow.Resize+=delegate{ApplyRadioBubbleLayout();};
            int targetClientWidth=Math.Min(960,Math.Max(620,area.Width-60));
            int targetClientHeight=Math.Min(900,Math.Max(700,area.Height-90));
            radioBubbleWindow.ClientSize=new Size(targetClientWidth,targetClientHeight);
            radioBubbleWindow.Location=new Point(
                area.Left+Math.Max(0,(area.Width-radioBubbleWindow.Width)/2),
                area.Top+Math.Max(0,(area.Height-radioBubbleWindow.Height)/2));
            ApplyRadioBubbleLayout();
            radioBubbleWindow.FormClosed+=delegate{
                DisposeRadioLayoutFonts();radioLayoutBaseBounds.Clear();radioLayoutBaseFonts.Clear();radioLayoutCaptured=false;
            };

            radioStationSelector.SelectedIndexChanged+=delegate{
                RadioStation s=radioStationSelector.SelectedItem as RadioStation;
                if(s!=null){radioStationNameInput.Text=s.Name;radioStreamUrlInput.Text=String.IsNullOrWhiteSpace(s.ResolvedUrl)?s.Url:s.ResolvedUrl;radioSelectedUuid=s.Uuid??"";}
            };
            if(radioStationSelector.SelectedIndex>=0)
            {
                RadioStation s=radioStationSelector.SelectedItem as RadioStation;
                if(s!=null){radioStationNameInput.Text=s.Name;radioStreamUrlInput.Text=String.IsNullOrWhiteSpace(s.ResolvedUrl)?s.Url:s.ResolvedUrl;radioSelectedUuid=s.Uuid??"";}
            }
            radioBubbleWindow.FormClosing+=delegate(object sender,FormClosingEventArgs e){
                if(e.CloseReason==CloseReason.UserClosing && !radioClosingForShutdown)
                {
                    e.Cancel=true;
                    ReturnToMainDashboardFromRadio();
                }
            };
            if(radioStateTimer==null)
            {
                radioStateTimer=new System.Windows.Forms.Timer();radioStateTimer.Interval=2000;
                radioStateTimer.Tick+=delegate{UpdateRadioPlaybackState();};
            }
            radioStateTimer.Start();
            LoadRadioCatalogMetadata();
            LoadRadioCatalog(false);
        }

        private void SaveCurrentRadioStation()
        {
            if(radioStationNameInput==null || radioStreamUrlInput==null)return;
            Uri u;if(!IsAllowedRadioUrl(radioStreamUrlInput.Text,out u))
            {MessageBox.Show("Wpisz poprawny adres strumienia http:// lub https://.","Nieprawidłowy adres",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
            string name=radioStationNameInput.Text.Trim();if(name.Length==0)name=u.Host;
            RadioStation existing=null;
            foreach(RadioStation s in radioStations)if(String.Equals(s.Name,name,StringComparison.OrdinalIgnoreCase)){existing=s;break;}
            if(existing==null){existing=new RadioStation();radioStations.Add(existing);}
            existing.Name=name;existing.Url=u.AbsoluteUri;existing.ResolvedUrl=u.AbsoluteUri;existing.Website="";
            if(radioWorldResults!=null && radioWorldResults.SelectedItem is RadioStation)
            {
                RadioStation remote=(RadioStation)radioWorldResults.SelectedItem;
                if(String.Equals(remote.Name,name,StringComparison.OrdinalIgnoreCase) || String.Equals(remote.ResolvedUrl,u.AbsoluteUri,StringComparison.OrdinalIgnoreCase) || String.Equals(remote.Url,u.AbsoluteUri,StringComparison.OrdinalIgnoreCase))
                {
                    existing.Uuid=remote.Uuid;existing.Country=remote.Country;existing.CountryCode=remote.CountryCode;
                    existing.Language=remote.Language;existing.Tags=remote.Tags;existing.Codec=remote.Codec;existing.Bitrate=remote.Bitrate;
                    existing.LastCheckOk=remote.LastCheckOk;existing.Hls=remote.Hls;existing.ClickCount=remote.ClickCount;
                    existing.Website=remote.Website;existing.ResolvedUrl=remote.ResolvedUrl;
                    if(!String.Equals(remote.Url,remote.ResolvedUrl,StringComparison.OrdinalIgnoreCase))existing.FallbackUrl=remote.Url;
                }
            }
            SaveRadioStations();
            if(radioStationSelector!=null){radioStationSelector.Items.Clear();foreach(RadioStation s in radioStations)radioStationSelector.Items.Add(s);radioStationSelector.SelectedItem=existing;}
            SetRadioStatus("Zapisano stację: "+name);
            AppendLog("Zapisano stację radio online: "+name);
        }


        private void RemoveRadioStation()
        {
            RadioStation selected=radioStationSelector==null?null:radioStationSelector.SelectedItem as RadioStation;
            if(selected==null)return;
            if(MessageBox.Show("Usunąć zapisaną stację: "+selected.Name+"?","Radio online",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            if(radioStreamUrlInput!=null && String.Equals(radioStreamUrlInput.Text,selected.Url,StringComparison.OrdinalIgnoreCase))StopRadioPlayback(true);
            radioStations.Remove(selected);SaveRadioStations();
            if(radioStationSelector!=null)
            {
                radioStationSelector.Items.Clear();foreach(RadioStation s in radioStations)radioStationSelector.Items.Add(s);
                if(radioStationSelector.Items.Count>0)radioStationSelector.SelectedIndex=0;
            }
            if(radioStationNameInput!=null)radioStationNameInput.Clear();
            if(radioStreamUrlInput!=null)radioStreamUrlInput.Clear();
            SetRadioStatus("Usunięto stację z listy lokalnej.");
            AppendLog("Usunięto stację radio online: "+selected.Name);
        }

        private string RadioBrowserRequest(string route, out string usedHost)
        {
            string[] hosts=new string[]{"https://all.api.radio-browser.info","https://de1.api.radio-browser.info","https://nl1.api.radio-browser.info","https://at1.api.radio-browser.info"};
            string errors="";
            try{ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;}catch{}
            foreach(string host in hosts)
            {
                HttpWebRequest req=null;
                try
                {
                    string path=route.StartsWith("/")?route:"/"+route;
                    req=(HttpWebRequest)WebRequest.Create(host+path);
                    req.Method="GET";req.UserAgent="NaprawaPC-UniversalWindowsMigrationPRO/1.0.0.144";
                    req.Accept="application/json";req.Timeout=10000;req.ReadWriteTimeout=10000;
                    req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
                    using(HttpWebResponse response=(HttpWebResponse)req.GetResponse())
                    using(Stream stream=response.GetResponseStream())
                    using(StreamReader reader=new StreamReader(stream,Encoding.UTF8))
                    {
                        string json=reader.ReadToEnd();
                        if((int)response.StatusCode>=200 && (int)response.StatusCode<300 && !String.IsNullOrWhiteSpace(json))
                        {usedHost=host;return json;}
                    }
                }
                catch(Exception ex){errors+=host+": "+ex.GetBaseException().Message+"\r\n";}
            }
            usedHost="";
            throw new InvalidOperationException("Katalog Radio Browser jest chwilowo niedostępny na wszystkich sprawdzonych serwerach.\r\n"+errors);
        }

        private object ParseRadioJson(string json)
        {
            JavaScriptSerializer serializer=new JavaScriptSerializer();serializer.MaxJsonLength=8*1024*1024;
            return serializer.DeserializeObject(json);
        }

        private string JsonText(Dictionary<string,object> row,string key)
        {
            if(row==null || !row.ContainsKey(key) || row[key]==null)return "";
            return Convert.ToString(row[key],CultureInfo.InvariantCulture);
        }

        private int JsonInt(Dictionary<string,object> row,string key)
        {
            int n=0;Int32.TryParse(JsonText(row,key),NumberStyles.Integer,CultureInfo.InvariantCulture,out n);return n;
        }

        private bool JsonBool(Dictionary<string,object> row,string key)
        {
            string v=JsonText(row,key);
            return v=="1" || v.Equals("true",StringComparison.OrdinalIgnoreCase);
        }

        private List<RadioStation> ParseRadioStationList(string json)
        {
            List<RadioStation> list=new List<RadioStation>();
            object parsed=ParseRadioJson(json);object[] rows=parsed as object[];
            if(rows==null)return list;
            foreach(object item in rows)
            {
                Dictionary<string,object> row=item as Dictionary<string,object>;if(row==null)continue;
                string name=JsonText(row,"name");
                string url=JsonText(row,"url");
                string resolved=JsonText(row,"url_resolved");
                Uri u;if(String.IsNullOrWhiteSpace(name) || !IsAllowedRadioUrl(String.IsNullOrWhiteSpace(resolved)?url:resolved,out u))continue;
                RadioStation s=new RadioStation();
                s.Uuid=JsonText(row,"stationuuid");s.Name=name;s.Url=url;s.ResolvedUrl=String.IsNullOrWhiteSpace(resolved)?url:resolved;
                s.Website=JsonText(row,"homepage");s.Country=JsonText(row,"country");s.CountryCode=JsonText(row,"countrycode");
                s.Language=JsonText(row,"language");s.Tags=JsonText(row,"tags");s.Codec=JsonText(row,"codec");
                s.Bitrate=JsonInt(row,"bitrate");s.LastCheckOk=JsonBool(row,"lastcheckok");s.Hls=JsonBool(row,"hls");s.ClickCount=JsonInt(row,"clickcount");
                list.Add(s);
            }
            return list;
        }

        private List<string> ParseRadioDirectory(string json)
        {
            List<string> values=new List<string>();
            object[] rows=ParseRadioJson(json) as object[];
            if(rows==null)return values;
            foreach(object item in rows)
            {
                Dictionary<string,object> row=item as Dictionary<string,object>;
                if(row==null)continue;
                string name=JsonText(row,"name");
                if(!String.IsNullOrWhiteSpace(name) && !values.Contains(name))values.Add(name);
            }
            return values;
        }

        private void LoadRadioCatalogMetadata()
        {
            if(radioDirectoryWorker!=null && radioDirectoryWorker.IsBusy)return;
            radioDirectoryWorker=new BackgroundWorker();
            radioDirectoryWorker.DoWork+=delegate(object sender,DoWorkEventArgs e)
            {
                RadioDirectoryLists dirs=new RadioDirectoryLists();string host;
                dirs.Countries=ParseRadioDirectory(RadioBrowserRequest("/json/countries?order=name&hidebroken=true&limit=500",out host));
                dirs.Languages=ParseRadioDirectory(RadioBrowserRequest("/json/languages?order=name&hidebroken=true&limit=500",out host));
                dirs.Tags=ParseRadioDirectory(RadioBrowserRequest("/json/tags?order=name&hidebroken=true&limit=700",out host));
                e.Result=dirs;
            };
            radioDirectoryWorker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e)
            {
                if(radioClosingForShutdown || radioBubbleWindow==null || radioBubbleWindow.IsDisposed)return;
                if(e.Error!=null){SetRadioCatalogStatus("Nie udało się pobrać filtrów katalogu. Możesz wpisać kraj/język/gatunek ręcznie.");AppendLog("Radio Browser metadata error: "+e.Error.GetBaseException().Message);return;}
                RadioDirectoryLists dirs=e.Result as RadioDirectoryLists;if(dirs==null)return;
                FillRadioFilter(radioCountryFilter,"Wszystkie kraje",dirs.Countries);
                FillRadioFilter(radioLanguageFilter,"Wszystkie języki",dirs.Languages);
                FillRadioFilter(radioGenreFilter,"Wszystkie gatunki",dirs.Tags);
                SetRadioCatalogStatus("Filtry pobrane: "+dirs.Countries.Count+" krajów, "+dirs.Languages.Count+" języków, "+dirs.Tags.Count+" gatunków.");
            };
            radioDirectoryWorker.RunWorkerAsync();
        }

        private void FillRadioFilter(ComboBox combo,string allText,List<string> values)
        {
            if(combo==null || combo.IsDisposed)return;
            string typed=combo.Text;
            combo.BeginUpdate();combo.Items.Clear();combo.Items.Add(allText);
            if(String.Equals(allText,"Wszystkie kraje",StringComparison.OrdinalIgnoreCase))
            {
                combo.Items.Add("Polska");combo.Items.Add("Cały świat");
            }
            foreach(string value in values)
            {
                if(String.Equals(value,"Polska",StringComparison.OrdinalIgnoreCase) || String.Equals(value,"Cały świat",StringComparison.OrdinalIgnoreCase))continue;
                if(!combo.Items.Contains(value))combo.Items.Add(value);
            }
            combo.EndUpdate();combo.Text=String.IsNullOrWhiteSpace(typed)?(String.Equals(allText,"Wszystkie kraje",StringComparison.OrdinalIgnoreCase)?"Polska":allText):typed;
        }

        private string RadioFilterValue(ComboBox combo,params string[] allNames)
        {
            if(combo==null)return "";
            string value=(combo.Text??"").Trim();
            foreach(string n in allNames)if(value.Equals(n,StringComparison.OrdinalIgnoreCase))return "";
            return value;
        }

        private string BuildRadioSearchRoute(int offset)
        {
            StringBuilder q=new StringBuilder("/json/stations/search?");
            bool first=true;
            Action<string,string> add=delegate(string key,string value)
            {
                if(String.IsNullOrWhiteSpace(value))return;
                if(!first)q.Append("&");first=false;
                q.Append(Uri.EscapeDataString(key));q.Append("=");q.Append(Uri.EscapeDataString(value.Trim()));
            };
            add("name",radioWorldSearchBox==null?"":radioWorldSearchBox.Text);
            string selectedCountry=RadioFilterValue(radioCountryFilter,"Wszystkie kraje","Cały świat","Świat");
            if(selectedCountry.Equals("Polska",StringComparison.OrdinalIgnoreCase) || selectedCountry.Equals("Poland",StringComparison.OrdinalIgnoreCase))
                add("countrycode","PL");
            else if(!String.IsNullOrWhiteSpace(selectedCountry))
                add("country",selectedCountry);
            add("language",RadioFilterValue(radioLanguageFilter,"Wszystkie języki"));
            add("tag",RadioFilterValue(radioGenreFilter,"Wszystkie gatunki"));
            string codec=radioCodecFilter==null?"MP3":radioCodecFilter.Text;
            if(codec.StartsWith("MP3",StringComparison.OrdinalIgnoreCase))codec="MP3";
            if(codec.Equals("Wszystkie",StringComparison.OrdinalIgnoreCase))codec="";
            add("codec",codec);
            add("hidebroken",radioHideBrokenCheck!=null && radioHideBrokenCheck.Checked?"true":"false");
            add("order",String.IsNullOrWhiteSpace(radioWorldSearchBox==null?"":radioWorldSearchBox.Text)?"clickcount":"clickcount");
            add("reverse","true");add("limit","50");add("offset",offset.ToString(CultureInfo.InvariantCulture));
            return q.ToString();
        }

        private void LoadRadioCatalog(bool nextPage)
        {
            if(radioCatalogWorker!=null && radioCatalogWorker.IsBusy)
            {
                if(!nextPage)radioCatalogReloadPending=true;
                SetRadioCatalogStatus("Trwa pobieranie; zastosuję ostatnio wybrany kraj po zakończeniu...");return;
            }
            int offset=nextPage?radioCatalogOffset:0;
            if(!nextPage){radioCatalogOffset=0;radioCatalogLastCount=0;if(radioWorldResults!=null)radioWorldResults.Items.Clear();radioCatalogStations.Clear();RefreshRadioFavorites("");}
            string route=BuildRadioSearchRoute(offset);
            SetRadioCatalogStatus("Łączę z katalogiem światowym Radio Browser...");
            if(radioSearchButton!=null)radioSearchButton.Enabled=false;
            radioCatalogWorker=new BackgroundWorker();
            radioCatalogWorker.DoWork+=delegate(object sender,DoWorkEventArgs e)
            {
                string host;string json=RadioBrowserRequest(route,out host);
                RadioCatalogResult result=new RadioCatalogResult();result.ApiHost=host;result.Offset=offset;
                result.Stations=ParseRadioStationList(json);e.Result=result;
            };
            radioCatalogWorker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e)
            {
                if(radioClosingForShutdown || radioBubbleWindow==null || radioBubbleWindow.IsDisposed)return;
                if(radioSearchButton!=null && !radioSearchButton.IsDisposed)radioSearchButton.Enabled=true;
                if(e.Error!=null)
                {
                    LoadRadioCatalogCache();
                    SetRadioCatalogStatus("OFFLINE: pokazuję ostatnią zapisaną listę (filtry online mogą nie odpowiadać bieżącemu zapytaniu). "+e.Error.GetBaseException().Message);
                    AppendLog("Radio Browser search error: "+e.Error.GetBaseException().Message);
                    if(radioCatalogReloadPending){radioCatalogReloadPending=false;LoadRadioCatalog(false);}
                    return;
                }
                RadioCatalogResult result=e.Result as RadioCatalogResult;if(result==null)return;
                radioCatalogApiHost=result.ApiHost;radioCatalogLastCount=result.Stations.Count;
                radioCatalogOffset=result.Offset+result.Stations.Count;
                foreach(RadioStation s in result.Stations)
                {
                    if(radioWorldResults!=null && !radioWorldResults.IsDisposed)radioWorldResults.Items.Add(s);
                    radioCatalogStations.Add(s);
                }
                SaveRadioCatalogCache();
                RefreshRadioFavorites("");
                SetRadioCatalogStatus("Radio Browser: "+result.Stations.Count+" stacji na stronie; łącznie pokazano "+radioCatalogStations.Count+". Źródło: "+result.ApiHost);
                AppendLog("Radio Browser catalog: added "+result.Stations.Count+" stations, offset="+result.Offset+" host="+result.ApiHost);
                if(radioCatalogReloadPending){radioCatalogReloadPending=false;LoadRadioCatalog(false);}
            };
            radioCatalogWorker.RunWorkerAsync();
        }

        private void SetRadioCatalogStatus(string text)
        {
            if(radioCatalogStatusLabel!=null && !radioCatalogStatusLabel.IsDisposed)radioCatalogStatusLabel.Text=text;
            if(radioStatusLabel!=null && !radioStatusLabel.IsDisposed && (text.StartsWith("BŁĄD",StringComparison.OrdinalIgnoreCase) || text.StartsWith("Katalog",StringComparison.OrdinalIgnoreCase)))
                radioStatusLabel.Text="STATUS: "+text;
        }

        private void UseSelectedWorldStation()
        {
            RadioStation s=radioWorldResults==null?null:radioWorldResults.SelectedItem as RadioStation;
            if(s==null){SetRadioCatalogStatus("Najpierw wybierz stację z katalogu światowego.");return;}
            radioStationNameInput.Text=s.Name;
            radioStreamUrlInput.Text=String.IsNullOrWhiteSpace(s.ResolvedUrl)?s.Url:s.ResolvedUrl;
            radioSelectedUuid=s.Uuid??"";
            SetRadioStatus("WYBRANO: "+s.Name+" | "+s.Country+" | "+s.Codec+" "+s.Bitrate+" kbps | katalog online: "+(s.LastCheckOk?"OK":"brak potwierdzenia"));
        }

        private void SaveSelectedWorldFavorite()
        {
            RadioStation s=radioWorldResults==null?null:radioWorldResults.SelectedItem as RadioStation;
            if(s==null){SetRadioCatalogStatus("Wybierz stację z katalogu.");return;}
            RadioStation existing=null;
            foreach(RadioStation f in radioStations)
                if((!String.IsNullOrWhiteSpace(s.Uuid) && f.Uuid==s.Uuid) || String.Equals(f.Url,s.Url,StringComparison.OrdinalIgnoreCase)){existing=f;break;}
            if(existing==null){existing=new RadioStation();radioStations.Add(existing);}
            CopyRadioStation(s,existing);SaveRadioStations();RefreshRadioFavorites(s.Uuid);
            SetRadioStatus("DODANO DO ULUBIONYCH: "+s.Name);
        }

        private void CopyRadioStation(RadioStation from,RadioStation to)
        {
            to.Uuid=from.Uuid;to.Name=from.Name;to.Url=from.Url;to.ResolvedUrl=from.ResolvedUrl;to.Website=from.Website;
            to.Country=from.Country;to.CountryCode=from.CountryCode;to.Language=from.Language;to.Tags=from.Tags;to.Codec=from.Codec;
            to.Bitrate=from.Bitrate;to.LastCheckOk=from.LastCheckOk;to.Hls=from.Hls;to.ClickCount=from.ClickCount;
        }

        private void RefreshRadioFavorites(string selectUuid)
        {
            if(radioStationSelector==null || radioStationSelector.IsDisposed)return;
            string priorUuid=selectUuid??"";
            string priorUrl="";
            RadioStation prior=radioStationSelector.SelectedItem as RadioStation;
            bool polishStart=radioCountryFilter!=null && String.Equals(radioCountryFilter.Text,"Polska",StringComparison.OrdinalIgnoreCase);
            if(prior!=null && polishStart && !String.Equals(prior.CountryCode,"PL",StringComparison.OrdinalIgnoreCase) &&
               !String.Equals(prior.Country,"Polska",StringComparison.OrdinalIgnoreCase) && !String.Equals(prior.Country,"Poland",StringComparison.OrdinalIgnoreCase))
            { priorUuid="";priorUrl="";prior=null; }
            if(prior!=null && String.IsNullOrWhiteSpace(priorUuid)){priorUuid=prior.Uuid??"";priorUrl=prior.ResolvedUrl??prior.Url??"";}
            radioStationSelector.BeginUpdate();radioStationSelector.Items.Clear();
            List<string> urls=new List<string>();
            RadioStation selected=null;
            Action<RadioStation> addStation=delegate(RadioStation station)
            {
                if(station==null)return;
                string key=(String.IsNullOrWhiteSpace(station.ResolvedUrl)?station.Url:station.ResolvedUrl)??"";
                foreach(string existing in urls)if(String.Equals(existing,key,StringComparison.OrdinalIgnoreCase))return;
                if(!String.IsNullOrWhiteSpace(key))urls.Add(key);
                radioStationSelector.Items.Add(station);
                if((!String.IsNullOrWhiteSpace(priorUuid) && station.Uuid==priorUuid) ||
                   (!String.IsNullOrWhiteSpace(priorUrl) && String.Equals(key,priorUrl,StringComparison.OrdinalIgnoreCase)) ||
                   (!String.IsNullOrWhiteSpace(selectUuid) && station.Uuid==selectUuid))selected=station;
            };
            // The current catalog appears first: on first open this is the Polish station list.
            foreach(RadioStation station in radioCatalogStations)addStation(station);
            // Existing favourites and custom stations remain available after the live catalogue.
            foreach(RadioStation station in radioStations)addStation(station);
            radioStationSelector.EndUpdate();
            if(selected!=null)radioStationSelector.SelectedItem=selected;
            else if(radioStationSelector.Items.Count>0)radioStationSelector.SelectedIndex=0;
        }

        private void SaveRadioCatalogCache()
        {
            try
            {
                if(String.IsNullOrWhiteSpace(radioCatalogCachePath))return;
                string dir=Path.GetDirectoryName(radioCatalogCachePath);if(!Directory.Exists(dir))Directory.CreateDirectory(dir);
                XmlDocument d=new XmlDocument();XmlElement root=d.CreateElement("RadioCatalogCache");
                root.SetAttribute("saved",DateTime.Now.ToString("o"));root.SetAttribute("source",radioCatalogApiHost);d.AppendChild(root);
                int count=0;
                foreach(RadioStation s in radioCatalogStations)
                {
                    if(count++>=250)break;
                    XmlElement e=d.CreateElement("Station");e.SetAttribute("uuid",s.Uuid??"");e.SetAttribute("name",s.Name??"");
                    e.SetAttribute("url",s.Url??"");e.SetAttribute("resolved",s.ResolvedUrl??"");e.SetAttribute("website",s.Website??"");
                    e.SetAttribute("country",s.Country??"");e.SetAttribute("countryCode",s.CountryCode??"");e.SetAttribute("language",s.Language??"");
                    e.SetAttribute("tags",s.Tags??"");e.SetAttribute("codec",s.Codec??"");e.SetAttribute("bitrate",s.Bitrate.ToString(CultureInfo.InvariantCulture));
                    e.SetAttribute("lastCheckOk",s.LastCheckOk?"1":"0");e.SetAttribute("hls",s.Hls?"1":"0");e.SetAttribute("clickCount",s.ClickCount.ToString(CultureInfo.InvariantCulture));root.AppendChild(e);
                }
                SaveXmlSafely(d,radioCatalogCachePath,3);
            }
            catch(Exception ex){AppendLog("Radio catalog cache save error: "+ex.Message);}
        }

        private void LoadRadioCatalogCache()
        {
            try
            {
                if(!File.Exists(radioCatalogCachePath) || radioWorldResults==null)return;
                XmlDocument d=new XmlDocument();d.XmlResolver=null;d.Load(radioCatalogCachePath);
                radioCatalogStations.Clear();radioWorldResults.Items.Clear();
                string countryFilter=RadioFilterValue(radioCountryFilter,"Wszystkie kraje","Cały świat","Świat");
                string languageFilter=RadioFilterValue(radioLanguageFilter,"Wszystkie języki");
                string genreFilter=RadioFilterValue(radioGenreFilter,"Wszystkie gatunki");
                string codecFilter=radioCodecFilter==null?"":radioCodecFilter.Text;
                if(codecFilter.StartsWith("MP3",StringComparison.OrdinalIgnoreCase))codecFilter="MP3";
                if(codecFilter.Equals("Wszystkie",StringComparison.OrdinalIgnoreCase))codecFilter="";
                foreach(XmlNode n in d.SelectNodes("/RadioCatalogCache/Station"))
                {
                    RadioStation s=new RadioStation();s.Uuid=XmlAttr(n,"uuid");s.Name=XmlAttr(n,"name");s.Url=XmlAttr(n,"url");s.ResolvedUrl=XmlAttr(n,"resolved");
                    s.Website=XmlAttr(n,"website");s.Country=XmlAttr(n,"country");s.CountryCode=XmlAttr(n,"countryCode");s.Language=XmlAttr(n,"language");
                    s.Tags=XmlAttr(n,"tags");s.Codec=XmlAttr(n,"codec");Int32.TryParse(XmlAttr(n,"bitrate"),out s.Bitrate);
                    s.LastCheckOk=XmlAttr(n,"lastCheckOk")=="1";s.Hls=XmlAttr(n,"hls")=="1";Int32.TryParse(XmlAttr(n,"clickCount"),out s.ClickCount);
                    bool match=String.IsNullOrWhiteSpace(countryFilter) || (countryFilter.Equals("Polska",StringComparison.OrdinalIgnoreCase) && String.Equals(s.CountryCode,"PL",StringComparison.OrdinalIgnoreCase)) || String.Equals(s.Country,countryFilter,StringComparison.OrdinalIgnoreCase);
                    if(match && !String.IsNullOrWhiteSpace(languageFilter))match=!String.IsNullOrWhiteSpace(s.Language) && s.Language.IndexOf(languageFilter,StringComparison.OrdinalIgnoreCase)>=0;
                    if(match && !String.IsNullOrWhiteSpace(genreFilter))match=!String.IsNullOrWhiteSpace(s.Tags) && s.Tags.IndexOf(genreFilter,StringComparison.OrdinalIgnoreCase)>=0;
                    if(match && !String.IsNullOrWhiteSpace(codecFilter))match=String.Equals(s.Codec,codecFilter,StringComparison.OrdinalIgnoreCase);
                    if(match && radioHideBrokenCheck!=null && radioHideBrokenCheck.Checked && !s.LastCheckOk)match=false;
                    Uri u;if(match && !String.IsNullOrWhiteSpace(s.Name)&&IsAllowedRadioUrl(String.IsNullOrWhiteSpace(s.ResolvedUrl)?s.Url:s.ResolvedUrl,out u)){radioCatalogStations.Add(s);radioWorldResults.Items.Add(s);}
                }
                radioCatalogLastCount=radioCatalogStations.Count;radioCatalogOffset=radioCatalogStations.Count;RefreshRadioFavorites("");
            }
            catch(Exception ex){AppendLog("Radio catalog cache load error: "+ex.Message);}
        }

        private void CountRadioBrowserClick(string uuid)
        {
            if(String.IsNullOrWhiteSpace(uuid))return;
            BackgroundWorker worker=new BackgroundWorker();
            worker.DoWork+=delegate(object sender,DoWorkEventArgs e){string host;RadioBrowserRequest("/json/url/"+Uri.EscapeDataString(uuid),out host);};
            worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){if(e.Error!=null)AppendLog("Radio Browser click counter error: "+e.Error.GetBaseException().Message);};
            worker.RunWorkerAsync();
        }

        private void ProbeSelectedRadio()
        {
            if(radioProbeWorker!=null && radioProbeWorker.IsBusy){SetRadioStatus("TEST: poprzedni test jeszcze trwa.");return;}
            Uri uri;if(!IsAllowedRadioUrl(radioStreamUrlInput==null?"":radioStreamUrlInput.Text,out uri)){SetRadioStatus("TEST: nieprawidłowy adres streamu.");return;}
            string target=uri.AbsoluteUri;SetRadioStatus("TEST: pobieram nagłówki i próbkę danych...");
            radioProbeWorker=new BackgroundWorker();
            radioProbeWorker.DoWork+=delegate(object sender,DoWorkEventArgs e)
            {
                HttpWebRequest req=(HttpWebRequest)WebRequest.Create(target);
                req.Method="GET";req.Timeout=9000;req.ReadWriteTimeout=7000;req.KeepAlive=false;
                req.AllowAutoRedirect=true;req.MaximumAutomaticRedirections=8;
                req.UserAgent="NaprawaPC Radio Stream Probe/1.0.0.144";req.Accept="audio/*,*/*;q=0.8";
                try{req.AddRange(0,2047);}catch{}
                using(HttpWebResponse response=(HttpWebResponse)req.GetResponse())
                using(Stream stream=response.GetResponseStream())
                {
                    byte[] buffer=new byte[2048];
                    int received=stream==null?0:stream.Read(buffer,0,buffer.Length);
                    if(received<=0)throw new IOException("Serwer odpowiedział, ale nie przesłał danych w próbce audio.");
                    string type=response.ContentType??"niepodany";
                    string finalUrl=response.ResponseUri==null?target:response.ResponseUri.AbsoluteUri;
                    e.Result="HTTP "+(int)response.StatusCode+" "+response.StatusDescription+
                        " | Content-Type: "+type+" | próbka: "+received+" bajtów | URL końcowy: "+finalUrl;
                }
            };
            radioProbeWorker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e)
            {
                if(e.Error!=null){SetRadioStatus("TEST NIEUDANY: "+e.Error.GetBaseException().Message);AppendLog("Radio stream probe failed: "+e.Error.GetBaseException().Message);}
                else{SetRadioStatus("TEST OK — serwer przesłał dane: "+Convert.ToString(e.Result));AppendLog("Radio stream probe OK: "+target+" | "+Convert.ToString(e.Result));}
            };
            radioProbeWorker.RunWorkerAsync();
        }

        private void OpenRadioInVlc()
        {
            Uri uri;if(!IsAllowedRadioUrl(radioStreamUrlInput==null?"":radioStreamUrlInput.Text,out uri)){SetRadioStatus("Wpisz poprawny adres streamu.");return;}
            string[] paths=new string[]{
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"VideoLAN","VLC","vlc.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"VideoLAN","VLC","vlc.exe")
            };
            string vlc="";foreach(string p in paths)if(File.Exists(p)){vlc=p;break;}
            if(String.IsNullOrWhiteSpace(vlc)){MessageBox.Show("Nie wykryto VLC. Możesz zainstalować odtwarzacz ze strony https://www.videolan.org/vlc/ lub otworzyć stronę stacji.","Radio online");return;}
            try{ProcessStartInfo pi=new ProcessStartInfo(vlc,"--no-video --network-caching=2500 \""+uri.AbsoluteUri+"\"");pi.UseShellExecute=true;radioExternalProcess=Process.Start(pi);SetRadioStatus("Uruchomiono strumień w zewnętrznym VLC.");}
            catch(Exception ex){SetRadioStatus("Nie można uruchomić VLC: "+ex.GetBaseException().Message);}
        }

        private void StartRadioPlayback()
        {
            radioFallbackAttempted=false;
            if(radioStreamUrlInput==null)return;
            Uri uri;if(!IsAllowedRadioUrl(radioStreamUrlInput.Text,out uri))
            {SetRadioStatus("BŁĄD: adres musi zaczynać się od http:// lub https://.");return;}
            try
            {
                if(radioWmpPlayer==null)
                {
                    Type wmpType=Type.GetTypeFromProgID("WMPlayer.OCX",false);
                    if(wmpType==null)wmpType=Type.GetTypeFromProgID("WMPlayer.OCX.7",false);
                    if(wmpType==null)
                    {
                        SetRadioStatus("Brak Windows Media Player COM — próbuję otworzyć strumień w VLC.");
                        OpenRadioInVlc();
                        return;
                    }
                    radioWmpPlayer=Activator.CreateInstance(wmpType);
                }
                dynamic player=radioWmpPlayer;
                player.settings.autoStart=true;player.settings.volume=radioVolumeControl==null?65:radioVolumeControl.Value;
                player.settings.mute=false;player.URL=uri.AbsoluteUri;player.controls.play();
                radioPlayStart=DateTime.Now;radioPlayWasStarted=true;radioLastPlayingUrl=uri.AbsoluteUri;
                SetRadioStatus("ŁĄCZENIE: "+(radioStationNameInput==null?uri.Host:radioStationNameInput.Text)+" — oczekiwanie na dźwięk/stan odtwarzacza...");
                if(!String.IsNullOrWhiteSpace(radioSelectedUuid))CountRadioBrowserClick(radioSelectedUuid);
                AppendLog("Radio online: rozpoczęto odtwarzanie "+uri.AbsoluteUri);
            }
            catch(Exception ex)
            {
                radioPlayWasStarted=false;
                SetRadioStatus("NIE MOŻNA URUCHOMIĆ: "+ex.GetBaseException().Message);
                AppendLog("Radio online error: "+ex.GetBaseException().Message);
                MessageBox.Show("Nie udało się uruchomić strumienia w Windows Media Player. Możliwa przyczyna: kodek AAC/HLS nieobsługiwany przez tę wersję odtwarzacza, niedostępny stream albo brak składnika multimedialnego.\r\n\r\nSpróbuj MP3, przycisku W VLC lub strony stacji.\r\n\r\n"+ex.GetBaseException().Message,"Radio online",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        private void PauseRadioPlayback()
        {
            try
            {
                if(radioExternalProcess!=null && !radioExternalProcess.HasExited)
                {SetRadioStatus("VLC działa osobno — pauzę ustaw klawiszem spacji w oknie VLC.");return;}
                if(radioWmpPlayer!=null){dynamic p=radioWmpPlayer;p.controls.pause();SetRadioStatus("PAUZA");}
                else SetRadioStatus("Odtwarzanie nie jest uruchomione.");
            }
            catch(Exception ex){SetRadioStatus("Nie można wstrzymać: "+ex.GetBaseException().Message);}
        }

        private void StopRadioPlayback(bool updateStatus)
        {
            try{if(radioWmpPlayer!=null){dynamic p=radioWmpPlayer;p.controls.stop();}}
            catch(Exception ex){AppendLog("Radio stop error: "+ex.GetBaseException().Message);}
            try{if(radioExternalProcess!=null && !radioExternalProcess.HasExited){radioExternalProcess.Kill();radioExternalProcess=null;}}catch{}
            radioPlayWasStarted=false;radioFallbackAttempted=false;radioLastPlayingUrl="";
            if(updateStatus)SetRadioStatus("ZATRZYMANO");
        }

        private void SetRadioVolume(int value)
        {
            try{if(radioWmpPlayer!=null){dynamic p=radioWmpPlayer;p.settings.volume=value;}}
            catch(Exception ex){AppendLog("Radio volume error: "+ex.GetBaseException().Message);}
        }

        private bool TryRadioFallback()
        {
            if(radioFallbackAttempted || radioStreamUrlInput==null)return false;
            string current=radioStreamUrlInput.Text.Trim();
            string alternative="";
            RadioStation selected=null;
            if(!String.IsNullOrWhiteSpace(radioSelectedUuid))
            {
                foreach(RadioStation s in radioCatalogStations)
                    if(String.Equals(s.Uuid,radioSelectedUuid,StringComparison.OrdinalIgnoreCase)){selected=s;break;}
                if(selected==null)
                    foreach(RadioStation s in radioStations)
                        if(String.Equals(s.Uuid,radioSelectedUuid,StringComparison.OrdinalIgnoreCase)){selected=s;break;}
            }
            if(selected==null && radioStationNameInput!=null)
            {
                foreach(RadioStation s in radioStations)
                    if(String.Equals(s.Name,radioStationNameInput.Text,StringComparison.OrdinalIgnoreCase)){selected=s;break;}
            }
            if(selected!=null)
            {
                if(!String.IsNullOrWhiteSpace(selected.FallbackUrl) && !String.Equals(current,selected.FallbackUrl,StringComparison.OrdinalIgnoreCase))
                    alternative=selected.FallbackUrl;
                else if(!String.IsNullOrWhiteSpace(selected.ResolvedUrl) && !String.Equals(current,selected.ResolvedUrl,StringComparison.OrdinalIgnoreCase))
                    alternative=selected.ResolvedUrl;
                else if(!String.IsNullOrWhiteSpace(selected.Url) && !String.Equals(current,selected.Url,StringComparison.OrdinalIgnoreCase))
                    alternative=selected.Url;
            }
            if(String.IsNullOrWhiteSpace(alternative))return false;
            Uri u;if(!IsAllowedRadioUrl(alternative,out u))return false;
            radioFallbackAttempted=true;
            try
            {
                if(radioWmpPlayer==null)return false;
                dynamic player=radioWmpPlayer;
                try{player.controls.stop();}catch{}
                player.settings.autoStart=true;
                player.settings.volume=radioVolumeControl==null?65:radioVolumeControl.Value;
                player.URL=u.AbsoluteUri;
                player.controls.play();
                radioLastPlayingUrl=u.AbsoluteUri;
                radioPlayStart=DateTime.Now;
                radioPlayWasStarted=true;
                SetRadioStatus("AUTOMATYCZNA PRÓBA ZAPASOWEGO ADRESU: "+u.Host);
                AppendLog("Radio fallback URL: "+u.AbsoluteUri);
                return true;
            }
            catch(Exception ex){SetRadioStatus("Nie udało się uruchomić zapasowego adresu: "+ex.GetBaseException().Message);return false;}
        }

        private void UpdateRadioPlaybackState()
        {
            try
            {
                if(radioWmpPlayer==null || radioStatusLabel==null || radioStatusLabel.IsDisposed)return;
                dynamic p=radioWmpPlayer;int state=Convert.ToInt32(p.playState);
                string value;
                if(state==3)value="ODTWARZANIE — Windows Media Player zgłasza stan Playing.";
                else if(state==6)value="BUFOWANIE — oczekiwanie na dane.";
                else if(state==2)value="PAUZA";
                else if(state==1)
                {
                    if(radioPlayWasStarted && radioPlayStart!=DateTime.MinValue && (DateTime.Now-radioPlayStart).TotalSeconds>12)
                    {
                        if(TryRadioFallback())return;
                        value="STRUMIEŃ ZATRZYMANY — sprawdź dostępność, kodek i adres URL.";
                    }
                    else value="ZATRZYMANO / OCZEKIWANIE";
                }
                else if(state==8)value="STRUMIEŃ ZAKOŃCZONY (MediaEnded).";
                else if(state==10)value="GOTOWY — odtwarzacz oczekuje na media.";
                else if(state==11)value="PONOWNE ŁĄCZENIE ZE STRUMIENIEM...";
                else value="STAN ODTWARZACZA: "+state;
                try
                {
                    int errors=Convert.ToInt32(p.error.errorCount);
                    if(errors>0)
                    {
                        string details="";
                        try{details=Convert.ToString(p.error.item(errors-1).errorDescription);}catch{}
                        if(radioPlayWasStarted && !radioFallbackAttempted && radioPlayStart!=DateTime.MinValue && (DateTime.Now-radioPlayStart).TotalSeconds>4 && TryRadioFallback())return;
                        value="BŁĄD ODTWARZACZA: "+(String.IsNullOrWhiteSpace(details)?"kodek, serwer lub strumień":details);
                    }
                }
                catch{}
                SetRadioStatus(value);
            }
            catch(Exception ex){SetRadioStatus("NIE MOŻNA ODCZYTAĆ STANU ODTWARZACZA: "+ex.GetBaseException().Message);}
        }

        private void SetRadioStatus(string text)
        {
            if(radioStatusLabel!=null && !radioStatusLabel.IsDisposed)radioStatusLabel.Text="STATUS: "+text;
        }

        private void OpenSelectedRadioWebsite()
        {
            RadioStation s=radioWorldResults==null?null:radioWorldResults.SelectedItem as RadioStation;
            if(s==null)s=radioStationSelector==null?null:radioStationSelector.SelectedItem as RadioStation;
            string url=s==null?"https://radio357.pl/":s.Website;
            if(String.IsNullOrWhiteSpace(url))url=String.IsNullOrWhiteSpace(s==null?"":s.Url)?"https://www.radio-browser.info/":s.Url;
            OpenUrl(url);
        }

        private void ReleaseRadioPlayer()
        {
            try
            {
                if(radioWmpPlayer!=null && Marshal.IsComObject(radioWmpPlayer))Marshal.FinalReleaseComObject(radioWmpPlayer);
            }
            catch{}
            radioWmpPlayer=null;
        }

        private bool presentationMode;
        private FormBorderStyle savedBorder;
        private FormWindowState savedState;
        private Rectangle savedBounds;

        private void TogglePresentation()
        {
            if (!presentationMode) {
                savedBorder=FormBorderStyle;
                savedState=WindowState;
                savedBounds=WindowState==FormWindowState.Normal ? Bounds : RestoreBounds;
                Rectangle screen=Screen.FromControl(this).Bounds;
                WindowState=FormWindowState.Normal;
                FormBorderStyle=FormBorderStyle.None;
                Bounds=screen;
            } else {
                FormBorderStyle=savedBorder;
                Bounds=savedBounds;
                WindowState=savedState;
            }
            presentationMode=!presentationMode;
        }

        private readonly List<string> foldedGroups=new List<string>();

        private void FoldGroup(object sender,EventArgs e)
        {
            string group=(string)((Label)sender).Tag;
            if(!foldedGroups.Remove(group))foldedGroups.Add(group);
            FilterNavigation();
            SaveConfig();
        }

        private static void PlayChannel(bool left)
        {
            const int rate=44100;
            using(MemoryStream wave=new MemoryStream())
            using(BinaryWriter writer=new BinaryWriter(wave)){
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36+rate*4);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);writer.Write((short)1);writer.Write((short)2);
                writer.Write(rate);writer.Write(rate*4);writer.Write((short)4);writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(rate*4);
                for(int i=0;i<rate;i++){
                    double fade=Math.Min(1.0,Math.Min(i,rate-1-i)/440.0);
                    short sample=(short)(4200*fade*Math.Sin(2*Math.PI*440*i/rate));
                    writer.Write(left?sample:(short)0);
                    writer.Write(left?(short)0:sample);
                }
                writer.Flush();wave.Position=0;
                using(System.Media.SoundPlayer player=new System.Media.SoundPlayer(wave))player.PlaySync();
            }
        }

        private sealed class Pad202 : Panel {
            public Pad202(){DoubleBuffered=true;SetStyle(ControlStyles.Selectable|ControlStyles.StandardDoubleClick|ControlStyles.StandardClick,true);TabStop=true;}
        }
        private void Pointer202(){
            using(Form w=new Form{Text="Mysz i touchpad",Size=new Size(820,580),MinimumSize=new Size(480,400),Padding=new Padding(14),Font=new Font("Segoe UI",11)}){
                Pad202 pad=new Pad202{Dock=DockStyle.Fill,BackColor=Color.FromArgb(21,34,50),Cursor=Cursors.Cross};
                Label info=new Label{Dock=DockStyle.Top,Height=115};
                FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true};
                Button reset=new Button{AutoSize=true,Text="Wyzeruj"};
                Button pdf=new Button{AutoSize=true,Text="Raport PDF"};
                bar.Controls.Add(reset);bar.Controls.Add(pdf);
                w.Controls.Add(pad);w.Controls.Add(info);w.Controls.Add(bar);
                List<Point> trail=new List<Point>();
                int left=0,right=0,middle=0,side=0,up=0,down=0,twice=0,drags=0;
                bool pressed=false,moved=false;Point start=Point.Empty;
                Action show=delegate{
                    info.Text="Przesuń wskaźnik po polu, klikaj, przeciągaj i przewijaj. Wyniki obejmują zdarzenia przekazane przez Windows."+Environment.NewLine+
                    "Lewy "+left+"    Prawy "+right+"    Środkowy "+middle+"    Boczne "+side+Environment.NewLine+
                    "Dwuklik "+twice+"    Przeciągnięcia "+drags+"    Przewijanie w górę "+up+"    W dół "+down;
                };
                pad.MouseEnter+=delegate{pad.Focus();};
                pad.MouseDown+=delegate(object sender,MouseEventArgs e){
                    pad.Focus();
                    if(e.Button==MouseButtons.Left){left++;pressed=true;moved=false;start=e.Location;}
                    else if(e.Button==MouseButtons.Right)right++;
                    else if(e.Button==MouseButtons.Middle)middle++;
                    else side++;
                    if(e.Clicks==2)twice++;
                    show();
                };
                pad.MouseMove+=delegate(object sender,MouseEventArgs e){
                    if(pressed&&(Math.Abs(start.X-e.X)>=SystemInformation.DragSize.Width||Math.Abs(start.Y-e.Y)>=SystemInformation.DragSize.Height))moved=true;
                    trail.Add(e.Location);if(trail.Count>600)trail.RemoveAt(0);pad.Invalidate();
                };
                pad.MouseUp+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left){if(pressed&&moved)drags++;pressed=false;show();}};
                pad.MouseCaptureChanged+=delegate{if(!pad.Capture)pressed=false;};
                pad.MouseWheel+=delegate(object sender,MouseEventArgs e){if(e.Delta>0)up++;if(e.Delta<0)down++;show();};
                pad.Paint+=delegate(object sender,PaintEventArgs e){
                    for(int x=0;x<pad.Width;x+=40)e.Graphics.DrawLine(Pens.DarkSlateGray,x,0,x,pad.Height);
                    for(int y=0;y<pad.Height;y+=40)e.Graphics.DrawLine(Pens.DarkSlateGray,0,y,pad.Width,y);
                    if(trail.Count>1)using(Pen pen=new Pen(Color.Turquoise,3))e.Graphics.DrawLines(pen,trail.ToArray());
                    if(trail.Count>0){Point p=trail[trail.Count-1];e.Graphics.FillEllipse(Brushes.Gold,p.X-5,p.Y-5,10,10);}
                };
                reset.Click+=delegate{left=right=middle=side=up=down=twice=drags=0;pressed=moved=false;trail.Clear();pad.Invalidate();show();};
                pdf.Click+=delegate{SaveComparison191(DateTime.Now.ToString("g")+Environment.NewLine+info.Text,"Mysz i touchpad");};
                show();w.ShowDialog(this);
            }
        }
        private void TestMediaDevices()
        {
            using(Form view=new Form()){
                view.Text="Kamera, mikrofon i głośniki";
                view.Size=new Size(640,420);
                FlowLayoutPanel panel=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(14),AutoScroll=true,FlowDirection=FlowDirection.TopDown,WrapContents=false};
                view.Controls.Add(panel);
                panel.Controls.Add(new Label{Width=550,Height=68,Text="Sprawdź obraz w aplikacji Aparat. W ustawieniach dźwięku wybierz mikrofon i obserwuj wskaźnik podczas mówienia. Ustaw niską głośność i odsłuchaj osobno oba kanały."});
                string[] names={"Kamera","Mikrofon","Lewy głośnik","Prawy głośnik"};
                ComboBox[] results=new ComboBox[4];
                for(int i=0;i<names.Length;i++){
                    int index=i;
                    FlowLayoutPanel row=new FlowLayoutPanel{AutoSize=true};
                    Button test=new Button{Width=250,Height=34,Text=names[i]};
                    test.Click+=delegate{
                        try{
                            if(index==0)Process.Start("microsoft.windows.camera:");
                            else if(index==1)Process.Start("ms-settings:sound");
                            else PlayChannel(index==2);
                        }catch(Exception error){MessageBox.Show(view,error.Message,"Test urządzenia");}
                    };
                    results[i]=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=200};
                    results[i].Items.AddRange(new string[]{"Nie sprawdzono","Działa","Usterka","Brak urządzenia"});
                    results[i].SelectedIndex=0;
                    row.Controls.Add(test);row.Controls.Add(results[i]);panel.Controls.Add(row);
                }
                Button save=new Button{Text="Zapisz ocenę w dzienniku",AutoSize=true};
                save.Click+=delegate{
                    StringBuilder report=new StringBuilder("Test multimediów • ocena serwisanta");
                    for(int i=0;i<names.Length;i++)report.Append(" | "+names[i]+" — "+results[i].Text);
                    AppendLog(report.ToString());view.Close();
                };
                Button mediaPdf=new Button{AutoSize=true,Text="Raport PDF z oceną ręczną"};
                mediaPdf.Click+=delegate{
                    StringBuilder lines=new StringBuilder(DateTime.Now.ToString("g")+" • ocena ręczna"+Environment.NewLine);
                    for(int i=0;i<names.Length;i++)lines.AppendLine(names[i]+" — "+results[i].Text);
                    SaveComparison191(lines.ToString(),"Kamera, mikrofon i głośniki");
                };
                Button audioSettings=new Button{AutoSize=true,Text="Urządzenia odtwarzania i nagrywania"};
                audioSettings.Click+=delegate{try{Process.Start(System.IO.Path.Combine(Environment.SystemDirectory,"control.exe"),"mmsys.cpl");}catch(Exception ex){MessageBox.Show(ex.Message);}};
                panel.Controls.Add(audioSettings);panel.Controls.Add(mediaPdf);
                panel.Controls.Add(save);view.ShowDialog(this);
            }
        }

        private Dictionary<string,string> ReadUsbDevices()
        {
            Dictionary<string,string> found=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            using(ManagementObjectSearcher query=CreateTimedWmiSearcher(@"root\CIMV2","SELECT DeviceID,Name,ConfigManagerErrorCode FROM Win32_PnPEntity",6))
            using(ManagementObjectCollection devices=query.Get()){
                foreach(ManagementObject device in devices){
                    string id=Convert.ToString(device["DeviceID"]);
                    if(!id.StartsWith("USB\\",StringComparison.OrdinalIgnoreCase))continue;
                    found[id]=Convert.ToString(device["Name"])+" • kod PnP "+Convert.ToString(device["ConfigManagerErrorCode"]);
                }
            }
            return found;
        }

        private void TestUsbConnection()
        {
            using(Form view=new Form()){
                view.Text="USB • porównanie urządzeń wykrytych przez Windows";
                view.Size=new Size(800,520);
                Label help=new Label{Dock=DockStyle.Top,Height=56,Text="Odłącz urządzenie testowe i zapisz stan początkowy. Podłącz je do badanego portu, poczekaj na wykrycie i porównaj. Zmiana listy potwierdza wykrycie urządzenia. Prędkość nośnika sprawdzisz osobnym pomiarem transferu."};
                TextBox output=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical};
                FlowLayoutPanel actions=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
                Button first=new Button{Text="Zapisz stan początkowy",AutoSize=true};
                Button compare=new Button{Text="Porównaj po podłączeniu",AutoSize=true,Enabled=false};
                actions.Controls.Add(first);actions.Controls.Add(compare);
                view.Controls.Add(output);view.Controls.Add(actions);view.Controls.Add(help);
                StringBuilder usbHistory=new StringBuilder();

                Dictionary<string,string> baseline=null,previous202=null;
                EventHandler scan=delegate(object sender,EventArgs e){
                    bool reset=sender==first;
                    first.Enabled=compare.Enabled=false;
                    BackgroundWorker reader=new BackgroundWorker();
                    reader.DoWork+=delegate(object source,DoWorkEventArgs work){work.Result=ReadUsbDevices();};
                    reader.RunWorkerCompleted+=delegate(object source,RunWorkerCompletedEventArgs done){
                        reader.Dispose();if(view.IsDisposed)return;
                        first.Enabled=true;compare.Enabled=baseline!=null;
                        if(done.Error!=null){output.Text=done.Error.Message;return;}
                        Dictionary<string,string> current=(Dictionary<string,string>)done.Result;
                        StringBuilder report=new StringBuilder();
                        if(reset){
                            baseline=current;compare.Enabled=true;
                            report.AppendLine("Urządzenia USB w stanie początkowym: "+current.Count);
                            foreach(string name in current.Values)report.AppendLine(name);
                        }else{
                            foreach(string key in current.Keys){
                                if(!baseline.ContainsKey(key))report.AppendLine("Dodano: "+current[key]);
                                else if(current[key]!=baseline[key])report.AppendLine("Zmiana: "+current[key]);
                            }
                            foreach(string key in baseline.Keys)if(!current.ContainsKey(key))report.AppendLine("Odłączono: "+baseline[key]);
                            if(report.Length==0)report.AppendLine("Windows nie zgłosił zmian na liście USB.");
                            if(sender==compare)AppendLog("Porównanie USB • "+report.ToString());
                        }
                        StringBuilder changes=new StringBuilder();
                        if(previous202!=null&&!reset){
                            foreach(string id in current.Keys){
                                if(!previous202.ContainsKey(id))changes.AppendLine("Podłączono • "+current[id]);
                                else if(previous202[id]!=current[id])changes.AppendLine("Zmiana • "+current[id]);
                            }
                            foreach(string id in previous202.Keys)if(!current.ContainsKey(id))changes.AppendLine("Odłączono • "+previous202[id]);
                        }
                        previous202=current;
                        if(reset||sender==compare||changes.Length>0){
                            string entry=DateTime.Now.ToString("G")+Environment.NewLine+(reset||sender==compare?report.ToString():changes.ToString())+(sender==compare&&changes.Length>0?"Od poprzedniego odczytu:"+Environment.NewLine+changes.ToString():"");
                            usbHistory.AppendLine(entry);
                            output.Text=entry;
                        }else output.Text="Ostatni odczyt "+DateTime.Now.ToString("T")+" • bez zmian od poprzedniego odczytu."+Environment.NewLine+usbHistory.ToString();
                    };
                    reader.RunWorkerAsync();
                };
                Button usbPdf=new Button{AutoSize=true,Text="Historia PDF"};
                usbPdf.Click+=delegate{if(usbHistory.Length>0)SaveComparison191(usbHistory.ToString(),"Historia wykrywania USB");else MessageBox.Show("Najpierw wykonaj odczyt.");};
                CheckBox watch=new CheckBox{Text="Śledź zmiany co 4 s",AutoSize=true};
                actions.Controls.Add(watch);actions.Controls.Add(usbPdf);
                first.Click+=scan;compare.Click+=scan;
                using(var timer=new System.Windows.Forms.Timer{Interval=4000}){
                    timer.Tick+=delegate{if(watch.Checked&&first.Enabled)scan(baseline==null?(object)first:watch,EventArgs.Empty);};
                    timer.Start();view.ShowDialog(this);
                }
            }
        }

        private int tilePoints=11;
        private readonly List<string> tileOrder=new List<string>();
        private readonly List<PremiumButton> dashboardTiles=new List<PremiumButton>();

        private void SwapTiles(int source,int target)
        {
            string id=tileOrder[source];
            tileOrder[source]=tileOrder[target];
            tileOrder[target]=id;
            PremiumButton first=dashboardTiles[source],second=dashboardTiles[target];
            string caption=first.Text;first.Text=second.Text;second.Text=caption;
            Image icon=first.Image;first.Image=second.Image;second.Image=icon;
            first.Tag=tileOrder[source];second.Tag=tileOrder[target];
            SaveConfig();
        }

        private void ConfigureTile(PremiumButton tile,int position)
        {
            Color[] shades={Color.FromArgb(27,87,115),Color.FromArgb(19,97,87),Color.FromArgb(80,63,136),
                Color.FromArgb(48,79,139),Color.FromArgb(115,62,99),Color.FromArgb(123,75,39),
                Color.FromArgb(40,95,107),Color.FromArgb(75,79,104),Color.FromArgb(102,57,75)};
            tile.TileColor=shades[position];
            tile.Tag=tileOrder[position];
            if(tile.Image!=null)tile.Image.Dispose();
            tile.Image=NavIconRenderer.Create((string)tile.Tag,Color.White,32,false);
            tile.Font=new Font("Segoe UI",tilePoints,FontStyle.Bold);
            dashboardTiles.Add(tile);
            ContextMenuStrip menu=new ContextMenuStrip();
            for(int i=0;i<9;i++){
                int target=i;
                if(i!=position)menu.Items.Add("Zamień z pozycją "+(i+1),null,delegate{SwapTiles(position,target);});
            }
            tile.ContextMenuStrip=menu;
            tile.Disposed+=delegate{menu.Dispose();};
        }

        private sealed class BackupMatch
        {
            public string Folder,Date;
            public RestoreFile File;
            public override string ToString(){
                return Date+"   |   "+File.Size.ToString("N0")+" B   |   "+File.Target+"   |   "+Folder;
            }
        }

        private void BrowseBackupFiles()
        {
            using(Form view=new Form()){
                view.Text="Pliki i wersje w kopiach zapasowych";
                view.Size=new Size(1100,680);
                view.MinimumSize=new Size(760,480);
                HashSet<string> folders=new HashSet<string>(restoreFolders,StringComparer.OrdinalIgnoreCase);
                if(restorePathBox.Text.Trim().Length>0)folders.Add(restorePathBox.Text.Trim());
                FlowLayoutPanel actions=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
                TextBox query=new TextBox{Width=240};
                Button add=new Button{Text="Dodaj folder kopii",AutoSize=true};
                Button search=new Button{Text="Szukaj",AutoSize=true};
                Button versions=new Button{Text="Wersje tego pliku",AutoSize=true,Enabled=false};
                Button use=new Button{Text="Wybierz kopię",AutoSize=true,Enabled=false};
                actions.Controls.AddRange(new Control[]{query,add,search,versions,use});
                Label status=new Label{Dock=DockStyle.Top,Height=45,AutoEllipsis=true};
                status.Text="Wpisz fragment nazwy lub ścieżki. Zakres obejmuje bieżącą i ostatnie kopie ("+folders.Count+"). Możesz dodać kolejne foldery z Backup.xml.";
                SplitContainer split=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Horizontal};
                ListBox list=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true};
                PictureBox image=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom};
                TextBox text=new TextBox{Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Both};
                split.Panel1.Controls.Add(list);split.Panel2.Controls.Add(image);split.Panel2.Controls.Add(text);
                view.Controls.Add(split);view.Controls.Add(status);view.Controls.Add(actions);
                view.AcceptButton=search;
                List<BackupMatch> matches=new List<BackupMatch>();
                Action clearImage=delegate{
                    Image previous=image.Image;image.Image=null;if(previous!=null)previous.Dispose();
                };
                view.FormClosing+=delegate{clearImage();};
                list.SelectedIndexChanged+=delegate{
                    clearImage();text.Visible=true;text.BringToFront();text.Clear();
                    BackupMatch selected=list.SelectedItem as BackupMatch;
                    versions.Enabled=use.Enabled=selected!=null;
                    if(selected==null)return;
                    string path=selected.File.Source;
                    try{
                        string ext=Path.GetExtension(path).ToLowerInvariant();
                        if(ext==".jpg" || ext==".jpeg" || ext==".png" || ext==".bmp"){
                            if(new FileInfo(path).Length>32L*1024*1024)throw new IOException("Zdjęcie przekracza limit podglądu 32 MiB.");
                            using(Image original=Image.FromFile(path)){
                                if((long)original.Width*original.Height>40000000)throw new IOException("Za duża rozdzielczość podglądu.");
                                image.Image=new Bitmap(original);
                            }
                            text.Visible=false;image.BringToFront();
                        }else if(ext==".txt" || ext==".csv" || ext==".log" || ext==".md"){
                            using(StreamReader reader=new StreamReader(path,true)){
                                char[] buffer=new char[65536];
                                int count=reader.ReadBlock(buffer,0,buffer.Length);
                                text.Text=new string(buffer,0,count)+(reader.Peek()>=0?Environment.NewLine+"[… dalszy tekst pominięto]":"");
                            }
                        }else text.Text="Brak podglądu tego formatu."+Environment.NewLine+path;
                    }catch(Exception error){text.Text="Podgląd niedostępny. "+error.Message;}
                };
                add.Click+=delegate{
                    using(FolderBrowserDialog picker=new FolderBrowserDialog()){
                        if(picker.ShowDialog(view)!=DialogResult.OK)return;
                        if(!File.Exists(Path.Combine(picker.SelectedPath,"Backup.xml"))){status.Text="Wskaż folder zawierający Backup.xml.";return;}
                        folders.Add(picker.SelectedPath);status.Text="Folderów do przeszukania: "+folders.Count+". Kliknij Szukaj.";
                    }
                };
                search.Click+=delegate{
                    string term=query.Text.Trim();
                    if(folders.Count==0){status.Text="Dodaj folder kopii.";return;}
                    if(term.Length==0){status.Text="Wpisz fragment nazwy lub ścieżki.";return;}
                    search.Enabled=add.Enabled=query.Enabled=false;
                    list.Items.Clear();matches.Clear();clearImage();text.Clear();versions.Enabled=use.Enabled=false;
                    status.Text="Przeszukiwanie kopii…";
                    List<string> problems=new List<string>();
                    BackgroundWorker scan=new BackgroundWorker();
                    scan.DoWork+=delegate{
                        foreach(string folder in folders){
                            try{
                                RestoreJob job=new RestoreJob();
                                job.Manifest=Path.GetFullPath(Path.Combine(folder,"Backup.xml"));job.Original=true;
                                RestoreInspection result=InspectBackupFiles(job,false);
                                problems.AddRange(result.Problems);
                                foreach(RestoreFile file in result.Files)
                                    if(file.Target.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0)
                                        matches.Add(new BackupMatch{Folder=folder,Date=result.BackupDate,File=file});
                            }catch(Exception error){problems.Add(folder+" • "+error.Message);}
                        }
                        matches.Sort(delegate(BackupMatch a,BackupMatch b){return String.CompareOrdinal(b.Date,a.Date);});
                    };
                    scan.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                        scan.Dispose();if(view.IsDisposed)return;
                        search.Enabled=add.Enabled=query.Enabled=true;
                        if(e.Error!=null){status.Text=e.Error.Message;return;}
                        list.BeginUpdate();
                        try{foreach(BackupMatch match in matches)list.Items.Add(match);}finally{list.EndUpdate();}
                        status.Text="Wyniki: "+matches.Count+"   •   foldery: "+folders.Count+"   •   problemy: "+problems.Count+
                            (problems.Count>0?"   •   "+problems[0]:"");
                    };
                    scan.RunWorkerAsync();
                };
                versions.Click+=delegate{
                    BackupMatch selected=list.SelectedItem as BackupMatch;if(selected==null)return;
                    list.Items.Clear();
                    foreach(BackupMatch match in matches)
                        if(String.Equals(selected.File.Target,match.File.Target,StringComparison.OrdinalIgnoreCase))list.Items.Add(match);
                    list.SelectedItem=selected;
                    status.Text="Kopie tej samej ścieżki: "+list.Items.Count+". Wybierz wpis do podglądu. Kliknij Szukaj, aby wrócić.";
                };
                use.Click+=delegate{if(list.SelectedItem!=null)view.DialogResult=DialogResult.OK;};
                if(view.ShowDialog(this)==DialogResult.OK){
                    BackupMatch selected=(BackupMatch)list.SelectedItem;
                    restorePathBox.Text=selected.Folder;InspectRestore(false);
                }
            }
        }

        private void FindBackupFolders()
        {
            using(Form dialog=new Form()){
                dialog.Text="Kopie na dyskach USB, lokalnych i sieciowych";
                dialog.Size=new Size(830,470);
                ListBox found=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true};
                Label status=new Label{Dock=DockStyle.Top,Height=55};
                FlowLayoutPanel actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true};
                Button browse=new Button{Text="Przeszukaj inny folder lub NAS",AutoSize=true};
                Button use=new Button{Text="Wybierz i pokaż podgląd",AutoSize=true,Enabled=false};
                actions.Controls.Add(browse);actions.Controls.Add(use);
                dialog.Controls.Add(found);dialog.Controls.Add(status);dialog.Controls.Add(actions);
                found.SelectedIndexChanged+=delegate{use.Enabled=found.SelectedIndex>=0;};
                use.Click+=delegate{dialog.DialogResult=DialogResult.OK;};
                List<string> remembered=new List<string>(restoreFolders);
                Action<string> scan=delegate(string selected){
                    browse.Enabled=false;status.Text="Szukam Backup.xml w katalogach głównych i ich bezpośrednich podfolderach…";
                    BackgroundWorker worker=new BackgroundWorker();
                    HashSet<string> matches=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    int unavailable=0;
                    worker.DoWork+=delegate{
                        HashSet<string> roots=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        if(selected!=null)roots.Add(selected);
                        else{
                            foreach(DriveInfo drive in DriveInfo.GetDrives())
                                if(drive.DriveType==DriveType.Fixed || drive.DriveType==DriveType.Network || drive.DriveType==DriveType.Removable)roots.Add(drive.Name);
                            foreach(string folder in remembered){
                                if(File.Exists(Path.Combine(folder,"Backup.xml")))matches.Add(folder);
                                string parent=Path.GetDirectoryName(folder);
                                if(!String.IsNullOrEmpty(parent))roots.Add(parent);
                            }
                        }
                        foreach(string root in roots){
                            try{
                                if(File.Exists(Path.Combine(root,"Backup.xml")))matches.Add(root);
                                foreach(string child in Directory.EnumerateDirectories(root))
                                    if(File.Exists(Path.Combine(child,"Backup.xml")))matches.Add(child);
                            }catch(IOException){unavailable++;}catch(UnauthorizedAccessException){unavailable++;}
                        }
                    };
                    worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                        worker.Dispose();if(dialog.IsDisposed)return;
                        browse.Enabled=true;
                        if(e.Error!=null){status.Text=e.Error.Message;return;}
                        foreach(string path in matches)if(!found.Items.Contains(path))found.Items.Add(path);
                        status.Text="Folderów z Backup.xml: "+found.Items.Count+". Niedostępne katalogi w ostatnim skanie: "+unavailable+
                            ". Dla głębiej zapisanych kopii wskaż ich folder nadrzędny.";
                        if(found.Items.Count>0 && found.SelectedIndex<0)found.SelectedIndex=0;
                    };
                    worker.RunWorkerAsync();
                };
                browse.Click+=delegate{
                    using(FolderBrowserDialog picker=new FolderBrowserDialog()){
                        if(picker.ShowDialog(dialog)==DialogResult.OK)scan(picker.SelectedPath);
                    }
                };
                dialog.Shown+=delegate{scan(null);};
                if(dialog.ShowDialog(this)==DialogResult.OK && found.SelectedItem!=null){
                    restorePathBox.Text=found.SelectedItem.ToString();InspectRestore(false);
                }
            }
        }

        private void LaptopInspection(){
            var window=new Form{Text="Przegląd laptopa",Size=new Size(940,620),MinimumSize=new Size(540,420),StartPosition=FormStartPosition.CenterParent,Font=new Font("Segoe UI",10)};
            {
                var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,WrapContents=true,Padding=new Padding(8)};
                var launch=new Button{Text="Otwórz wybrany test",AutoSize=true};
                var refresh=new Button{Text="Odczytaj zasilanie",AutoSize=true};
                var save=new Button{Text="Zapisz TXT",AutoSize=true};
                var pdf=new Button{Text="Zapisz PDF",AutoSize=true};
                var draft=new Button{Text="Zapisz przegląd",AutoSize=true};
                var resume=new Button{Text="Wznów z pliku",AutoSize=true};
                bar.Controls.AddRange(new Control[]{launch,refresh,draft,resume,save,pdf});
                var grid=new DataGridView{Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
                grid.Columns.Add("component","Podzespół");grid.Columns[0].ReadOnly=true;
                var outcome=new DataGridViewComboBoxColumn{HeaderText="Wynik oględzin",Name="outcome"};
                string[] states={"Do sprawdzenia","Sprawny","Wykryto problem","Brak wyposażenia"};
                outcome.Items.AddRange(states);grid.Columns.Add(outcome);
                grid.Columns.Add("remarks","Uwagi");grid.Columns[2].FillWeight=170;
                foreach(DataGridViewColumn column in grid.Columns)column.SortMode=DataGridViewColumnSortMode.NotSortable;
                string[] names={"Bateria","Matryca","Klawiatura","Touchpad","Kamera, mikrofon i głośniki","Porty USB"};
                System.Action[] tests={BatteryHistory203,TestPanelColors,TestLocalKeys,Pointer202,TestMediaDevices,TestUsbConnection};
                foreach(string name in names)grid.Rows.Add(name,states[0],"");
                var power=new Label{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(10)};
                var footer=new Label{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(10),Text="Wybierz wiersz, wykonaj test, a następnie ustaw wynik. Raport obejmuje bieżącą sesję."};
                window.Controls.Add(grid);window.Controls.Add(power);window.Controls.Add(bar);window.Controls.Add(footer);
                System.Action poll=delegate{
                    try{
                        PowerStatus p=SystemInformation.PowerStatus;
                        string line=p.PowerLineStatus==PowerLineStatus.Online?"sieciowe":p.PowerLineStatus==PowerLineStatus.Offline?"bateryjne":"brak odczytu";
                        string charge="brak odczytu";
                        if(p.BatteryChargeStatus==BatteryChargeStatus.NoSystemBattery)charge="brak baterii";
                        else if(p.BatteryLifePercent>=0&&p.BatteryLifePercent<=1)charge=(p.BatteryLifePercent*100).ToString("F0")+"%";
                        power.Text=DateTime.Now.ToString("T")+" • Zasilanie "+line+" • Bateria "+charge;
                    }catch(Exception ex){power.Text="Odczyt zasilania niedostępny • "+ex.Message;}
                };
                poll();refresh.Click+=delegate{poll();};
                launch.Click+=delegate{
                    if(grid.CurrentRow==null)return;
                    grid.EndEdit();int index=grid.CurrentRow.Index;
                    try{tests[index]();}catch(Exception ex){MessageBox.Show(window,ex.Message);}
                };
                Func<string> report=delegate{
                    grid.EndEdit();
                    var body=new StringBuilder();int checkedCount=0,problems=0;
                    body.AppendLine("Przegląd laptopa • "+DateTime.Now.ToString("G")).AppendLine(power.Text);
                    foreach(DataGridViewRow row in grid.Rows){
                        string state=Convert.ToString(row.Cells[1].Value);
                        if(state==states[1]||state==states[2])checkedCount++;
                        if(state==states[2])problems++;
                        body.AppendLine().AppendLine(row.Cells[0].Value+" • "+state);
                        string note=Convert.ToString(row.Cells[2].Value).Trim();if(note.Length>0)body.AppendLine(note);
                    }
                    body.AppendLine().AppendLine("Sprawdzone podzespoły • "+checkedCount+" z "+names.Length+"   Problemy • "+problems);
                    return body.ToString();
                };
                const string draftHeader="KCS-LAPTOP-1";
                const string draftFilter="Przegląd laptopa (*.kcs)|*.kcs";
                Func<string[]> snapshot=delegate{
                    var lines=new List<string>();
                    lines.Add(draftHeader);
                    foreach(DataGridViewRow row in grid.Rows){
                        lines.Add(Convert.ToString(row.Cells[1].Value));
                        lines.Add(Convert.ToBase64String(Encoding.UTF8.GetBytes(Convert.ToString(row.Cells[2].Value))));
                    }
                    return lines.ToArray();
                };
                string[] baseline=snapshot();
                Func<bool> saveDraft=delegate{
                    if(!grid.EndEdit())return false;
                    using(var d=new SaveFileDialog{Filter=draftFilter,DefaultExt="kcs",FileName="Laptop_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".kcs"}){
                        if(d.ShowDialog(window)!=DialogResult.OK)return false;
                        string temporary=null;
                        try{
                            temporary=d.FileName+"."+Guid.NewGuid().ToString("N")+".tmp";
                            string[] lines=snapshot();
                            File.WriteAllLines(temporary,lines,Encoding.UTF8);
                            if(File.Exists(d.FileName))File.Replace(temporary,d.FileName,null);
                            else File.Move(temporary,d.FileName);
                            baseline=lines;
                            footer.Text="Zapisano przegląd • "+Path.GetFileName(d.FileName);
                            return true;
                        }catch(Exception ex){MessageBox.Show(window,ex.Message);return false;}
                        finally{try{if(temporary!=null)File.Delete(temporary);}catch(IOException){}}
                    }
                };
                draft.Click+=delegate{saveDraft();};
                Func<bool> allowLeaving=delegate{
                    if(!grid.EndEdit())return false;
                    if(System.Linq.Enumerable.SequenceEqual(baseline,snapshot()))return true;
                    DialogResult choice=MessageBox.Show(window,"Zapisać zmiany w przeglądzie laptopa?","Niezapisane zmiany",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button1);
                    return choice==DialogResult.No||(choice==DialogResult.Yes&&saveDraft());
                };
                window.FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!e.Cancel&&!allowLeaving())e.Cancel=true;};
                Func<string,string[]> readInspection=delegate(string path){
                    var strictUtf8=new UTF8Encoding(false,true);
                    string[] lines=File.ReadAllLines(path,strictUtf8);
                    if(lines.Length!=1+2*names.Length||lines[0]!=draftHeader)throw new FormatException("Nieprawidłowy format przeglądu.");
                    for(int i=0;i<names.Length;i++){
                        if(Array.IndexOf(states,lines[1+2*i])<0)throw new FormatException("Nieznany wynik dla podzespołu "+names[i]+".");
                        lines[2+2*i]=strictUtf8.GetString(Convert.FromBase64String(lines[2+2*i]));
                    }
                    return lines;
                };
                var compare=new Button{Text="Porównaj przeglądy",AutoSize=true};
                bar.Controls.Add(compare);
                compare.Click+=delegate{
                    using(var d=new OpenFileDialog{Filter=draftFilter,Title="Wybierz wcześniejszy przegląd"}){
                        try{
                            if(d.ShowDialog(window)!=DialogResult.OK)return;
                            string first=d.FileName;
                            string[] before=readInspection(first);
                            d.FileName="";d.Title="Wybierz późniejszy przegląd";
                            if(d.ShowDialog(window)!=DialogResult.OK)return;
                            string[] after=readInspection(d.FileName);
                            var result=new StringBuilder();
                            result.AppendLine(Path.GetFileName(first)+" → "+Path.GetFileName(d.FileName));
                            int changes=0;
                            for(int i=0;i<names.Length;i++){
                                int k=1+2*i;
                                if(before[k]==after[k]&&before[k+1]==after[k+1])continue;
                                changes++;
                                result.AppendLine().AppendLine(names[i]).AppendLine(before[k]+" → "+after[k]);
                                if(before[k+1]!=after[k+1]){
                                    result.AppendLine("Uwagi przed: "+before[k+1]);
                                    result.AppendLine("Uwagi po: "+after[k+1]);
                                }
                            }
                            if(changes==0)result.AppendLine("Wyniki i uwagi są identyczne.");
                            result.AppendLine().AppendLine("Podzespoły ze zmianami: "+changes+" z "+names.Length);
                            string comparison=result.ToString();
                            using(var view=new Form{Text="Porównanie przeglądów",Size=new Size(700,470),StartPosition=FormStartPosition.CenterParent}){
                                view.Controls.Add(new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Text=comparison});
                                var actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(6)};
                                var exportText=new Button{Text="Zapisz TXT",AutoSize=true};
                                var exportPdf=new Button{Text="Zapisz PDF",AutoSize=true};
                                actions.Controls.AddRange(new Control[]{exportText,exportPdf});
                                view.Controls.Add(actions);
                                exportText.Click+=delegate{
                                    using(var picker=new SaveFileDialog{Filter="Raport TXT|*.txt",FileName="Porownanie_laptopa_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                                        if(picker.ShowDialog(view)!=DialogResult.OK)return;
                                        try{SaveDiagnosticText(picker.FileName,comparison);}
                                        catch(Exception ex){MessageBox.Show(view,ex.Message);}
                                    }
                                };
                                exportPdf.Click+=delegate{SaveComparison191(comparison,"Porównanie przeglądów laptopa");};
                                view.ShowDialog(window);
                            }
                        }catch(Exception ex){MessageBox.Show(window,ex.Message);}
                    }
                };
                resume.Click+=delegate{
                    using(var d=new OpenFileDialog{Filter=draftFilter}){
                        if(d.ShowDialog(window)!=DialogResult.OK)return;
                        try{
                            string[] lines=readInspection(d.FileName);
                            if(!allowLeaving())return;
                            for(int i=0;i<names.Length;i++){
                                grid.Rows[i].Cells[1].Value=lines[1+2*i];
                                grid.Rows[i].Cells[2].Value=lines[2+2*i];
                            }
                            baseline=snapshot();
                            poll();
                            footer.Text="Wznowiono przegląd • "+Path.GetFileName(d.FileName);
                        }catch(Exception ex){MessageBox.Show(window,ex.Message);}
                    }
                };
                pdf.Click+=delegate{SaveComparison191(report(),"Przegląd laptopa");};
                save.Click+=delegate{
                    using(var d=new SaveFileDialog{Filter="Raport TXT|*.txt",FileName="Laptop_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                        if(d.ShowDialog(window)!=DialogResult.OK)return;
                        try{SaveDiagnosticText(d.FileName,report());footer.Text="Zapisano • "+d.FileName;}
                        catch(Exception ex){MessageBox.Show(window,ex.Message);}
                    }
                };
                window.Show(this);
            }
        }
        private void ShowBenchMenu(Control anchor)
        {
            ContextMenuStrip menu=new ContextMenuStrip();
            ToolStripMenuItem sizes=new ToolStripMenuItem("Rozmiar napisów kafelków");
            foreach(int size in new int[]{9,11,13,15}){
                int points=size;
                ToolStripMenuItem choice=new ToolStripMenuItem(points+" pkt");
                choice.Checked=points==tilePoints;
                choice.Click+=delegate{
                    tilePoints=points;
                    foreach(PremiumButton tile in dashboardTiles)if(!tile.IsDisposed){
                        Font previous=tile.Font;
                        tile.Font=new Font("Segoe UI",points,FontStyle.Bold);
                        previous.Dispose();
                    }
                    SaveConfig();
                };
                sizes.DropDownItems.Add(choice);
            }
            menu.Items.Add(sizes);
            menu.Items.Add("Porównaj temperatury z dwóch CSV",null,delegate{CompareHeat191();});
            menu.Items.Add("Przed naprawą • zapisz sprzęt",null,delegate{CompareWorkshop190(true);});
            menu.Items.Add("Po naprawie • porównaj sprzęt",null,delegate{CompareWorkshop190(false);});
            menu.Items.Add("Porównaj dwa skany",null,delegate{Compare205();});
            menu.Items.Insert(0,new ToolStripMenuItem("Kontrola Windows • rozruch, sterowniki i usługi",null,delegate{CheckWindow211();}));
            menu.Items.Insert(0,new ToolStripMenuItem("Spowolnienia i awarie Windows",null,delegate{Review210();}));
            menu.Items.Insert(0,new ToolStripMenuItem("Wykresy CPU, RAM i temperatur",null,delegate{Live213();}));
            menu.Items.Insert(0,new ToolStripMenuItem("Skala stron 100–200%",null,delegate{Zoom217();}));
            menu.Items.Insert(0,new ToolStripMenuItem("Grafika 3D, FPS i pamięć tekstur",null,delegate{Graphics220();}));
            menu.Items.Insert(0,new ToolStripMenuItem("Testy CPU, RAM i Direct3D",null,delegate{Lab217(0);}));
            menu.Items.Insert(0,new ToolStripMenuItem("Internet, router i NAS",null,delegate{Lab217(3);}));
            menu.Items.Insert(0,new ToolStripMenuItem("Kontrola i naprawa Windows",null,delegate{Lab217(5);}));
            menu.Items.Add("Monitor stabilności połączenia",null,delegate{NetworkWatch208();});
            menu.Items.Insert(0,new ToolStripMenuItem("Przegląd laptopa",null,delegate{LaptopInspection();}));
            menu.Items.Add("Bateria • pojemność i historia",null,delegate{Power209("batteryreport");});
            menu.Items.Add("Uśpienie • diagnostyka systemu",null,delegate{Power209("systemsleepdiagnostics");});
            menu.Items.Add("Modern Standby • zużycie energii",null,delegate{Power209("sleepstudy");});
            menu.Items.Add("Porównaj liczniki dysków",null,delegate{CompareDisk208();});
            menu.Items.Add("Historia stanu dysków",null,delegate{Tools207(true);});
            menu.Items.Add("Sieć, router i NAS",null,delegate{Tools207(false);});
            menu.Items.Add("Duplikaty plików • SHA-256",null,delegate{Duplicates206();});
            menu.Items.Add("Analizuj rozmiary folderów",null,delegate{Space204();});
            menu.Items.Add("Przegląd kondycji komputera",null,delegate{Scan204();});
            menu.Items.Add("Dyski i wolne miejsce",null,delegate{VolumeView201();});
            menu.Items.Add("Przegląd sprzętu",null,delegate{ShowDiagnostic200();});
            menu.Items.Add("Temperatury i alarmy",null,delegate{ShowThermalMonitor();});
            menu.Items.Add("Wykresy obciążenia",null,delegate{ShowLiveCharts();});
            menu.Items.Add("Kamera, mikrofon i głośniki",null,delegate{TestMediaDevices();});
            menu.Items.Add("Sprawdź podłączenie USB",null,delegate{TestUsbConnection();});
            menu.Items.Add("Test matrycy",null,delegate{TestPanelColors();});
            menu.Items.Add("Mysz i touchpad",null,delegate{Pointer202();});
            menu.Items.Add("Test klawiatury",null,delegate{TestLocalKeys();});
            menu.Items.Add("Historia kondycji baterii",null,delegate{BatteryHistory203();});
            menu.Items.Add("Raport baterii",null,delegate{CreateBatteryReport();});
            menu.Items.Add("Zajętość dysków",null,delegate{ShowVolumeBars();});
            menu.Items.Add("Biblioteka usterek",null,delegate{BrowseFaults();});
            menu.Items.Add("Pomiar transferu dysku lub NAS",null,delegate{MeasureFolderTransfer();});
            menu.Items.Add("Pełny ekran (F11)",null,delegate{TogglePresentation();});
            menu.Items.Add("Historia zmian",null,delegate{
                MessageBox.Show(this,"FIX237 • Przegląd laptopa i raport z testów.","Historia zmian");
            });
            menu.Closed+=delegate{BeginInvoke(new Action(menu.Dispose));};
            menu.Show(anchor,0,anchor.Height);
        }

        private void VolumeView201(){
            Form w=new Form{Text="Dyski i wolne miejsce",Size=new Size(780,620),MinimumSize=new Size(460,360),Padding=new Padding(14),Font=new Font("Segoe UI",10)};
            Panel list=new Panel{Dock=DockStyle.Fill,AutoScroll=true};
            FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            Button refresh=new Button{Text="Odśwież",AutoSize=true};
            Button pdf=new Button{Text="Raport PDF",AutoSize=true};
            Label status=new Label{AutoSize=true};
            bar.Controls.AddRange(new Control[]{refresh,pdf,status});
            w.Controls.Add(list);w.Controls.Add(bar);
            string report="";
            pdf.Click+=delegate{SaveComparison191(report,"Dyski i wolne miejsce");};
            refresh.Click+=delegate{
                refresh.Enabled=pdf.Enabled=false;status.Text="Odczyt dysków widocznych w tej sesji Windows…";
                while(list.Controls.Count>0)list.Controls[0].Dispose();
                report=DateTime.Now.ToString("g")+Environment.NewLine;
                BackgroundWorker worker=new BackgroundWorker{WorkerReportsProgress=true};
                worker.DoWork+=delegate{
                    int index=0;
                    foreach(System.IO.DriveInfo drive in System.IO.DriveInfo.GetDrives()){
                        string line=drive.Name;int percent=-1;
                        try{
                            string type=drive.DriveType.ToString();
                            if(type=="Network")type="sieciowy";
                            if(type=="Fixed")type="lokalny";
                            if(type=="Removable")type="wymienny";
                            line+="   "+type;
                            long total=drive.TotalSize,free=drive.TotalFreeSpace;
                            if(total>0&&free>=0&&free<=total){
                                percent=(int)Math.Round(100.0*(total-free)/total);
                                line+="   •   zajęte "+percent+"%   •   wolne "+(free/1073741824.0).ToString("N1")+" z "+(total/1073741824.0).ToString("N1")+" GiB";
                            }else line+="   •   brak danych";
                        }catch(Exception ex){line+="   •   brak odczytu   "+ex.Message;}
                        worker.ReportProgress(++index,new object[]{line,percent});
                    }
                };
                worker.ProgressChanged+=delegate(object sender,ProgressChangedEventArgs e){
                    if(w.IsDisposed)return;
                    object[] pair=(object[])e.UserState;int pct=(int)pair[1];
                    string line=(string)pair[0];report+=line+Environment.NewLine;
                    Panel row=new Panel{Dock=DockStyle.Top,Height=98,Padding=new Padding(10)};
                    Label label=new Label{Dock=DockStyle.Fill,Text=line,AutoEllipsis=true};
                    row.Controls.Add(label);
                    if(pct>=0)row.Controls.Add(new ProgressBar{Dock=DockStyle.Bottom,Height=16,Value=pct});
                    list.Controls.Add(row);row.BringToFront();
                    status.Text="Odczytano "+list.Controls.Count+" • trwa sprawdzanie…";
                };
                worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    worker.Dispose();if(w.IsDisposed)return;
                    refresh.Enabled=true;pdf.Enabled=list.Controls.Count>0;
                    status.Text=e.Error==null?"Dyski z literą • "+list.Controls.Count:e.Error.Message;
                };
                worker.RunWorkerAsync();
            };
            w.Show(this);refresh.PerformClick();
        }
        private void TestPanelColors(){
            Screen[] screens=Screen.AllScreens;
            int chosen=0;
            if(screens.Length>1)using(Form pick=new Form{Text="Wybierz ekran",Width=470,Height=270,StartPosition=FormStartPosition.CenterParent}){
                ListBox monitors=new ListBox{Dock=DockStyle.Fill};
                foreach(Screen monitor in screens)monitors.Items.Add(monitor.DeviceName+"   "+monitor.Bounds.Width+" × "+monitor.Bounds.Height+(monitor.Primary?"   główny":""));
                monitors.SelectedIndex=0;
                Button start=new Button{Text="Rozpocznij test",Dock=DockStyle.Bottom,Height=42,DialogResult=DialogResult.OK};
                pick.Controls.Add(monitors);pick.Controls.Add(start);
                if(pick.ShowDialog(this)!=DialogResult.OK||monitors.SelectedIndex<0)return;
                chosen=monitors.SelectedIndex;
            }
            using(Form screen=new Form()){
                Color[] colors={Color.White,Color.Black,Color.Red,Color.Lime,Color.Blue,Color.Gray,Color.Cyan,Color.Magenta,Color.Yellow};
                int current=0,n=colors.Length+2;
                screen.FormBorderStyle=FormBorderStyle.None;screen.StartPosition=FormStartPosition.Manual;
                screen.Bounds=screens[chosen].Bounds;screen.TopMost=true;
                screen.Paint+=delegate(object sender,PaintEventArgs e){
                    Graphics g=e.Graphics;int width=screen.ClientSize.Width,height=screen.ClientSize.Height;
                    if(current<colors.Length)g.Clear(colors[current]);
                    else if(current==colors.Length){
                        for(int i=0;i<256;i++)using(SolidBrush brush=new SolidBrush(Color.FromArgb(i,i,i)))
                            g.FillRectangle(brush,i*width/256,0,(i+1)*width/256-i*width/256,height);
                    }else{
                        g.Clear(Color.Black);
                        for(int x=0;x<width;x+=40)g.DrawLine(Pens.White,x,0,x,height);
                        for(int y=0;y<height;y+=40)g.DrawLine(Pens.White,0,y,width,y);
                    }
                };
                screen.Click+=delegate{current=(current+1)%n;screen.Invalidate();};
                screen.KeyDown+=delegate(object sender,KeyEventArgs e){
                    if(e.KeyCode==Keys.Escape)screen.Close();
                    else if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Right||e.KeyCode==Keys.Left){
                        current=(current+n+(e.KeyCode==Keys.Left?-1:1))%n;screen.Invalidate();
                    }
                };
                MessageBox.Show(this,"11 plansz do ręcznej kontroli pikseli, przejść szarości i geometrii. Kliknięcie, spacja lub strzałki zmieniają planszę. Esc kończy test.","Test matrycy");
                screen.ShowDialog(this);
            }
        }
        private void TestLocalKeys(){
            using(Form test=new Form{Text="Test klawiatury",Width=740,Height=510,Font=new Font("Segoe UI",12),Padding=new Padding(20),KeyPreview=true}){
                Label reset=new Label{Text="Wyzeruj wynik",Cursor=Cursors.Hand,Dock=DockStyle.Bottom,Height=45,BackColor=Color.Teal,ForeColor=Color.White,TextAlign=ContentAlignment.MiddleCenter};
                Label info=new Label{Dock=DockStyle.Fill};
                Panel scroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true};
                info.Dock=DockStyle.None;info.AutoSize=true;scroll.Controls.Add(info);
                scroll.Resize+=delegate{info.MaximumSize=new Size(Math.Max(120,scroll.ClientSize.Width-26),0);};
                test.Controls.Add(scroll);test.Controls.Add(reset);
                Dictionary<Keys,int> counts=new Dictionary<Keys,int>();
                HashSet<Keys> held=new HashSet<Keys>();
                Action update=delegate{
                    List<string> active=new List<string>(),all=new List<string>();
                    foreach(Keys key in held)active.Add(key.ToString());
                    foreach(KeyValuePair<Keys,int> entry in counts)all.Add(entry.Key+" × "+entry.Value);
                    info.Text="Naciskaj klawisze w tym oknie. Windows może przejąć niektóre skróty. Wyniki pozostają w pamięci do zamknięcia okna.\r\n\r\nPrzytrzymane   "+String.Join(" + ",active.ToArray())+"\r\n\r\nRóżne klawisze   "+counts.Count+"\r\n\r\n"+String.Join("     ",all.ToArray());
                };
                reset.Click+=delegate{held.Clear();counts.Clear();update();};
                test.Deactivate+=delegate{held.Clear();update();};
                test.PreviewKeyDown+=delegate(object sender,PreviewKeyDownEventArgs e){e.IsInputKey=true;};
                test.KeyDown+=delegate(object sender,KeyEventArgs e){
                    if(held.Add(e.KeyCode)){int previous;counts.TryGetValue(e.KeyCode,out previous);counts[e.KeyCode]=previous+1;update();}
                };
                test.KeyUp+=delegate(object sender,KeyEventArgs e){held.Remove(e.KeyCode);update();};
                update();test.ShowDialog(this);
            }
        }

        private void BatteryHistory203(){
            Form w=new Form{Text="Historia kondycji baterii",Width=950,Height=520,MinimumSize=new Size(530,360),Padding=new Padding(16),Font=new Font("Segoe UI",10)};
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Bateria");
            string path=Path.Combine(folder,"historia.csv");
            Label info=new Label{Dock=DockStyle.Bottom,Height=60,Text="Wybierz Zapisz pomiar. Procent porównuje pełną pojemność z projektową. Po wymianie baterii identyfikator gniazda może pozostać taki sam."};
            FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            Button read=new Button{AutoSize=true,Text="Zapisz pomiar"};
            Button csv=new Button{AutoSize=true,Text="Eksport CSV"};
            Button pdf=new Button{AutoSize=true,Text="Raport PDF"};
            Button system=new Button{AutoSize=true,Text="Raport Windows"};
            bar.Controls.AddRange(new Control[]{read,csv,pdf,system});
            ListView list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,GridLines=true};
            string header="Data lokalna;Identyfikator;Projektowa;Pełna;Pełna / projektowa (%)";
            foreach(string name in header.Split(';'))list.Columns.Add(name,170);
            w.Controls.Add(list);w.Controls.Add(info);w.Controls.Add(bar);
            Action reload=delegate{
                list.Items.Clear();
                try{
                    if(File.Exists(path)){
                        string[] lines=File.ReadAllLines(path);
                        for(int i=lines.Length-1;i>0;i--){
                            string[] fields=lines[i].Split(';');
                            if(fields.Length==5)list.Items.Add(new ListViewItem(fields));
                        }
                    }
                }catch(Exception ex){info.Text=ex.Message;}
                csv.Enabled=pdf.Enabled=list.Items.Count>0;
            };
            system.Click+=delegate{CreateBatteryReport();};
            csv.Click+=delegate{
                using(SaveFileDialog dlg=new SaveFileDialog{Filter="CSV|*.csv",FileName="Historia_baterii.csv"}){
                    if(dlg.ShowDialog(w)==DialogResult.OK)try{File.Copy(path,dlg.FileName,true);}catch(Exception ex){MessageBox.Show(w,ex.Message);}
                }
            };
            pdf.Click+=delegate{
                StringBuilder text=new StringBuilder("Pojemności w jednostkach kontrolera. Procent oznacza stosunek pełnej pojemności do projektowej.\r\n");
                foreach(ListViewItem row in list.Items)text.AppendLine(row.Text+"   "+row.SubItems[1].Text+"   "+row.SubItems[3].Text+" / "+row.SubItems[2].Text+"   "+row.SubItems[4].Text+"%");
                SaveComparison191(text.ToString(),"Historia baterii");
            };
            read.Click+=delegate{
                read.Enabled=false;info.Text="Odczyt kontrolera baterii…";
                BackgroundWorker job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    var full=new Dictionary<string,double>(StringComparer.OrdinalIgnoreCase);
                    using(var q=new ManagementObjectSearcher(@"root\WMI","SELECT InstanceName,FullChargedCapacity FROM BatteryFullChargedCapacity"))
                    using(var rows=q.Get())foreach(ManagementBaseObject r in rows)full[Convert.ToString(r["InstanceName"])]=Convert.ToDouble(r["FullChargedCapacity"]);
                    List<string> records=new List<string>();
                    using(var q=new ManagementObjectSearcher(@"root\WMI","SELECT InstanceName,DesignedCapacity FROM BatteryStaticData"))
                    using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                        string id=Convert.ToString(r["InstanceName"]);
                        double design=Convert.ToDouble(r["DesignedCapacity"]),actual;
                        if(id.Length==0||!full.TryGetValue(id,out actual)||actual<=0||design<=0||actual>=4294967295d||design>=4294967295d)continue;
                        string token;
                        using(var sha=System.Security.Cryptography.SHA256.Create())token=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(id))).Replace("-","").Substring(0,12);
                        records.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+";BAT-"+token+";"+design+";"+actual+";"+(100*actual/design).ToString("F2",CultureInfo.GetCultureInfo("pl-PL")));
                    }
                    if(records.Count==0){e.Result="Brak zgodnych danych baterii. Nie zapisano pomiaru.";return;}
                    Directory.CreateDirectory(folder);
                    using(var stream=new FileStream(path,FileMode.Append,FileAccess.Write,FileShare.Read)){
                        bool empty=stream.Length==0;
                        using(var writer=new StreamWriter(stream,new UTF8Encoding(true))){
                            if(empty)writer.WriteLine(header);
                            foreach(string record in records)writer.WriteLine(record);
                        }
                    }
                    e.Result="Zapisane pomiary: "+records.Count+". Pełna i projektowa w jednostkach kontrolera. Plik: "+path;
                };
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(w.IsDisposed)return;
                    read.Enabled=true;info.Text=e.Error==null?(string)e.Result:"Nie zapisano pełnego pomiaru. "+e.Error.Message;reload();
                };
                job.RunWorkerAsync();
            };
            reload();w.Show(this);
        }
        private List<string[]> Probe204(int stage,int cpuLimit,int gpuLimit,int hotLimit){
            var data=new List<string[]>();
            string ok="Odczyt",warn="Sprawdź",na="Brak danych";
            if(stage==0){
                data.Add(new string[]{ok,"Windows",GetOsCaption()+" • "+GetBuild()+" • "+GetArchitecture()});
            }else if(stage==7){
                bool hasCpu=false,hasGpu=false;
                foreach(ThermalSample t in ReadThermalSamples()){
                    if(t.Group=="CPU")hasCpu=true;if(t.Group=="GPU")hasGpu=true;
                    int limit=t.Group=="CPU"?cpuLimit:t.Group=="GPU"?gpuLimit:hotLimit;
                    data.Add(new string[]{t.Degrees>=limit?warn:ok,t.Caption,t.Degrees.ToString("F1")+" °C • próg "+limit+" °C"});
                }
                if(!hasCpu)data.Add(new string[]{na,"CPU","Brak temperatury procesora. Sprawdź dostępność czujników WMI."});
                if(!hasGpu)data.Add(new string[]{na,"GPU","Brak temperatury rdzenia GPU. Hot Spot jest osobnym odczytem."});
            }else{
                string[] classes={"","Win32_Processor","Win32_OperatingSystem","Win32_VideoController","Win32_Volume WHERE DriveType=3","Win32_PnPEntity WHERE ConfigManagerErrorCode <> 0","MSStorageDriver_FailurePredictStatus","","Win32_Battery"};
                using(var q=CreateTimedWmiSearcher(stage==6?@"root\WMI":@"root\CIMV2","SELECT * FROM "+classes[stage],6))
                using(var rows=q.Get())foreach(ManagementBaseObject row in rows){
                    if(stage==1||stage==3){
                        string model=Convert.ToString(row["Name"]);
                        string detail=stage==1?"Rdzenie: "+row["NumberOfCores"]+" • wątki: "+row["NumberOfLogicalProcessors"]:"Sterownik: "+row["DriverVersion"];
                        data.Add(new string[]{model.Length>0?ok:na,model,detail});
                    }else if(stage==2||stage==4){
                        bool ram=stage==2;
                        string name=ram?"RAM":Convert.ToString(row["DriveLetter"]);
                        if(name.Length==0)name="Bez litery • "+Convert.ToString(row["FileSystem"]);
                        object total=row[ram?"TotalVisibleMemorySize":"Capacity"],free=row[ram?"FreePhysicalMemory":"FreeSpace"];
                        double size=Convert.ToDouble(total),available=Convert.ToDouble(free),unit=ram?1048576.0:1073741824.0;
                        if(free==null||size<=0||available<0||available>size)data.Add(new string[]{na,name,"Brak porównywalnych wartości"});
                        else{
                            double pct=100*available/size;
                            data.Add(new string[]{pct<10?warn:ok,name,(available/unit).ToString("N2")+" z "+(size/unit).ToString("N2")+" GiB wolne ("+pct.ToString("F1")+"%)"+(pct<10?" • poniżej 10%":"")});
                        }
                    }else if(stage==5)data.Add(new string[]{warn,Convert.ToString(row["Name"]),"Kod Menedżera urządzeń "+row["ConfigManagerErrorCode"]});
                    else if(stage==6){
                        object flag=row["PredictFailure"];
                        bool alert=flag!=null&&Convert.ToBoolean(flag);
                        data.Add(new string[]{flag==null?na:alert?warn:ok,"Odczyt "+(data.Count+1),flag==null?"Brak flagi":alert?"Sterownik przewiduje awarię. Sprawdź kopię danych.":"Sterownik nie zgłasza przewidywanej awarii."});
                    }else{
                        int level=row["EstimatedChargeRemaining"]==null?-1:Convert.ToInt32(row["EstimatedChargeRemaining"]);
                        data.Add(new string[]{level<0||level>100?na:ok,"Naładowanie",level<0||level>100?"Brak wskazania":level+"%"});
                    }
                }
                if(stage==5&&data.Count==0)data.Add(new string[]{ok,"Urządzenia","Windows nie zwrócił urządzeń z kodem błędu."});
            }
            if(data.Count==0)data.Add(new string[]{na,"—",stage==7?"Sprawdź czujniki LibreHardwareMonitor lub OpenHardwareMonitor.":"Brak urządzenia lub obsługi odczytu."});
            return data;
        }
        private readonly List<double>[] samples218={new List<double>(),new List<double>(),new List<double>(),new List<double>()};
        private Label lastScan218;
        private string scanSummary218="Uruchom diagnozę, aby zobaczyć zalecenia.";
        private PictureBox Chart218(int index,int width){
            var box=new PictureBox{Left=UX(18),Top=UY(132),Width=UX(width-36),Height=UY(48),BackColor=Color.FromArgb(19,30,45),Cursor=Cursors.Hand};
            Color accent=new Color[]{Color.Turquoise,Color.DeepSkyBlue,Color.Plum,Color.Gold}[index];
            box.AccessibleName="Historia obciążenia • otwórz wykresy";
            dashboardMetricTip.SetToolTip(box,"Ostatnie 60 odczytów • skala 0–100%. Kliknij, aby otworzyć monitor.");
            box.Click+=delegate{Live213();};
            box.Paint+=delegate(object sender,PaintEventArgs e){
                var series=samples218[index];int w=box.ClientSize.Width-8,h=box.ClientSize.Height-8;
                if(w<5||h<5)return;
                var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
                for(int i=0;i<3;i++)g.DrawLine(Pens.DarkSlateGray,4,4+i*h/2,4+w,4+i*h/2);
                PointF? previous=null;bool found=false;
                using(var pen=new Pen(accent,2))using(var brush=new SolidBrush(accent)){
                    for(int i=0;i<series.Count;i++){
                        double value=series[i];if(Double.IsNaN(value)){previous=null;continue;}
                        var pt=new PointF(4+w*(60-series.Count+i)/59f,4+h*(1-(float)value/100));
                        if(previous.HasValue)g.DrawLine(pen,previous.Value,pt);
                        g.FillEllipse(brush,pt.X-2,pt.Y-2,4,4);previous=pt;found=true;
                    }
                }
                if(!found)g.DrawString("Brak próbek",box.Font,Brushes.Silver,8,6);
            };
            return box;
        }
        private PictureBox[] charts218=new PictureBox[4];
        private List<string[]> Extra218(int stage,int[] limits){
            var rows=new List<string[]>();
            if(stage==9){
                using(var q=CreateTimedWmiSearcher(@"root\Microsoft\Windows\Storage","SELECT FriendlyName,HealthStatus FROM MSFT_PhysicalDisk",8))
                using(var devices=q.Get())foreach(ManagementBaseObject disk in devices){
                    string state=Convert.ToString(disk["HealthStatus"]);
                    rows.Add(new string[]{state=="0"?"Odczyt":state=="1"||state=="2"?"Sprawdź":"Brak danych",Convert.ToString(disk["FriendlyName"]),state=="0"?"Stan prawidłowy według Windows":state=="1"?"Ostrzeżenie":state=="2"?"Stan nieprawidłowy":"Stan nieznany"});
                }
            }else if(stage==10){
                var values=Sample213();
                foreach(int i in new int[]{0,1,5}){
                    double x=values[i];bool missing=Double.IsNaN(x);
                    rows.Add(new string[]{missing?"Brak danych":x>=limits[i]?"Sprawdź":"Odczyt",i==0?"CPU":i==1?"RAM":"Najcieplejszy dysk",missing?"Brak odczytu":x.ToString("F1")+(i==5?" °C":"%")+" • próg "+limits[i]});
                }
            }else if(stage==11){
                string since=ManagementDateTimeConverter.ToDmtfDateTime(DateTime.Now.AddDays(-7));
                var counts=new SortedDictionary<string,int>();
                using(var q=CreateTimedWmiSearcher(@"root\CIMV2","SELECT SourceName,EventCode FROM Win32_NTLogEvent WHERE Logfile='System' AND TimeGenerated>='"+since+"' AND (EventCode=41 OR EventCode=1001 OR SourceName='Microsoft-Windows-WHEA-Logger')",12))
                using(var events=q.Get())foreach(ManagementBaseObject item in events){
                    string source=Convert.ToString(item["SourceName"]),code=Convert.ToString(item["EventCode"]);
                    string label=source=="Microsoft-Windows-WHEA-Logger"?"WHEA":code=="41"&&source=="Microsoft-Windows-Kernel-Power"?"Nieoczekiwany restart":code=="1001"&&(source=="BugCheck"||source=="Microsoft-Windows-WER-SystemErrorReporting")?"Błąd zatrzymania":"";
                    if(label=="")continue;
                    if(!counts.ContainsKey(label))counts[label]=0;counts[label]++;
                }
                foreach(var pair in counts)rows.Add(new string[]{"Sprawdź",pair.Key,"Wpisy w dzienniku • "+pair.Value});
                if(counts.Count==0)rows.Add(new string[]{"Odczyt","System","Brak pasujących wpisów w dostępnym dzienniku."});
            }
            if(rows.Count==0)rows.Add(new string[]{"Brak danych","Dyski","Windows nie udostępnił stanu nośników."});
            return rows;
        }
        private static string Advice218(int stage,string item){
            switch(stage){
                case 6:case 9:return "1 • Zabezpiecz dane na innym nośniku przed testami obciążeniowymi. Sprawdź stan dysku i kopię.";
                case 7:return "1 • Przerwij obciążenie. Sprawdź chłodzenie, przepływ powietrza i próg czujnika.";
                case 4:return "2 • Sprawdź zajętość woluminu. Przed usuwaniem plików przejrzyj największe foldery.";
                case 5:return "2 • Sprawdź kod w Menedżerze urządzeń i czy urządzenie nie zostało celowo wyłączone.";
                case 11:return "2 • Otwórz Spowolnienia i awarie Windows. Porównaj godziny zdarzeń z objawami.";
                case 10:if(item=="Najcieplejszy dysk")return "1 • Sprawdź temperatury poszczególnych dysków i chłodzenie.";
                    break;
            }
            return "3 • Powtórz pomiar podczas spowolnienia. Sprawdź obciążenie procesów i dostępny RAM.";
        }
        private Form scanWindow204;
        private void Scan204(){
            if(scanWindow204!=null&&!scanWindow204.IsDisposed){scanWindow204.WindowState=FormWindowState.Normal;scanWindow204.Activate();return;}
            Form w=new Form{Text="Przegląd kondycji komputera",Size=new Size(1050,660),MinimumSize=new Size(590,430),Font=new Font("Segoe UI",10),Padding=new Padding(14)};
            scanWindow204=w;
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Skany");
            string[] stages={"System","Procesor","Pamięć","Grafika","Woluminy lokalne","Urządzenia","SMART • prognoza","Temperatury","Bateria","Stan nośników","Obciążenie i dyski","Awarie • 7 dni"};
            DataGridView grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,RowHeadersVisible=false,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells,BackgroundColor=Color.White};
            grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
            foreach(string title in new[]{"Stan","Obszar","Element","Wynik"})grid.Columns.Add("c"+grid.Columns.Count,title);
            grid.Columns[3].FillWeight=260;foreach(DataGridViewColumn column in grid.Columns)column.SortMode=DataGridViewColumnSortMode.NotSortable;
            Label status=new Label{Dock=DockStyle.Top,Height=55,BackColor=Color.FromArgb(22,40,62),ForeColor=Color.White,Padding=new Padding(10)};
            Label note=new Label{Dock=DockStyle.Bottom,Height=64,Text="Skan odczytuje bieżące dane. Nie obciąża sprzętu. SMART obejmuje tylko flagę prognozy udostępnianą przez sterownik. Raport TXT zapisuje się lokalnie w %LocalAppData%\\KCS\\Skany."};
            ProgressBar progress=new ProgressBar{Dock=DockStyle.Top,Maximum=stages.Length};
            FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            Button run=new Button{Text="Skanuj ponownie",AutoSize=true},stop=new Button{Text="Przerwij",AutoSize=true},pdf=new Button{Text="Zapisz PDF",AutoSize=true},history=new Button{Text="Historia TXT",AutoSize=true};
            CheckBox filter=new CheckBox{Text="Tylko uwagi i braki",AutoSize=true};
            Button compare205=new Button{Text="Porównaj skany",AutoSize=true};
            compare205.Click+=delegate{Compare205();};
            var plan218=new Button{Text="Zalecenia",AutoSize=true,Enabled=false};
            var events218=new Button{Text="Spowolnienia i awarie",AutoSize=true};
            events218.Click+=delegate{Review210();};
            bar.Controls.AddRange(new Control[]{run,stop,filter,plan218,pdf,history,compare205,events218});
            w.Controls.Add(grid);w.Controls.Add(note);w.Controls.Add(bar);w.Controls.Add(progress);w.Controls.Add(status);
            string report="",planText218="";
            plan218.Click+=delegate{
                var dialog=new Form{Text="Co sprawdzić najpierw",Size=new Size(790,520),StartPosition=FormStartPosition.CenterParent};
                dialog.Controls.Add(new TextBox{Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",11),Text=planText218});
                dialog.Show(w);
            };
            history.Click+=delegate{try{Directory.CreateDirectory(folder);Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(w,ex.Message);}};
            pdf.Click+=delegate{SaveComparison191(report,"Przegląd kondycji komputera");};
            filter.CheckedChanged+=delegate{grid.CurrentCell=null;foreach(DataGridViewRow row in grid.Rows)row.Visible=!filter.Checked||Convert.ToString(row.Cells[0].Value)!="Odczyt";};
            BackgroundWorker active=null;
            stop.Click+=delegate{if(active!=null){active.CancelAsync();stop.Enabled=false;status.Text="Zatrzymywanie po bieżącym odczycie…";}};
            w.FormClosing+=delegate{if(active!=null)active.CancelAsync();};
            run.Click+=delegate{
                grid.Rows.Clear();run.Enabled=pdf.Enabled=false;stop.Enabled=true;progress.Value=0;status.Text="Trwa odczyt…";
                note.Text="Trwa diagnostyka bez testów obciążeniowych. Zalecenia pojawią się po zakończeniu.";plan218.Enabled=false;var actions218=new SortedSet<string>(StringComparer.Ordinal);
                int[] limits218=Limits217();
                int alerts=0,missing=0,cpu=limits218[2],gpu=limits218[3],hot=limits218[4];
                var body=new StringBuilder();
                DateTime start=DateTime.Now;
                var job=new BackgroundWorker{WorkerReportsProgress=true,WorkerSupportsCancellation=true};active=job;
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    for(int i=0;i<stages.Length;i++){
                        if(job.CancellationPending){e.Cancel=true;return;}
                        List<string[]> rows;
                        try{rows=i<9?Probe204(i,cpu,gpu,hot):Extra218(i,limits218);}catch(Exception ex){rows=new List<string[]>{new string[]{"Brak danych","—",ex.GetBaseException().Message}};}
                        job.ReportProgress(i,rows);
                    }
                };
                job.ProgressChanged+=delegate(object sender,ProgressChangedEventArgs e){
                    if(w.IsDisposed)return;
                    string group=stages[e.ProgressPercentage];
                    foreach(string[] entry in (List<string[]>)e.UserState){
                        int n=grid.Rows.Add(entry[0],group,entry[1],entry[2]);
                        DataGridViewRow row=grid.Rows[n];
                        if(entry[0]=="Sprawdź"){
                            alerts++;string advice=Advice218(e.ProgressPercentage,entry[1]);
                            actions218.Add(advice+"  ["+group+" / "+entry[1]+"]");
                            row.DefaultCellStyle.BackColor=advice.StartsWith("1")?Color.MistyRose:Color.LightGoldenrodYellow;
                            row.Cells[0].ToolTipText=advice;
                        }
                        if(entry[0]=="Brak danych"){missing++;row.DefaultCellStyle.BackColor=Color.Gainsboro;}
                        if(filter.Checked&&entry[0]=="Odczyt"){grid.CurrentCell=null;row.Visible=false;}
                        body.AppendLine(group+" • "+entry[0]+" • "+entry[1]+" • "+entry[2]);
                    }
                    progress.Value=e.ProgressPercentage+1;
                    status.Text="Odczytano "+progress.Value+" / "+stages.Length+"   •   "+group;
                };
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    active=null;job.Dispose();if(w.IsDisposed)return;
                    run.Enabled=true;stop.Enabled=false;
                    string summary=(e.Error!=null?"Błąd: "+e.Error.Message:e.Cancelled?"Przerwano":"Zakończono")+"   •   Etapy "+progress.Value+"/"+stages.Length+"   •   Do sprawdzenia "+alerts+"   •   Brak danych "+missing;
                    status.Text=summary;
                    report=start.ToString("G")+Environment.NewLine+summary+Environment.NewLine+"Odczyt chwilowy. Wynik nie potwierdza pełnej sprawności sprzętu."+Environment.NewLine+body;
                    var planBody218=new StringBuilder();
                    planBody218.AppendLine(summary);
                    planBody218.AppendLine("1 • Pilne     2 • Sprawdź     3 • Obserwuj");
                    if(actions218.Count==0)planBody218.AppendLine("Brak ostrzeżeń w odczytanych wynikach.");
                    foreach(string action in actions218)planBody218.AppendLine(action);
                    if(missing>0)planBody218.AppendLine("Niepełne dane. Włącz filtr uwag i braków. Brak baterii w komputerze stacjonarnym jest normalny.");
                    if(progress.Value<stages.Length)planBody218.AppendLine("Skan częściowy. Powtórz go przed oceną komputera.");
                    planText218=planBody218.ToString();plan218.Enabled=true;
                    report+=Environment.NewLine+"[ZALECENIA KCS]"+Environment.NewLine+planText218;
                    scanSummary218=start.ToString("HH:mm")+" • "+summary;
                    if(lastScan218!=null&&!lastScan218.IsDisposed)lastScan218.Text=scanSummary218;
                    note.Text=actions218.Count>0?"Najpierw "+actions218.Min:"Otwórz Zalecenia, aby sprawdzić podsumowanie i ograniczenia skanu.";
                    pdf.Enabled=true;
                    try{Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,"Skan_"+start.ToString("yyyyMMdd_HHmmss_fff")+".txt"),report,Encoding.UTF8);}
                    catch(Exception ex){MessageBox.Show(w,"Nie zapisano historii. "+ex.Message);}
                };
                job.RunWorkerAsync();
            };
            w.Show(this);run.PerformClick();
        }
        private Dictionary<string,int> ScanLines205(string file,out string heading){
            string[] lines=File.ReadAllLines(file);
            if(lines.Length<3||!lines[1].Contains("Etapy ")||!lines[2].StartsWith("Odczyt chwilowy"))throw new InvalidDataException("Wybierz raport Skan_*.txt z przeglądu kondycji FIX204 lub nowszego.");
            heading=Path.GetFileName(file)+" • "+lines[0]+" • "+lines[1];
            var counts=new Dictionary<string,int>(StringComparer.Ordinal);
            for(int i=3;i<lines.Length;i++){
                string value=lines[i].Trim();
                if(value=="[ZALECENIA KCS]")break;
                if(value.Length==0)continue;
                int n;counts.TryGetValue(value,out n);counts[value]=n+1;
            }
            return counts;
        }
        private void Compare205(){
            try{
                using(var pick=new OpenFileDialog{Filter="Skany KCS|Skan_*.txt|Tekst|*.txt",Title="Wybierz wcześniejszy skan"}){
                    string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Skany");
                    if(Directory.Exists(folder))pick.InitialDirectory=folder;
                    if(pick.ShowDialog(this)!=DialogResult.OK)return;
                    string first=pick.FileName;
                    pick.FileName="";pick.Title="Wybierz późniejszy skan";
                    if(pick.ShowDialog(this)!=DialogResult.OK)return;
                    if(String.Equals(first,pick.FileName,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Wybierz dwa różne pliki.");
                    string oldTitle,newTitle;
                    var oldRows=ScanLines205(first,out oldTitle);
                    var newRows=ScanLines205(pick.FileName,out newTitle);
                    var ids=new SortedSet<string>(oldRows.Keys,StringComparer.Ordinal);ids.UnionWith(newRows.Keys);
                    StringBuilder removed=new StringBuilder(),added=new StringBuilder(),same=new StringBuilder();
                    int minus=0,plus=0,equal=0;
                    foreach(string id in ids){
                        int a,b;oldRows.TryGetValue(id,out a);newRows.TryGetValue(id,out b);
                        for(int i=0;i<Math.Min(a,b);i++){same.AppendLine(id);equal++;}
                        for(int i=b;i<a;i++){removed.AppendLine(id);minus++;}
                        for(int i=a;i<b;i++){added.AppendLine(id);plus++;}
                    }
                    string summary="Wcześniej   "+oldTitle+Environment.NewLine+"Później   "+newTitle+Environment.NewLine+
                        "Porównano treść wpisów. Zmieniona wartość pojawia się po obu stronach. Sprawdź kompletność skanów i zgodność komputera."+Environment.NewLine;
                    string changes=summary+"\r\nTylko wcześniej ("+minus+")\r\n"+removed+"\r\nTylko później ("+plus+")\r\n"+added+"\r\nBez zmian ("+equal+")\r\n";
                    Form w=new Form{Text="Porównanie skanów",Width=950,Height=650,Padding=new Padding(12),Font=new Font("Segoe UI",10)};
                    TextBox output=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Text=changes};
                    FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
                    CheckBox all=new CheckBox{Text="Pokaż również identyczne wpisy",AutoSize=true};
                    all.CheckedChanged+=delegate{output.Text=changes+(all.Checked?same.ToString():"");};
                    Button pdf=new Button{Text="Zapisz widok PDF",AutoSize=true};
                    pdf.Click+=delegate{SaveComparison191(output.Text,"Porównanie skanów");};
                    bar.Controls.Add(all);bar.Controls.Add(pdf);
                    w.Controls.Add(output);w.Controls.Add(bar);w.Show(this);
                }
            }catch(Exception ex){MessageBox.Show(this,ex.Message);}
        }
        private string DiskRead207(string folder){
            var b=new StringBuilder();
            b.AppendLine("Stan dysków • "+DateTime.Now.ToString("G"));
            b.AppendLine("Zakres zależy od sterownika. Numery urządzeń mogą się zmienić po restarcie.");
            b.AppendLine().AppendLine("PROGNOZA AWARII SMART");
            string previous=Path.Combine(folder,"ostatnie.tsv");
            var flags=new Dictionary<string,string>();
            if(File.Exists(previous))foreach(string line in File.ReadAllLines(previous)){
                string[] parts=line.Split('\t');if(parts.Length==2)flags[parts[0]]=parts[1];
            }
            int count=0;
            try{
                using(var q=CreateTimedWmiSearcher(@"root\WMI","SELECT InstanceName,PredictFailure FROM MSStorageDriver_FailurePredictStatus",6))
                using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                    string id=Convert.ToString(r["InstanceName"]);
                    if(id.Length==0||r["PredictFailure"]==null)continue;
                    string key;
                    using(var hash=SHA256.Create())key=BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(id))).Replace("-","").Substring(0,16);
                    bool alert=Convert.ToBoolean(r["PredictFailure"]);
                    string value=alert?"1":"0",old;
                    string change=flags.TryGetValue(key,out old)?(old==value?"bez zmiany":"ZMIANA od ostatniego odczytu"):"pierwszy odczyt";
                    flags[key]=value;count++;
                    b.AppendLine(key+"   "+change+"   "+(alert?"ALARM • sterownik przewiduje awarię. Sprawdź kopię danych.":"Brak zgłoszenia przewidywanej awarii."));
                }
                if(count==0)b.AppendLine("Brak dostępnej prognozy SMART.");
                if(count>0){
                    using(var writer=new StreamWriter(previous,false,Encoding.UTF8))
                        foreach(var pair in flags)writer.WriteLine(pair.Key+"\t"+pair.Value);
                }
            }catch(Exception ex){b.AppendLine("Niepełny odczyt lub zapis prognozy • "+ex.Message);}
            string scope=@"root\Microsoft\Windows\Storage";
            foreach(string type in new string[]{"MSFT_PhysicalDisk","MSFT_StorageReliabilityCounter"}){
                bool disk=type=="MSFT_PhysicalDisk";
                b.AppendLine().AppendLine(disk?"DYSKI FIZYCZNE":"LICZNIKI NIEZAWODNOŚCI");
                string[] keys=disk?new string[]{"DeviceId","FriendlyName","HealthStatus"}:new string[]{"DeviceId","Temperature","Wear","PowerOnHours","ReadErrorsUncorrected","WriteErrorsUncorrected"};
                string[] names=disk?new string[]{"Numer","Model","Stan Windows"}:new string[]{"Numer","Temperatura °C","Zużycie %","Godziny pracy","Nieskorygowane błędy odczytu","Nieskorygowane błędy zapisu"};
                int found=0;
                try{
                    using(var q=CreateTimedWmiSearcher(scope,"SELECT * FROM "+type,8))
                    using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                        found++;b.AppendLine();
                        for(int i=0;i<keys.Length;i++){
                            string v="";
                            try{v=Convert.ToString(r[keys[i]]);}catch(ManagementException){}
                            if(keys[i]=="HealthStatus")v=v=="0"?"Prawidłowy":v=="1"?"Ostrzeżenie":v=="2"?"Nieprawidłowy":"Nieznany";
                            b.AppendLine(names[i]+"   "+(v.Length==0?"brak danych":v));
                        }
                        if(disk)b.AppendLine("Identyfikator KCS   "+DiskTag212(r));
                    }
                    if(found==0)b.AppendLine("Brak odczytów.");
                }catch(Exception ex){b.AppendLine("Dane niedostępne lub niepełne • "+ex.Message);}
            }
            return b.ToString();
        }
        private string NetworkRead207(string host,bool smb){
            var b=new StringBuilder();
            b.AppendLine("Sieć • "+DateTime.Now.ToString("G"));
            var targets=new List<string>();
            foreach(var nic in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()){
                if(nic.OperationalStatus!=System.Net.NetworkInformation.OperationalStatus.Up||nic.NetworkInterfaceType==System.Net.NetworkInformation.NetworkInterfaceType.Loopback)continue;
                b.AppendLine().AppendLine(nic.Name);
                try{
                    var props=nic.GetIPProperties();
                    foreach(var ip in props.UnicastAddresses)b.AppendLine("Adres   "+ip.Address);
                    foreach(var dns in props.DnsAddresses)b.AppendLine("DNS   "+dns);
                    foreach(var gateway in props.GatewayAddresses){
                        string g=gateway.Address.ToString();b.AppendLine("Brama   "+g);
                        if(g!="0.0.0.0"&&g!="::"&&!targets.Contains(g))targets.Add(g);
                    }
                }catch(Exception ex){b.AppendLine(ex.Message);}
            }
            string nas="";
            if(host.Length>0){
                try{
                    var addresses=System.Net.Dns.GetHostAddresses(host);
                    if(addresses.Length>0){
                        nas=addresses[0].ToString();
                        foreach(var ip in addresses)if(ip.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork){nas=ip.ToString();break;}
                        b.AppendLine("Wybrany cel   "+host+" → "+nas);
                        if(!targets.Contains(nas))targets.Add(nas);
                    }else b.AppendLine("Brak adresu celu.");
                }catch(Exception ex){b.AppendLine("Nie ustalono adresu celu • "+ex.Message);}
            }
            if(targets.Count==0)b.AppendLine("Brak bramy lub celu do pomiaru.");
            foreach(string target in targets){
                b.AppendLine().AppendLine("Ping   "+target);
                long min=long.MaxValue,max=0,total=0;int received=0,attempts=0;
                try{
                    using(var ping=new System.Net.NetworkInformation.Ping()){
                        for(int i=0;i<5;i++){
                            var reply=ping.Send(target,1200);attempts++;
                            if(reply.Status==System.Net.NetworkInformation.IPStatus.Success){
                                received++;long ms=reply.RoundtripTime;total+=ms;min=Math.Min(min,ms);max=Math.Max(max,ms);
                                b.AppendLine("   "+ms+" ms");
                            }else b.AppendLine("   "+reply.Status);
                            if(i<4)System.Threading.Thread.Sleep(250);
                        }
                    }
                }catch(Exception ex){b.AppendLine("Pomiar przerwany • "+ex.GetBaseException().Message);}
                if(attempts>0)b.AppendLine("Odpowiedzi "+received+"/"+attempts+" • bez odpowiedzi "+((attempts-received)*100.0/attempts).ToString("F0")+"%");
                if(received>0)b.AppendLine("Min / średnia / maks.   "+min+" / "+((double)total/received).ToString("F1")+" / "+max+" ms");
            }
            b.AppendLine("Brak odpowiedzi ICMP może wynikać z filtrowania ruchu.");
            if(smb&&nas.Length>0){
                try{
                    var addr=System.Net.IPAddress.Parse(nas);
                    using(var tcp=new System.Net.Sockets.TcpClient(addr.AddressFamily)){
                        var ar=tcp.BeginConnect(addr,445,null,null);
                        using(var wait=ar.AsyncWaitHandle){
                            if(!wait.WaitOne(2500))throw new TimeoutException("Przekroczono czas połączenia.");
                            tcp.EndConnect(ar);
                        }
                    }
                    b.AppendLine("NAS • port TCP 445 przyjmuje połączenia. Uprawnienia do udziałów nie były sprawdzane.");
                }catch(Exception ex){b.AppendLine("NAS • TCP 445 • "+ex.GetBaseException().Message);}
            }
            return b.ToString();
        }
        private double[] Sample213(){
            double[] v={Double.NaN,Double.NaN,Double.NaN,Double.NaN,Double.NaN,Double.NaN};
            for(int i=0;i<3;i++){
                try{
                    string sql=i==0?"SELECT PercentProcessorTime FROM Win32_PerfFormattedData_PerfOS_Processor WHERE Name='_Total'":i==1?"SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem":"SELECT Temperature FROM MSFT_StorageReliabilityCounter";
                    using(var q=CreateTimedWmiSearcher(i==2?@"root\Microsoft\Windows\Storage":@"root\CIMV2",sql,3))
                    using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                        if(i==1){
                            double total=Convert.ToDouble(r["TotalVisibleMemorySize"]);
                            if(total>0&&r["FreePhysicalMemory"]!=null)v[1]=100*(1-Convert.ToDouble(r["FreePhysicalMemory"])/total);
                        }else{
                            object raw=r[i==0?"PercentProcessorTime":"Temperature"];if(raw==null)continue;
                            double x=Convert.ToDouble(raw);
                            if(i==0&&x>=0&&x<=100)v[0]=x;
                            if(i==2&&x>0&&x<=150&&(Double.IsNaN(v[5])||x>v[5]))v[5]=x;
                        }
                    }
                }catch(Exception){v[i==2?5:i]=Double.NaN;}
            }
            try{foreach(var t in ReadThermalSamples()){
                int k=t.Group=="CPU"?2:t.Group=="GPU"?3:4;
                if(Double.IsNaN(v[k])||t.Degrees>v[k])v[k]=t.Degrees;
            }}catch(Exception){v[2]=v[3]=v[4]=Double.NaN;}
            return v;
        }
        private static bool Drop217(double mhz,double load,double peak){
            return mhz>0&&load>=70&&peak>0&&mhz<peak*0.85;
        }
        private static int Streak217(double value,int limit,int previous){
            return !Double.IsNaN(value)&&value>=limit?previous+1:0;
        }
        private static int Extent217(int value,float zoom){
            return (int)Math.Ceiling(value*zoom);
        }
        private float zoom217=1;
        private bool labBusy217;
        private string Pref217(string name){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS",name+".txt");}
        private void Write217(string name,string value){
            string path=Pref217(name);Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp=path+"."+Guid.NewGuid().ToString("N");
            File.WriteAllText(tmp,value,Encoding.UTF8);
            if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
        }
        private int[] Limits217(){
            int[] defaults={95,90,90,85,100,65};
            try{
                string[] parts=File.ReadAllText(Pref217("progi")).Split(',');
                for(int i=0;i<Math.Min(parts.Length,defaults.Length);i++){
                    int value;
                    if(Int32.TryParse(parts[i],out value)&&value>=1&&value<=(i<2?100:150))
                        defaults[i]=value;
                }
                return defaults;
            }catch(Exception){return defaults;}
        }
        private void Zoom217(){
            var menu=new ContextMenuStrip();
            foreach(int percent in new int[]{100,125,150,175,200}){
                int choice=percent;
                menu.Items.Add(choice+"%",null,delegate{
                    try{Write217("skala",choice.ToString());MessageBox.Show(this,"Skala stron "+choice+"% zostanie zastosowana po ponownym otwarciu programu. Przy dużym powiększeniu użyj pasków przewijania.");}
                    catch(Exception ex){MessageBox.Show(this,ex.Message);}
                });
            }
            menu.Show(System.Windows.Forms.Cursor.Position);
        }
        private string Tcp217(string host,int port){
            try{
                using(var c=new System.Net.Sockets.TcpClient()){
                    var ar=c.BeginConnect(host,port,null,null);
                    using(var wait=ar.AsyncWaitHandle){
                        if(!wait.WaitOne(3000))return "brak odpowiedzi w 3 s";
                        c.EndConnect(ar);return "połączenie nawiązane";
                    }
                }
            }catch(Exception ex){return ex.Message;}
        }
        private string Ping217(string host){
            int ok=0;long total=0,low=Int64.MaxValue,high=0,previous=0,variation=0;string last="";
            using(var ping=new System.Net.NetworkInformation.Ping()){
                for(int i=0;i<4;i++)try{
                    var reply=ping.Send(host,1200);
                    if(reply.Status==System.Net.NetworkInformation.IPStatus.Success){long ms=reply.RoundtripTime;if(ok>0)variation+=Math.Abs(ms-previous);previous=ms;low=Math.Min(low,ms);high=Math.Max(high,ms);ok++;total+=ms;}else last=reply.Status.ToString();
                }catch(Exception ex){last=ex.GetBaseException().Message;}
            }
            return host+" • ICMP "+ok+"/4 • brak odpowiedzi "+(4-ok)*25+"% "+(ok>0?" • min/średnia/maks "+low+" / "+(total/(double)ok).ToString("F1")+" / "+high+" ms ":"")+(ok>1?" • średnia zmiana "+(variation/(double)(ok-1)).ToString("F1")+" ms ":"")+last;
        }
        private string Network217(string nas,string share){
            var b=new StringBuilder("Sieć • "+DateTime.Now.ToString("g")+Environment.NewLine);
            var gates=new HashSet<string>();
            foreach(var adapter in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()){
                if(adapter.OperationalStatus!=System.Net.NetworkInformation.OperationalStatus.Up||adapter.NetworkInterfaceType==System.Net.NetworkInformation.NetworkInterfaceType.Loopback)continue;
                try{
                    var ip=adapter.GetIPProperties();
                    b.AppendLine(adapter.Name+" • "+adapter.NetworkInterfaceType+" • łącze "+adapter.Speed/1000000+" Mb/s");
                    foreach(var addr in ip.UnicastAddresses)b.AppendLine("Adres "+addr.Address);
                    foreach(var dns in ip.DnsAddresses)b.AppendLine("DNS "+dns);
                    foreach(var gw in ip.GatewayAddresses)gates.Add(gw.Address.ToString());
                }catch(Exception ex){b.AppendLine(ex.Message);}
            }
            if(gates.Count==0)b.AppendLine("Nie znaleziono bramy domyślnej.");
            foreach(string gate in gates)b.AppendLine("Brama "+Ping217(gate));
            try{var sw=Stopwatch.StartNew();var addresses=Dns.GetHostAddresses("www.microsoft.com");b.AppendLine("DNS www.microsoft.com • "+addresses.Length+" adresów • "+sw.ElapsedMilliseconds+" ms (możliwa pamięć podręczna)");}
            catch(Exception ex){b.AppendLine("Błąd DNS • "+ex.Message);}
            b.AppendLine("Internet • www.microsoft.com TCP 443 • "+Tcp217("www.microsoft.com",443));
            if(nas.Length>0){
                b.AppendLine("NAS "+Ping217(nas));
                b.AppendLine("SMB TCP 445 • "+Tcp217(nas,445));
                b.AppendLine("Panel HTTPS TCP 443 • "+Tcp217(nas,443));
            }else b.AppendLine("Pominięto NAS. Podaj adres IP lub nazwę hosta.");
            if(share!=null){
                try{
                    using(var entries=Directory.EnumerateFileSystemEntries(share).GetEnumerator()){
                        b.AppendLine(entries.MoveNext()?"Folder NAS • można odczytać listę wpisów.":"Folder NAS • odczyt udany, folder pusty.");
                    }
                }catch(UnauthorizedAccessException){b.AppendLine("Folder NAS • odmowa dostępu na bieżącym koncie Windows.");}
                catch(IOException ex){b.AppendLine("Folder NAS • odczyt nie powiódł się: "+ex.Message);}
                catch(System.Security.SecurityException){b.AppendLine("Folder NAS • odczyt zablokowany przez zasady zabezpieczeń.");}
            }
            b.AppendLine("Router może blokować ping. Otwarty port nie potwierdza dostępu do udziału ani szybkości internetu. Raport zawiera adresy sieciowe.");
            return b.ToString();
        }
        private string Health217(){
            double[] values=Sample213();int[] limits=Limits217();
            string[] labels={"CPU %","RAM %","CPU °C","GPU °C","Hot Spot °C","Dyski °C"};
            int flags=0,missing=0;var b=new StringBuilder();
            for(int i=0;i<6;i++){
                if(Double.IsNaN(values[i])){missing++;b.AppendLine(labels[i]+" • brak odczytu");continue;}
                bool high=values[i]>=limits[i];if(high)flags++;
                b.AppendLine(labels[i]+" • "+values[i].ToString("F1")+" / próg "+limits[i]+(high?" • sprawdź w monitorze":""));
            }
            foreach(var drive in DriveInfo.GetDrives())if(drive.DriveType==DriveType.Fixed){
                try{double free=100.0*drive.AvailableFreeSpace/drive.TotalSize;if(Double.IsNaN(free))throw new IOException("Brak rozmiaru");
                    if(free<10)flags++;b.AppendLine(drive.Name+" wolne "+free.ToString("F1")+"%"+(free<10?" • mało miejsca":""));
                }catch(Exception ex){missing++;b.AppendLine(drive.Name+" • "+ex.Message);}
            }
            try{
                int seen=0;
                using(var q=CreateTimedWmiSearcher(@"root\CIMV2","SELECT Name,ConfigManagerErrorCode FROM Win32_PnPEntity",10))
                using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                    seen++;if(r["ConfigManagerErrorCode"]==null){missing++;continue;}
                    int code=Convert.ToInt32(r["ConfigManagerErrorCode"]);
                    if(code!=0){flags++;b.AppendLine("Sprawdź urządzenie "+r["Name"]+" • kod "+code);}
                }
                if(seen==0)missing++;b.AppendLine("Urządzenia odczytane • "+seen);
            }catch(Exception ex){missing++;b.AppendLine(ex.Message);}
            try{
                int disks217=0;
                using(var q=CreateTimedWmiSearcher(@"root\Microsoft\Windows\Storage","SELECT FriendlyName,HealthStatus FROM MSFT_PhysicalDisk",8))
                using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                    disks217++;string state=Convert.ToString(r["HealthStatus"]);
                    if(state=="1"||state=="2")flags++;else if(state!="0")missing++;
                    b.AppendLine("Dysk "+r["FriendlyName"]+" • "+(state=="0"?"stan prawidłowy według Windows":state=="1"?"ostrzeżenie":state=="2"?"stan nieprawidłowy":"brak oceny"));
                }
                if(disks217==0){missing++;b.AppendLine("Brak oceny dysków fizycznych.");}
            }catch(Exception ex){missing++;b.AppendLine("Dyski fizyczne • "+ex.Message);}
            return DateTime.Now.ToString("g")+" • do sprawdzenia "+flags+" • braki danych "+missing+Environment.NewLine+
                "Ocena chwilowa. Powtórz pomiar pod obciążeniem. Brak ostrzeżeń nie wyklucza usterki."+Environment.NewLine+b.ToString();
        }
        private static string[] Plan221(bool repair){
            const string scan="/Online /Cleanup-Image /ScanHealth /NoRestart";
            return repair?new string[]{scan,"/Online /Cleanup-Image /RestoreHealth /NoRestart","/scannow",scan,"/verifyonly"}:new string[]{scan,"/verifyonly"};
        }
        private static string Hint221(int code){
            if(code==0)return "Proces zakończony. Sprawdź treść komunikatu narzędzia.";
            switch(unchecked((uint)code)){
                case 3010:case 1641:return "Wymagany restart. Zapisz pracę, uruchom ponownie Windows i wykonaj kontrolę.";
                case 5:case 740:case 0x80070005:return "Sprawdź uprawnienia administratora i dostęp do plików.";
                case 112:case 0x80070070:return "Sprawdź wolne miejsce na dysku systemowym.";
                case 87:case 0x80070057:return "Sprawdź obsługę polecenia w tej wersji Windows i dziennik DISM.";
                case 0x800f081f:return "Brak plików źródłowych. Sprawdź zgodność obrazu instalacyjnego z wersją, językiem i edycją Windows.";
                case 0x800f0906:return "Nie udało się pobrać źródła naprawy. Sprawdź sieć i Windows Update.";
                default:return "Sprawdź końcowy komunikat narzędzia i dzienniki CBS oraz DISM.";
            }
        }
        private sealed class Image222{
            public string PathName,Name,Details;
            public int Index;
            public override string ToString(){return Index+" • "+Name;}
        }
        private static string Source222(string file,int index){
            string ext=Path.GetExtension(file).ToLowerInvariant();
            if((ext!=".wim"&&ext!=".esd")||index<1||file.IndexOf('"')>=0||!Path.IsPathRooted(file))throw new ArgumentException("Nieprawidłowy plik obrazu lub indeks.");
            return " /Source:\""+ext.Substring(1).ToUpperInvariant()+":"+file+":"+index.ToString(CultureInfo.InvariantCulture)+"\" /LimitAccess";
        }
        private static List<Image222> Parse222(string file,string text){
            var list=new List<Image222>();var seen=new HashSet<int>();
            foreach(Match match in Regex.Matches(text,@"(?im)^[ \t]*Index[ \t]*:[ \t]*(\d+)[ \t]*\r?\n[ \t]*Name[ \t]*:[ \t]*([^\r\n]+)")){
                int number;
                if(!Int32.TryParse(match.Groups[1].Value,out number)||number<1||!seen.Add(number))throw new InvalidDataException("Niejednoznaczny indeks obrazu.");
                list.Add(new Image222{PathName=file,Index=number,Name=match.Groups[2].Value.Trim()});
            }
            if(list.Count==0)throw new InvalidDataException("DISM nie zwrócił listy edycji. Sprawdź plik WIM lub ESD.");
            return list;
        }
        private string Native222(){
            return Environment.Is64BitOperatingSystem&&!Environment.Is64BitProcess?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Sysnative"):Environment.SystemDirectory;
        }
        private string Mount222(string file){
            if(!String.Equals(Path.GetExtension(file),".iso",StringComparison.OrdinalIgnoreCase))return file;
            string script="$ErrorActionPreference='Stop';$p="+QuotePowerShell(file)+";$img=Get-DiskImage -ImagePath $p;if(!$img.Attached){$img=Mount-DiskImage -ImagePath $p -Access ReadOnly -PassThru};for($i=0;$i -lt 12;$i++){ $v=$img | Get-Volume | Where-Object {$_.DriveLetter} | Select-Object -First 1;if($v){Write-Output ('KCS_DRIVE='+$v.DriveLetter);exit 0};Start-Sleep -Milliseconds 500};exit 3";
            int code;string result=CaptureExternal(Path.Combine(Native222(),@"WindowsPowerShell\v1.0\powershell.exe"),"-NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(script)),out code);
            Match m=Regex.Match(result,@"(?im)^KCS_DRIVE=([A-Z])\s*$");
            if(code!=0||!m.Success)throw new IOException("Nie odczytano napędu ISO. Zamontuj obraz w Eksploratorze i wybierz plik z folderu sources. "+result);
            string root=m.Groups[1].Value+@":\sources";
            foreach(string name in new string[]{"install.wim","install.esd"}){
                string candidate=Path.Combine(root,name);if(File.Exists(candidate))return candidate;
            }
            throw new FileNotFoundException("Brak install.wim lub install.esd w "+root+". Podzielone pliki SWM nie są obsługiwane.");
        }
        private string Inspect222(string file,int index){
            if(!File.Exists(file))throw new FileNotFoundException("Źródło jest niedostępne.",file);
            int code;string result=CaptureExternal(Path.Combine(Native222(),"dism.exe"),"/English /Get-WimInfo /WimFile:"+QuoteCmd(file)+(index>0?" /Index:"+index:""),out code);
            if(code!=0)throw new IOException("DISM • kod "+code+Environment.NewLine+result);
            return result;
        }
        private static string Field222(string text,string key){
            Match m=Regex.Match(text,@"(?im)^[ \t]*"+Regex.Escape(key)+@"[ \t]*:[ \t]*([^\r\n]+)");
            return m.Success?m.Groups[1].Value.Trim():"";
        }
        private Image222 Choose222(Form owner){
            string file;
            using(var pick=new OpenFileDialog{Title="Wybierz zaufany obraz Windows",Filter="Obrazy Windows|*.iso;*.wim;*.esd"}){
                if(pick.ShowDialog(owner)!=DialogResult.OK)return null;file=pick.FileName;
            }
            using(var window=new Form{Text="Źródło naprawy Windows",Size=new Size(820,610),MinimumSize=new Size(510,410),StartPosition=FormStartPosition.CenterParent,Font=new Font("Segoe UI",10),Padding=new Padding(12)}){
                var select=new ComboBox{Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList,Enabled=false};
                var info=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Text="Odczyt edycji obrazu…"};
                var accept=new Button{Dock=DockStyle.Bottom,Height=44,Text="Użyj wybranej edycji",Enabled=false,DialogResult=DialogResult.OK};
                var cancel=new Button{Dock=DockStyle.Bottom,Height=36,Text="Anuluj",DialogResult=DialogResult.Cancel};
                string edition=GetEditionId(),arch=GetArchitecture().ToLowerInvariant().Replace("amd64","x64");
                var current=new Label{Dock=DockStyle.Top,Height=72,Text="System • "+edition+" • "+GetBuild()+" • "+arch+Environment.NewLine+"Wybierz zgodną edycję. Sprawdź język, kompilację i poziom aktualizacji. Po zakończeniu wysuń ISO w Eksploratorze."};
                window.Controls.Add(info);window.Controls.Add(select);window.Controls.Add(current);window.Controls.Add(accept);window.Controls.Add(cancel);window.CancelButton=cancel;
                select.SelectedIndexChanged+=delegate{
                    var image=select.SelectedItem as Image222;accept.Enabled=false;if(image==null)return;
                    select.Enabled=false;info.Text="Sprawdzanie metadanych edycji…";
                    var read=new BackgroundWorker();
                    read.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Inspect222(image.PathName,image.Index);};
                    read.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                        read.Dispose();if(window.IsDisposed||!window.Visible)return;select.Enabled=true;
                        if(e.Error!=null){info.Text=e.Error.Message;return;}
                        image.Details=(string)e.Result;
                        string a=Field222(image.Details,"Architecture").ToLowerInvariant().Replace("amd64","x64"),v=Field222(image.Details,"Edition");
                        bool unknown222=a==""||v==""||arch=="nieznana"||String.IsNullOrEmpty(edition)||edition=="Unknown";
                        bool wrong=(a!=""&&arch!="nieznana"&&a!=arch)||(v!=""&&edition!=""&&edition!="Unknown"&&!String.Equals(v,edition,StringComparison.OrdinalIgnoreCase));
                        info.Text=(wrong?"Niezgodna architektura lub edycja. Wybierz inny obraz.":unknown222?"Nie udało się automatycznie potwierdzić edycji lub architektury. Sprawdź ręcznie przed użyciem.":"Potwierdź zgodność danych poniżej. DISM użyje /LimitAccess bez Windows Update.")+Environment.NewLine+image.PathName+Environment.NewLine+image.Details;
                        accept.Enabled=!wrong;
                    };read.RunWorkerAsync();
                };
                window.Shown+=delegate{
                    var load=new BackgroundWorker();
                    load.DoWork+=delegate(object sender,DoWorkEventArgs e){string path=Mount222(file);e.Result=Parse222(path,Inspect222(path,0));};
                    load.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                        load.Dispose();if(window.IsDisposed||!window.Visible)return;
                        if(e.Error!=null){info.Text=e.Error.Message;return;}
                        foreach(var image in (List<Image222>)e.Result)select.Items.Add(image);
                        select.Enabled=true;info.Text="Wybierz edycję z listy powyżej.";
                    };load.RunWorkerAsync();
                };
                return window.ShowDialog(owner)==DialogResult.OK&&accept.Enabled?select.SelectedItem as Image222:null;
            }
        }
        private string Repair217(bool repair,Stop217 stop,BackgroundWorker job,Image222 source){
            string windows=Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string system=Environment.Is64BitOperatingSystem&&!Environment.Is64BitProcess?Path.Combine(windows,"Sysnative"):Environment.SystemDirectory;
            string dir=Path.Combine(dataRoot,"KontrolaWindows",DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"));
            Directory.CreateDirectory(dir);
            string path=Path.Combine(dir,"Podsumowanie.txt");
            var b=new StringBuilder();
            b.AppendLine(repair?"Naprawa i kontrola Windows":"Kontrola bez naprawy");
            b.AppendLine(DateTime.Now.ToString("G")+" • "+Environment.OSVersion);
            b.AppendLine("Raporty • "+dir);
            b.AppendLine(Path.Combine(windows,@"Logs\DISM\dism.log"));
            b.AppendLine(Path.Combine(windows,@"Logs\CBS\CBS.log"));
            string[] args=Plan221(repair);
            if(repair&&source!=null){
                args[1]+=Source222(source.PathName,source.Index);
                b.AppendLine("Źródło lokalne • "+source.PathName+" • "+source.ToString());
                File.WriteAllText(Path.Combine(dir,"Edycja.txt"),source.Details,Encoding.UTF8);
            }
            string[] names=repair?new string[]{"Kontrola obrazu przed naprawą","Naprawa obrazu","Naprawa plików systemowych","Kontrola obrazu po naprawie","Weryfikacja plików po naprawie"}:new string[]{"Kontrola obrazu","Weryfikacja plików systemowych"};
            int done=0;
            try{
                for(int i=0;i<args.Length;i++){
                    if(stop.Requested){b.AppendLine("Zatrzymano na życzenie przed następnym etapem.");break;}
                    if(i==1&&source!=null){
                        string latest222=Inspect222(source.PathName,source.Index);
                        foreach(string key222 in new string[]{"Name","Architecture","Edition","Version","ServicePack Build"})
                            if(!String.Equals(Field222(latest222,key222),Field222(source.Details,key222),StringComparison.OrdinalIgnoreCase))
                                throw new IOException("Zmieniły się dane źródła. Wybierz obraz ponownie.");
                    }
                    bool dism=args[i].StartsWith("/Online",StringComparison.Ordinal);
                    string exe=Path.Combine(system,dism?"dism.exe":"sfc.exe");
                    string title=(i+1)+" / "+args.Length+" • "+names[i];
                    string detail=Path.Combine(dir,(i+1).ToString("00")+(dism?"_DISM.txt":"_SFC.txt"));
                    b.AppendLine().AppendLine(title).AppendLine(exe+" "+args[i]);
                    b.AppendLine("Start "+DateTime.Now.ToString("T"));
                    File.WriteAllText(path,b.ToString(),Encoding.UTF8);
                    job.ReportProgress(i*100/args.Length,b.ToString()+"Trwa operacja. Możesz zatrzymać kolejne etapy.");
                    var command=new ProcessStartInfo(exe,args[i]){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,CreateNoWindow=true};
                    command.StandardOutputEncoding=dism?Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage):Encoding.Unicode;
                    var errors=new StringBuilder();var tail=new Queue<string>();int code;
                    var watch=Stopwatch.StartNew();
                    using(var proc=new Process{StartInfo=command})
                    using(var writer=new StreamWriter(detail,false,Encoding.UTF8)){
                        proc.ErrorDataReceived+=delegate(object sender,DataReceivedEventArgs e){if(e.Data!=null)errors.AppendLine(e.Data);};
                        proc.Start();proc.BeginErrorReadLine();
                        string line;
                        while((line=proc.StandardOutput.ReadLine())!=null){
                            line=line.Replace("\0","").Trim();if(line.Length==0)continue;
                            writer.WriteLine(line);if(tail.Count>=10)tail.Dequeue();tail.Enqueue(line);
                        }
                        proc.WaitForExit();code=proc.ExitCode;
                        writer.Write(errors.ToString());
                    }
                    b.AppendLine("Koniec "+DateTime.Now.ToString("T")+" • "+watch.Elapsed.ToString().Split('.')[0]);
                    foreach(string line in tail)b.AppendLine(line);
                    if(errors.Length>0)b.AppendLine(errors.ToString());
                    b.AppendLine("Kod "+code+" • 0x"+unchecked((uint)code).ToString("X8"));
                    b.AppendLine(Hint221(code));
                    b.AppendLine("Pełny zapis • "+Path.GetFileName(detail));
                    if(code!=0){b.AppendLine("Sekwencja zatrzymana. Dalsze etapy pominięto.");break;}
                    done++;
                    File.WriteAllText(path,b.ToString(),Encoding.UTF8);
                    job.ReportProgress(done*100/args.Length,b.ToString());
                }
            }catch(Exception ex){b.AppendLine("Przerwano • "+ex.GetBaseException().Message);}
            b.AppendLine("Etapy zakończone kodem 0 • "+done+" / "+args.Length);
            b.AppendLine("Oceń komunikaty końcowe DISM i SFC. Sam kod 0 nie potwierdza usunięcia wszystkich problemów.");
            File.WriteAllText(path,b.ToString(),Encoding.UTF8);return b.ToString();
        }
        private sealed class Stop217{public volatile bool Requested;public volatile string Reason;public volatile int Passes;}
        private void Watch217(Stop217 stop,int[] limits){
            try{
                while(!stop.Requested){
                    foreach(var t in ReadThermalSamples()){
                        int k=t.Group=="CPU"?2:t.Group=="GPU"?3:4;
                        if(t.Degrees>=limits[k]){
                            stop.Reason="Przerwano po osiągnięciu progu • "+t.Caption+" • "+t.Degrees.ToString("F1")+" °C";
                            stop.Requested=true;return;
                        }
                    }
                    System.Threading.Thread.Sleep(1200);
                }
            }catch(Exception ex){stop.Reason="Przerwano odczyt temperatur • "+ex.Message;stop.Requested=true;}
        }
        private static byte Pattern219(int offset,int pass){
            unchecked{
                int pattern=((offset>>16)+pass)&7;
                byte address=(byte)(offset^(offset>>8)^(offset>>16)^(offset>>24)^(pass>>3));
                switch(pattern){
                    case 0:return 0;
                    case 1:return 255;
                    case 2:return 85;
                    case 3:return 170;
                    case 4:return address;
                    case 5:return (byte)~address;
                    case 6:return (byte)(1<<(offset&7));
                    default:return (byte)~(1<<(offset&7));
                }
            }
        }
        private string Load217(int mode,int seconds,int mb,Stop217 stop){
            var b=new StringBuilder();var sw=Stopwatch.StartNew();int passes=0;double peak=0;int drops=0,readings=0;
            if(mode==2){
                string tool=Path.Combine(Environment.SystemDirectory,"winsat.exe");
                if(!File.Exists(tool))return "Brak WinSAT w tym systemie. Test GPU pominięty.";
                using(var proc=Process.Start(new ProcessStartInfo(tool,"d3d -time "+seconds){UseShellExecute=false})){
                    while(!proc.WaitForExit(250)){
                        bool timedOut=sw.Elapsed.TotalSeconds>seconds+15;
                        if(stop.Requested||timedOut){
                            try{if(!proc.HasExited)proc.Kill();}catch(InvalidOperationException){if(!proc.HasExited)throw;}
                            return stop.Requested?"Przerwano próbę WinSAT.":"Przekroczono limit czasu próby WinSAT.";
                        }
                    }
                    return "WinSAT Direct3D • kod "+proc.ExitCode+" • "+sw.Elapsed.TotalSeconds.ToString("F1")+" s. Kod różny od zera oznacza nieudaną próbę. Sprawdź dostępność D3D i sterownik. Wynik nie potwierdza stabilności GPU.";
                }
            }
            if(mode==1){
                byte[] block=new byte[mb*1024*1024];
                while(sw.Elapsed.TotalSeconds<seconds&&!stop.Requested){
                    for(int j=0;j<block.Length;j+=65536){
                        if(stop.Requested)return "Przerwano test RAM. Pełne przebiegi "+passes;
                        for(int k=j;k<j+65536;k++)block[k]=Pattern219(k,passes);
                    }
                    for(int j=0;j<block.Length;j++){
                        if((j&65535)==0&&stop.Requested)return "Przerwano test RAM. Pełne przebiegi "+passes;
                        byte expected219=Pattern219(j,passes);
                        if(block[j]!=expected219)return "Błąd bufora RAM • przebieg "+(passes+1)+" • offset "+j+" • oczekiwano 0x"+expected219.ToString("X2")+" • odczytano 0x"+block[j].ToString("X2");
                    }
                    passes++;stop.Passes=passes;
                }
                if(stop.Requested)return "Przerwano test RAM. Pełne przebiegi "+passes;
                if(passes==0)return "Nie ukończono żadnego przebiegu RAM.";
                return "RAM • "+mb+" MiB • pełne cykle 8 wzorców na każdy blok "+(passes/8)+" • pełne przebiegi "+passes+" • bez wykrytej niezgodności w badanym buforze. Test obejmuje pamięć przydzieloną procesowi.";
            }
            int count=Math.Max(1,Math.Min(32,Environment.ProcessorCount-1));
            Exception cpuError217=null;var threads=new List<System.Threading.Thread>();
            try{
                for(int i=0;i<count;i++){
                    var thread=new System.Threading.Thread(new System.Threading.ThreadStart(delegate{
                        try{using(var sha=SHA256.Create()){
                            byte[] bytes=new byte[65536];
                            while(!stop.Requested&&sw.Elapsed.TotalSeconds<seconds)bytes[0]=sha.ComputeHash(bytes)[0];
                        }}catch(Exception ex217){cpuError217=ex217;stop.Requested=true;}
                    }));thread.IsBackground=true;thread.Priority=System.Threading.ThreadPriority.BelowNormal;thread.Start();threads.Add(thread);
                }
                while(!stop.Requested&&sw.Elapsed.TotalSeconds<seconds){
                    try{
                        using(var q=CreateTimedWmiSearcher(@"root\CIMV2","SELECT ProcessorFrequency,PercentProcessorTime FROM Win32_PerfFormattedData_Counters_ProcessorInformation WHERE Name='_Total'",3))
                        using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                            double mhz=Convert.ToDouble(r["ProcessorFrequency"]),load=Convert.ToDouble(r["PercentProcessorTime"]);
                            if(mhz<=0)continue;readings++;
                            bool drop=Drop217(mhz,load,peak);
                            if(load>=70)peak=Math.Max(peak,mhz);
                            if(drop)drops++;
                            b.AppendLine(DateTime.Now.ToString("T")+" • "+mhz+" MHz • CPU "+load+"%"+(drop?" • spadek":""));
                        }
                    }catch(Exception ex){if(b.Length==0)b.AppendLine(ex.Message);}
                    System.Threading.Thread.Sleep(850);
                }
                b.Insert(0,(stop.Requested?"Przerwano":"Zakończono")+" • wątki "+count+" • odczyty MHz "+readings+" • próbki ze spadkiem "+drops+Environment.NewLine);
                b.AppendLine(readings==0?"Brak danych o taktowaniu.":"Spadek oznacza ponad 15% poniżej maksimum sesji przy obciążeniu ≥70%. Przyczyna wymaga sprawdzenia temperatur i zasilania.");
            }finally{stop.Requested=true;foreach(var thread in threads)thread.Join();}
            if(cpuError217!=null)throw cpuError217;return b.ToString();
        }
        private void Graphics220(){
            if(labBusy217){MessageBox.Show(this,"Zakończ bieżące zadanie przed otwarciem testu grafiki.");return;}
            try{
                string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Grafika");
                Directory.CreateDirectory(folder);
                string page=Path.Combine(folder,"KCS_GPU_FIX237.html");
                File.WriteAllText(page,@"<!doctype html><html lang=""pl""><meta charset=""utf-8""><meta name=""viewport"" content=""width=device-width,initial-scale=1""><title>KCS • Test grafiki</title>
<style>
*{box-sizing:border-box}body{margin:auto;max-width:1200px;padding:4vw;background:#0d1522;color:#edf6ff;font:16px/1.5 ""Segoe UI"",sans-serif}small{color:#66e5cc;letter-spacing:.14em}h1{font-size:clamp(26px,4vw,42px);margin:6px 0 16px}main{display:grid;grid-template-columns:minmax(0,2fr) minmax(270px,1fr);gap:20px}section{background:#192638;border:1px solid #33465d;border-radius:16px;padding:20px}canvas{width:100%;aspect-ratio:16/9;background:#09111c;border-radius:10px}b{color:#71eed2;font-size:30px}p{color:#bed0e4;overflow-wrap:anywhere}button,select{font:inherit;border:1px solid #57718b;border-radius:8px;padding:10px;background:#22364b;color:white;margin:5px 0;width:100%}button{cursor:pointer;font-weight:600}button:first-of-type{background:#65ead0;color:#092426}button:disabled{opacity:.45;cursor:default}label{display:block;margin-top:8px}#log{white-space:pre-wrap}#stop{border-color:#ee947d} @media(max-width:800px){main{grid-template-columns:1fr}}
</style>
<small>KOMPUTEROWE CENTRUM SERWISU / GPU</small><h1>Grafika 3D i pamięć tekstur</h1>
<main><section><canvas id=""scene"" width=""640"" height=""360""></canvas><br><b id=""fps"">— FPS</b><p id=""stats""></p><p id=""gpu""></p><p id=""log"" role=""status"">Wybierz próbę. Podczas pomiaru pozostaw kartę na pierwszym planie.</p><button id=""save"" disabled>Pobierz raport TXT</button></section>
<section><label>Rozdzielczość renderowania<select id=""res""><option value=""640"">640 × 360</option><option value=""1280"">1280 × 720</option><option value=""1920"">1920 × 1080</option></select></label>
<label>Czas próby 3D<select id=""duration""><option>10</option><option selected>30</option><option>60</option><option>120</option></select> sekund</label>
<button id=""draw"">Rozpocznij test 3D</button>
<label>Rozmiar danych tekstur<select id=""size""><option>16</option><option>32</option><option>64</option><option>128</option></select> MiB</label>
<button id=""mem"">Sprawdź zapis i odczyt tekstur</button><button id=""stop"" disabled>Zatrzymaj</button></section></main>
<p>Próba działa lokalnie w WebGL 2. Przeglądarka wybiera układ graficzny i może korzystać z renderowania programowego lub pamięci współdzielonej. Odświeżanie ekranu może ograniczać FPS. Test tekstur obejmuje wyłącznie przydzielone dane. Nie potwierdza sprawności całej VRAM.</p>
<p>Obserwuj temperatury w KCS. Ta karta nie ma automatycznego wyłączenia termicznego. W razie nadmiernego nagrzania zatrzymaj próbę. Zamknięcie aplikacji KCS nie zamyka karty.</p>
<script>
'use strict';
const el=id=>document.getElementById(id),canvas=el('scene'),gl=canvas.getContext('webgl2',{antialias:false,preserveDrawingBuffer:true}),log=el('log');
let busy=false,halt=false,program,loc,details='',lost=false;
function controls(on){busy=on;for(const id of ['draw','mem','res','duration','size'])el(id).disabled=on||lost||!gl;el('stop').disabled=!on;el('save').disabled=on||!details}
function check(){if(lost||gl.isContextLost())throw Error('Utracono kontekst grafiki. Odśwież kartę i zmniejsz obciążenie.');const e=gl.getError();if(e)throw Error('WebGL '+e+'. Zmniejsz rozdzielczość lub rozmiar danych.')}
canvas.addEventListener('webglcontextlost',()=>{lost=true;halt=true;log.textContent='Utracono kontekst grafiki. Odśwież kartę.';controls(busy)});
document.addEventListener('visibilitychange',()=>{if(document.hidden&&busy)halt=true});
function shader(type,src){let s=gl.createShader(type);gl.shaderSource(s,src);gl.compileShader(s);if(!gl.getShaderParameter(s,gl.COMPILE_STATUS))throw Error(gl.getShaderInfoLog(s));return s}
function init(){
program=gl.createProgram();
gl.attachShader(program,shader(gl.VERTEX_SHADER,`#version 300 es
void main(){vec2 p=vec2(float((gl_VertexID<<1)&2),float(gl_VertexID&2));gl_Position=vec4(p*2.-1.,0.,1.);}`));
gl.attachShader(program,shader(gl.FRAGMENT_SHADER,`#version 300 es
precision highp float;
uniform vec3 u;out vec4 color;
mat2 rot(float a){float c=cos(a),s=sin(a);return mat2(c,s,-s,c);}
vec2 field(vec3 p){
 p.xz=rot(.45*u.z)*p.xz;p.xy=rot(.24*u.z)*p.xy;
 vec2 best=vec2(9.,0.);
 for(int i=0;i<3;i++){
 float k=float(i);vec3 q=p;q.yz=rot(.82+k*.87+.32*sin(u.z+k))*q.yz;
 q.xy=rot(.2*k*u.z)*q.xy;
 float a=atan(q.y,q.x);float d=length(vec2(length(q.xy)-(1.28-.34*k),q.z))-.105+.008*cos(42.*a);
 if(d<best.x)best=vec2(d,k);
 }return best;}
void main(){
 vec2 uv=(2.*gl_FragCoord.xy-u.xy)/u.y;vec3 ro=vec3(0.,0.,4.5),rd=normalize(vec3(uv,-2.55));
 vec3 col=vec3(.009,.018,.038)+vec3(.015,.05,.085)*exp(-dot(uv,uv)*1.8);
 float t=2.7;vec2 h=vec2(1.);
 for(int i=0;i<96;i++){h=field(ro+t*rd);if(h.x<.001||t>6.2)break;t+=h.x*.78;}
 if(h.x<.001&&t<6.2){vec3 p=ro+t*rd;vec2 e=vec2(.001,0.);
 vec3 n=normalize(vec3(field(p+e.xyy).x,field(p+e.yxy).x,field(p+e.yyx).x)-h.x);
 vec3 base=h.y<.5?vec3(.05,.78,.69):h.y<1.5?vec3(.28,.41,1.):vec3(1.,.47,.13);
 vec3 l=normalize(vec3(-.6,.9,.7));vec3 r=reflect(rd,n);
 col=base*(.16+.78*max(0.,dot(n,l))+.65*pow(1.-max(0.,dot(n,-rd)),3.))+vec3(.9)*pow(max(dot(r,l),0.),38.)+base*.55*smoothstep(.86,.98,r.y);
 }color=vec4(pow(col,vec3(.4545)),1.);}`));
gl.linkProgram(program);if(!gl.getProgramParameter(program,gl.LINK_STATUS))throw Error(gl.getProgramInfoLog(program));loc=gl.getUniformLocation(program,'u');render(1)}
function render(t){gl.bindFramebuffer(gl.FRAMEBUFFER,null);gl.viewport(0,0,canvas.width,canvas.height);gl.useProgram(program);gl.uniform3f(loc,canvas.width,canvas.height,t);gl.drawArrays(gl.TRIANGLES,0,3);check()}
const tick=()=>new Promise(resolve=>setTimeout(resolve,0));
async function draw(){
canvas.width=+el('res').value;canvas.height=canvas.width*9/16;
const limit=+el('duration').value*1000;render(0);gl.finish();
let start=performance.now(),last=start,count=0,prev=0,rates=[];
while(!halt){
 await new Promise(requestAnimationFrame);if(halt)break;
 render((performance.now()-start)/1000);count++;
 const now=performance.now();
 if(now-last>=500){let rate=(count-prev)*1000/(now-last);rates.push(rate);el('fps').textContent=rate.toFixed(1)+' FPS';prev=count;last=now}
 el('stats').textContent=canvas.width+' × '+canvas.height+' • '+((now-start)/1000).toFixed(1)+' s • '+count+' klatek';
 if(now-start>=limit)break;
}
gl.finish();check();let time=(performance.now()-start)/1000;
return 'Średnia '+(count/Math.max(.001,time)).toFixed(1)+' FPS • '+time.toFixed(2)+' s'+(rates.length?'\nMin / maks w oknach ≥ 0,5 s • '+Math.min(...rates).toFixed(1)+' / '+Math.max(...rates).toFixed(1)+' FPS':'')}
function fill(a,i,p){for(let j=0;j<a.length;j++){let x=(j^(j>>>8)^(j>>>16)^(i*37))&255;a[j]=p===0?x:p===1?255-x:p===2?((j+i)&1?170:85):((j+i)&1?85:170)}}
async function memory(){
const n=+el('size').value/4,tex=[],fb=gl.createFramebuffer(),a=new Uint8Array(4194304),b=new Uint8Array(a.length);
let checked=0;el('stats').textContent=(4*n)+' MiB • 4 wzorce';
try{
if(!fb)throw Error('Brak bufora odczytu');
for(let i=0;i<n;i++){let t=gl.createTexture();if(!t)throw Error('Brak tekstury');tex.push(t);gl.bindTexture(gl.TEXTURE_2D,t);gl.texStorage2D(gl.TEXTURE_2D,1,gl.RGBA8UI,1024,1024);check()}
gl.bindFramebuffer(gl.FRAMEBUFFER,fb);
for(let p=0;p<4;p++){
 for(let i=0;i<n;i++){if(halt)return 'Sprawdzono '+checked+' MiB';fill(a,i,p);gl.bindTexture(gl.TEXTURE_2D,tex[i]);gl.texSubImage2D(gl.TEXTURE_2D,0,0,0,1024,1024,gl.RGBA_INTEGER,gl.UNSIGNED_BYTE,a);check();log.textContent='Wzorzec '+(p+1)+'/4 • zapis '+(i+1)+'/'+n;await tick()}
 for(let i=0;i<n;i++){if(halt)return 'Sprawdzono '+checked+' MiB';fill(a,i,p);gl.framebufferTexture2D(gl.FRAMEBUFFER,gl.COLOR_ATTACHMENT0,gl.TEXTURE_2D,tex[i],0);
 if(gl.checkFramebufferStatus(gl.FRAMEBUFFER)!==gl.FRAMEBUFFER_COMPLETE)throw Error('Brak obsługi odczytu tekstury');
 gl.readPixels(0,0,1024,1024,gl.RGBA_INTEGER,gl.UNSIGNED_BYTE,b);check();
 for(let j=0;j<a.length;j++)if(a[j]!==b[j])throw Error('Wzorzec '+(p+1)+', tekstura '+(i+1)+', bajt '+j+', oczekiwano '+a[j]+', odczytano '+b[j]);
 checked+=4;log.textContent='Porównano '+checked+' / '+(16*n)+' MiB';await tick()}
}
return 'Bez różnic w badanych teksturach. Łącznie porównano '+checked+' MiB w czterech przebiegach.'
}finally{gl.bindFramebuffer(gl.FRAMEBUFFER,null);gl.deleteFramebuffer(fb);for(const t of tex)gl.deleteTexture(t)}}
async function run(fn){if(busy)return;halt=false;details='';controls(true);el('fps').textContent='— FPS';el('stats').textContent='';log.textContent='Trwa próba…';
try{const result=await fn();check();log.textContent=(halt?'Przerwano. ':'Zakończono. ')+result}catch(e){log.textContent='Próba nieukończona • '+e.message}
finally{details=[new Date().toLocaleString('pl-PL'),fn===draw?'KCS • WebGL 2 • grafika 3D':'KCS • WebGL 2 • tekstury',el('gpu').textContent,el('stats').textContent,log.textContent,'Wynik dotyczy przeglądarki i przydzielonych zasobów.'].join('\r\n');controls(false)}}
el('draw').onclick=()=>run(draw);el('mem').onclick=()=>run(memory);el('stop').onclick=()=>{halt=true};
el('save').onclick=()=>{let a=document.createElement('a');a.href=URL.createObjectURL(new Blob(['\ufeff',details],{type:'text/plain;charset=utf-8'}));a.download='KCS_GPU_'+Date.now()+'.txt';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),5000)};
try{if(!gl)throw Error('Brak WebGL 2. Sprawdź przeglądarkę i sterownik.');let ext=gl.getExtension('WEBGL_debug_renderer_info');el('gpu').textContent=gl.getParameter(ext?ext.UNMASKED_RENDERER_WEBGL:gl.RENDERER);init()}catch(e){lost=true;log.textContent=e.message}controls(false)
</script></html>
",Encoding.UTF8);
                Process.Start(new ProcessStartInfo(page){UseShellExecute=true});
            }catch(Exception ex){MessageBox.Show(this,"Nie udało się otworzyć lokalnego testu grafiki. "+ex.Message);}
        }
        private static void SaveDiagnosticText(string destination,string report){
            string temporary=Path.Combine(Path.GetDirectoryName(destination),Guid.NewGuid().ToString("N")+".tmp");
            try{
                File.WriteAllText(temporary,report,Encoding.UTF8);
                if(File.Exists(destination))File.Replace(temporary,destination,null);
                else File.Move(temporary,destination);
            }finally{
                try{File.Delete(temporary);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
        private void Lab217(int mode){
            string[] names={"Obciążenie CPU i taktowanie","Sprawdzenie bufora RAM","Grafika Direct3D • WinSAT","Internet, router i NAS","Ocena kondycji komputera","Kontrola Windows • DISM i SFC","Naprawa Windows • DISM i SFC"};
            var f=new Form{Text="Diagnostyka komputera",Font=new Font("Segoe UI",10),Size=new Size(980,680),MinimumSize=new Size(520,460),StartPosition=FormStartPosition.CenterParent,AutoScroll=true};
            var top=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(10),WrapContents=true};
            var pick=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=280};pick.Items.AddRange(names);
            var duration=new NumericUpDown{Minimum=10,Maximum=3600,Value=30,Width=75};
            var presets219=new FlowLayoutPanel{AutoSize=true,Margin=Padding.Empty};
            foreach(int minutes219 in new int[]{15,30,60}){
                int selected219=minutes219;
                var preset219=new Button{AutoSize=true,Text=selected219+" min"};
                preset219.Click+=delegate{duration.Value=selected219*60;};
                presets219.Controls.Add(preset219);
            }
            var memory=new NumericUpDown{Minimum=32,Maximum=512,Increment=32,Value=128,Width=72};
            var nas=new TextBox{Width=210};
            var start=new Button{Text="Uruchom",AutoSize=true};var stop=new Button{Text="Zatrzymaj",AutoSize=true,Enabled=false};
            var pdf=new Button{Text="Raport PDF",AutoSize=true,Enabled=false};
            var txt=new Button{Text="Raport TXT",AutoSize=true,Enabled=false};
            pdf.EnabledChanged+=delegate{txt.Enabled=pdf.Enabled;};
            var monitor=new Button{Text="Wykresy i alarmy",AutoSize=true};
            var secondsLabel=new Label{Text="Sekundy",AutoSize=true};var memoryLabel=new Label{Text="RAM MiB",AutoSize=true};
            var nasLabel=new Label{Text="NAS: host, IP lub folder UNC",AutoSize=true};
            var graphics220=new Button{Text="3D, FPS i tekstury",AutoSize=true};
            graphics220.Click+=delegate{Graphics220();};
            var logs221=new Button{Text="Historia kontroli i napraw",AutoSize=true};
            logs221.Click+=delegate{
                try{string folder=Path.Combine(dataRoot,"KontrolaWindows");Directory.CreateDirectory(folder);Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});}
                catch(Exception ex){MessageBox.Show(f,ex.Message);}
            };
            var progress221=new ProgressBar{Dock=DockStyle.Top,Height=12};
            var local222=new CheckBox{Text="Napraw z ISO / WIM / ESD bez Windows Update",AutoSize=true};
            top.Controls.Add(logs221);top.Controls.Add(local222);
            var sessionText=new Button{Text="Zapisz sesję TXT",AutoSize=true,Enabled=false};
            top.Controls.AddRange(new Control[]{pick,secondsLabel,duration,presets219,memoryLabel,memory,nasLabel,nas,start,stop,monitor,txt,pdf,sessionText,graphics220});
            var output=new TextBox{Dock=DockStyle.Fill,Multiline=true,ScrollBars=ScrollBars.Vertical,ReadOnly=true,Font=new Font("Segoe UI",11),BackColor=Color.FromArgb(22,34,49),ForeColor=Color.White};
            var status=new Label{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(10)};
            f.Controls.Add(output);f.Controls.Add(progress221);f.Controls.Add(top);f.Controls.Add(status);
            Stop217 token=null;var timer=new System.Windows.Forms.Timer{Interval=500};var watch=new Stopwatch();
            timer.Tick+=delegate{status.Text="Czas • "+watch.Elapsed.ToString().Split('.')[0]+(pick.SelectedIndex<=2?" / "+TimeSpan.FromSeconds((double)duration.Value).ToString():"")+(token!=null&&pick.SelectedIndex==1?" • przebiegi RAM "+token.Passes+" • cykle "+(token.Passes/8):"")+(token!=null&&token.Requested?" • kończenie pracy":"");};
            string[] lastReports=new string[names.Length];
            string description217="";
            pick.SelectedIndexChanged+=delegate{
                int m=pick.SelectedIndex;
                presets219.Visible=m<2;duration.Maximum=m==2?120:3600;secondsLabel.Visible=duration.Visible=m<=2;memoryLabel.Visible=memory.Visible=m==1;nasLabel.Visible=nas.Visible=m==3;
                local222.Visible=m==6;logs221.Visible=progress221.Visible=m>=5;progress221.Value=0;stop.Visible=m<=2||m>=5;stop.Text=m>=5?"Zatrzymaj po etapie":"Zatrzymaj";pdf.Enabled=false;status.Text="Gotowe do uruchomienia.";
                description217=new string[]{
                    "CPU • obliczenia SHA-256 na maksymalnie 32 wątkach. Pomiar MHz zależy od liczników Windows. Otwórz wykresy i obserwuj temperatury. Zatrzymaj próbę przy nadmiernym nagrzewaniu.",
                    "RAM • osiem wzorców zmienia się pomiędzy blokami 64 KiB. Po ośmiu pełnych przebiegach każdy blok przechodzi wszystkie wzorce. Ostatni przebieg może potrwać dłużej niż zadany czas.",
                    "GPU • pojedyncza próba WinSAT Direct3D na domyślnej karcie. Obsługa zależy od wersji Windows. Obserwuj temperaturę. Test nie obejmuje całej pamięci VRAM.",
                    "Sprawdzę aktywne karty, bramy, DNS i TCP 443 do www.microsoft.com. Opcjonalnie podaj host NAS do prób ping, SMB i HTTPS. Nie zapisuję plików na NAS.",
                    "Sprawdzę dostępne temperatury, obciążenie, wolne miejsce i kody urządzeń. Raport wskaże również brakujące dane.",
                    "Kontrola obrazu Windows i weryfikacja plików systemowych. Po błędzie pierwszego etapu drugi zostanie pominięty.",
                    "Pięć etapów • kontrola obrazu, naprawa DISM, naprawa SFC, ponowna kontrola obrazu i weryfikacja plików. Błąd lub wymagany restart zatrzymuje sekwencję. Zapisz pracę i wykonaj kopię danych. DISM może użyć Windows Update. Nie zamykaj programu podczas pracy. Wynik pojawi się po zakończeniu."
                }[m];
                output.Text=lastReports[m]??description217;
                pdf.Enabled=lastReports[m]!=null;
                if(pdf.Enabled)status.Text="Ostatni wynik w tej sesji.";
            };
            pick.SelectedIndex=mode;
            monitor.Click+=delegate{Live213();};
            sessionText.Click+=delegate{
                var combined=new StringBuilder();
                combined.AppendLine("Sesja diagnostyczna • "+DateTime.Now.ToString("G"));
                foreach(string entry in lastReports){
                    if(entry!=null)combined.AppendLine().AppendLine(entry);
                }
                using(var dialog=new SaveFileDialog{Title="Zapisz wyniki sesji",Filter="Raport tekstowy (*.txt)|*.txt",DefaultExt="txt",FileName="Sesja_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                    if(dialog.ShowDialog(f)!=DialogResult.OK)return;
                    try{SaveDiagnosticText(dialog.FileName,combined.ToString());}
                    catch(Exception ex){MessageBox.Show(f,"Nie udało się zapisać sesji. "+ex.Message);}
                }
            };
            txt.Click+=delegate{
                using(var dialog=new SaveFileDialog{Title="Zapisz raport diagnostyczny",Filter="Raport tekstowy (*.txt)|*.txt",DefaultExt="txt",FileName="Diagnostyka_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                    if(dialog.ShowDialog(f)!=DialogResult.OK)return;
                    try{SaveDiagnosticText(dialog.FileName,output.Text);}
                    catch(Exception ex){MessageBox.Show(f,"Nie udało się zapisać raportu. "+ex.Message);}
                }
            };
            pdf.Click+=delegate{SaveComparison191(output.Text,names[pick.SelectedIndex]);};
            stop.Click+=delegate{if(token!=null)token.Requested=true;stop.Enabled=false;};
            f.FormClosing+=delegate(object sender,FormClosingEventArgs e){if(token!=null&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;MessageBox.Show(f,"Poczekaj na zakończenie operacji. Test obciążenia możesz zatrzymać przyciskiem.");}};
            f.FormClosed+=delegate{timer.Dispose();if(token!=null)token.Requested=true;};
            start.Click+=delegate{
                if(isBusy){MessageBox.Show(f,"Poczekaj na zakończenie operacji głównej.");return;}
                if(labBusy217){MessageBox.Show(f,"Poczekaj na zakończenie zadania diagnostycznego w drugim oknie.");return;}
                int m=pick.SelectedIndex,seconds=(int)duration.Value,mb=(int)memory.Value;string host=nas.Text.Trim();
                string share=null;
                if(m==3 && host.StartsWith(@"\\",StringComparison.Ordinal)){
                    share=host.TrimEnd('\\');
                    string[] parts=share.Substring(Math.Min(2,share.Length)).Split('\\');
                    if(parts.Length<2 || Uri.CheckHostName(parts[0])==UriHostNameType.Unknown || parts[0]=="." || parts[0]=="?" ||
                        Array.Exists(parts,delegate(string part){return part.Length==0 || part=="." || part==".." || part.IndexOfAny(Path.GetInvalidFileNameChars())>=0;})){
                        MessageBox.Show(f,@"Podaj folder sieciowy w formacie \\serwer\udział lub \\serwer\udział\folder.");return;
                    }
                    host=parts[0];
                }
                if(m==3&&host.Length>0&&Uri.CheckHostName(host)==UriHostNameType.Unknown){MessageBox.Show(f,"Podaj nazwę hosta, adres IP lub ścieżkę UNC do folderu.");return;}
                Image222 source222=null;
                if(m==6&&local222.Checked){source222=Choose222(f);if(source222==null)return;}
                string prompt222=source222==null?description217:description217.Replace("DISM może użyć Windows Update.","DISM użyje źródła lokalnego. Nie odłączaj nośnika.")+Environment.NewLine+source222.PathName+" • "+source222.ToString();
                if((m<=2||m==6)&&MessageBox.Show(f,prompt222+Environment.NewLine+(m<=2?"Próba może działać bez czujników. Obserwuj temperatury. Dostępny odczyt CPU, GPU lub Hot Spot na poziomie zapisanego progu zatrzymuje próbę.\r\n":"")+"Uruchomić "+names[m]+"?",names[m],MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                local222.Enabled=false;labBusy217=true;token=new Stop217();var current=token;
                presets219.Enabled=start.Enabled=pick.Enabled=duration.Enabled=memory.Enabled=nas.Enabled=pdf.Enabled=false;stop.Enabled=m<=2||m>=5;progress221.Value=0;
                output.Text=names[m]+" • trwa praca…";watch.Reset();watch.Start();timer.Start();
                var job=new BackgroundWorker{WorkerReportsProgress=true};
                job.ProgressChanged+=delegate(object sender,ProgressChangedEventArgs e){
                    if(f.IsDisposed||token!=current)return;
                    progress221.Value=e.ProgressPercentage;output.Text=(string)e.UserState;
                    output.SelectionStart=output.TextLength;output.ScrollToCaret();
                };
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    if(m<=2){
                        int[] saved=Limits217();
                        var guard=new System.Threading.Thread(new System.Threading.ThreadStart(delegate{Watch217(current,saved);}));
                        guard.IsBackground=true;guard.Start();
                        try{e.Result=Load217(m,seconds,mb,current);}
                        finally{current.Requested=true;}
                        if(current.Reason!=null)e.Result=current.Reason+Environment.NewLine+e.Result;
                        e.Result=e.Result+Environment.NewLine+"Kontrola temperatur obejmuje wyłącznie dostępne czujniki CPU, GPU i Hot Spot. Progi przy starcie • "+saved[2]+" / "+saved[3]+" / "+saved[4]+" °C.";
                    }
                    else if(m==3)e.Result=Network217(host,share);
                    else if(m==4)e.Result=Health217();
                    else e.Result=Repair217(m==6,current,job,source222);
                };
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    labBusy217=false;token=null;job.Dispose();if(f.IsDisposed)return;local222.Enabled=true;
                    timer.Stop();watch.Stop();status.Text="Czas pracy • "+watch.Elapsed.ToString().Split('.')[0];
                    presets219.Enabled=start.Enabled=pick.Enabled=duration.Enabled=memory.Enabled=nas.Enabled=pdf.Enabled=true;stop.Enabled=false;
                    output.Text=names[m]+" • "+DateTime.Now.ToString("G")+" • czas "+watch.Elapsed.ToString().Split('.')[0]+Environment.NewLine+(e.Error==null?(string)e.Result:"Operacja nieukończona • "+e.Error.GetBaseException().Message);
                    lastReports[m]=output.Text;
                    sessionText.Enabled=true;
                };job.RunWorkerAsync();
            };
            f.Show(this);
            if(mode==4)start.PerformClick();
        }

        private readonly HashSet<Panel> scaled217=new HashSet<Panel>();
        private void Fonts217(Control root){
            foreach(Control child in root.Controls){
                Font original=child.Font;
                Fonts217(child);
                child.Font=new Font(original.FontFamily,original.Size*zoom217,original.Style,original.Unit);
            }
        }
        private void ScalePage217(Panel page){
            if(zoom217<=1||!scaled217.Add(page))return;
            page.Disposed+=delegate{scaled217.Remove(page);};
            page.SuspendLayout();
            try{
                Size extent=page.AutoScrollMinSize;
                foreach(Control item in page.Controls){
                    Fonts217(item);
                    Font old=item.Font;item.Font=new Font(old.FontFamily,old.Size*zoom217,old.Style,old.Unit);
                    item.Scale(new SizeF(zoom217,zoom217));
                }
                page.AutoScroll=true;
                page.AutoScrollMinSize=new Size(Extent217(extent.Width,zoom217),Extent217(extent.Height,zoom217));
            }finally{page.ResumeLayout(true);}
        }
        private void Live213(){
            var f=new Form{Text="Wydajność i temperatury",Size=new Size(940,600),MinimumSize=new Size(450,390),StartPosition=FormStartPosition.CenterParent};
            string[] names={"CPU %","RAM %","CPU °C","GPU °C","Hot Spot °C","Dyski °C"};
            var data=new List<double[]>();var times=new List<DateTime>();
            var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(8)};
            var select=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=155};select.Items.AddRange(names);select.SelectedIndex=0;
            var pause=new Button{Text="Pauza",AutoSize=true};var save=new Button{Text="Zapisz CSV",AutoSize=true,Enabled=false};
            var clear=new Button{Text="Wyczyść wykres",AutoSize=true};
            bar.Controls.AddRange(new Control[]{select,pause,save,clear});
            var graph=new PictureBox{Dock=DockStyle.Fill,BackColor=Color.FromArgb(18,29,45)};
            var info=new Label{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(10),Text="Oczekiwanie na pierwszy pomiar…"};
            f.Controls.Add(graph);f.Controls.Add(info);
            int[] limits=Limits217();
            int[] streak=new int[6];bool[] active=new bool[6];
            var history=new List<string>();
            var threshold=new NumericUpDown{Minimum=1,Maximum=100,Value=limits[0],Width=62};
            var report=new Button{Text="Historia i raport PDF",AutoSize=true};
            var warning=new Label{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(8),BackColor=Color.FromArgb(35,53,71),ForeColor=Color.White,Text="Alarm po 3 kolejnych pomiarach. Dopasuj progi do sprzętu."};
            bar.Controls.AddRange(new Control[]{new Label{Text="Próg serii",AutoSize=true,Padding=new Padding(0,5,0,0)},threshold,report});
            f.Controls.Add(warning);
            bool changing=false;
            select.SelectedIndexChanged+=delegate{
                int idx=select.SelectedIndex;if(idx<0)return;
                changing=true;threshold.Maximum=idx<2?100:150;threshold.Value=limits[idx];changing=false;
            };
            threshold.ValueChanged+=delegate{
                int idx=select.SelectedIndex;if(changing||idx<0)return;
                limits[idx]=(int)threshold.Value;
                try{Write217("progi",String.Join(",",Array.ConvertAll(limits,delegate(int value){return value.ToString();})));}catch(Exception ex){MessageBox.Show(f,"Próg działa tylko w tej sesji. "+ex.Message);}
                streak[idx]=0;active[idx]=false;
                history.Add(DateTime.Now.ToString("G")+" • "+names[idx]+" • nowy próg "+limits[idx]+", licznik wyzerowany");
                graph.Invalidate();
            };
            report.Click+=delegate{
                var summary=new StringBuilder();
                summary.AppendLine("Próbki w pamięci • "+data.Count);
                if(data.Count>0)summary.AppendLine(times[0].ToString("G")+" — "+times[times.Count-1].ToString("G"));
                summary.AppendLine("Zapisane progi są orientacyjne. Alarm oznacza trzy kolejne odczyty na poziomie progu lub wyżej.");
                for(int k=0;k<6;k++){
                    int n=0;double min=Double.MaxValue,max=Double.MinValue,sum=0;
                    foreach(double[] row in data){double x=row[k];if(Double.IsNaN(x))continue;n++;sum+=x;min=Math.Min(min,x);max=Math.Max(max,x);}
                    summary.AppendLine(names[k]+" • próg "+limits[k]+" • "+(n==0?"brak odczytu":String.Format("min {0:F1}, średnia {1:F1}, maks {2:F1}, brak {3}/{4}",min,sum/n,max,data.Count-n,data.Count)));
                }
                summary.AppendLine().AppendLine("Historia sesji do chwili otwarcia raportu");
                if(history.Count==0)summary.AppendLine("Brak zarejestrowanych zdarzeń.");
                foreach(string entry in history)summary.AppendLine(entry);
                var win=new Form{Text="Raport pomiarów",Size=new Size(780,540),StartPosition=FormStartPosition.CenterParent};
                var export=new Button{Text="Zapisz PDF",Dock=DockStyle.Bottom,Height=42};
                export.Click+=delegate{SaveComparison191(summary.ToString(),"Wydajność i temperatury");};
                win.Controls.Add(new TextBox{Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,Text=summary.ToString(),Font=new Font("Segoe UI",11)});
                win.Controls.Add(export);win.Show(f);
            };
            f.Controls.Add(bar);
            graph.Paint+=delegate(object sender,PaintEventArgs e){
                int k=select.SelectedIndex;if(k<0)return;
                int w=graph.Width-80,h=graph.Height-95;if(w<40||h<40)return;
                double lo=k<2?0:-30,hi=k<2?100:150;
                var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawString(names[k]+"   •   ostatnie 120 próbek",f.Font,Brushes.White,14,9);
                for(int j=0;j<=5;j++){
                    float y=40+h*j/5f;g.DrawLine(Pens.DarkSlateGray,54,y,54+w,y);
                    g.DrawString((hi-(hi-lo)*j/5).ToString("0"),f.Font,Brushes.Silver,7,y-7);
                }
                float limitY=40+(float)((hi-limits[k])*h/(hi-lo));g.DrawLine(Pens.Orange,54,limitY,54+w,limitY);
                int start=Math.Max(0,data.Count-120),n=0;double sum=0,min=Double.MaxValue,max=Double.MinValue;
                PointF? last=null;
                using(var pen=new Pen(Color.Turquoise,2)){
                    for(int j=start;j<data.Count;j++){
                        double x=data[j][k];if(Double.IsNaN(x)){last=null;continue;}
                        var pt=new PointF(54+w*(j-start)/(float)Math.Max(1,data.Count-start-1),40+(float)((hi-x)*h/(hi-lo)));
                        if(last.HasValue)g.DrawLine(pen,last.Value,pt);
                        g.FillEllipse(Brushes.Turquoise,pt.X-2,pt.Y-2,4,4);last=pt;
                        n++;sum+=x;min=Math.Min(min,x);max=Math.Max(max,x);
                    }
                }
                g.DrawString(n==0?"Brak odczytu dla tej serii":String.Format("Min {0:F1}    Średnia {1:F1}    Maks {2:F1}    Pomiary {3}",min,sum/n,max,n),f.Font,Brushes.White,12,h+55);
            };
            select.SelectedIndexChanged+=delegate{graph.Invalidate();};graph.Resize+=delegate{graph.Invalidate();};
            var timer=new System.Windows.Forms.Timer{Interval=3000};bool busy=false,running=true;
            System.Action sample=delegate{
                if(busy||!running)return;busy=true;var job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Sample213();};
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    busy=false;job.Dispose();if(f.IsDisposed||!running)return;
                    if(e.Error!=null){info.Text=e.Error.Message;return;}
                    double[] values=(double[])e.Result;
                    if(data.Count>=10000){data.RemoveAt(0);times.RemoveAt(0);}
                    data.Add(values);times.Add(DateTime.Now);
                    var alerts=new List<string>();int available=0;
                    for(int k=0;k<6;k++){
                        double x=values[k];bool missing=Double.IsNaN(x);if(!missing)available++;
                        streak[k]=Streak217(x,limits[k],streak[k]);
                        bool high=streak[k]>=3;
                        if(active[k]!=high)history.Add(times[times.Count-1].ToString("G")+" • "+names[k]+" • "+(missing?"utrata odczytu":(high?"przekroczenie ":"poniżej progu ")+x.ToString("F1")+" (próg "+limits[k]+")"));
                        active[k]=high;if(high)alerts.Add(names[k]);
                    }
                    warning.BackColor=alerts.Count>0?Color.DarkRed:Color.FromArgb(35,53,71);
                    warning.Text=(alerts.Count>0?"Alarm • "+String.Join(", ",alerts.ToArray()):"Bez aktywnych alarmów")+" • dostępne serie "+available+"/6 • próg przez 3 pomiary";

                    var s=new StringBuilder(DateTime.Now.ToString("T")+"   •   "+data.Count+" / 10 000");
                    for(int j=0;j<6;j++){if(j%3==0)s.AppendLine();s.Append(names[j]+"   "+(Double.IsNaN(values[j])?"—":values[j].ToString("F1"))+"      ");}
                    info.Text=s.ToString()+Environment.NewLine+"Temperatury pokazują najwyższy dostępny odczyt w grupie."+Environment.NewLine+"CPU i GPU wymagają czujników WMI LibreHardwareMonitor lub OpenHardwareMonitor."+Environment.NewLine+"Kreska oznacza brak danych. Zapisz CSV przed zamknięciem.";
                    save.Enabled=true;graph.Invalidate();
                };job.RunWorkerAsync();
            };
            timer.Tick+=delegate{sample();};
            pause.Click+=delegate{running=!running;pause.Text=running?"Pauza":"Wznów";Array.Clear(streak,0,6);Array.Clear(active,0,6);history.Add(DateTime.Now.ToString("G")+(running?" • wznowienie":" • pauza, liczniki wyzerowane"));warning.Text=running?"Oczekiwanie na pomiar":"Pauza";warning.BackColor=Color.FromArgb(35,53,71);if(running)sample();};
            clear.Click+=delegate{if(MessageBox.Show(f,"Usunąć całą historię tej sesji z pamięci?","Historia",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;data.Clear();times.Clear();history.Clear();Array.Clear(active,0,6);Array.Clear(streak,0,6);warning.Text="Historia wyczyszczona";warning.BackColor=Color.FromArgb(35,53,71);save.Enabled=false;info.Text="Historia wyczyszczona";graph.Invalidate();};
            save.Click+=delegate{
                using(var d=new SaveFileDialog{Filter="CSV|*.csv",FileName="Monitor_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".csv"}){
                    if(d.ShowDialog(f)!=DialogResult.OK)return;
                    try{using(var writer=new StreamWriter(d.FileName,false,Encoding.UTF8)){
                        writer.WriteLine("Czas;"+String.Join(";",names));
                        for(int j=0;j<data.Count;j++){
                            writer.Write(times[j].ToString("yyyy-MM-dd HH:mm:ss"));
                            foreach(double x in data[j])writer.Write(";"+(Double.IsNaN(x)?"":x.ToString("F2",CultureInfo.GetCultureInfo("pl-PL"))));
                            writer.WriteLine();
                        }
                    }}catch(Exception ex){MessageBox.Show(f,ex.Message);}
                }
            };
            f.FormClosed+=delegate{running=false;timer.Stop();timer.Dispose();};
            f.Show(this);timer.Start();sample();
        }
        private string BootValue211(XmlDocument doc,string field){
            XmlNode n=doc.SelectSingleNode("//*[local-name()='EventData']/*[local-name()='Data' and @Name='"+field+"']");
            return n==null?"":n.InnerText;
        }
        private string Seconds211(string raw){
            long ms;return long.TryParse(raw,out ms)&&ms>=0?(ms/1000.0).ToString("F2")+" s":"brak";
        }
        private string Audit211(){
            var b=new StringBuilder();
            b.AppendLine("Kontrola Windows • "+DateTime.Now.ToString("g"));
            b.AppendLine("ROZRUCH • do 10 ostatnich pomiarów Windows, od najnowszego");
            try{
                var query=new System.Diagnostics.Eventing.Reader.EventLogQuery("Microsoft-Windows-Diagnostics-Performance/Operational",System.Diagnostics.Eventing.Reader.PathType.LogName,"*[System[EventID=100]]");
                query.ReverseDirection=true;
                var times=new List<long>();
                using(var reader=new System.Diagnostics.Eventing.Reader.EventLogReader(query)){
                    for(int i=0;i<10;i++){
                        using(var ev=reader.ReadEvent()){
                            if(ev==null)break;
                            var doc=new XmlDocument();doc.XmlResolver=null;doc.LoadXml(ev.ToXml());
                            string total=BootValue211(doc,"BootTime");long ms;
                            if(long.TryParse(total,out ms)&&ms>0)times.Add(ms);
                            b.AppendLine(ev.TimeCreated.ToString()+"   razem "+Seconds211(total)+"   faza główna "+Seconds211(BootValue211(doc,"MainPathBootTime"))+"   po starcie "+Seconds211(BootValue211(doc,"BootPostBootTime")));
                        }
                    }
                }
                if(times.Count==0)b.AppendLine("Brak pomiarów. Sprawdź dostępność dziennika wydajności rozruchu.");
                else{
                    double sum=0;foreach(long t in times)sum+=t;
                    if(times.Count>1)b.AppendLine("Ostatni poprawny pomiar względem poprzedniego • "+((times[0]-times[1])/1000.0).ToString("+0.00;-0.00;0.00")+" s");
                    times.Sort();b.AppendLine("Liczba pomiarów "+times.Count+"   średnia "+(sum/times.Count/1000).ToString("F2")+" s   minimum "+Seconds211(times[0].ToString())+"   maksimum "+Seconds211(times[times.Count-1].ToString()));
                }
            }catch(Exception ex){b.AppendLine("Niepełne dane rozruchu • "+ex.Message);}
            var issues=new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] titles={"Urządzenia i kody błędów","Podpisy sterowników według Windows","Usługi automatyczne zatrzymane"};
            string[] queries={"SELECT Name,ConfigManagerErrorCode FROM Win32_PnPEntity","SELECT DeviceName,DriverVersion,IsSigned FROM Win32_PnPSignedDriver","SELECT DisplayName,State FROM Win32_Service WHERE StartMode='Auto' AND State='Stopped'"};
            for(int i=0;i<3;i++){
                int count=0,unknown=0,flags=0;
                b.AppendLine().AppendLine(titles[i]);
                try{
                    using(var q=CreateTimedWmiSearcher(@"root\CIMV2",queries[i],15))
                    using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                        count++;string item="";
                        if(i==0){
                            int code;if(!int.TryParse(Convert.ToString(r["ConfigManagerErrorCode"]),out code)){unknown++;continue;}
                            if(code==0)continue;
                            string hint=code==22?"wyłączone":code==28?"brak sterownika":code==10?"problem z uruchomieniem":code==43?"urządzenie zgłosiło problem":"sprawdź Menedżer urządzeń";
                            item="Urządzenie • "+r["Name"]+" • kod "+code+" • "+hint;
                        }else if(i==1){
                            bool signed;if(!bool.TryParse(Convert.ToString(r["IsSigned"]),out signed)){unknown++;continue;}
                            if(signed)continue;
                            item="Brak podpisu według WMI • "+r["DeviceName"]+" • "+r["DriverVersion"];
                        }else item="Zatrzymana usługa • "+r["DisplayName"];
                        flags++;issues.Add(item);
                    }
                    b.AppendLine("Odczytano "+count+"   do sprawdzenia "+flags+"   brak wartości "+unknown);
                    if(count==0)b.AppendLine(i==2?"Zapytanie nie zwróciło zatrzymanych usług.":"Brak danych do oceny.");
                }catch(Exception ex){b.AppendLine("Odczyt niepełny • "+ex.Message);}
            }
            b.AppendLine().AppendLine("POZYCJE DO SPRAWDZENIA");
            b.AppendLine("Wyłączone urządzenie lub zatrzymana usługa mogą być zamierzone. Podpis pochodzi z WMI. Identyczne opisy są scalone.");
            foreach(string s in issues)b.AppendLine("• "+s);
            b.AppendLine("KCS211-KONIEC");
            return b.ToString();
        }
        private SortedSet<string> Items211(string report){
            var set=new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            bool start=false;
            foreach(string line in report.Split(new char[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)){
                if(line=="POZYCJE DO SPRAWDZENIA")start=true;
                if(start&&line=="KCS211-KONIEC")return set;
                if(start&&line.StartsWith("• "))set.Add(line);
            }
            throw new InvalidDataException("Wybierz pełny raport TXT z kontroli Windows FIX237.");
        }
        private void CheckWindow211(){
            var f=new Form{Text="Kontrola Windows przed i po naprawie",Size=new Size(970,690),MinimumSize=new Size(440,360),StartPosition=FormStartPosition.CenterParent};
            var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(8)};
            var output=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.FromArgb(26,38,53),ForeColor=Color.White,Font=new Font("Segoe UI",11)};
            Button run=new Button{Text="Skanuj ponownie",AutoSize=true},save=new Button{Text="Zapisz pomiar TXT",AutoSize=true},compare=new Button{Text="Porównaj z wcześniejszym TXT",AutoSize=true},pdf=new Button{Text="Widok do PDF",AutoSize=true};
            bar.Controls.AddRange(new Control[]{run,save,compare,pdf});f.Controls.Add(output);f.Controls.Add(bar);
            string current="";
            run.Click+=delegate{
                bar.Enabled=false;output.Text="Odczyt rozruchu, urządzeń, podpisów sterowników i usług…";
                var job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Audit211();};
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(f.IsDisposed)return;
                    current=e.Error==null?(string)e.Result:"";
                    output.Text=e.Error==null?current:e.Error.Message;
                    save.Enabled=compare.Enabled=pdf.Enabled=current.Length>0;bar.Enabled=true;
                };job.RunWorkerAsync();
            };
            save.Click+=delegate{
                using(var d=new SaveFileDialog{Filter="Raport TXT|*.txt",FileName="Kontrola_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                    if(d.ShowDialog(f)==DialogResult.OK)try{File.WriteAllText(d.FileName,current,Encoding.UTF8);}catch(Exception ex){MessageBox.Show(f,ex.Message);}
                }
            };
            compare.Click+=delegate{
                using(var d=new OpenFileDialog{Filter="Raport TXT|*.txt"}){
                    if(d.ShowDialog(f)!=DialogResult.OK)return;
                    try{
                        var old=Items211(File.ReadAllText(d.FileName));var now=Items211(current);
                        var diff=new StringBuilder();
                        diff.AppendLine("Porównanie z "+Path.GetFileName(d.FileName));
                        diff.AppendLine("Porównano opisy urządzeń, sterowników i usług. Upewnij się, że oba odczyty dotyczą tego samego komputera i są kompletne. Brak wpisu nie potwierdza naprawy.");
                        int added=0,gone=0,same=0;
                        foreach(string s in now)if(!old.Contains(s)){diff.AppendLine("Nowe "+s);added++;}else same++;
                        foreach(string s in old)if(!now.Contains(s)){diff.AppendLine("Już niewidoczne "+s);gone++;}
                        diff.AppendLine("Nowe "+added+"   zniknęły "+gone+"   nadal widoczne "+same);
                        output.Text=diff.ToString()+Environment.NewLine+current;
                    }catch(Exception ex){MessageBox.Show(f,ex.Message);}
                }
            };
            pdf.Click+=delegate{SaveComparison191(output.Text,"Kontrola Windows");};
            f.Show(this);run.PerformClick();
        }
        private void Review210(){
            Form f=new Form{Text="Spowolnienia i awarie Windows",Size=new Size(920,660),MinimumSize=new Size(460,360),StartPosition=FormStartPosition.CenterParent};
            var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(7)};
            var days=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=105};
            days.Items.AddRange(new object[]{"24 godziny","7 dni","30 dni"});days.SelectedIndex=1;
            var run=new Button{Text="Skanuj",AutoSize=true};
            var pdf=new Button{Text="Zapisz PDF",AutoSize=true,Enabled=false};
            var copy=new Button{Text="Kopiuj raport",AutoSize=true,Enabled=false};
            var view=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",11),BackColor=Color.FromArgb(24,35,49),ForeColor=Color.White};
            bar.Controls.AddRange(new Control[]{days,run,pdf,copy});f.Controls.Add(view);f.Controls.Add(bar);
            pdf.Click+=delegate{SaveComparison191(view.Text,"Spowolnienia i awarie Windows");};
            copy.Click+=delegate{try{Clipboard.SetText(view.Text);}catch(Exception ex){MessageBox.Show(f,ex.Message);}};
            run.Click+=delegate{
                int span=new int[]{1,7,30}[days.SelectedIndex];
                days.Enabled=run.Enabled=pdf.Enabled=copy.Enabled=false;
                view.Text="Trwa pomiar obciążenia i odczyt dzienników Windows…";
                var job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Report210(span);};
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(f.IsDisposed)return;
                    days.Enabled=run.Enabled=true;
                    if(e.Error!=null){view.Text=e.Error.Message;return;}
                    view.Text=(string)e.Result;pdf.Enabled=copy.Enabled=true;
                };job.RunWorkerAsync();
            };
            f.Show(this);run.PerformClick();
        }
        private string Report210(int days){
            var b=new StringBuilder();var tips=new StringBuilder();
            b.AppendLine(DateTime.Now.ToString("g")+"   •   Dzienniki za ostatnie "+days+" dni");
            b.AppendLine("Obciążenie to krótki pomiar bieżący. Powtórz skan podczas spowolnienia. Przed udostępnieniem sprawdź nazwy procesów.");
            string since=ManagementDateTimeConverter.ToDmtfDateTime(DateTime.Now.AddDays(-days));
            string[] titles={"Procesor","Pamięć fizyczna","Dyski lokalne","Procesy według pamięci roboczej","Autostart","Awarie systemu","Awarie i zawieszenia aplikacji"};
            string[] queries={"SELECT PercentProcessorTime FROM Win32_PerfFormattedData_PerfOS_Processor WHERE Name='_Total'","SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem","SELECT DeviceID,Size,FreeSpace FROM Win32_LogicalDisk WHERE DriveType=3","SELECT Name,WorkingSetSize FROM Win32_Process","SELECT Name FROM Win32_StartupCommand",
            "SELECT TimeGenerated,SourceName,EventCode FROM Win32_NTLogEvent WHERE Logfile='System' AND TimeGenerated>='"+since+"' AND (EventCode=41 OR EventCode=6008 OR EventCode=1001 OR SourceName='Microsoft-Windows-WHEA-Logger')",
            "SELECT TimeGenerated,SourceName,EventCode FROM Win32_NTLogEvent WHERE Logfile='Application' AND TimeGenerated>='"+since+"' AND (EventCode=1000 OR EventCode=1002)"};
            for(int i=0;i<queries.Length;i++){
                b.AppendLine().AppendLine(titles[i].ToUpperInvariant());
                try{
                    int count=0;var lines=new List<string>();var totals=new SortedDictionary<string,int>();
                    using(var q=CreateTimedWmiSearcher(@"root\CIMV2",queries[i],12))
                    using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                        if(i==0){
                            if(r["PercentProcessorTime"]==null)continue;
                            double cpu=Convert.ToDouble(r["PercentProcessorTime"]);b.AppendLine(cpu+"%");
                            if(cpu>=90)tips.AppendLine("• CPU ≥ 90%. Sprawdź procesy w Menedżerze zadań i powtórz pomiar.");
                        }else if(i==1){
                            double total=Convert.ToDouble(r["TotalVisibleMemorySize"]);if(total<=0||r["FreePhysicalMemory"]==null)continue;
                            double free=Convert.ToDouble(r["FreePhysicalMemory"]);
                            b.AppendLine((free/1048576).ToString("F1")+" GB dostępne z "+(total/1048576).ToString("F1")+" GB");
                            if(free/total<0.1)tips.AppendLine("• Dostępne mniej niż 10% RAM. Sprawdź ranking procesów.");
                        }else if(i==2){
                            double size=Convert.ToDouble(r["Size"]);if(size<=0||r["FreeSpace"]==null){b.AppendLine(r["DeviceID"]+" brak odczytu");continue;}
                            double free=Convert.ToDouble(r["FreeSpace"]);
                            b.AppendLine(r["DeviceID"]+"   "+(free/1073741824).ToString("F1")+" GB wolne ("+(100*free/size).ToString("F1")+"%)");
                            if(free/size<0.1)tips.AppendLine("• "+r["DeviceID"]+" mniej niż 10% miejsca. Sprawdź analizator folderów.");
                        }else if(i==3){
                            if(r["WorkingSetSize"]==null)continue;
                            lines.Add((Convert.ToInt64(r["WorkingSetSize"])/1048576).ToString("D12")+" MB   "+r["Name"]);
                        }else if(i==4)lines.Add(Convert.ToString(r["Name"]));
                        else{
                            string src=Convert.ToString(r["SourceName"]),id=Convert.ToString(r["EventCode"]),label="";
                            if(src=="Microsoft-Windows-WHEA-Logger")label="WHEA • zdarzenie sprzętowe";
                            else if(id=="41"&&src=="Microsoft-Windows-Kernel-Power")label="Restart bez prawidłowego zamknięcia";
                            else if(id=="6008"&&src=="EventLog")label="Nieoczekiwane zamknięcie";
                            else if(id=="1001"&&(src=="Microsoft-Windows-WER-SystemErrorReporting"||src=="BugCheck"))label="Błąd zatrzymania • sprawdź Analizę BSOD";
                            else if(id=="1000"&&src=="Application Error")label="Awaria aplikacji";
                            else if(id=="1002"&&src=="Application Hang")label="Zawieszenie aplikacji";
                            else continue;
                            if(!totals.ContainsKey(label))totals[label]=0;totals[label]++;
                            lines.Add(ManagementDateTimeConverter.ToDateTime(Convert.ToString(r["TimeGenerated"])).ToString("yyyy-MM-dd HH:mm:ss")+"   "+label+"   ID "+id);
                        }
                        count++;
                    }
                    if(count==0)b.AppendLine(i>=5?"Brak pasujących wpisów w dostępnym dzienniku.":"Brak danych.");
                    if(i>=3&&count>0){
                        lines.Sort(StringComparer.OrdinalIgnoreCase);if(i!=4)lines.Reverse();
                        int limit=Math.Min(lines.Count,i==3?10:30);
                        b.AppendLine("Pokazano "+limit+" z "+count);
                        foreach(var pair in totals)b.AppendLine(pair.Key+" • "+pair.Value);
                        for(int j=0;j<limit;j++)b.AppendLine(i==3?lines[j].Substring(0,12).TrimStart('0').PadLeft(1,'0')+lines[j].Substring(12):lines[j]);
                        if(i>=5)tips.AppendLine("• "+titles[i]+" — sprawdź godziny zdarzeń. Kilka wpisów może dotyczyć jednej awarii.");
                    }
                }catch(Exception ex){b.AppendLine("Odczyt niepełny lub niedostępny • "+ex.Message);}
            }
            return "CO SPRAWDZIĆ"+Environment.NewLine+(tips.Length==0?"Brak wskazań w odczytanych danych. Sprawdź też dostępność pomiarów.":tips.ToString())+Environment.NewLine+b.ToString();
        }
        private void Power209(string mode){
            try{
                string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Zasilanie");
                Directory.CreateDirectory(dir);
                string file=Path.Combine(dir,mode+"_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".html");
                var proc=new System.Diagnostics.Process();
                proc.StartInfo=new System.Diagnostics.ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"powercfg.exe"),"/"+mode+" /output \""+file+"\""){UseShellExecute=false,CreateNoWindow=true};
                proc.EnableRaisingEvents=true;
                proc.SynchronizingObject=this;
                proc.Exited+=delegate{
                    try{
                        if(proc.ExitCode!=0||!File.Exists(file))throw new InvalidOperationException("Raport niedostępny (kod "+proc.ExitCode+"). Sprawdź obsługę funkcji przez Windows i sprzęt oraz uprawnienia administratora.");
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(file){UseShellExecute=true});
                    }catch(Exception ex){MessageBox.Show(this,ex.Message+Environment.NewLine+dir);}
                    finally{proc.Dispose();}
                };
                proc.Start();
            }catch(Exception ex){MessageBox.Show(this,ex.Message);}
        }
        private string DiskTag212(ManagementBaseObject row){
            foreach(string field in new string[]{"SerialNumber","UniqueId"}){
                string value;
                try{value=Convert.ToString(row[field]).Trim().ToUpperInvariant();}catch(ManagementException){continue;}
                string clean=value.Replace(" ","").Replace("-","").Replace(".","");
                if(clean.Length<4||clean.Trim('0').Length==0||clean.Trim('F').Length==0||clean=="UNKNOWN"||clean=="NONE"||clean=="DEFAULTSTRING"||clean=="NOTSPECIFIED"||clean=="TOBEFILLEDBYOEM")continue;
                using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(field+"|"+value))).Replace("-","").Substring(0,24);
            }
            return "brak danych";
        }
        private Dictionary<string,long> Counters208(string path,StringBuilder notes,string side){
            var result=new Dictionary<string,long>();
            var models=new Dictionary<string,string>();
            var tags=new Dictionary<string,string>();
            var labels=new Dictionary<string,string>();
            bool physical=false,section=false;string id="";
            foreach(string line in File.ReadAllLines(path)){
                if(line=="DYSKI FIZYCZNE"){physical=true;continue;}
                if(line=="LICZNIKI NIEZAWODNOŚCI"){
                    section=true;id="";
                    foreach(var item in models){
                        string tag;tags.TryGetValue(item.Key,out tag);
                        bool stable=!String.IsNullOrEmpty(tag)&&tag!="brak danych";
                        int matches=0;
                        foreach(var other in models){
                            string token;tags.TryGetValue(other.Key,out token);
                            if(stable?token==tag:String.Equals(item.Value,other.Value,StringComparison.OrdinalIgnoreCase))matches++;
                        }
                        string label=stable?"ID "+tag:"Warunkowo • numer "+item.Key+" • "+item.Value;
                        if(matches!=1||(!stable&&(item.Value==""||item.Value=="brak danych"))){
                            label="Bez porównania "+side+" • numer "+item.Key;
                        }
                        labels.Add(item.Key,label);
                        notes.AppendLine(side+" • dysk "+item.Key+" • "+item.Value+" • "+label);
                    }
                    continue;
                }
                if(!physical)continue;
                int split=line.IndexOf("   ",StringComparison.Ordinal);if(split<1)continue;
                string name=line.Substring(0,split),value=line.Substring(split+3).Trim();
                if(name=="Numer"){
                    id=value=="brak danych"?"":value;
                    if(!section&&id!=""){
                        if(models.ContainsKey(id))throw new InvalidDataException("Powtórzony numer dysku w "+path);
                        models.Add(id,"");
                    }
                    continue;
                }
                if(id=="")continue;
                if(!section){
                    if(name=="Model")models[id]=value;
                    if(name=="Identyfikator KCS")tags.Add(id,value);
                    continue;
                }
                string prefix;long number;
                if(!labels.TryGetValue(id,out prefix)||!long.TryParse(value,out number))continue;
                string key=prefix+" • "+name;
                if(result.ContainsKey(key))throw new InvalidDataException("Powtórzony licznik w "+path);
                result.Add(key,number);
            }
            if(result.Count==0)throw new InvalidDataException("Brak liczników przypisanych do dysków w "+Path.GetFileName(path));
            return result;
        }
        private void CompareDisk208(){
            try{
                using(var dlg=new OpenFileDialog{Filter="Historia dysków|Dyski_*.txt",InitialDirectory=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Dyski"),Title="Wybierz wcześniejszy pomiar"}){
                    if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                    string first=dlg.FileName;dlg.FileName="";dlg.Title="Wybierz późniejszy pomiar";
                    if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                    if(String.Equals(first,dlg.FileName,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Wybierz dwa różne pomiary.");
                    var notes=new StringBuilder();var a=Counters208(first,notes,"A");var b=Counters208(dlg.FileName,notes,"B");
                    var keys=new SortedSet<string>(a.Keys);keys.UnionWith(b.Keys);
                    StringBuilder text=new StringBuilder();
                    text.AppendLine(Path.GetFileName(first)+" → "+Path.GetFileName(dlg.FileName));
                    text.AppendLine("A = pierwszy raport, B = drugi. Zgodny ID pozwala śledzić zmianę numeru. Bez ID w obu pomiarach wynik warunkowy wymaga zgodności numeru i pojedynczego modelu. Potwierdź tożsamość nośnika. Różne lub powtórzone ID nie są łączone. Zmiana zużycia jest w punktach procentowych.");text.AppendLine(notes.ToString());
                    foreach(string key in keys){
                        long x,y;bool hasA=a.TryGetValue(key,out x),hasB=b.TryGetValue(key,out y);
                        string delta=hasA&&hasB?((decimal)y-x).ToString("+0;-0;0"):"brak porównania";
                        text.AppendLine().AppendLine(key).AppendLine((hasA?x.ToString():"brak")+" → "+(hasB?y.ToString():"brak")+"    •    "+delta);
                        if(hasA&&hasB&&y<x&&!key.Contains("Temperatura"))text.AppendLine("Spadek licznika. Sprawdź kolejność raportów, wymianę dysku lub reset licznika.");
                        if(hasA&&hasB&&y>x&&key.Contains("Zużycie"))text.AppendLine("Wzrost zużycia nośnika.");
                        if(hasA&&hasB&&y>x&&key.Contains("Nieskorygowane"))text.AppendLine("Wzrost liczby błędów. Sprawdź kopię danych i stan nośnika.");
                    }
                    Form w=new Form{Text="Porównanie liczników dysków",Size=new Size(840,590)};
                    Button pdf=new Button{Dock=DockStyle.Bottom,Text="Raport PDF",Height=42};
                    pdf.Click+=delegate{SaveComparison191(text.ToString(),"Porównanie dysków");};
                    w.Controls.Add(new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Text=text.ToString(),Font=new Font("Segoe UI",11)});
                    w.Controls.Add(pdf);w.Show(this);
                }
            }catch(Exception ex){MessageBox.Show(this,ex.Message);}
        }
        private void NetworkWatch208(){
            Form w=new Form{Text="Stabilność połączenia",Size=new Size(960,620),MinimumSize=new Size(560,470),Padding=new Padding(12),Font=new Font("Segoe UI",10)};
            var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            var host=new TextBox{Width=210};
            var period=new NumericUpDown{Minimum=1,Maximum=300,Value=5,Width=65};
            var start=new Button{Text="Start",AutoSize=true};
            var stop=new Button{Text="Zatrzymaj",AutoSize=true,Enabled=false};
            var resume=new Button{Text="Wznów",AutoSize=true,Enabled=false};
            var csv=new Button{Text="Otwórz folder CSV",AutoSize=true};
            var pdf=new Button{Text="Podsumowanie PDF",AutoSize=true,Enabled=false};
            bar.Controls.AddRange(new Control[]{new Label{Text="Host lub IP",AutoSize=true},host,new Label{Text="Odstęp (s)",AutoSize=true},period,start,stop,resume,csv,pdf});
            var stat=new Label{Dock=DockStyle.Top,Height=84,Padding=new Padding(8),BackColor=Color.FromArgb(22,39,57),ForeColor=Color.White,Text="Podaj adres routera, NAS lub hosta internetowego. Brak odpowiedzi ICMP nie przesądza o awarii internetu. Każda sesja zapisuje lokalny CSV."};
            var graph=new Panel{Dock=DockStyle.Top,Height=180,BackColor=Color.FromArgb(16,28,42)};
            var log=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true};
            w.Controls.Add(log);w.Controls.Add(graph);w.Controls.Add(stat);w.Controls.Add(bar);
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Siec");
            string file="",target="",began="";
            var points=new List<long>();
            var timer=new System.Windows.Forms.Timer();
            bool running=false,busy=false,missing=false;
            int sent=0,received=0,gaps=0,errors=0;
            long sum=0,min=long.MaxValue,max=0;
            DateTime gapStart=DateTime.MinValue;
            Action buttons=delegate{
                start.Enabled=host.Enabled=period.Enabled=!running&&!busy;
                stop.Enabled=running;resume.Enabled=!running&&!busy&&file.Length>0;pdf.Enabled=sent>0;
            };
            Action<string> append=delegate(string line){
                log.Items.Insert(0,line);
                if(log.Items.Count>500)log.Items.RemoveAt(500);
            };
            graph.Resize+=delegate{graph.Invalidate();};
            graph.Paint+=delegate(object sender,PaintEventArgs e){
                Graphics g=e.Graphics;int h=graph.Height-45,wide=graph.Width-32;
                long ceiling=10;foreach(long sample in points)ceiling=Math.Max(ceiling,sample);
                g.DrawString("Ostatnie 120 prób   •   skala 0–"+ceiling+" ms   •   czerwony = brak odpowiedzi lub błąd",graph.Font,Brushes.White,10,6);
                PointF last=PointF.Empty;bool connect=false;
                for(int i=0;i<points.Count;i++){
                    float x=16+wide*i/119f;
                    if(points[i]<0){g.DrawLine(Pens.Salmon,x,h+14,x,h+31);connect=false;continue;}
                    PointF p=new PointF(x,30+h*(1-points[i]/(float)ceiling));
                    if(connect)g.DrawLine(Pens.Turquoise,last,p);
                    g.FillEllipse(Brushes.Turquoise,p.X-2,p.Y-2,4,4);last=p;connect=true;
                }
            };
            EventHandler tick=delegate{
                if(!running||busy)return;
                busy=true;timer.Stop();buttons();
                var job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    using(var ping=new System.Net.NetworkInformation.Ping())e.Result=ping.Send(target,2000);
                };
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(w.IsDisposed)return;
                    busy=false;sent++;
                    var reply=e.Error==null?(System.Net.NetworkInformation.PingReply)e.Result:null;
                    long ms=-1;string state=reply==null?"Błąd":reply.Status.ToString();
                    DateTime now=DateTime.Now;
                    if(reply==null){errors++;append(now.ToString("T")+" • "+e.Error.GetBaseException().Message);}
                    if(reply!=null&&reply.Status==System.Net.NetworkInformation.IPStatus.Success){
                        ms=reply.RoundtripTime;received++;sum+=ms;min=Math.Min(min,ms);max=Math.Max(max,ms);
                        if(missing)append(now.ToString("G")+" • odpowiedź po "+(now-gapStart).ToString());
                        missing=false;
                    }else if(!missing){missing=true;gapStart=now;gaps++;append(now.ToString("G")+" • początek serii bez odpowiedzi • "+state);}
                    points.Add(ms);if(points.Count>120)points.RemoveAt(0);graph.Invalidate();
                    stat.Text=target+"   •   od "+began+"   •   odpowiedzi "+received+"/"+sent+"   •   bez odpowiedzi lub błąd "+((sent-received)*100.0/sent).ToString("F1")+"%"+
                        Environment.NewLine+"Serie bez odpowiedzi "+gaps+"   •   błędy wykonania "+errors+"   •   ostatnia próba "+(ms<0?state:ms+" ms")+
                        Environment.NewLine+"Min / średnia / maks.   "+(received==0?"brak":min+" / "+(sum/(double)received).ToString("F1")+" / "+max+" ms");
                    try{File.AppendAllText(file,now.ToString("o")+";"+target+";"+state+";"+(ms<0?"":ms.ToString())+Environment.NewLine,Encoding.UTF8);}
                    catch(Exception ex){running=false;MessageBox.Show(w,"Zatrzymano pomiar. Błąd zapisu CSV: "+ex.Message);}
                    buttons();if(running)timer.Start();
                };
                job.RunWorkerAsync();
            };
            timer.Tick+=tick;
            start.Click+=delegate{
                string name=host.Text.Trim();
                if(Uri.CheckHostName(name)==UriHostNameType.Unknown||!Char.IsLetterOrDigit(name[0])&&name[0]!=':'){MessageBox.Show(w,"Podaj nazwę hosta lub adres IP bez ścieżki.");return;}
                try{
                    Directory.CreateDirectory(folder);
                    string next=Path.Combine(folder,"Ping_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,6)+".csv");
                    File.WriteAllText(next,"Czas;Cel;Stan;Milisekundy"+Environment.NewLine,Encoding.UTF8);file=next;
                }catch(Exception ex){MessageBox.Show(w,ex.Message);return;}
                target=name;began=DateTime.Now.ToString("G");sent=received=gaps=errors=0;sum=max=0;min=long.MaxValue;missing=false;
                log.Items.Clear();points.Clear();graph.Invalidate();append("CSV • "+file);
                stat.Text="Pierwszy pomiar • "+target;timer.Interval=(int)period.Value*1000;running=true;tick(null,EventArgs.Empty);
            };
            stop.Click+=delegate{running=false;timer.Stop();append(DateTime.Now.ToString("G")+" • zatrzymano po bieżącej próbie");buttons();};
            resume.Click+=delegate{
                try{File.AppendAllText(file,DateTime.Now.ToString("o")+";"+target+";Wznowienie;"+Environment.NewLine,Encoding.UTF8);}
                catch(Exception ex){MessageBox.Show(w,ex.Message);return;}
                missing=false;points.Clear();graph.Invalidate();running=true;append(DateTime.Now.ToString("G")+" • wznowiono");tick(null,EventArgs.Empty);
            };
            csv.Click+=delegate{try{Directory.CreateDirectory(folder);Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(w,ex.Message);}};
            pdf.Click+=delegate{
                var text=new StringBuilder(stat.Text);text.AppendLine().AppendLine("Ostatnie zdarzenia, od najnowszych. Brak odpowiedzi ICMP nie potwierdza awarii internetu.");
                foreach(object item in log.Items)text.AppendLine(item.ToString());
                SaveComparison191(text.ToString(),"Stabilność połączenia");
            };
            w.Disposed+=delegate{running=false;timer.Dispose();};w.Show(this);
        }
        private void Tools207(bool disk){
            string title=disk?"Historia stanu dysków":"Sieć, router i NAS";
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KCS","Dyski");
            var w=new Form{Text=title,Width=930,Height=620,MinimumSize=new Size(560,420),Padding=new Padding(14),Font=new Font("Segoe UI",10)};
            var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            var host=new TextBox{Width=215};
            var smb=new CheckBox{Text="Sprawdź TCP 445 celu",AutoSize=true};
            var run=new Button{Text=disk?"Odczytaj i zapisz":"Rozpocznij pomiar",AutoSize=true};
            var history=new Button{Text="Otwórz pomiar",AutoSize=true};
            var pdf=new Button{Text="Zapisz PDF",AutoSize=true,Enabled=false};
            var output=new TextBox{Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical};
            output.Text=disk?"Każdy odczyt zapisuje raport TXT w "+folder+". Zmiany prognozy SMART są porównywane według identyfikatora sterownika.":"Program sprawdzi aktywne karty i wykona po pięć prób ping do bram. Opcjonalnie podaj nazwę lub adres IP routera, NAS albo hosta internetowego. Raport zawiera adresy sieciowe.";
            if(!disk)bar.Controls.AddRange(new Control[]{new Label{Text="Nazwa lub IP",AutoSize=true},host,smb});
            bar.Controls.Add(run);if(disk)bar.Controls.Add(history);bar.Controls.Add(pdf);
            Button extra208=new Button{AutoSize=true,Text=disk?"Porównaj dwa pomiary":"Monitor stabilności"};
            extra208.Click+=delegate{if(disk)CompareDisk208();else NetworkWatch208();};
            bar.Controls.Add(extra208);
            w.Controls.Add(output);w.Controls.Add(bar);
            pdf.Click+=delegate{SaveComparison191(output.Text,title);};
            history.Click+=delegate{
                using(var dlg=new OpenFileDialog{InitialDirectory=folder,Filter="Pomiary dysków|Dyski_*.txt"}){
                    if(dlg.ShowDialog(w)==DialogResult.OK)try{output.Text=File.ReadAllText(dlg.FileName);pdf.Enabled=true;}catch(Exception ex){MessageBox.Show(w,ex.Message);}
                }
            };
            run.Click+=delegate{
                string target=host.Text.Trim();bool test=smb.Checked;
                if(!disk&&test&&target.Length==0){MessageBox.Show(w,"Podaj nazwę lub IP celu testu NAS.");return;}
                run.Enabled=history.Enabled=pdf.Enabled=host.Enabled=smb.Enabled=false;output.Text="Trwa pomiar…";
                var job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    if(!disk){e.Result=NetworkRead207(target,test);return;}
                    Directory.CreateDirectory(folder);
                    string report=DiskRead207(folder);
                    string path=Path.Combine(folder,"Dyski_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".txt");
                    try{File.WriteAllText(path,report,Encoding.UTF8);e.Result=report+Environment.NewLine+"Zapisano • "+path;}
                    catch(Exception ex){e.Result=report+Environment.NewLine+"Nie zapisano historii • "+ex.Message;}
                };
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(w.IsDisposed)return;
                    run.Enabled=history.Enabled=host.Enabled=smb.Enabled=true;pdf.Enabled=e.Error==null;
                    output.Text=e.Error==null?(string)e.Result:e.Error.GetBaseException().Message;
                };
                job.RunWorkerAsync();
            };
            w.Show(this);
        }
        private void Duplicates206(){
            Form w=new Form{Text="Duplikaty plików • SHA-256",Size=new Size(1060,650),MinimumSize=new Size(560,420),Padding=new Padding(14),Font=new Font("Segoe UI",10)};
            var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            var start=new Button{Text="Wybierz folder i skanuj",AutoSize=true};
            var stop=new Button{Text="Przerwij",AutoSize=true,Enabled=false};
            var open=new Button{Text="Otwórz folder pliku",AutoSize=true};
            var copy=new Button{Text="Kopiuj ścieżkę",AutoSize=true};
            var save=new Button{Text="Raport TXT",AutoSize=true,Enabled=false};
            var minimum=new NumericUpDown{Minimum=0,Maximum=1000000,Width=100};
            var query=new TextBox{Width=220};
            bar.Controls.AddRange(new Control[]{new Label{Text="Minimum MiB",AutoSize=true},minimum,start,stop,open,copy,save,new Label{Text="Filtr ścieżki",AutoSize=true},query});
            var status=new Label{Dock=DockStyle.Bottom,Height=84,Text="Skan obejmuje podfoldery. Pomija dowiązania symboliczne i punkty ponownej analizy. Odczyt może pobierać dane z sieci. Wynik dotyczy chwili skanu. Twarde łącza mogą wskazywać te same dane."};
            var list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,HideSelection=false};
            list.Columns.Add("Grupa",80);list.Columns.Add("Bajty",135);list.Columns.Add("Plik",220);list.Columns.Add("Ścieżka",630);list.Columns.Add("SHA-256",560);
            w.Controls.Add(list);w.Controls.Add(status);w.Controls.Add(bar);
            var results=new List<string[]>();
            string report="";
            BackgroundWorker current=null;
            Action render=delegate{
                list.BeginUpdate();list.Items.Clear();
                foreach(string[] row in results)if(row[3].IndexOf(query.Text,StringComparison.OrdinalIgnoreCase)>=0)list.Items.Add(new ListViewItem(row));
                list.EndUpdate();
            };
            query.TextChanged+=delegate{render();};
            EventHandler selected=delegate(object sender,EventArgs e){
                if(list.SelectedItems.Count!=1){MessageBox.Show(w,"Wybierz plik z listy.");return;}
                string path=list.SelectedItems[0].SubItems[3].Text;
                try{
                    if(sender==copy)Clipboard.SetText(path);
                    else Process.Start(new ProcessStartInfo(Path.GetDirectoryName(path)){UseShellExecute=true});
                }catch(Exception ex){MessageBox.Show(w,ex.Message);}
            };
            open.Click+=selected;copy.Click+=selected;
            save.Click+=delegate{
                using(var dlg=new SaveFileDialog{Filter="Tekst|*.txt",Title="Pełny raport ze ścieżkami, również poza filtrem",FileName="Duplikaty_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                    if(dlg.ShowDialog(w)==DialogResult.OK)try{File.WriteAllText(dlg.FileName,report,Encoding.UTF8);}catch(Exception ex){MessageBox.Show(w,ex.Message);}
                }
            };
            stop.Click+=delegate{if(current!=null){current.CancelAsync();stop.Enabled=false;status.Text="Zatrzymywanie po bieżącym odczycie…";}};
            w.FormClosing+=delegate{if(current!=null)current.CancelAsync();};
            start.Click+=delegate{
                string root;
                using(var pick=new FolderBrowserDialog{Description="Wybierz folder do porównania zawartości",ShowNewFolderButton=false}){
                    if(pick.ShowDialog(w)!=DialogResult.OK)return;
                    root=pick.SelectedPath;
                }
                long limit=(long)minimum.Value*1048576L;
                results.Clear();query.Clear();render();
                start.Enabled=minimum.Enabled=save.Enabled=false;stop.Enabled=true;
                status.Text="Wyszukiwanie plików o jednakowym rozmiarze…";
                var sizes=new Dictionary<long,List<string>>();
                var hashes=new Dictionary<string,List<string>>(StringComparer.Ordinal);
                var errors=new List<string>();
                int skipped=0,seen=0,checkedFiles=0;
                Action<string> skip=delegate(string reason){skipped++;if(errors.Count<100)errors.Add(reason);};
                var job=new BackgroundWorker{WorkerSupportsCancellation=true,WorkerReportsProgress=true};current=job;
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    var clock=Stopwatch.StartNew();
                    var stack=new Stack<string>();stack.Push(root);
                    while(stack.Count>0){
                        if(job.CancellationPending){e.Cancel=true;return;}
                        string dir=stack.Pop();
                        try{
                            foreach(FileSystemInfo f in new DirectoryInfo(dir).EnumerateFileSystemInfos()){
                                if(job.CancellationPending){e.Cancel=true;return;}
                                try{
                                    FileAttributes flags=f.Attributes;
                                    if((flags&FileAttributes.ReparsePoint)!=0){skip("Dowiązanie lub punkt ponownej analizy • "+f.FullName);continue;}
                                    if((flags&FileAttributes.Directory)!=0){stack.Push(f.FullName);continue;}
                                    long length=((FileInfo)f).Length;
                                    if(length<limit)continue;
                                    seen++;
                                    List<string> paths;
                                    if(!sizes.TryGetValue(length,out paths)){paths=new List<string>();sizes.Add(length,paths);}
                                    paths.Add(f.FullName);
                                }catch(IOException ex){skip(f.FullName+" • "+ex.Message);}catch(UnauthorizedAccessException ex){skip(f.FullName+" • "+ex.Message);}
                                if(clock.ElapsedMilliseconds>400){job.ReportProgress(0,"Znalezione pliki spełniające limit: "+seen);clock.Restart();}
                            }
                        }catch(IOException ex){skip(dir+" • "+ex.Message);}catch(UnauthorizedAccessException ex){skip(dir+" • "+ex.Message);}
                    }
                    byte[] buffer=new byte[1048576];
                    foreach(var bucket in sizes){
                        if(bucket.Value.Count<2)continue;
                        foreach(string path in bucket.Value){
                            if(job.CancellationPending){e.Cancel=true;return;}
                            try{
                                string digest;
                                using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.SequentialScan))
                                using(var sha=SHA256.Create()){
                                    if(stream.Length!=bucket.Key){skip("Zmieniono rozmiar • "+path);continue;}
                                    int n;
                                    while((n=stream.Read(buffer,0,buffer.Length))>0){
                                        if(job.CancellationPending){e.Cancel=true;return;}
                                        sha.TransformBlock(buffer,0,n,buffer,0);
                                        if(clock.ElapsedMilliseconds>350){job.ReportProgress(0,"SHA-256 • sprawdzono "+checkedFiles+" • "+path);clock.Restart();}
                                    }
                                    sha.TransformFinalBlock(buffer,0,0);
                                    digest=BitConverter.ToString(sha.Hash).Replace("-","");
                                }
                                string key=bucket.Key.ToString(CultureInfo.InvariantCulture)+"|"+digest;
                                if(!hashes.ContainsKey(key))hashes[key]=new List<string>();
                                hashes[key].Add(path);checkedFiles++;
                            }catch(IOException ex){skip(path+" • "+ex.Message);}catch(UnauthorizedAccessException ex){skip(path+" • "+ex.Message);}
                        }
                    }
                };
                job.ProgressChanged+=delegate(object sender,ProgressChangedEventArgs e){if(!w.IsDisposed&&stop.Enabled)status.Text=(string)e.UserState;};
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    current=null;job.Dispose();if(w.IsDisposed)return;
                    int groups=0;decimal repeated=0;
                    var keys=new List<string>(hashes.Keys);
                    keys.Sort(delegate(string x,string y){return long.Parse(y.Split('|')[0],CultureInfo.InvariantCulture).CompareTo(long.Parse(x.Split('|')[0],CultureInfo.InvariantCulture));});
                    var body=new StringBuilder();
                    foreach(string key in keys){
                        var paths=hashes[key];if(paths.Count<2)continue;
                        string[] parts=key.Split('|');groups++;
                        long size=long.Parse(parts[0],CultureInfo.InvariantCulture);
                        repeated+=(decimal)size*(paths.Count-1);
                        body.AppendLine().AppendLine("Grupa "+groups+" • "+size+" B • SHA-256 "+parts[1]);
                        foreach(string path in paths){
                            results.Add(new string[]{groups.ToString(),size.ToString("N0"),Path.GetFileName(path),path,parts[1]});
                            body.AppendLine(path);
                        }
                    }
                    string state=e.Error!=null?"Błąd • wynik częściowy • "+e.Error.Message:e.Cancelled?"Przerwano • wynik częściowy":"Zakończono";
                    status.Text=state+" • pliki spełniające limit "+seen+" • obliczone sumy "+checkedFiles+" • pominięcia "+skipped+Environment.NewLine+
                        "Grupy "+groups+" • pliki w grupach "+results.Count+" • powtórzone dane "+(repeated/1048576m).ToString("N2")+" MiB. Twarde łącza mogą zawyżać wynik.";
                    report=DateTime.Now.ToString("G")+" • "+root+" • minimum "+limit+" B"+Environment.NewLine+status.Text+Environment.NewLine+body+Environment.NewLine+"Pominięcia (pierwsze 100)"+Environment.NewLine+String.Join(Environment.NewLine,errors.ToArray());
                    render();start.Enabled=minimum.Enabled=save.Enabled=true;stop.Enabled=false;
                };
                job.RunWorkerAsync();
            };
            w.Show(this);
        }
        private void Space204(){
            using(var pick=new FolderBrowserDialog{Description="Wybierz folder do analizy rozmiarów logicznych plików",ShowNewFolderButton=false}){
                if(pick.ShowDialog(this)!=DialogResult.OK)return;
                string root=pick.SelectedPath;
                Form w=new Form{Text="Analiza miejsca • "+root,Width=950,Height=620,MinimumSize=new Size(530,370),Font=new Font("Segoe UI",10),Padding=new Padding(12)};
                var list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true};
                list.Columns.Add("Rozmiar (MiB)",145);list.Columns.Add("Pliki",95);list.Columns.Add("Pominięte",110);list.Columns.Add("Folder",560);
                var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
                var stop=new Button{Text="Przerwij",AutoSize=true};
                var pdf=new Button{Text="Raport PDF",Enabled=false,AutoSize=true};
                var open=new Button{Text="Otwórz folder",AutoSize=true};
                var status=new Label{Dock=DockStyle.Bottom,Height=65,Text="Liczenie rozmiarów logicznych. Dowiązania i niedostępne elementy są pomijane."};
                var tabs=new TabControl{Dock=DockStyle.Fill};
                var foldersTab=new TabPage("Foldery");
                var filesTab=new TabPage("100 największych plików");
                var chartTab=new TabPage("Udział folderów");
                tabs.TabPages.AddRange(new TabPage[]{foldersTab,filesTab,chartTab});
                foldersTab.Controls.Add(list);
                var files=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true};
                files.Columns.Add("MiB",125);files.Columns.Add("Ścieżka",1100);
                filesTab.Controls.Add(files);
                var bars=new Panel{Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(8)};
                chartTab.Controls.Add(bars);
                var largest=new List<KeyValuePair<long,string>>();
                Button copy=new Button{Text="Kopiuj ścieżkę",AutoSize=true};
                Func<string> selectedPath=delegate{
                    if(tabs.SelectedTab==filesTab&&files.SelectedItems.Count>0)return (string)files.SelectedItems[0].Tag;
                    if(tabs.SelectedTab==foldersTab&&list.SelectedItems.Count>0)return (string)list.SelectedItems[0].Tag;
                    return null;
                };
                copy.Click+=delegate{
                    string selected=selectedPath();
                    if(selected==null){MessageBox.Show(w,"Wybierz plik lub folder w tabeli.");return;}
                    try{Clipboard.SetText(selected);}catch(Exception ex){MessageBox.Show(w,ex.Message);}
                };
                Button duplicates206=new Button{Text="Szukaj duplikatów",AutoSize=true};
                duplicates206.Click+=delegate{Duplicates206();};
                bar.Controls.AddRange(new Control[]{stop,open,copy,pdf,duplicates206});w.Controls.Add(tabs);w.Controls.Add(bar);w.Controls.Add(status);
                var paths=new Dictionary<string,long[]>(StringComparer.OrdinalIgnoreCase);
                var stack=new Stack<KeyValuePair<string,string>>();
                stack.Push(new KeyValuePair<string,string>(root,root));
                paths[root]=new long[3];
                long count=0,bytes=0,skipped=0;
                string report="";
                var job=new BackgroundWorker{WorkerSupportsCancellation=true,WorkerReportsProgress=true};
                stop.Click+=delegate{job.CancelAsync();stop.Enabled=false;status.Text="Trwa zatrzymywanie…";};
                w.FormClosing+=delegate{if(!pdf.Enabled)job.CancelAsync();};
                pdf.Click+=delegate{if(MessageBox.Show(w,"Raport zawiera pełne ścieżki folderów i największych plików. Zapisać PDF?","Analiza miejsca",MessageBoxButtons.YesNo)==DialogResult.Yes)SaveComparison191(report,"Analiza miejsca");};
                open.Click+=delegate{
                    string selected=selectedPath();
                    if(selected==null){MessageBox.Show(w,"Wybierz plik lub folder w tabeli.");return;}
                    if(tabs.SelectedTab==filesTab)selected=Path.GetDirectoryName(selected);
                    try{Process.Start(new ProcessStartInfo(selected){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(w,ex.Message);}
                };
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    var clock=System.Diagnostics.Stopwatch.StartNew();
                    while(stack.Count>0){
                        if(job.CancellationPending){e.Cancel=true;return;}
                        var item=stack.Pop();long[] stats=paths[item.Value];
                        try{
                            foreach(FileSystemInfo f in new DirectoryInfo(item.Key).EnumerateFileSystemInfos()){
                                if(job.CancellationPending){e.Cancel=true;return;}
                                try{
                                    FileAttributes flags=f.Attributes;
                                    if((flags&FileAttributes.ReparsePoint)!=0){stats[2]++;skipped++;}
                                    else if((flags&FileAttributes.Directory)!=0){
                                        string group=item.Key==root?f.FullName:item.Value;
                                        if(!paths.ContainsKey(group))paths[group]=new long[3];
                                        stack.Push(new KeyValuePair<string,string>(f.FullName,group));
                                    }else{
                                        long size=((FileInfo)f).Length;
                                        stats[0]+=size;stats[1]++;count++;bytes+=size;
                                        if(largest.Count<100||size>largest[largest.Count-1].Key){
                                            int pos=largest.Count;
                                            while(pos>0&&largest[pos-1].Key<size)pos--;
                                            largest.Insert(pos,new KeyValuePair<long,string>(size,f.FullName));
                                            if(largest.Count>100)largest.RemoveAt(100);
                                        }
                                    }
                                }catch(IOException){stats[2]++;skipped++;}catch(UnauthorizedAccessException){stats[2]++;skipped++;}
                                if(clock.ElapsedMilliseconds>=400){job.ReportProgress(0,"Pliki: "+count+"   •   Pominięte: "+skipped+"   •   "+item.Key);clock.Restart();}
                            }
                        }catch(IOException){stats[2]++;skipped++;}catch(UnauthorizedAccessException){stats[2]++;skipped++;}
                    }
                };
                job.ProgressChanged+=delegate(object sender,ProgressChangedEventArgs e){if(!w.IsDisposed&&stop.Enabled)status.Text=(string)e.UserState;};
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(w.IsDisposed)return;
                    stop.Enabled=false;
                    status.Text=(e.Error!=null?"Wynik częściowy • "+e.Error.Message:e.Cancelled?"Przerwano • wynik częściowy":"Zakończono")+"   •   "+count+" plików   •   "+(bytes/1048576.0).ToString("N2")+" MiB   •   pominięte: "+skipped;
                    var sorted=new List<string>(paths.Keys);
                    sorted.Sort(delegate(string x,string y){return paths[y][0].CompareTo(paths[x][0]);});
                    var text=new StringBuilder(root+Environment.NewLine+status.Text+Environment.NewLine+"Rozmiary logiczne. Dowiązania i niedostępne elementy pominięto. Twarde łącza mogą być liczone wielokrotnie."+Environment.NewLine);
                    list.BeginUpdate();
                    foreach(string path in sorted){
                        long[] values=paths[path];
                        string[] fields={(values[0]/1048576.0).ToString("N2"),values[1].ToString(),values[2].ToString(),path==root?"Pliki bezpośrednio w wybranym folderze":path};
                        list.Items.Add(new ListViewItem(fields){Tag=path});
                        text.AppendLine(fields[3]+"   •   "+fields[0]+" MiB   •   pliki "+fields[1]+"   •   pominięte "+fields[2]);
                    }
                    list.EndUpdate();
                    text.AppendLine().AppendLine("Największe pliki • do 100 pozycji");
                    foreach(var file205 in largest){
                        string mb=(file205.Key/1048576.0).ToString("N2");
                        files.Items.Add(new ListViewItem(new string[]{mb,file205.Value}){Tag=file205.Value});
                        text.AppendLine(mb+" MiB   "+file205.Value);
                    }
                    long rest=bytes;
                    int limit=Math.Min(20,sorted.Count);
                    for(int i=0;i<limit;i++)rest-=paths[sorted[i]][0];
                    for(int i=sorted.Count>limit?limit:limit-1;i>=0;i--){
                        string name=i==limit?"Pozostałe foldery":sorted[i]==root?"Pliki bezpośrednio w wybranym folderze":sorted[i];
                        long amount=i==limit?rest:paths[sorted[i]][0];
                        double share=bytes>0?100.0*amount/bytes:0;
                        Panel block=new Panel{Dock=DockStyle.Top,Height=70,Padding=new Padding(6)};
                        Label label=new Label{Dock=DockStyle.Fill,AutoEllipsis=true,Text=share.ToString("F2")+"%   •   "+(amount/1048576.0).ToString("N2")+" MiB   •   "+name};
                        block.Controls.Add(label);
                        block.Controls.Add(new ProgressBar{Dock=DockStyle.Bottom,Height=15,Maximum=10000,Value=(int)Math.Round(share*100)});
                        bars.Controls.Add(block);block.BringToFront();
                    }
                    report=text.ToString();pdf.Enabled=true;
                };
                w.Show(this);job.RunWorkerAsync();
            }
        }
        private void CreateBatteryReport()
        {
            try{
                string path=Path.Combine(dataRoot,"Bateria_"+Guid.NewGuid().ToString("N")+".html");
                ProcessStartInfo info=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"powercfg.exe"),"/batteryreport /output \""+path+"\"");
                info.UseShellExecute=false;info.CreateNoWindow=true;
                BackgroundWorker worker=new BackgroundWorker();
                worker.DoWork+=delegate{
                    using(Process proc=Process.Start(info)){
                        proc.WaitForExit();
                        if(proc.ExitCode!=0 || !File.Exists(path))throw new IOException("Windows nie utworzył raportu baterii.");
                    }
                };
                worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    worker.Dispose();
                    if(IsDisposed)return;
                    if(e.Error!=null){MessageBox.Show(this,e.Error.Message);return;}
                    try{Process.Start(path);}catch(Exception ex){MessageBox.Show(this,ex.Message+Environment.NewLine+path);}
                };
                worker.RunWorkerAsync();
            }catch(Exception ex){MessageBox.Show(this,ex.Message);}
        }

        private void ShowVolumeBars()
        {
            using(Form view=new Form()){
                view.Text="Zajętość woluminów";view.Size=new Size(720,500);
                FlowLayoutPanel rows=new FlowLayoutPanel();rows.Dock=DockStyle.Fill;rows.AutoScroll=true;
                rows.FlowDirection=FlowDirection.TopDown;rows.WrapContents=false;view.Controls.Add(rows);
                foreach(DriveInfo drive in DriveInfo.GetDrives()){
                    Label caption=new Label();caption.AutoSize=true;caption.Text=drive.Name+" • brak odczytu";rows.Controls.Add(caption);
                    try{
                        if(!drive.IsReady)continue;
                        long size=drive.TotalSize,free=drive.TotalFreeSpace;
                        if(size<=0)continue;
                        int used=(int)Math.Round(100.0*(size-free)/size);
                        caption.Text=drive.Name+"   "+used+"% zajęte     "+(free/1073741824.0).ToString("N1")+" GiB wolne z "+(size/1073741824.0).ToString("N1")+" GiB";
                        if(free<size/10){caption.Text+="   •   mniej niż 10% wolnego miejsca";caption.ForeColor=Color.Firebrick;}
                        ProgressBar bar=new ProgressBar();bar.Width=500;bar.Value=Math.Max(0,Math.Min(100,used));rows.Controls.Add(bar);
                    }catch(IOException){}catch(UnauthorizedAccessException){}
                }
                view.ShowDialog(this);
            }
        }

        private double ReadUsage(string query,string field)
        {
            double value=Double.NaN;
            try{
                using(ManagementObjectSearcher search=CreateTimedWmiSearcher(@"root\CIMV2",query,3))
                using(ManagementObjectCollection rows=search.Get()){
                    foreach(ManagementObject row in rows){
                        object raw=row[field];if(raw==null)continue;
                        double sample=Convert.ToDouble(raw);
                        if(field=="FreePhysicalMemory"){
                            double total=Convert.ToDouble(row["TotalVisibleMemorySize"]);
                            if(total<=0)continue;
                            sample=100*(1-sample/total);
                        }
                        if(Double.IsNaN(value) || sample>value)value=sample;
                    }
                }
            }catch(ManagementException){}catch(UnauthorizedAccessException){}catch(COMException){}
            return Math.Min(100,Math.Max(0,value));
        }

        private void ShowLiveCharts()
        {
            Form view=new Form();view.Text="Obciążenie • ostatnie 60 pomiarów • skala 0–100%";
            view.Size=new Size(850,620);view.MinimumSize=new Size(470,380);
            view.BackColor=Color.FromArgb(25,28,36);
            string[] names={"Procesor","Pamięć RAM","GPU • najbardziej obciążony silnik","Dyski • aktywność łącznie"};
            Color[] colors={Color.DeepSkyBlue,Color.MediumSpringGreen,Color.Orchid,Color.Gold};
            List<double[]> history=new List<double[]>();
            view.Paint+=delegate(object sender,PaintEventArgs e){
                int height=view.ClientSize.Height/4,width=view.ClientSize.Width-40;
                for(int i=0;i<4;i++){
                    int top=i*height+8;
                    double last=history.Count==0?Double.NaN:history[history.Count-1][i];
                    string status=history.Count==0?"odczyt…":Double.IsNaN(last)?"brak odczytu":last.ToString("N1")+"%";
                    TextRenderer.DrawText(e.Graphics,names[i]+"    "+status,view.Font,new Point(20,top),colors[i]);
                    int bottom=top+height-18,range=Math.Max(1,height-47);
                    e.Graphics.DrawLine(Pens.DimGray,20,bottom,20+width,bottom);
                    using(Pen pen=new Pen(colors[i],2)){
                        Point? prev=null;
                        for(int j=0;j<history.Count;j++){
                            double value=history[j][i];
                            if(Double.IsNaN(value)){prev=null;continue;}
                            Point point=new Point(20+(60-history.Count+j)*width/59,bottom-(int)(range*value/100));
                            if(prev.HasValue)e.Graphics.DrawLine(pen,prev.Value,point);
                            else e.Graphics.DrawEllipse(pen,point.X-1,point.Y-1,2,2);
                            prev=point;
                        }
                    }
                }
            };
            System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();timer.Interval=2000;
            BackgroundWorker worker=new BackgroundWorker();
            worker.DoWork+=delegate(object sender,DoWorkEventArgs e){
                e.Result=new double[]{
                    ReadUsage("SELECT PercentProcessorTime FROM Win32_PerfFormattedData_PerfOS_Processor WHERE Name='_Total'","PercentProcessorTime"),
                    ReadUsage("SELECT FreePhysicalMemory,TotalVisibleMemorySize FROM Win32_OperatingSystem","FreePhysicalMemory"),
                    ReadUsage("SELECT UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine","UtilizationPercentage"),
                    ReadUsage("SELECT PercentDiskTime FROM Win32_PerfFormattedData_PerfDisk_PhysicalDisk WHERE Name='_Total'","PercentDiskTime")};
            };
            worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                if(view.IsDisposed){worker.Dispose();return;}
                if(e.Error!=null){view.Text="Błąd pomiaru • "+e.Error.Message;return;}
                history.Add((double[])e.Result);if(history.Count>60)history.RemoveAt(0);view.Invalidate();
            };
            timer.Tick+=delegate{if(!worker.IsBusy)worker.RunWorkerAsync();};
            view.Disposed+=delegate{timer.Dispose();if(!worker.IsBusy)worker.Dispose();};
            view.Show(this);timer.Start();worker.RunWorkerAsync();
        }
        private void BrowseFaults()
        {
            string[] entries={
                "Brak obrazu | Sprawdź wybrane wejście monitora, przewód i drugi ekran. Zapisz, czy obraz pojawia się przed startem Windows. Porównaj wynik z testem matrycy.",
                "Laptop nie ładuje | Sprawdź rozpoznanie zasilacza w BIOS, limit ładowania producenta i raport baterii. Porównaj zachowanie na zgodnym zasilaczu.",
                "Krótki czas pracy baterii | Porównaj pojemność projektową z pełnym naładowaniem w raporcie baterii. Sprawdź obciążenie w spoczynku i historię zużycia.",
                "Przegrzewanie i hałas | Porównaj temperatury i taktowanie w spoczynku oraz podczas zwykłej pracy. Sprawdź przepływ powietrza i stan chłodzenia. Powtórz pomiary po serwisie.",
                "Wolne działanie Windows | Sprawdź użycie RAM, aktywność dysku, wolne miejsce i autostart. Porównaj obciążenie po zakończeniu aktualizacji.",
                "BSOD lub restart | Zapisz kod zatrzymania i godzinę. Porównaj zdarzenia systemowe z ostatnimi zmianami sterowników. Uruchom diagnostykę RAM.",
                "Dysk znika lub zgłasza błędy odczytu | Ogranicz operacje zapisu. Najpierw zabezpiecz dane. Sprawdź stan nośnika, połączenie i zdarzenia systemowe.",
                "Brak dźwięku | Sprawdź wyjście domyślne, mikser aplikacji i dźwięk testowy. Porównaj głośniki ze słuchawkami.",
                "Kamera lub mikrofon niedostępne | Sprawdź przesłonę, wyciszenie sprzętowe, uprawnienia aplikacji i wybór urządzenia. Porównaj dwie aplikacje.",
                "Problemy Wi-Fi | Porównaj połączenie kablowe i bezprzewodowe. Sprawdź poziom sygnału, tryb oszczędzania energii i wersję sterownika.",
                "Port USB nie wykrywa urządzenia | Porównaj dwa sprawne urządzenia i dwa porty. Sprawdź komunikat w Menedżerze urządzeń. Zapisz, czy problem występuje także bez koncentratora.",
                "Błędy pamięci RAM | Zapisz konfigurację modułów i wynik diagnostyki pamięci Windows. Powiąż błędy z konkretnym modułem lub gniazdem przez osobne testy.",
                "Brak rozruchu | Sprawdź widoczność dysku w UEFI, kolejność rozruchu i dokładny komunikat. Zabezpiecz dane przed zmianami partycji.",
                "Artefakty grafiki | Porównaj obraz na drugim ekranie i na zrzucie. Sprawdź przewód, temperaturę i sterownik. Zapisz, czy objaw pojawia się już w UEFI.",
                "Klawiatura pomija klawisze | Uruchom test klawiatury, sprawdź układ językowy i funkcję filtrowania klawiszy. Porównaj wynik z klawiaturą zewnętrzną.",
                "Windows Update zatrzymuje się | Zanotuj numer KB i kod błędu. Sprawdź wolne miejsce, datę systemową i historię aktualizacji."
            };
            using(Form view=new Form()){
                view.Text="Biblioteka usterek • wyszukaj objaw lub podzespół";
                view.Size=new Size(780,560);
                TextBox filter=new TextBox{Dock=DockStyle.Top};
                ListBox list=new ListBox{Dock=DockStyle.Fill};
                TextBox advice=new TextBox{Dock=DockStyle.Bottom,Height=135,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical};
                view.Controls.Add(list);view.Controls.Add(advice);view.Controls.Add(filter);
                List<string> matches=new List<string>();
                list.SelectedIndexChanged+=delegate{
                    advice.Text=list.SelectedIndex<0?"":matches[list.SelectedIndex];
                };
                EventHandler refresh=delegate{
                    list.Items.Clear();matches.Clear();
                    foreach(string entry in entries){
                        if(entry.IndexOf(filter.Text.Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
                        string[] pair=entry.Split('|');
                        matches.Add(pair[1].Trim());list.Items.Add(pair[0].Trim());
                    }
                    if(matches.Count>0)list.SelectedIndex=0;
                    else advice.Text="Brak pasujących wpisów.";
                };
                filter.TextChanged+=refresh;refresh(filter,EventArgs.Empty);
                view.Shown+=delegate{filter.Focus();};
                view.ShowDialog(this);
            }
        }

        private bool transferTestActive;
        private void MeasureFolderTransfer()
        {
            if(transferTestActive){MessageBox.Show(this,"Trwa już pomiar transferu.");return;}
            using(FolderBrowserDialog picker=new FolderBrowserDialog()){
                picker.Description="Wybierz folder pomiaru. Program zapisze i odczyta własny plik 128 MiB, po czym go usunie. Wynik uwzględnia pamięć podręczną i ewentualne połączenie sieciowe.";
                if(picker.ShowDialog(this)!=DialogResult.OK)return;
                string directory=picker.SelectedPath;
                string path=Path.Combine(directory,"KCS-"+Guid.NewGuid().ToString("N")+".tmp");
                BackgroundWorker worker=new BackgroundWorker();
                worker.DoWork+=delegate(object sender,DoWorkEventArgs args){
                    byte[] buffer=new byte[1024*1024];
                    Random random=new Random();
                    Stopwatch write=new Stopwatch(),read=new Stopwatch();
                    long bytes=0;
                    using(FileStream stream=new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,65536,FileOptions.DeleteOnClose|FileOptions.SequentialScan)){
                        for(int i=0;i<128;i++){
                            random.NextBytes(buffer);
                            write.Start();stream.Write(buffer,0,buffer.Length);write.Stop();
                        }
                        write.Start();stream.Flush(true);write.Stop();
                        stream.Position=0;read.Start();
                        int count;
                        while((count=stream.Read(buffer,0,buffer.Length))>0)bytes+=count;
                        read.Stop();
                    }
                    if(bytes!=128L*buffer.Length)throw new IOException("Niepełny odczyt pliku pomiarowego.");
                    args.Result=String.Format("Folder {0}\r\nZapis {1:N1} MiB/s\r\nOdczyt {2:N1} MiB/s\r\n128 MiB • wynik zależy od pamięci podręcznej oraz połączenia.",directory,128/write.Elapsed.TotalSeconds,128/read.Elapsed.TotalSeconds);
                };
                worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs args){
                    transferTestActive=false;worker.Dispose();if(IsDisposed)return;
                    string result=args.Error==null?(string)args.Result:"Błąd pomiaru: "+args.Error.Message;
                    AppendLog(result);MessageBox.Show(this,result,"Pomiar transferu");
                };
                transferTestActive=true;AppendLog("Rozpoczęto pomiar transferu w "+directory);
                worker.RunWorkerAsync();
            }
        }
        private void InspectVisibleLayout(Control parent, StringBuilder report)
        {
            foreach(Control child in parent.Controls){
                if(!child.Visible)continue;
                if(parent is NeonCardPanel){
                    if(child.Right>parent.ClientSize.Width || child.Bottom>parent.ClientSize.Height)
                        report.AppendLine("Poza kartą: "+child.Text);
                    foreach(Control other in parent.Controls){
                        if(other==child)break;
                        if(other.Visible && child.Bounds.IntersectsWith(other.Bounds))
                            report.AppendLine("Przecięcie: "+child.Text+" / "+other.Text);
                    }
                }
                InspectVisibleLayout(child,report);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData==Keys.F11 || (presentationMode && keyData==Keys.Escape)){
                TogglePresentation();return true;
            }
            if(keyData==(Keys.Control|Keys.Shift|Keys.F11)){
                StringBuilder findings=new StringBuilder();
                InspectVisibleLayout(content,findings);
                MessageBox.Show(this,findings.Length==0?"Brak przecięć w widocznych kartach.":findings.ToString(),"Kontrola układu");
                return true;
            }
            if(keyData==(Keys.Control|Keys.B)){hidden219=!hidden219;Navigation219(true);return true;}
            if(keyData==(Keys.Control|Keys.K) && navSearchBox!=null && !navSearchBox.IsDisposed)
            {
                if(hidden219){hidden219=false;Navigation219(true);}
                navSearchBox.Focus();
                navSearchBox.SelectAll();
                return true;
            }
            if(keyData==(Keys.Control|Keys.Home))
            {
                RestoreMainWindow();
                ShowPage("Pulpit");
                return true;
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }

        private void BuildShell()
        {
            BackColor=Color.FromArgb(7,12,21);MinimumSize=new Size(1200,760);Size=new Size(1600,1000);
            DoubleBuffered=true;
            sidebar=new Panel();sidebar.Dock=DockStyle.Left;sidebar.Width=276;sidebar.BackColor=Color.FromArgb(13,20,31);sidebar.AutoScroll=false;
            header=new Panel();header.Dock=DockStyle.Top;header.Height=112;header.BackColor=Color.FromArgb(12,19,30);
            content=new Panel();content.Dock=DockStyle.Fill;content.BackColor=Color.FromArgb(7,12,21);
            Controls.Add(content);Controls.Add(sidebar);Controls.Add(header);

            header.Paint+=delegate(object sender,PaintEventArgs e){
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                e.Graphics.Clear(header.BackColor);
                using(Pen line=new Pen(Color.FromArgb(75,82,99)))
                    e.Graphics.DrawLine(line,0,header.Height-1,header.Width,header.Height-1);
            };
            sidebar.Paint+=delegate(object sender,PaintEventArgs e){
                e.Graphics.Clear(sidebar.BackColor);
            };

            // Left brand/search area. All modules are preserved below in searchable grouped navigation.
            Panel sideTop=new Panel();sideTop.Dock=DockStyle.Top;sideTop.Height=232;sideTop.BackColor=Color.Transparent;
            PictureBox brandLogo=new PictureBox();brandLogo.Location=new Point(14,14);brandLogo.Size=new Size(48,48);brandLogo.SizeMode=PictureBoxSizeMode.Zoom;
            try{using(System.Drawing.Icon exe=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath)){if(exe!=null)brandLogo.Image=exe.ToBitmap();}}catch{}
            sideTop.Controls.Add(brandLogo);
            Label brand=new Label();brand.Text="KOMPUTEROWE\r\nCENTRUM SERWISU";brand.Font=new Font("Segoe UI",10.4F,FontStyle.Bold);brand.ForeColor=Color.FromArgb(244,248,252);brand.Location=new Point(68,12);brand.Size=new Size(178,48);brand.TextAlign=ContentAlignment.MiddleLeft;sideTop.Controls.Add(brand);
            Label sub=new Label();sub.Text="SERWIS KOMPUTERÓW I DANYCH";sub.Font=new Font("Segoe UI",6.8F,FontStyle.Bold);sub.ForeColor=Color.FromArgb(105,196,211);sub.Location=new Point(16,67);sub.Size=new Size(226,15);sideTop.Controls.Add(sub);
            Label caption=new Label();caption.Text="MIGRACJA  •  DIAGNOSTYKA  •  NAPRAWA";caption.Font=new Font("Segoe UI",6.6F,FontStyle.Bold);caption.ForeColor=Color.FromArgb(145,160,178);caption.Location=new Point(16,85);caption.Size=new Size(226,15);sideTop.Controls.Add(caption);
            navSearchBox=new TextBox();navSearchBox.Location=new Point(14,108);navSearchBox.Size=new Size(230,32);navSearchBox.Font=new Font("Segoe UI",9.5F);navSearchBox.BorderStyle=BorderStyle.FixedSingle;
            navSearchBox.BackColor=Color.FromArgb(22,32,46);navSearchBox.ForeColor=Color.FromArgb(225,236,244);navSearchBox.Text="Szukaj funkcji lub modułu";
            navSearchBox.GotFocus+=delegate{if(navSearchBox.Text=="Szukaj funkcji lub modułu")navSearchBox.Text="";};
            navSearchBox.LostFocus+=delegate{if(String.IsNullOrWhiteSpace(navSearchBox.Text))navSearchBox.Text="Szukaj funkcji lub modułu";};
            navSearchBox.TextChanged+=delegate{FilterNavigation();};sideTop.Controls.Add(navSearchBox);
            matches195=new Label{Left=14,Top=190,Width=230,Height=37,ForeColor=Color.LightSkyBlue,Font=new Font("Segoe UI",9F)};
            sideTop.Controls.Add(matches195);
            navSearchBox.Width=190;
            Button clear195=new Button{Text="×",Left=208,Top=106,Width=36,Height=30,AccessibleName="Wyczyść wyszukiwanie",BackColor=Color.FromArgb(36,54,73),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            clear195.Click+=delegate{navSearchBox.Focus();navSearchBox.Clear();};
            sideTop.Controls.Add(clear195);
            navSearchBox.KeyDown+=delegate(object sender,KeyEventArgs e){
                if(e.KeyCode==Keys.Escape){navSearchBox.Clear();e.SuppressKeyPress=true;}
                if(e.KeyCode==Keys.Enter){
                    e.SuppressKeyPress=true;
                    foreach(Control candidate in navFlow.Controls)if(candidate is Button && candidate.Visible&&candidate.Enabled){((Button)candidate).PerformClick();break;}
                }
            };
            PremiumButton homeButton=new PremiumButton();
            homeButton.Text="⌂  PULPIT GŁÓWNY";
            homeButton.Location=new Point(14,148);
            homeButton.Size=new Size(230,36);
            homeButton.AccentColor=Color.FromArgb(20,151,183);
            homeButton.ForeColor=Color.White;
            homeButton.Font=new Font("Segoe UI",8.8F,FontStyle.Bold);
            homeButton.Click+=delegate{RestoreMainWindow();ShowPage("Pulpit");};
            sideTop.Controls.Add(homeButton);
            ToolTip homeTip=new ToolTip();
            homeTip.SetToolTip(homeButton,"Powrót do głównego pulpitu programu — Ctrl+Home");
            sidebar.Controls.Add(sideTop);

            navFlow=new FlowLayoutPanel();navFlow.Dock=DockStyle.Fill;navFlow.FlowDirection=FlowDirection.TopDown;navFlow.WrapContents=false;
            navFlow.AutoScroll=true;navFlow.Padding=new Padding(10,10,10,18);navFlow.Margin=Padding.Empty;navFlow.BackColor=Color.Transparent;
            sidebar.Controls.Add(navFlow);navFlow.BringToFront();sideTop.BringToFront();
            navFlow.SizeChanged+=delegate{UpdateNavigationWidths();};

            Label headerBrand=new Label();headerBrand.Text="KOMPUTEROWE CENTRUM SERWISU";headerBrand.Font=new Font("Segoe UI",17F,FontStyle.Bold);headerBrand.ForeColor=Color.FromArgb(245,248,251);
            headerBrand.Location=new Point(26,8);headerBrand.Size=new Size(Math.Max(400,Width-900),32);headerBrand.AutoEllipsis=true;header.Controls.Add(headerBrand);
            
            Label headerSubtitle=new Label();headerSubtitle.Text="MIGRACJA DANYCH  •  NAPRAWA WINDOWS  •  KOPIE ZAPASOWE  •  DIAGNOSTYKA";
            headerSubtitle.Font=new Font("Segoe UI",8.4F,FontStyle.Bold);headerSubtitle.ForeColor=Color.FromArgb(146,169,188);
            headerSubtitle.Text="MIGRACJA DANYCH  •  DIAGNOSTYKA  •  NAPRAWA WINDOWS  •  ODZYSKIWANIE";headerSubtitle.Location=new Point(29,42);headerSubtitle.Size=new Size(Math.Max(360,Width-900),17);
            header.Controls.Add(headerSubtitle);
            pageTitle=new Label();pageTitle.Text="PULPIT GŁÓWNY";pageTitle.Font=new Font("Segoe UI",9.2F,FontStyle.Bold);
            pageTitle.ForeColor=Color.FromArgb(94,207,218);pageTitle.Location=new Point(29,72);pageTitle.Size=new Size(440,20);header.Controls.Add(pageTitle);

            topStatusLabel=new Label();topStatusLabel.Text="● KOPIA ZAPASOWA WYMAGANA";topStatusLabel.Font=new Font("Segoe UI",8F,FontStyle.Bold);
            topStatusLabel.ForeColor=Color.FromArgb(242,180,90);topStatusLabel.TextAlign=ContentAlignment.MiddleRight;
            topStatusLabel.Size=new Size(235,22);topStatusLabel.Location=new Point(Width-720,14);topStatusLabel.Anchor=AnchorStyles.Top|AnchorStyles.Right;header.Controls.Add(topStatusLabel);
            headerClockLabel=new Label();headerClockLabel.Text=DateTime.Now.ToString("HH:mm:ss");headerClockLabel.Font=new Font("Segoe UI",13F,FontStyle.Bold);
            headerClockLabel.ForeColor=Color.FromArgb(235,243,249);headerClockLabel.TextAlign=ContentAlignment.MiddleRight;headerClockLabel.Size=new Size(100,26);
            headerClockLabel.Location=new Point(Width-460,11);headerClockLabel.Anchor=AnchorStyles.Top|AnchorStyles.Right;header.Controls.Add(headerClockLabel);
            headerClockTimer=new System.Windows.Forms.Timer();headerClockTimer.Interval=1000;
            headerClockTimer.Tick+=delegate{if(headerClockLabel!=null&&!headerClockLabel.IsDisposed)headerClockLabel.Text=DateTime.Now.ToString("HH:mm:ss");};headerClockTimer.Start();

            Label styleLabel=new Label();styleLabel.Text="WYGLĄD";styleLabel.Font=new Font("Segoe UI",7F,FontStyle.Bold);styleLabel.ForeColor=Color.FromArgb(145,164,182);
            styleLabel.Location=new Point(Width-710,66);styleLabel.Size=new Size(58,16);styleLabel.Anchor=AnchorStyles.Top|AnchorStyles.Right;header.Controls.Add(styleLabel);
            interfaceStyleBox=new ComboBox();interfaceStyleBox.DropDownStyle=ComboBoxStyle.DropDownList;interfaceStyleBox.Width=158;interfaceStyleBox.Location=new Point(Width-710,81);interfaceStyleBox.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            interfaceStyleBox.Items.AddRange(new object[]{"PROFESJONALNY","FUTURYSTYCZNY","SZKLANY"});interfaceStyleBox.SelectedItem=currentInterfaceStyle;
            interfaceStyleBox.SelectedIndexChanged+=delegate{currentInterfaceStyle=NormalizeInterfaceStyle(interfaceStyleBox.Text);ApplyInterfaceStyle();ApplyTheme();SaveConfig();};header.Controls.Add(interfaceStyleBox);
            Label themeLabel=new Label();themeLabel.Text="KOLORYSTYKA";themeLabel.Font=new Font("Segoe UI",7F,FontStyle.Bold);themeLabel.ForeColor=Color.FromArgb(145,164,182);
            themeLabel.Location=new Point(Width-530,66);themeLabel.Size=new Size(94,16);themeLabel.Anchor=AnchorStyles.Top|AnchorStyles.Right;header.Controls.Add(themeLabel);
            themeBox=new ComboBox();themeBox.DropDownStyle=ComboBoxStyle.DropDownList;themeBox.Width=146;themeBox.Location=new Point(Width-530,81);themeBox.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            foreach(Theme t in themes)themeBox.Items.Add(t.Name);themeBox.SelectedItem=currentTheme;
            themeBox.SelectedIndexChanged+=delegate{currentTheme=themeBox.Text;ApplyTheme();SaveConfig();};header.Controls.Add(themeBox);
            PremiumButton globalUpdatesButton=new PremiumButton();globalUpdatesButton.Text="AKTUALIZACJE";globalUpdatesButton.Font=new Font("Segoe UI",8.1F,FontStyle.Bold);
            globalUpdatesButton.ForeColor=Color.White;globalUpdatesButton.AccentColor=Color.FromArgb(22,151,187);
            globalUpdatesButton.Size=new Size(158,36);globalUpdatesButton.Location=new Point(Width-252,73);
            globalUpdatesButton.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            globalUpdatesButton.Click+=delegate{ShowPage("Aktualizator PRO");};
            ToolTip updateTip=new ToolTip();updateTip.SetToolTip(globalUpdatesButton,"Aktualizacje globalne — regiony, języki i serwery zapasowe");
            header.Controls.Add(globalUpdatesButton);

            Button notify=new Button();notify.Text="♧";notify.Font=new Font("Segoe UI Symbol",16F,FontStyle.Bold);notify.ForeColor=Color.White;notify.BackColor=Color.FromArgb(29,43,58);
            notify.FlatStyle=FlatStyle.Flat;notify.FlatAppearance.BorderColor=Color.FromArgb(70,110,133);notify.FlatAppearance.BorderSize=1;
            notify.Size=new Size(42,38);notify.Location=new Point(Width-60,72);notify.Anchor=AnchorStyles.Top|AnchorStyles.Right;notify.Click+=delegate{ShowPage("Powiadomienia PRO");};header.Controls.Add(notify);
            notify.Text="Powiadomienia";
            notify.Font=globalUpdatesButton.Font;
            globalUpdatesButton.Text="Aktualizacje";
            headerBrand.Text="Komputerowe Centrum Serwisu";
            headerBrand.Font=new Font("Segoe UI",11F,FontStyle.Bold);
            pageTitle.Font=new Font("Segoe UI",16F,FontStyle.Bold);
            headerSubtitle.Text="Warsztat   •   Diagnostyka   •   Migracja   •   Odzyskiwanie danych";
            foreach(Label label196 in new Label[]{headerBrand,pageTitle,headerSubtitle,topStatusLabel,headerClockLabel,styleLabel,themeLabel}){
                label196.AutoEllipsis=true;
                label196.TextAlign=ContentAlignment.MiddleLeft;
            }
            headerClockLabel.TextAlign=ContentAlignment.MiddleRight;
            topStatusLabel.Cursor=Cursors.Hand;
            topStatusLabel.Click+=delegate{ShowPage("Kopia zapasowa");};
            updateTip.SetToolTip(topStatusLabel,"Otwórz kopie zapasowe");
            Button search196=new Button{Text="Szukaj   Ctrl+K",FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Color.FromArgb(29,78,99),Font=globalUpdatesButton.Font};
            search196.Click+=delegate{if(hidden219){hidden219=false;Navigation219(true);}navSearchBox.Focus();navSearchBox.SelectAll();};
            toggle219=new Button{FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(29,78,99),ForeColor=Color.White,Font=globalUpdatesButton.Font};
            mode219=new Button{FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(39,55,76),ForeColor=Color.White,Font=globalUpdatesButton.Font};
            toggle219.Click+=delegate{hidden219=!hidden219;Navigation219(true);};
            mode219.Click+=delegate{simple219=!simple219;hidden219=false;Navigation219(true);};
            updateTip.SetToolTip(toggle219,"Pokaż lub ukryj menu • Ctrl+B");
            updateTip.SetToolTip(mode219,"Kliknij, aby zmienić tryb listy. Ctrl+K wyszukuje we wszystkich modułach.");
            header.Controls.Add(toggle219);header.Controls.Add(mode219);
            try{string pref=File.ReadAllText(Pref217("menu")).Trim();simple219=pref=="10"||pref=="11";hidden219=pref=="01"||pref=="11";}catch(IOException){}catch(UnauthorizedAccessException){}
            Navigation219(false);
            header.Controls.Add(search196);
            foreach(Control control196 in header.Controls)control196.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            EventHandler arrange196=delegate{
                int w196=header.ClientSize.Width;
                int span196=Math.Min(740,Math.Max(620,w196/2));
                int x196=w196-span196-20;
                int unit196=(span196-40)/5;
                int y196=Math.Max(68,header.ClientSize.Height-44);
                int left196=Math.Max(1,x196-44);
                headerBrand.SetBounds(22,4,left196,29);
                pageTitle.SetBounds(22,34,left196,42);
                headerSubtitle.Visible=false;
                int navWidth219=Math.Min(155,Math.Max(70,(left196-8)/2));
                toggle219.SetBounds(22,y196,navWidth219,35);
                mode219.SetBounds(30+navWidth219,y196,navWidth219,35);
                pageTitle.Height=Math.Max(24,y196-36);
                topStatusLabel.SetBounds(x196,5,span196-150,33);
                headerClockLabel.SetBounds(w196-159,5,139,33);
                styleLabel.SetBounds(x196,40,unit196, y196-40);
                themeLabel.SetBounds(x196+unit196+10,40,unit196,y196-40);
                interfaceStyleBox.SetBounds(x196,y196,unit196,32);
                themeBox.SetBounds(x196+unit196+10,y196,unit196,32);
                search196.SetBounds(x196+2*(unit196+10),y196,unit196,35);
                globalUpdatesButton.SetBounds(x196+3*(unit196+10),y196,unit196,35);
                notify.SetBounds(x196+4*(unit196+10),y196,unit196,35);
                interfaceStyleBox.DropDownWidth=Math.Max(220,unit196);
                themeBox.DropDownWidth=Math.Max(220,unit196);
            };
            header.SizeChanged+=arrange196;
            arrange196(header,EventArgs.Empty);


            // Radio remains available as a floating player; it no longer competes with primary navigation.
            radioBubbleButton=new PremiumButton();radioBubbleButton.Text="♫";radioBubbleButton.Font=new Font("Segoe UI Symbol",19F,FontStyle.Bold);
            radioBubbleButton.ForeColor=Color.White;radioBubbleButton.AccentColor=Color.FromArgb(25,142,164);radioBubbleButton.Size=new Size(54,54);
            radioBubbleButton.Location=new Point(ClientSize.Width-78,ClientSize.Height-82);radioBubbleButton.Anchor=AnchorStyles.Right|AnchorStyles.Bottom;
            radioBubbleButton.Click+=delegate{ToggleRadioBubble();};ToolTip radioTip=new ToolTip();radioTip.SetToolTip(radioBubbleButton,"Otwórz radio internetowe");Controls.Add(radioBubbleButton);radioBubbleButton.BringToFront();

            AddNav("Pulpit","Pulpit",0);
            AddNav("Migracja","Migracja Windows",0);
            AddNav("Kopia zapasowa","Kopia zapasowa",0);
            AddNav("Przywracanie","Przywracanie danych",0);
            AddNav("Katalog Windows","Instalatory Windows",0);
            AddNav("Diagnostyka PC","Diagnostyka komputera",0);
            AddNav("Narzędzia","Narzędzia serwisowe",0);
            AddNav("Tryby i kanały","Tryby i kanały aktualizacji",0);
            AddNav("Dziennik operacji","Dziennik operacji",0);
            AddNav("Windows 11 Bypass","Weryfikacja zgodności Windows 11",0);
            AddNav("Kreator USB","Kreator nośnika USB",0);
            AddNav("Raporty serwisowe","Raporty techniczne",0);
            AddNav("Sterowniki PRO","Centrum sterowników",0);
            AddNav("Naprawa Windows","Naprawa systemu Windows",0);
            AddNav("Analiza BSOD","Analiza błędów BSOD",0);
            AddNav("Aktualizator PRO","Aktualizator programu",0);
            AddNav("Monitor sprzętu","Monitor sprzętu",0);
            AddNav("Zdrowie dysków","Stan dysków",0);
            AddNav("Kontrola integralności","Kontrola integralności",0);
            AddNav("Konfiguracja PRO","Ustawienia i konfiguracja",0);
            AddNav("Raport przed migracją","Raport przed migracją",0);
            AddNav("Partycje i UEFI","Partycje • GPT • UEFI",0);
            AddNav("Kontrola narzędzi","Kontrola narzędzi Windows",0);
            AddNav("Plan migracji PRO","Plan migracji",0);
            AddNav("Obraz systemu PRO","Obraz systemu i odzyskiwanie",0);
            AddNav("Boot Manager PRO","Menedżer rozruchu",0);
            AddNav("Zgodność sterowników","Zgodność sterowników",0);
            AddNav("Centrum zadań","Centrum zadań",0);
            AddNav("Licencja Windows","Licencja Windows",0);
            AddNav("Kopia rejestru","Kopia rejestru",0);
            AddNav("Naprawa sieci","Naprawa sieci",0);
            AddNav("Windows Update PRO","Aktualizacje Windows",0);
            AddNav("Dziennik zdarzeń","Dziennik zdarzeń Windows",0);
            AddNav("Naprawa offline","Naprawa systemu offline",0);
            AddNav("Radio online","Radio internetowe",0);
            AddNav("Windows Performance","Wydajność Windows",0);
            AddNav("Application Migration","Migracja aplikacji",0);
            AddNav("Security Center","Centrum bezpieczeństwa",0);
            AddNav("Rollback Manager","Cofanie zmian",0);
            AddNav("Benchmark CPU RAM","Test procesora i pamięci RAM",0);
            AddNav("NVMe SSD Doctor","Diagnostyka NVMe i SSD",0);
            AddNav("PC Rescue Center","Centrum ratunkowe komputera",0);
            AddNav("RAM Test PRO","Test pamięci RAM",0);
            AddNav("Quality Control PRO","Kontrola jakości",0);
            AddNav("Powiadomienia PRO","Centrum powiadomień",0);
            AddNav("Backup Scheduler PRO","Harmonogram kopii",0);
            AddNav("AI Service Assistant","Asystent serwisowy AI",0);
            AddNav("Driver Repository PRO","Archiwum sterowników",0);
            AddNav("Wi-Fi Analyzer PRO","Analizator Wi-Fi",0);
            AddNav("Windows File Recovery","Odzyskiwanie plików Windows",0);
            AddNav("App Compatibility Center","Zgodność aplikacji",0);
            AddNav("Migration Intelligence PRO","Inteligentna migracja",0);
            AddNav("Backup Recovery ULTIMATE","Kopia i odzyskiwanie",0);
            AddNav("Hardware Intelligence PRO","Diagnostyka sprzętu",0);
            AddNav("Windows Compatibility DB","Baza zgodności Windows",0);
            AddNav("Universal Boot Repair","Naprawa rozruchu",0);
            AddNav("Driver Download Center","Pobieranie sterowników",0);
            AddNav("Operation Recovery Center","Odzyskiwanie operacji",0);
            AddNav("Migracja PC PRO","Migracja danych komputera",0);
            AddNav("Zdrowie PC","Stan zdrowia komputera",0);
            AddNav("Porównanie PC","Porównanie komputerów",0);
            AddNav("Spis programów","Spis programów i licencji",0);
            BuildNavigationGroups();
            ApplyInterfaceStyle();ApplyTheme();
        }

        private string GetNavigationGroup(string id)
        {
            string k=(id??"").ToLowerInvariant();
            if(k=="pulpit")return "START";
            if(k.Contains("aktualiz")||k.Contains("update"))return "AKTUALIZACJE";
            if(k.Contains("migrac")||k.Contains("migration")||k.Contains("transfer")||k.Contains("rollback"))return "MIGRACJA I PRZENOSZENIE";
            if(k.Contains("kopia")||k.Contains("backup")||k.Contains("przywr")||k.Contains("recovery")||k.Contains("obraz systemu"))return "KOPIE I ODZYSKIWANIE";
            if(k.Contains("zdrowie")||k.Contains("porówn")||k.Contains("diagnost")||k.Contains("hardware")||k.Contains("monitor")||k.Contains("benchmark")||k.Contains("ram test")||k.Contains("ssd")||k.Contains("wi-fi"))return "DIAGNOSTYKA I SPRZĘT";
            if(k.Contains("windows")||k.Contains("sterownik")||k.Contains("driver")||k.Contains("boot")||k.Contains("partyc")||k.Contains("usb")||k.Contains("katalog"))return "WINDOWS I NARZĘDZIA";
            if(k.Contains("serwis")||k.Contains("magazyn")||k.Contains("program")||k.Contains("raport")||k.Contains("dziennik")||k.Contains("zad")||k.Contains("quality")||k.Contains("powiadom")||k.Contains("licenc"))return "SERWIS I RAPORTY";
            return "USTAWIENIA I POZOSTAŁE";
        }

        private void BuildNavigationGroups()
        {
            if(navFlow==null)return;
            navFlow.SuspendLayout();navFlow.Controls.Clear();navSectionLabels.Clear();
            FlowLayoutPanel actions195=new FlowLayoutPanel{Width=220,AutoSize=true,WrapContents=true};
            foreach(string name195 in new string[]{"Zwiń grupy","Rozwiń grupy"}){
                Button action195=new Button{AutoSize=true,Text=name195,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(34,49,68),ForeColor=Color.White};
                action195.Click+=delegate(object sender,EventArgs e){
                    foldedGroups.Clear();
                    if(((Button)sender).Text=="Zwiń grupy")foldedGroups.AddRange(navSectionLabels.Keys);
                    navSearchBox.Clear();FilterNavigation();SaveConfig();
                };
                actions195.Controls.Add(action195);
            }
            navFlow.Controls.Add(actions195);
            string[] groups=new string[]{"START","AKTUALIZACJE","MIGRACJA I PRZENOSZENIE","KOPIE I ODZYSKIWANIE","DIAGNOSTYKA I SPRZĘT","WINDOWS I NARZĘDZIA","SERWIS I RAPORTY","USTAWIENIA I POZOSTAŁE"};
            foreach(string group in groups)
            {
                bool any=false;foreach(Button b in navButtons)if(GetNavigationGroup(Convert.ToString(b.Tag))==group){any=true;break;}
                if(!any)continue;
                Label section=new Label();section.Text=group;section.Tag=group;section.Height=24;section.Width=236;section.Margin=new Padding(4,13,4,4);
                section.Height=36;section.Font=new Font("Segoe UI",9F,FontStyle.Bold);section.ForeColor=Color.FromArgb(133,157,178);section.TextAlign=ContentAlignment.MiddleLeft;
                section.Cursor=Cursors.Hand;
                section.Click+=FoldGroup;
                navSectionLabels[group]=section;navFlow.Controls.Add(section);
                foreach(Button b in navButtons)if(GetNavigationGroup(Convert.ToString(b.Tag))==group)navFlow.Controls.Add(b);
            }
            UpdateNavigationWidths();FilterNavigation();navFlow.ResumeLayout(true);
        }

        private void UpdateNavigationWidths()
        {
            if(navFlow==null)return;int w=Math.Max(190,navFlow.ClientSize.Width-30);
            foreach(Button b in navButtons){b.Width=w;b.Height=currentInterfaceStyle=="SZKLANY"?43:41;}
            foreach(Label l in navSectionLabels.Values)l.Width=w;
        }

        private string NormalizeNavigationSearch(string value)
        {
            string result=(value??"").ToLowerInvariant();
            string from="ąćęłńóśźż",to="acelnoszz";
            for(int i=0;i<from.Length;i++)result=result.Replace(from[i],to[i]);
            return result;
        }

        private bool simple219,hidden219;
        private Button toggle219,mode219;
        private void Navigation219(bool persist){
            sidebar.Visible=!hidden219;
            toggle219.Text=hidden219?"Pokaż menu":"Ukryj menu";
            mode219.Text=simple219?"Tryb podstawowy":"Tryb pełny";
            FilterNavigation();
            if(persist)try{Write217("menu",(simple219?"1":"0")+(hidden219?"1":"0"));}catch(Exception ex){MessageBox.Show(this,"Nie zapisano ustawień menu. "+ex.Message);}
        }
        private static bool Basic219(string id){
            switch(id){
                case "Pulpit":case "Migracja":case "Kopia zapasowa":case "Przywracanie":
                case "Naprawa Windows":case "Zdrowie PC":case "Hardware Intelligence PRO":
                case "Backup Recovery ULTIMATE":case "Dziennik operacji":case "Aktualizator PRO":
                case "Centrum zadań":case "Narzędzia":return true;
                default:return false;
            }
        }
        private void FilterNavigation()
        {
            if(navFlow==null)return;string q=navSearchBox==null?"":navSearchBox.Text.Trim();
            if(q=="Szukaj funkcji lub modułu")q="";
            q=NormalizeNavigationSearch(q);
            string[] words195=q.Split(new char[]{' '},StringSplitOptions.RemoveEmptyEntries);
            int count195=0;
            Dictionary<string,bool> visibleByGroup=new Dictionary<string,bool>();
            foreach(Button b in navButtons)
            {
                string id=Convert.ToString(b.Tag),group=GetNavigationGroup(id);
                string caption=NormalizeNavigationSearch(b.Text+" "+id+" "+group);
                bool visible=!simple219||q.Length>0||Basic219(id);
                foreach(string word195 in words195)if(!caption.Contains(word195)){visible=false;break;}
                if(visible)count195++;
                b.Visible=visible && (q.Length>0 || !foldedGroups.Contains(group));if(visible)visibleByGroup[group]=true;
            }
            foreach(KeyValuePair<string,Label> item in navSectionLabels){
                item.Value.Visible=(!simple219&&q.Length==0)||visibleByGroup.ContainsKey(item.Key);
                item.Value.Text=(q.Length>0?"":foldedGroups.Contains(item.Key)?"＋ ":"− ")+item.Key;
            }
            if(matches195!=null)matches195.Text=q.Length==0?"Ctrl+K   Szukaj     •     Esc   Wyczyść":count195==0?"Brak wyników. Skróć zapytanie.":"Wyniki: "+count195+"   •   Enter otwiera pierwszy";
            if(q.Length>0)navFlow.AutoScrollPosition=Point.Empty;
        }

        private void UpdateNavigationWidthsSafe()
        {
            if(navFlow!=null && !navFlow.IsDisposed)UpdateNavigationWidths();
        }

        private string GetPolishModuleName(string id)
        {
            switch(id)
            {
                case "Pulpit": return "Pulpit główny";
                case "Migracja": return "Migracja Windows";
                case "Kopia zapasowa": return "Kopie zapasowe";
                case "Przywracanie": return "Przywracanie danych";
                case "Katalog Windows": return "Instalatory Windows";
                case "Diagnostyka PC": return "Diagnostyka komputera";
                case "Narzędzia": return "Narzędzia serwisowe";
                case "Tryby i kanały": return "Tryby i kanały aktualizacji";
                case "Dziennik operacji": return "Dziennik operacji";
                case "Windows 11 Bypass": return "Weryfikacja zgodności Windows 11";
                case "Kreator USB": return "Kreator nośnika USB";
                case "Raporty serwisowe": return "Raporty techniczne";
                case "Sterowniki PRO": return "Centrum sterowników";
                case "Naprawa Windows": return "Naprawa systemu Windows";
                case "Analiza BSOD": return "Analiza błędów BSOD";
                case "Aktualizator PRO": return "Aktualizacje globalne";
                case "Monitor sprzętu": return "Monitor sprzętu";
                case "Zdrowie dysków": return "Stan dysków";
                case "Kontrola integralności": return "Kontrola integralności";
                case "Konfiguracja PRO": return "Ustawienia i konfiguracja";
                case "Raport przed migracją": return "Raport przed migracją";
                case "Partycje i UEFI": return "Partycje • GPT • UEFI";
                case "Kontrola narzędzi": return "Kontrola narzędzi Windows";
                case "Plan migracji PRO": return "Plan migracji";
                case "Obraz systemu PRO": return "Obraz systemu i odzyskiwanie";
                case "Boot Manager PRO": return "Menedżer rozruchu";
                case "Zgodność sterowników": return "Zgodność sterowników";
                case "Centrum zadań": return "Centrum zadań";
                case "Licencja Windows": return "Licencja Windows";
                case "Kopia rejestru": return "Kopia rejestru";
                case "Naprawa sieci": return "Naprawa sieci";
                case "Windows Update PRO": return "Aktualizacje Windows";
                case "Dziennik zdarzeń": return "Dziennik zdarzeń Windows";
                case "Naprawa offline": return "Naprawa systemu offline";
                case "Radio online": return "Radio internetowe";
                case "Windows Performance": return "Wydajność Windows";
                case "Application Migration": return "Migracja aplikacji";
                case "Security Center": return "Centrum bezpieczeństwa";
                case "Rollback Manager": return "Cofanie zmian";
                case "Benchmark CPU RAM": return "Test procesora i pamięci RAM";
                case "NVMe SSD Doctor": return "Diagnostyka NVMe i SSD";
                case "PC Rescue Center": return "Centrum ratunkowe komputera";
                case "RAM Test PRO": return "Test pamięci RAM";
                case "Quality Control PRO": return "Kontrola jakości";
                case "Powiadomienia PRO": return "Centrum powiadomień";
                case "Backup Scheduler PRO": return "Harmonogram kopii";
                case "AI Service Assistant": return "Asystent serwisowy AI";
                case "Driver Repository PRO": return "Archiwum sterowników";
                case "Wi-Fi Analyzer PRO": return "Analizator Wi-Fi";
                case "Windows File Recovery": return "Odzyskiwanie plików Windows";
                case "App Compatibility Center": return "Zgodność aplikacji";
                case "Migration Intelligence PRO": return "Inteligentna migracja";
                case "Backup Recovery ULTIMATE": return "Kopia i odzyskiwanie";
                case "Hardware Intelligence PRO": return "Diagnostyka sprzętu";
                case "Windows Compatibility DB": return "Baza zgodności Windows";
                case "Universal Boot Repair": return "Naprawa rozruchu";
                case "Driver Download Center": return "Pobieranie sterowników";
                case "Operation Recovery Center": return "Odzyskiwanie operacji";
                case "Migracja PC PRO": return "Migracja danych komputera";
                case "Zdrowie PC": return "Stan zdrowia komputera";
                case "Porównanie PC": return "Porównanie komputerów";
                case "Spis programów": return "Spis programów i licencji";
                default: return PolishUiText(id);
            }
        }

        private string PolishUiText(string value)
        {
            if(String.IsNullOrEmpty(value))return value;
            string[,] map=new string[,] {
                {"NEXUS ULTIMATE","Centrum migracji i napraw"},
                {"NEXUS PREMIUM","PROFESJONALNY"},{"NEXUS FUTURE","FUTURYSTYCZNY"},{"NEXUS PRO GLASS","SZKLANY"},
                {"AI SERVICE ASSISTANT","ASYSTENT SERWISOWY AI"},{"QUALITY CONTROL PRO","KONTROLA JAKOŚCI"},
                {"QUALITY CONTROL","KONTROLA JAKOŚCI"},
                {"BUILD MANAGER","MENEDŻER KOMPILACJI"},{"APPLICATION MIGRATION","MIGRACJA APLIKACJI"},
                {"SECURITY & ALERT CENTER","CENTRUM BEZPIECZEŃSTWA I OSTRZEŻEŃ"},
                {"ROLLBACK MANAGER","COFANIE ZMIAN"},{"CPU & RAM BENCHMARK","TEST PROCESORA I RAM"},
                {"NVME & SSD DOCTOR","DIAGNOSTYKA NVME I SSD"},{"PC RESCUE CENTER","CENTRUM RATUNKOWE KOMPUTERA"},
                {"DRIVER REPOSITORY","ARCHIWUM STEROWNIKÓW"},{"WI-FI ANALYZER","ANALIZATOR WI-FI"},
                {"WINDOWS FILE RECOVERY","ODZYSKIWANIE PLIKÓW WINDOWS"},{"APP COMPATIBILITY CENTER","ZGODNOŚĆ APLIKACJI"},
                {"MIGRATION INTELLIGENCE","INTELIGENTNA MIGRACJA"},{"BACKUP & RECOVERY","KOPIA I ODZYSKIWANIE"},
                {"HARDWARE INTELLIGENCE","DIAGNOSTYKA SPRZĘTU"},{"WINDOWS COMPATIBILITY DB","BAZA ZGODNOŚCI WINDOWS"},
                {"UNIVERSAL BOOT REPAIR","NAPRAWA ROZRUCHU"},{"DRIVER DOWNLOAD CENTER","POBIERANIE STEROWNIKÓW"},
                {"OPERATION RECOVERY CENTER","ODZYSKIWANIE OPERACJI"},
                {"DASHBOARD","PULPIT"},{"SETTINGS","USTAWIENIA"},{"BACKUP","KOPIA ZAPASOWA"},
                {"RESTORE","PRZYWRACANIE"},{"DIAGNOSTICS","DIAGNOSTYKA"},{"TOOLS","NARZĘDZIA"},
                {"INSTALLATION","INSTALACJA"},{"REPORTS","RAPORTY"},{"SEARCH","SZUKAJ"},
                {"NEXUS SERVICE HUB","CENTRUM SERWISOWE"},
                {"UNIVERSAL WINDOWS MIGRATION CENTER","CENTRUM MIGRACJI WINDOWS"},
                {"UNIVERSAL WINDOWS MIGRATION PRO AI","CENTRUM MIGRACJI I NAPRAW"},
                {"MIGRATION INTELLIGENCE PRO","INTELIGENTNA MIGRACJA"},
                {"MIGRATION TASK CENTER","CENTRUM ZADAŃ MIGRACJI"},
                {"WINDOWS MIGRATION PLANNER PRO","PLANER MIGRACJI WINDOWS"},
                {"AI SERVICE ASSISTANT","ASYSTENT SERWISOWY AI"},
                {"RADIO ONLINE • POLSKA NA START","POLSKIE RADIO INTERNETOWE"},
                {"OPEN POLISH RADIO","OTWÓRZ POLSKIE RADIO"},
                {"START MIGRATION","ROZPOCZNIJ MIGRACJĘ"},
                {"BACKUP + RESTORE","KOPIA ZAPASOWA I PRZYWRACANIE"},
                {"REGISTRY BACKUP PRO","KOPIA REJESTRU WINDOWS"},
                {"DRIVER DOWNLOAD CENTER","CENTRUM POBIERANIA STEROWNIKÓW"},
                
                {"FILE RECOVERY","ODZYSKIWANIE PLIKÓW"},
                {"DEVICE MANAGER","MENEDŻER URZĄDZEŃ"},
                {"DISM RESTOREHEALTH","NAPRAWA OBRAZU WINDOWS (DISM)"},
                {"DISM SCANHEALTH","SKANOWANIE OBRAZU WINDOWS (DISM)"},
                {"OPEN TASK CENTER","OTWÓRZ CENTRUM ZADAŃ"},
                {"SYSTEM • SESSION • SECURITY","SYSTEM • SESJA • BEZPIECZEŃSTWO"},
                {"SOURCE SYSTEM","SYSTEM ŹRÓDŁOWY"},{"TARGET SYSTEM","SYSTEM DOCELOWY"},
                {"LIVE HARDWARE","SPRZĘT NA ŻYWO"},{"HARDWARE MONITOR PRO","MONITOR SPRZĘTU PRO"}
            };
            string result=value;
            for(int i=0;i<map.GetLength(0);i++) result=result.Replace(map[i,0],map[i,1]);
            return result;
        }

        private string NormalizeInterfaceStyle(string value)
        {
            if(value=="NEXUS FUTURE" || value=="FUTURYSTYCZNY")return "FUTURYSTYCZNY";
            if(value=="NEXUS PRO GLASS" || value=="SZKLANY")return "SZKLANY";
            return "PROFESJONALNY";
        }

        private string NormalizeThemeName(string value)
        {
            if(String.IsNullOrEmpty(value))return "GRANATOWY";
            string[,] map=new string[,] {
                {"NEXUS ULTIMATE","GRANATOWY"},{"NEXUS CYAN","TURKUSOWY"},{"NEXUS VIOLET","FIOLETOWY"},
                {"NEXUS EMERALD","SZMARAGDOWY"},{"NEXUS ICE","LODOWY"},{"NEXUS GRAPHITE","GRAFITOWY"},
                {"NEXUS AMBER","BURSZTYNOWY"},{"NEXUS RUBY","RUBINOWY"},{"NEXUS SOLAR","SŁONECZNY"},
                {"NEXUS OCEAN","OCEANICZNY"}
            };
            for(int i=0;i<map.GetLength(0);i++)if(String.Equals(value,map[i,0],StringComparison.OrdinalIgnoreCase))return map[i,1];
            foreach(Theme t in themes)if(String.Equals(value,t.Name,StringComparison.OrdinalIgnoreCase))return t.Name;
            return "GRANATOWY";
        }

        private void AddNav(string id,string text,int y)
        {
            string caption=GetPolishModuleName(id);
            Button b=new Button();b.Text=caption;b.Tag=id;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
            b.FlatAppearance.MouseDownBackColor=Color.FromArgb(45,92,115);b.TextAlign=ContentAlignment.MiddleLeft;
            b.TextImageRelation=TextImageRelation.ImageBeforeText;b.ImageAlign=ContentAlignment.MiddleLeft;
            b.Image=NavIconRenderer.Create(id,Color.FromArgb(116,174,190),20,true);
            b.Font=new Font("Segoe UI",9.2F,FontStyle.Regular);b.ForeColor=Color.FromArgb(201,213,223);
            b.BackColor=Color.FromArgb(16,27,41);b.Size=new Size(232,44);b.Margin=new Padding(2,3,2,3);
            b.Padding=new Padding(12,0,7,0);b.Cursor=Cursors.Hand;
            b.Click+=delegate{ShowPage((string)b.Tag);};
            b.MouseEnter+=delegate{if(activePage!=(string)b.Tag){b.BackColor=Color.FromArgb(34,48,64);}};
            b.MouseLeave+=delegate{UpdateNavState();};
            ContextMenuStrip pinMenu=new ContextMenuStrip();
            ToolStripMenuItem pin=new ToolStripMenuItem();
            pinMenu.Items.Add(pin);
            pinMenu.Opening+=delegate{pin.Text=pinnedTools.Contains(id)?"Odepnij z ulubionych":"Przypnij do ulubionych";};
            pin.Click+=delegate{
                if(!pinnedTools.Remove(id))pinnedTools.Add(id);
                FillToolPicker(pinnedPicker,pinnedTools);SaveConfig();
            };
            b.ContextMenuStrip=pinMenu;b.Disposed+=delegate{pinMenu.Dispose();};
            navButtons.Add(b);
        }
        private void UpdateNavState()
        {
            foreach(Button b in navButtons)
            {
                bool active=String.Equals(Convert.ToString(b.Tag),activePage,StringComparison.OrdinalIgnoreCase);
                b.BackColor=active?Color.FromArgb(63,68,85):Color.FromArgb(32,36,47);
                b.ForeColor=active?Color.White:Color.FromArgb(194,208,219);
                b.FlatAppearance.BorderSize=active?1:0;b.FlatAppearance.BorderColor=GetCurrentTheme().Accent;
                if(b.Image!=null)b.Image.Dispose();
                b.Image=NavIconRenderer.Create(Convert.ToString(b.Tag),active?Color.FromArgb(158,226,226):Color.FromArgb(117,165,180),20,true);
            }
        }

        private float CalculateLayoutScale()
        {
            int available = content == null ? ClientSize.Width - 260 : content.ClientSize.Width - 55;
            float factor = available / 1030.0F;
            if (factor < 0.90F) factor = 0.90F;
            if (factor > 1.68F) factor = 1.68F;
            return factor;
        }
        private float CalculateLayoutScaleY()
        {
            int available = content == null ? ClientSize.Height - 120 : content.ClientSize.Height - 35;
            float factor = available / 820.0F;
            if (factor < 0.88F) factor = 0.88F;
            if (factor > 1.10F) factor = 1.10F;
            return factor;
        }
        private int UX(int value) { return (int)Math.Round(value * layoutScale); }
        private int UY(int value) { return (int)Math.Round(value * layoutScaleY); }
        private int U(int value) { return UX(value); }

        private Panel NewPage(string key,string title)
        {
            Panel p=new Panel(); p.Name=key; p.Dock=DockStyle.Fill; p.Visible=false; p.AutoScroll=true; p.BackColor=Color.FromArgb(2,8,19);
            p.Padding=new Padding(UX(18),UY(18),UX(18),UY(18)); p.BackColor=GetCurrentTheme()==null?baseBack:GetCurrentTheme().Back; content.Controls.Add(p); return p;
        }
        private Panel Card(Panel parent,string title,int x,int y,int w,int h)
        {
            Theme t=GetCurrentTheme();
            NeonCardPanel p=new NeonCardPanel(
                t==null?Color.FromArgb(24,49,75):ControlPaint.Light(t.Panel,0.08F),
                t==null?Color.FromArgb(14,27,44):t.Panel,
                t==null?Color.FromArgb(0,174,239):t.Accent);
            p.Location=new Point(UX(x),UY(y)); p.Size=new Size(UX(w),UY(h)); p.BackColor=parent.BackColor; p.Padding=new Padding(2); p.InterfaceStyle=currentInterfaceStyle;
            parent.Controls.Add(p);
            Label l=new Label(); l.Text=PolishUiText(title).ToUpperInvariant();
            l.Font=new Font("Segoe UI",10.2F*layoutScaleY,FontStyle.Bold); l.ForeColor=Color.FromArgb(164,197,207); l.Tag="CardTitle";
            l.Location=new Point(UX(20),UY(10)); l.Size=new Size(UX(w-40),UY(28)); l.BackColor=Color.Transparent; l.UseMnemonic=false;
            p.Controls.Add(l);
            return p;
        }
        private Theme GetCurrentTheme()
        {
            foreach(Theme t in themes) if(t.Name==currentTheme) return t;
            return null;
        }
        private Label LabelAt(Control p,string text,int x,int y,int w,int h)
        {
            Label l=new Label(); l.Text=PolishUiText(text); l.Location=new Point(UX(x),UY(y)); l.Size=new Size(UX(w),UY(h));
            l.ForeColor=Color.FromArgb(232,246,255); l.Font=new Font("Segoe UI",9.8F*layoutScaleY,FontStyle.Regular);
            l.BackColor=Color.Transparent; l.UseMnemonic=false; l.AutoEllipsis=true; p.Controls.Add(l); return l;
        }
        private TextBox TextAt(Control p,int x,int y,int w,int h,string value)
        {
            TextBox t=new TextBox(); t.Location=new Point(UX(x),UY(y)); t.Size=new Size(UX(w),UY(h)); t.Text=value;
            t.BackColor=Color.FromArgb(3,13,27); t.ForeColor=Color.FromArgb(244,251,255); t.BorderStyle=BorderStyle.FixedSingle; t.Font=new Font("Segoe UI",9.2F*layoutScaleY);
            p.Controls.Add(t); return t;
        }
        private ComboBox ComboAt(Control p,string[] items,int x,int y,int w)
        {
            ComboBox c=new ComboBox(); c.DropDownStyle=ComboBoxStyle.DropDownList; c.Location=new Point(UX(x),UY(y)); c.Size=new Size(UX(w),UY(28));
            c.BackColor=Color.FromArgb(3,13,27); c.ForeColor=Color.FromArgb(244,251,255); c.Font=new Font("Segoe UI",9.1F*layoutScaleY);
            foreach(string s in items)c.Items.Add(PolishUiText(s));
            if(c.Items.Count>0)c.SelectedIndex=0; p.Controls.Add(c); return c;
        }
        private Button ButtonAt(Control p,string text,int x,int y,int w,EventHandler click)
        {
            return ButtonAt(p,text,x,y,w,40,click);
        }

        // Overload with an explicit height for compact or taller module-specific actions.
        // The original five-argument layout contract remains unchanged for existing pages.
        private Button ButtonAt(Control p,string text,int x,int y,int w,int h,EventHandler click)
        {
            PremiumButton b=new PremiumButton();
            Theme t=GetCurrentTheme();b.AccentColor=t==null?Color.FromArgb(18,169,225):t.Accent;
            b.Text=PolishUiText(text); b.InterfaceStyle=currentInterfaceStyle; b.Location=new Point(UX(x),UY(y)); b.Size=new Size(UX(w),UY(h));
            b.ForeColor=Color.White; b.Font=new Font("Segoe UI",9.3F*layoutScaleY,FontStyle.Bold);
            b.Image=NavIconRenderer.Create(text,Color.White,18,false); b.Click+=click; p.Controls.Add(b); return b;
        }
        private CheckBox CheckAt(Control p,string text,int x,int y,int w,bool value)
        {
            CheckBox c=new CheckBox(); c.Text=PolishUiText(text); c.Location=new Point(UX(x),UY(y)); c.Size=new Size(UX(w),UY(25));
            c.Checked=value; c.ForeColor=Color.Gainsboro; p.Controls.Add(c); return c;
        }

        private void ShowPage(string id)
        {
            activePage=id;
            if(id!="Pulpit") StopDashboardMonitor();
            if(id!="Windows Performance") StopPerformanceMonitor();
            foreach(Control c in content.Controls)c.Visible=false;
            pageTitle.Text=GetPolishModuleName(id).ToUpperInvariant();
            if(id=="Pulpit") BuildDashboard();
            if(id=="Migracja") BuildMigration();
            if(id=="Kopia zapasowa") BuildBackup();
            if(id=="Przywracanie") BuildRestore();
            if(id=="Narzędzia") BuildTools();
            if(id=="Dziennik operacji") BuildLogPage();
            if(id=="Katalog Windows") BuildCatalogPage();
            if(id=="Diagnostyka PC") BuildDiagnosticsPage();
            if(id=="Tryby i kanały") BuildModesPage();
            if(id=="Windows 11 Bypass") BuildWin11BypassPage();
            if(id=="Kreator USB") BuildUsbPage();
            if(id=="Raporty serwisowe") BuildReportsPage();
            if(id=="Sterowniki PRO") BuildDriverCenterPage();
            if(id=="Naprawa Windows") BuildRepairCenterPage();
            if(id=="Analiza BSOD") BuildBsodAnalyzerPage();
            if(id=="Aktualizator PRO") BuildUpdaterPage();
            if(id=="Monitor sprzętu") BuildHardwareMonitorPage();
            if(id=="Zdrowie dysków") BuildDiskHealthPage();
            if(id=="Kontrola integralności") BuildIntegrityPage();
            if(id=="Konfiguracja PRO") BuildConfigurationPage();
            if(id=="Raport przed migracją") BuildMigrationReadinessPage();
            if(id=="Partycje i UEFI") BuildPartitionFirmwarePage();
            if(id=="Kontrola narzędzi") BuildSystemToolsPage();
            if(id=="Plan migracji PRO") BuildMigrationPlannerPage();
            if(id=="Obraz systemu PRO") BuildSystemImageRecoveryPage();
            if(id=="Boot Manager PRO") BuildBootManagerPage();
            if(id=="Zgodność sterowników") BuildDriverCompatibilityPage();
            if(id=="Centrum zadań") BuildMigrationTaskCenterPage();
            if(id=="Licencja Windows") BuildWindowsLicensePage();
            if(id=="Kopia rejestru") BuildRegistryBackupPage();
            if(id=="Naprawa sieci") BuildNetworkRecoveryPage();
            if(id=="Windows Update PRO") BuildWindowsUpdatePage();
            if(id=="Dziennik zdarzeń") BuildEventLogAnalyzerPage();
            if(id=="Naprawa offline") BuildOfflineRepairPage();
            if(id=="Radio online") BuildRadioOnlinePage();
            if(id=="Windows Performance") BuildWindowsPerformancePage();
            if(id=="Application Migration") BuildApplicationMigrationPage();
            if(id=="Security Center") BuildSecurityAlertPage();
            if(id=="Rollback Manager") BuildRollbackManagerPage();
            if(id=="Benchmark CPU RAM") BuildCpuRamBenchmarkPage();
            if(id=="NVMe SSD Doctor") BuildNvmeDoctorPage();
            if(id=="PC Rescue Center") BuildPcRescuePage();
            if(id=="RAM Test PRO") BuildMemoryTestPage();
            if(id=="Quality Control PRO") BuildQualityControlPage();
            if(id=="Powiadomienia PRO") BuildNotificationCenterPage();
            if(id=="Backup Scheduler PRO") BuildBackupSchedulerPage();
            if(id=="AI Service Assistant") BuildServiceAssistantPage();
            if(id=="Driver Repository PRO") BuildDriverRepositoryPage();
            if(id=="Wi-Fi Analyzer PRO") BuildWifiAnalyzerPage();
            if(id=="Windows File Recovery") BuildWindowsFileRecoveryPage();
            if(id=="App Compatibility Center") BuildAppCompatibilityPage();
            if(id=="Migration Intelligence PRO") BuildMigrationIntelligencePage();
            if(id=="Backup Recovery ULTIMATE") BuildBackupRecoveryUltimatePage();
            if(id=="Hardware Intelligence PRO") BuildHardwareIntelligencePage();
            if(id=="Windows Compatibility DB") BuildWindowsCompatibilityDatabasePage();
            if(id=="Universal Boot Repair") BuildUniversalBootRepairPage();
            if(id=="Driver Download Center") BuildDriverDownloadCenterPage();
            if(id=="Operation Recovery Center") BuildOperationRecoveryCenterPage();
            if(id=="Migracja PC PRO") BuildPcMigrationTransferPage();
            if(id=="Zdrowie PC") BuildPcHealthCenterPage();
            if(id=="Porównanie PC") BuildComputerComparisonPage();
            if(id=="Spis programów") BuildInstalledSoftwarePage();
            foreach(Control c in content.Controls) if(c.Name==id)c.Visible=true;
            UpdateNavState();
            ApplyTheme();
            if(id=="Pulpit" && riskAccepted && IsHandleCreated && Visible) StartDashboardMonitor();
            if(id=="Windows Performance" && riskAccepted && IsHandleCreated && Visible) StartPerformanceMonitor();
            // Remember the last module after it has been created successfully.
            if(id!="Pulpit" && FindPage(id)!=null){
                recentTools.Remove(id);recentTools.Insert(0,id);
                if(recentTools.Count>8)recentTools.RemoveAt(8);
            }
            if(id=="Pulpit"){FillToolPicker(recentPicker,recentTools);FillToolPicker(pinnedPicker,pinnedTools);}
            Panel displayed=FindPage(id);
            if(displayed!=null){ScalePage217(displayed);EnableFlexibleCards(displayed);}
            savedLastPage=id;
            SaveConfig();
        }



        private void BuildDashboard()
        {
            if(FindPage("Pulpit")!=null)return;
            Panel p=NewPage("Pulpit","Pulpit");
            int width=1000;
            if(content!=null && layoutScale>0.1F)
            {
                width=(int)(content.ClientSize.Width/layoutScale)-46;
                if(width<800)width=800;if(width>2400)width=2400;
            }
            int gap=16;
            if(dashboardMetricTip==null)dashboardMetricTip=new ToolTip();
            dashboardMetricTip.AutoPopDelay=15000;dashboardMetricTip.InitialDelay=350;dashboardMetricTip.ReshowDelay=120;
            dashboardMetricTip.ShowAlways=true;

            // Branded overview: real machine details and backup state, no invented health score.
            Panel hero=Card(p,"Stan komputera",12,8,width,180);
            Label machine=LabelAt(hero,GetOsCaption()+"  •  kompilacja "+GetBuild()+"  •  "+GetArchitecture(),20,46,width-330,26);
            int hw=(width-76)/4;
            ButtonAt(hero,"Diagnoza • 12 etapów",20,85,hw,44,delegate{Scan204();});
            ButtonAt(hero,"Szybki odczyt",32+hw,85,hw,44,delegate{Lab217(4);});
            lastScan218=LabelAt(hero,scanSummary218,20,138,width-40,30);
            ButtonAt(hero,"Wykresy i alarmy",44+2*hw,85,hw,44,delegate{Live213();});
            ButtonAt(hero,"Warsztat i testy",56+3*hw,85,hw,44,delegate(object sender,EventArgs e){ShowBenchMenu((Control)sender);});
            Panel statusChip=new Panel();statusChip.Location=new Point(UX(width-292),UY(24));statusChip.Size=new Size(UX(260),UY(38));statusChip.BackColor=Color.FromArgb(22,39,53);statusChip.BorderStyle=BorderStyle.FixedSingle;hero.Controls.Add(statusChip);
            Label statusTitle=new Label();statusTitle.Text=HasVerifiedBackup()?"KOPIA ZAPASOWA POTWIERDZONA":"WYMAGANA KOPIA ZAPASOWA";
            statusTitle.Font=new Font("Segoe UI",8.1F*layoutScaleY,FontStyle.Bold);statusTitle.ForeColor=HasVerifiedBackup()?Color.FromArgb(102,220,177):Color.FromArgb(245,185,100);
            statusTitle.Dock=DockStyle.Fill;statusTitle.TextAlign=ContentAlignment.MiddleCenter;statusChip.Controls.Add(statusTitle);

            // Four live hardware cards with consistent spacing and clearer value hierarchy.
            int cols217=content!=null&&content.ClientSize.Width/zoom217<1150?2:4;int metricY=202,metricH=200,metricGap=gap,metricW=(width-(cols217-1)*metricGap)/cols217;
            Panel cpu=Card(p,"PROCESOR",12,metricY,metricW,metricH);
            dashCpuLabel=LabelAt(cpu,"Odczyt procesora...",18,48,metricW-36,47);dashCpuLabel.Font=new Font("Segoe UI",9.4F*layoutScaleY,FontStyle.Bold);
            Panel ram=Card(p,"PAMIĘĆ RAM",12+metricW+metricGap,metricY,metricW,metricH);
            dashRamLabel=LabelAt(ram,"Odczyt pamięci...",18,48,metricW-36,47);dashRamLabel.Font=new Font("Segoe UI",9.4F*layoutScaleY,FontStyle.Bold);
            Panel gpu=Card(p,"KARTA GRAFICZNA",12+(2%cols217)*(metricW+metricGap),metricY+(2/cols217)*(metricH+gap),metricW,metricH);
            dashGpuLabel=LabelAt(gpu,"Odczyt grafiki...",18,48,metricW-36,47);dashGpuLabel.Font=new Font("Segoe UI",9.4F*layoutScaleY,FontStyle.Bold);
            Panel disk=Card(p,"DYSKI I PRZESTRZEŃ",12+(3%cols217)*(metricW+metricGap),metricY+(3/cols217)*(metricH+gap),metricW,metricH);
            dashStorageLabel=LabelAt(disk,"Odczyt dysków...",18,48,metricW-36,47);dashStorageLabel.Font=new Font("Segoe UI",9.4F*layoutScaleY,FontStyle.Bold);

            Panel[] hosts194={cpu,ram,gpu,disk};
            for(int i194=0;i194<4;i194++){
                labels194[i194]=LabelAt(hosts194[i194],"Oczekiwanie…",18,98,metricW-36,28);
                bars194[i194]=new ProgressBar{Left=labels194[i194].Left,Top=UY(128),Width=labels194[i194].Width,Height=Math.Max(6,UY(10)),Style=ProgressBarStyle.Continuous};
                hosts194[i194].Controls.Add(bars194[i194]);
                charts218[i194]=Chart218(i194,metricW);hosts194[i194].Controls.Add(charts218[i194]);
            }
            // Main workspace: prominent migration process plus data safety and service assistant.
            int toolsY217=metricY+(4/cols217)*(metricH+gap);
            Panel hub217=Card(p,"Diagnostyka i naprawa",12,toolsY217,width,164);
            string[] titles217={"Test CPU i MHz","Test pamięci RAM","Grafika 3D i FPS","Router i NAS","Kontrola Windows","Naprawa DISM + SFC","Porównaj stan","Skala "+Math.Round(zoom217*100)+"%"};
            for(int j217=0;j217<8;j217++){
                int action217=j217;
                Button actionButton217=ButtonAt(hub217,titles217[j217],20+(j217%4)*(hw+12),44+(j217/4)*54,hw,46,delegate{
                    if(action217==2)Graphics220();else if(action217==7)Zoom217();else if(action217==6)CheckWindow211();else Lab217(action217<4?action217:action217+1);
                });
                actionButton217.AccessibleName=titles217[j217];
            }
            int mainY=toolsY217+180,mainH=284,sideGap=gap,sideW=Math.Max(270,(width-24)*30/100),mainW=width-24-sideW-sideGap;
            Panel migration=Card(p,"ASYSTENT MIGRACJI KOMPUTERA",12,mainY,mainW,mainH);
            Label intro=LabelAt(migration,"Przygotuj komputer źródłowy, wybierz system docelowy i zabezpiecz dane przed rozpoczęciem operacji.",20,40,mainW-42,32);
            intro.Font=new Font("Segoe UI",9.2F*layoutScaleY,FontStyle.Regular);intro.ForeColor=Color.FromArgb(190,205,218);
            string[] steps=new string[]{"01  ANALIZA","02  SYSTEM","03  OPCJE","04  KOPIA","05  START"};
            int stepGap=7,stepW=(mainW-42-4*stepGap)/5;
            for(int i=0;i<steps.Length;i++)
            {
                NeonCardPanel step=new NeonCardPanel(Color.FromArgb(34,55,70),Color.FromArgb(18,31,46),Color.FromArgb(105,174,184));
                step.InterfaceStyle=currentInterfaceStyle;step.Location=new Point(UX(20+i*(stepW+stepGap)),UY(76));step.Size=new Size(UX(stepW),UY(36));migration.Controls.Add(step);
                Label sl=new Label();sl.Text=steps[i];sl.Dock=DockStyle.Fill;sl.TextAlign=ContentAlignment.MiddleCenter;sl.Font=new Font("Segoe UI",7.8F*layoutScaleY,FontStyle.Bold);sl.ForeColor=Color.FromArgb(225,237,244);step.Controls.Add(sl);
            }
            LabelAt(migration,"KOMPUTER ŹRÓDŁOWY",20,119,210,17);
            LabelAt(migration,GetOsCaption()+"  |  "+GetBuild()+"  |  "+GetArchitecture(),20,137,mainW-48,18);
            LabelAt(migration,"SYSTEM DOCELOWY",20,166,180,16);
            ComboBox dashTarget=ComboAt(migration,new string[]{"Windows 11","Windows 10","Windows 8.1","Windows 8","Windows 7"},20,184,190);
            int targetIndex=dashTarget.Items.IndexOf(savedTarget);if(targetIndex>=0)dashTarget.SelectedIndex=targetIndex;
            dashTarget.SelectedIndexChanged+=delegate{savedTarget=dashTarget.Text;SaveConfig();};
            LabelAt(migration,"SPOSÓB MIGRACJI",226,166,210,16);
            ComboBox dashMode=ComboAt(migration,new string[]{"Aktualizacja — zachowaj aplikacje i pliki","Aktualizacja — zachowaj pliki","Czysta instalacja","Migracja etapowa"},226,184,Math.Max(190,mainW-266));
            int modeIndex=dashMode.Items.IndexOf(savedInstallMode);if(modeIndex>=0)dashMode.SelectedIndex=modeIndex;
            dashMode.SelectedIndexChanged+=delegate{savedInstallMode=dashMode.Text;SaveConfig();};
            LabelAt(migration,HasVerifiedBackup()?"OCHRONA DANYCH: KOPIA ZAPASOWA POTWIERDZONA":"OCHRONA DANYCH: WYKONAJ KOPIĘ NA INNYM DYSKU",20,220,mainW-42,17);
            int actionW=(mainW-56)/3;
            ButtonAt(migration,"ANALIZUJ PLAN",20,241,actionW,delegate{ShowPage("Migration Intelligence PRO");});
            ButtonAt(migration,"WYBIERZ NOŚNIK",20+actionW+8,241,actionW,delegate{ShowPage("Katalog Windows");});
            ButtonAt(migration,"OTWÓRZ MIGRACJĘ",20+2*(actionW+8),241,actionW,delegate{ShowPage("Migracja");});

            int sideX=24+mainW+sideGap;
            Panel health=Card(p,"BEZPIECZEŃSTWO DANYCH",sideX,mainY,sideW,132);
            LabelAt(health,"Kopia zapasowa",16,45,sideW-32,17);
            LabelAt(health,HasVerifiedBackup()?"Potwierdzona — dostępna do użycia":"Brak potwierdzonej kopii",16,64,sideW-32,23);
            ButtonAt(health,"ZARZĄDZAJ KOPIAMI",16,88,sideW-32,delegate{ShowPage("Backup Recovery ULTIMATE");});
            Panel assistant=Card(p,"ASYSTENT SERWISOWY",sideX,mainY+144,sideW,140);
            LabelAt(assistant,"Analiza usterek, zgodności podzespołów, kopii zapasowych i migracji.",16,46,sideW-32,38);
            ButtonAt(assistant,"URUCHOM ASYSTENTA",16,90,sideW-32,delegate{ShowPage("AI Service Assistant");});

            // Six large primary actions in a compact, balanced three-column grid.
            int needed193=0,height193=68;
            using(Font largest193=new Font("Segoe UI",15,FontStyle.Bold)){
                foreach(string caption193 in new[]{"INTELIGENTNA MIGRACJA","KOPIA / ODZYSKIWANIE","DIAGNOSTYKA SPRZĘTU","HISTORIA / ROLLBACK","MONITOR SPRZĘTU","NAPRAWA WINDOWS","RAPORT TECHNICZNY"}){
                    Size measured193=TextRenderer.MeasureText(caption193,largest193);
                    needed193=Math.Max(needed193,measured193.Width+70);
                    height193=Math.Max(height193,(int)Math.Ceiling((2*measured193.Height+18)/layoutScaleY));
                }
            }
            int qCols=3;
            while(qCols>1 && UX((width-48-(qCols-1)*12)/qCols)<needed193)qCols--;
            int quickY=mainY+mainH+16,quickH=48+((9+qCols-1)/qCols)*(height193+9);
            Panel quick=Card(p,"NAJCZĘŚCIEJ UŻYWANE NARZĘDZIA",12,quickY,width,quickH);
            string[] qLabels=new string[]{"DIAGNOSTYKA SPRZĘTU","KOPIA / ODZYSKIWANIE","INTELIGENTNA MIGRACJA","STEROWNIKI PRO","RAPORT TECHNICZNY","NAPRAWA WINDOWS","MONITOR SPRZĘTU","TRYB OFFLINE","HISTORIA / ROLLBACK"};
            string[] qPages=new string[]{"Hardware Intelligence PRO","Backup Recovery ULTIMATE","Migration Intelligence PRO","Driver Download Center","Raporty serwisowe","Naprawa Windows","Monitor sprzętu","Naprawa offline","Operation Recovery Center"};
            int qGap=12,qW=(width-48-(qCols-1)*qGap)/qCols;
            dashboardTiles.Clear();
            List<string> ordered=new List<string>();
            foreach(string id in tileOrder)if(Array.IndexOf(qPages,id)>=0 && !ordered.Contains(id))ordered.Add(id);
            foreach(string id in qPages)if(!ordered.Contains(id))ordered.Add(id);
            tileOrder.Clear();tileOrder.AddRange(ordered);
            for(int qi=0;qi<qLabels.Length;qi++){
                int index=Array.IndexOf(qPages,tileOrder[qi]);
                PremiumButton tile=(PremiumButton)ButtonAt(quick,qLabels[index],20+(qi%qCols)*(qW+qGap),39+(qi/qCols)*(height193+9),qW,height193,
                    delegate(object sender,EventArgs e){ShowPage((string)((Button)sender).Tag);});
                ConfigureTile(tile,qi);
            }

            // Lower row is moved down to leave breathing room under the third quick-action row.
            int bottomY=quickY+quickH+12,bottomH=176,bottomGap=gap,bottomCols=width<1100?1:3,bottomW=(width-24-(bottomCols-1)*bottomGap)/bottomCols;
            Panel activity=Card(p,"OSTATNIE CZYNNOŚCI",12,bottomY,bottomW,bottomH);
            string last=logHistory.Count>0?logHistory[logHistory.Count-1]:"Brak zapisanych operacji w tej sesji.";
            LabelAt(activity,last,16,43,bottomW-32,76);
            ButtonAt(activity,"OTWÓRZ DZIENNIK",16,128,bottomW-32,delegate{ShowPage("Dziennik operacji");});
            Panel system=Card(p,"PŁYTA GŁÓWNA I ROZRUCH",12+(1%bottomCols)*(bottomW+bottomGap),bottomY+(1/bottomCols)*(bottomH+bottomGap),bottomW,bottomH);
            dashSensorLabel=LabelAt(system,"Czujniki: odczyt w toku...",16,43,bottomW-32,39);
            dashFirmwareLabel=LabelAt(system,"BIOS / płyta / UEFI: odczyt w toku...",16,84,bottomW-32,39);
            ButtonAt(system,"DIAGNOSTYKA SPRZĘTU",16,128,bottomW-32,delegate{ShowPage("Hardware Intelligence PRO");});
            ToolTip details193=new ToolTip{AutoPopDelay=20000};
            foreach(Panel box193 in new Panel[]{activity,system})foreach(Control child193 in box193.Controls){
                Label label193=child193 as Label;
                if(label193==null)continue;
                details193.SetToolTip(label193,label193.Text);
                label193.TextChanged+=delegate{details193.SetToolTip(label193,label193.Text);};
            }
            system.Disposed+=delegate{details193.Dispose();};
            Panel tasks=Card(p,"ZADANIA I KONTROLA JAKOŚCI",12+(2%bottomCols)*(bottomW+bottomGap),bottomY+(2/bottomCols)*(bottomH+bottomGap),bottomW,bottomH);
            LabelAt(tasks,isBusy?"Trwa wykonywanie operacji. Szczegóły znajdziesz w centrum zadań.":"Brak aktywnych zadań. Sprawdź gotowość przed migracją.",16,43,bottomW-32,76);
            ButtonAt(tasks,"OTWÓRZ CENTRUM ZADAŃ",16,128,bottomW-32,delegate{ShowPage("Centrum zadań");});

            bottomY+=(2/bottomCols)*(bottomH+bottomGap);
            dashUpdatedLabel=LabelAt(p,"ODCZYT SPRZĘTU: uruchamianie...",12,bottomY+bottomH+10,width,26);
            dashUpdatedLabel.ForeColor=Color.FromArgb(133,158,176);
            Panel shortcuts=Card(p,"Skróty serwisowe",12,bottomY+bottomH+46,width,145);
            int half=(width-50)/2;
            pinnedPicker=ToolPicker(shortcuts,"Ulubione",18,half,pinnedTools);
            recentPicker=ToolPicker(shortcuts,"Ostatnio otwierane",30+half,half,recentTools);
            p.AutoScrollMinSize=new Size(UX(width+30),UY(bottomY+bottomH+210));
            RefreshBackupStatus();
        }

        private void StartDashboardMonitor()
        {
            if(FindPage("Pulpit")==null)return;
            if(dashboardTimer==null) {
                dashboardTimer=new System.Windows.Forms.Timer();
                dashboardTimer.Interval=5000;
                dashboardTimer.Tick+=delegate{RefreshDashboardHardware();};
            }
            if(!dashboardTimer.Enabled)dashboardTimer.Start();
            if(dashUpdatedLabel!=null)dashUpdatedLabel.Text="STAN: odczytuję parametry sprzętu...";
            RefreshDashboardHardware();
        }

        private void StopDashboardMonitor()
        {
            if(dashboardTimer!=null && dashboardTimer.Enabled)dashboardTimer.Stop();
        }

        private ManagementObjectSearcher CreateTimedWmiSearcher(string scope,string query,int timeoutSeconds)
        {
            EnumerationOptions options=new EnumerationOptions();
            options.Timeout=TimeSpan.FromSeconds(timeoutSeconds);
            options.ReturnImmediately=true;
            options.Rewindable=false;
            return new ManagementObjectSearcher(scope,query,options);
        }

        private bool IsVirtualVideoAdapter(string name,string pnpDeviceId)
        {
            string value=((name??"")+" "+(pnpDeviceId??"")).ToLowerInvariant();
            string[] markers=new string[]{"virtual","remote display","rdpidd","mirror driver","indirect display","spacedesk","parsec","teamviewer","anydesk display","vnc mirror","hyper-v video"};
            foreach(string marker in markers)if(value.IndexOf(marker,StringComparison.OrdinalIgnoreCase)>=0)return true;
            return false;
        }

        private static string AdapterCapacity(string pnp,ulong legacyBytes)
        {
            if(!String.IsNullOrWhiteSpace(pnp)){
                try{
                    using(RegistryKey device=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\"+pnp)){
                        string driver=device==null?"":Convert.ToString(device.GetValue("Driver"));
                        if(driver.StartsWith(@"{4d36e968-e325-11ce-bfc1-08002be10318}\",StringComparison.OrdinalIgnoreCase)){
                            using(RegistryKey key=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\"+driver)){
                                object raw=key==null?null:key.GetValue("HardwareInformation.qwMemorySize");
                                byte[] binary=raw as byte[];
                                long bytes=raw is long?(long)raw:binary!=null && binary.Length==8?BitConverter.ToInt64(binary,0):0;
                                if(bytes>0)return (bytes/1073741824.0).ToString("0.##")+" GiB (sterownik, 64 bity)";
                            }
                        }
                    }
                }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
            }
            if(legacyBytes==0 || legacyBytes>=0xFFF00000UL)return "brak potwierdzonej pojemności (limit WMI)";
            return (legacyBytes/1073741824.0).ToString("0.##")+" GiB (szacunek WMI, możliwe zaniżenie)";
        }

        private Form thermalWindow;
        private int cpuWarning=90,gpuWarning=85,hotWarning=100;

        private static int ReadWarning(XmlDocument settings,string name,int fallback)
        {
            XmlNode node=settings.SelectSingleNode("/Settings/"+name);
            int number;
            return node!=null && Int32.TryParse(node.InnerText,out number) && number>=30 && number<=125 ? number : fallback;
        }

        private sealed class ThermalSample
        {
            public string Key,Caption,Group;
            public double Degrees;
        }

        private List<ThermalSample> ReadThermalSamples()
        {
            List<ThermalSample> samples=new List<ThermalSample>();
            foreach(string provider in new string[]{"LibreHardwareMonitor","OpenHardwareMonitor"}){
                try{
                    using(ManagementObjectSearcher query=CreateTimedWmiSearcher(@"root\"+provider,
                        "SELECT Identifier,Name,Value FROM Sensor WHERE SensorType='Temperature'",2))
                    using(ManagementObjectCollection sensors=query.Get()){
                        foreach(ManagementObject sensor in sensors){
                            string id=Convert.ToString(sensor["Identifier"]).ToLowerInvariant();
                            string name=Convert.ToString(sensor["Name"]);
                            string label=name.Replace(" ","").ToLowerInvariant();
                            string group;
                            if(id.Contains("cpu") && (label.Contains("package") || label.Contains("tctl") || label.Contains("core")))group="CPU";
                            else if(id.Contains("gpu") && (label.Contains("hotspot") || label.Contains("junction")))group="Hot Spot";
                            else if(id.Contains("gpu") && label.Contains("core"))group="GPU";
                            else continue;
                            double value;
                            if(!Double.TryParse(Convert.ToString(sensor["Value"],CultureInfo.InvariantCulture),NumberStyles.Float,CultureInfo.InvariantCulture,out value)
                                || Double.IsNaN(value) || value < -30 || value>150)continue;
                            samples.Add(new ThermalSample{Key=provider+id,Caption=name+" • "+id,Group=group,Degrees=value});
                        }
                    }
                }catch(ManagementException){}catch(COMException){}catch(UnauthorizedAccessException){}
                if(samples.Count>0)break;
            }
            return samples;
        }

        private string ReadComponentTemperatures()
        {
            Dictionary<string,double> peaks=new Dictionary<string,double>();
            foreach(ThermalSample sample in ReadThermalSamples())
                if(!peaks.ContainsKey(sample.Group) || peaks[sample.Group]<sample.Degrees)peaks[sample.Group]=sample.Degrees;
            List<string> labels=new List<string>();
            foreach(KeyValuePair<string,double> peak in peaks)labels.Add(peak.Key+" maks. "+peak.Value.ToString("0.#")+" °C");
            return String.Join(" • ",labels.ToArray());
        }

        private string Diagnostic200(){
            var b=new System.Text.StringBuilder();
            b.AppendLine("Przegląd sprzętu   "+DateTime.Now.ToString("g"));
            b.AppendLine("Dane zgłoszone przez Windows. Odczyt nie zastępuje testu sprawności.");
            string[] queries={
                "Moduły RAM|Win32_PhysicalMemory|DeviceLocator|Manufacturer|PartNumber|Capacity|ConfiguredClockSpeed",
                "Dyski fizyczne|Win32_DiskDrive|Model|Size|InterfaceType|Status",
                "Bateria|Win32_Battery|Name|EstimatedChargeRemaining|Status",
                "Urządzenia z kodem problemu|Win32_PnPEntity WHERE ConfigManagerErrorCode <> 0|Name|ConfigManagerErrorCode"};
            string[] captions={"Gniazdo|Producent|Model|Pojemność|Taktowanie wg WMI","Model|Pojemność|Interfejs wg WMI|Stan wg WMI","Model|Naładowanie|Stan wg WMI","Urządzenie|Kod Windows"};
            for(int i=0;i<queries.Length;i++){
                string[] f=queries[i].Split('|'),names=captions[i].Split('|');
                b.AppendLine().AppendLine(f[0].ToUpperInvariant());
                try{
                    int count=0;
                    using(var q=new ManagementObjectSearcher("SELECT * FROM "+f[1]))
                    using(var rows=q.Get()){
                        foreach(ManagementBaseObject row in rows){
                            b.AppendLine("• "+(++count));
                            for(int j=2;j<f.Length;j++){
                                string v="";
                                try{v=Convert.ToString(row[f[j]]).Trim();}catch(ManagementException){}
                                double number;
                                if(f[j]=="Size"||f[j]=="Capacity")v=double.TryParse(v,out number)&&number>0?(number/1073741824.0).ToString("N2")+" GiB":"";
                                if(f[j]=="ConfiguredClockSpeed")v=double.TryParse(v,out number)&&number>0?v+" MHz":"";
                                if(f[j]=="EstimatedChargeRemaining")v=double.TryParse(v,out number)&&number>=0&&number<=100?v+"%":"";
                                b.AppendLine(names[j-2]+"   "+(v.Length==0?"brak odczytu":v));
                            }
                        }
                    }
                    if(count==0)b.AppendLine(i==3?"Windows nie zwrócił urządzeń z kodem problemu.":"Brak urządzenia lub danych WMI.");
                }catch(Exception ex){b.AppendLine("Odczyt niepełny lub niedostępny. "+ex.Message);}
            }
            b.AppendLine().AppendLine("BATERIA • POJEMNOŚĆ WEDŁUG KONTROLERA");
            try{
                var full=new Dictionary<string,double>(StringComparer.OrdinalIgnoreCase);
                using(var q=new ManagementObjectSearcher(@"root\WMI","SELECT * FROM BatteryFullChargedCapacity"))
                using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                    string id=Convert.ToString(r["InstanceName"]);
                    if(id.Length>0)full[id]=Convert.ToDouble(r["FullChargedCapacity"]);
                }
                int count=0;
                using(var q=new ManagementObjectSearcher(@"root\WMI","SELECT * FROM BatteryStaticData"))
                using(var rows=q.Get())foreach(ManagementBaseObject r in rows){
                    double design=Convert.ToDouble(r["DesignedCapacity"]),actual;
                    b.AppendLine("Bateria "+(++count));
                    if(full.TryGetValue(Convert.ToString(r["InstanceName"]),out actual)&&actual>0&&design>0&&actual<4294967295d&&design<4294967295d)
                        b.AppendLine("Pełna / projektowa w jednostkach kontrolera   "+actual+" / "+design+"   ("+(100*actual/design).ToString("F1")+"%)");
                    else b.AppendLine("Brak porównywalnych pojemności.");
                }
                if(count==0)b.AppendLine("Brak danych kontrolera.");
            }catch(Exception ex){b.AppendLine("Brak pełnego odczytu baterii. "+ex.Message);}
            return b.ToString();
        }
        private void ShowDiagnostic200(){
            Form w=new Form{Text="Przegląd sprzętu",Width=860,Height=690,MinimumSize=new Size(480,330),Padding=new Padding(16),Font=new Font("Segoe UI",11),StartPosition=FormStartPosition.CenterScreen};
            TextBox output=new TextBox{Dock=DockStyle.Fill,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical};
            FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            Button refresh=new Button{AutoSize=true,Text="Odśwież"};
            Button txt=new Button{AutoSize=true,Text="Zapisz TXT"};
            Button pdf=new Button{AutoSize=true,Text="Zapisz PDF"};
            Button devices=new Button{AutoSize=true,Text="Menedżer urządzeń"};
            bar.Controls.AddRange(new Control[]{refresh,txt,pdf,devices});
            w.Controls.Add(output);w.Controls.Add(bar);
            devices.Click+=delegate{try{System.Diagnostics.Process.Start(System.IO.Path.Combine(Environment.SystemDirectory,"mmc.exe"),"devmgmt.msc");}catch(Exception ex){MessageBox.Show(w,ex.Message);}};
            pdf.Click+=delegate{SaveComparison191(output.Text,"Przegląd sprzętu");};
            txt.Click+=delegate{
                using(var dlg=new SaveFileDialog{Filter="Tekst|*.txt",FileName="Sprzet_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
                    if(dlg.ShowDialog(w)==DialogResult.OK)try{System.IO.File.WriteAllText(dlg.FileName,output.Text,System.Text.Encoding.UTF8);}catch(Exception ex){MessageBox.Show(w,ex.Message);}
                }
            };
            refresh.Click+=delegate{
                refresh.Enabled=txt.Enabled=pdf.Enabled=false;
                output.Text="Odczyt sprzętu…";
                BackgroundWorker job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Diagnostic200();};
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();if(w.IsDisposed)return;
                    refresh.Enabled=true;txt.Enabled=pdf.Enabled=e.Error==null;
                    output.Text=e.Error==null?(string)e.Result:e.Error.Message;
                    output.Select(0,0);output.ScrollToCaret();
                };
                job.RunWorkerAsync();
            };
            w.Show(this);refresh.PerformClick();
        }
        private void SaveComparison191(string content,string heading198="Raport techniczny"){
            using(var picker=new SaveFileDialog{Filter="Dokument PDF|*.pdf",FileName="Porownanie_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".pdf"}){
                if(picker.ShowDialog()!=DialogResult.OK)return;
                string temporary=Path.Combine(Path.GetDirectoryName(picker.FileName),Guid.NewGuid().ToString("N")+".pdf");
                try{
                    using(var doc=new System.Drawing.Printing.PrintDocument())
                    using(var title=new Font("Segoe UI",16,FontStyle.Bold))
                    using(var body=new Font("Segoe UI",10))
                    using(var fmt=new StringFormat{FormatFlags=StringFormatFlags.LineLimit}){
                        doc.PrinterSettings.PrinterName="Microsoft Print to PDF";
                        if(!doc.PrinterSettings.IsValid)throw new InvalidOperationException("Włącz Microsoft Print to PDF w funkcjach Windows.");
                        doc.PrinterSettings.PrintToFile=true;
                        doc.PrinterSettings.PrintFileName=temporary;
                        doc.PrintController=new System.Drawing.Printing.StandardPrintController();
                        int page=0;
                        doc.PrintPage+=delegate(object sender,System.Drawing.Printing.PrintPageEventArgs ev){
                            Rectangle r=ev.MarginBounds;
                            Graphics g=ev.Graphics;
                            g.DrawString("Komputerowe Centrum Serwisu",body,Brushes.Teal,r.Left,r.Top);
                            g.DrawString(heading198,title,Brushes.Black,r.Left,r.Top+24);
                            RectangleF box=new RectangleF(r.Left,r.Top+80,r.Width,r.Height-125);
                            int count,lines;
                            g.MeasureString(content,body,box.Size,fmt,out count,out lines);
                            if(count<1)throw new InvalidOperationException("Za mały format strony.");
                            g.DrawString(content.Substring(0,count),body,Brushes.Black,box,fmt);
                            content=content.Substring(count);
                            g.DrawString("Raport techniczny     •     "+(++page),body,Brushes.DimGray,r.Left,r.Bottom-24);
                            ev.HasMorePages=content.Length>0;
                        };
                        doc.Print();
                    }
                    using(var file=File.OpenRead(temporary)){
                        byte[] header=new byte[5];
                        if(file.Read(header,0,5)!=5||Encoding.ASCII.GetString(header)!="%PDF-")
                            throw new IOException("Drukarka nie utworzyła raportu PDF.");
                        int length=(int)Math.Min(file.Length,1024L);
                        file.Seek(-length,SeekOrigin.End);
                        byte[] tail=new byte[length];
                        int read=file.Read(tail,0,length);
                        if(!Encoding.ASCII.GetString(tail,0,read).TrimEnd().EndsWith("%%EOF",StringComparison.Ordinal))
                            throw new IOException("Zapis PDF jest niekompletny.");
                    }
                    if(File.Exists(picker.FileName))File.Replace(temporary,picker.FileName,null);
                    else File.Move(temporary,picker.FileName);
                }catch(Exception ex){MessageBox.Show(ex.Message);}
                finally{try{File.Delete(temporary);}catch(IOException){}catch(UnauthorizedAccessException){}}
            }
        }
        private Dictionary<string,double> ReadPeaks191(string file){
            var peaks=new Dictionary<string,double>(StringComparer.OrdinalIgnoreCase);
            using(var reader=new System.IO.StreamReader(file)){
                if(reader.ReadLine()!="Czas;Czujnik;Teraz °C;Minimum °C;Maksimum °C;Próg °C;Stan")throw new FormatException("Wybierz plik Pomiary.csv z monitora KCS.");
                string line;
                while((line=reader.ReadLine())!=null){
                    int start=line.IndexOf(";\"",StringComparison.Ordinal),end=line.LastIndexOf("\";",StringComparison.Ordinal);
                    if(start<0||end<start+2)throw new FormatException("Uszkodzony wiersz pomiaru.");
                    string id=line.Substring(start+2,end-start-2).Replace("\"\"","\"");
                    string raw=line.Substring(end+2).Split(';')[0];
                    double v;
                    if(!double.TryParse(raw.Replace(',','.'),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out v)||double.IsNaN(v)||double.IsInfinity(v))continue;
                    if(!peaks.ContainsKey(id)||v>peaks[id])peaks[id]=v;
                }
            }
            if(peaks.Count==0)throw new FormatException("Brak pomiarów liczbowych.");
            return peaks;
        }
        private void CompareHeat191(){
            using(var pick=new OpenFileDialog{Filter="Pomiary KCS|*.csv",Title="Przed serwisem"}){
                if(pick.ShowDialog()!=DialogResult.OK)return;
                string first=pick.FileName;
                pick.Title="Po serwisie";pick.FileName="";
                if(pick.ShowDialog()!=DialogResult.OK)return;
                string second=pick.FileName;
                if(String.Equals(first,second,StringComparison.OrdinalIgnoreCase)){MessageBox.Show("Wybierz dwie różne sesje.");return;}
                var job=new BackgroundWorker();
                job.DoWork+=delegate(object sender,DoWorkEventArgs e){
                    var a=ReadPeaks191(first);var b=ReadPeaks191(second);
                    var ids=new SortedSet<string>(a.Keys,StringComparer.OrdinalIgnoreCase);ids.UnionWith(b.Keys);
                    var text=new System.Text.StringBuilder();
                    text.AppendLine("Maksymalne temperatury z dostępnych próbek CSV (°C)");
                    text.AppendLine("Przed • "+new System.IO.DirectoryInfo(System.IO.Path.GetDirectoryName(first)).Name);
                    text.AppendLine("Po • "+new System.IO.DirectoryInfo(System.IO.Path.GetDirectoryName(second)).Name);
                    text.AppendLine("Sprawdź zgodność sprzętu, obciążenia i czasu testu. Czujniki są łączone według nazwy.");
                    foreach(string id in ids){
                        text.AppendLine().AppendLine(id);
                        text.AppendLine("Przed "+(a.ContainsKey(id)?a[id].ToString("F1"):"brak")+"    Po "+(b.ContainsKey(id)?b[id].ToString("F1"):"brak")+"    Różnica "+(a.ContainsKey(id)&&b.ContainsKey(id)?(b[id]-a[id]).ToString("+0.0;-0.0;0.0"):"—"));
                    }
                    e.Result=text.ToString();
                };
                job.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                    job.Dispose();
                    if(e.Error!=null){MessageBox.Show(e.Error.Message);return;}
                    ShowComparison191((string)e.Result);
                };
                job.RunWorkerAsync();
            }
        }
        private void CompareWorkshop190(bool before){
            string path;
            using(FileDialog picker=before?(FileDialog)new SaveFileDialog{FileName="Przed_"+Environment.MachineName+".kcs190"}:new OpenFileDialog()){
                picker.Filter="Stan przed naprawą|*.kcs190";
                if(picker.ShowDialog()!=DialogResult.OK)return;
                path=picker.FileName;
            }
            BackgroundWorker scan=new BackgroundWorker();
            scan.DoWork+=delegate(object sender,DoWorkEventArgs e){
                string[] fields={"CPU Processor Name","RAM PhysicalMemory PartNumber Capacity","GPU VideoController Name DriverVersion","Dyski DiskDrive Model Size","Płyta BaseBoard Manufacturer Product","BIOS BIOS SMBIOSBIOSVersion","Windows OperatingSystem Caption Version"};
                List<string> data=new List<string>{"KCS190",Environment.MachineName,DateTime.Now.ToString("s")};
                foreach(string spec in fields){
                    string[] f=spec.Split(' ');
                    List<string> values=new List<string>();
                    try{
                        using(var q=new ManagementObjectSearcher("SELECT * FROM Win32_"+f[1]))
                        using(var results=q.Get()){
                            foreach(ManagementBaseObject obj in results){
                                List<string> parts=new List<string>();
                                for(int i=2;i<f.Length;i++){
                                    string v=Convert.ToString(obj[f[i]]).Trim().Replace("\r"," ").Replace("\n"," ");
                                    double bytes;
                                    if((f[i]=="Capacity"||f[i]=="Size")&&double.TryParse(v,out bytes))v=(bytes/1073741824.0).ToString("0.##")+" GiB";
                                    parts.Add(v.Length==0?"?":v);
                                }
                                values.Add(String.Join(" / ",parts.ToArray()));
                            }
                        }
                    }catch(ManagementException){values.Clear();}catch(UnauthorizedAccessException){values.Clear();}
                    values.Sort(StringComparer.Ordinal);
                    data.Add(values.Count==0?"?":String.Join(" + ",values.ToArray()));
                }
                if(before){System.IO.File.WriteAllLines(path,data.ToArray());e.Result="Zapisano stan przed naprawą. "+path;return;}
                string[] old=System.IO.File.ReadAllLines(path);
                if(old.Length!=data.Count||old[0]!="KCS190")throw new FormatException("Nieprawidłowy zapis stanu sprzętu.");
                var report=new System.Text.StringBuilder();
                report.AppendLine("PRZED   "+old[1]+"   "+old[2]).AppendLine("PO   "+data[1]+"   "+data[2]);
                if(old[1]!=data[1])report.AppendLine("Uwaga! Różne nazwy komputerów. Sprawdź zgodność sprzętu.");
                for(int i=3;i<data.Count;i++){
                    string state=old[i].Contains("?")||data[i].Contains("?")?"Niepełny odczyt":old[i]==data[i]?"Bez zmian":"Zmiana";
                    report.AppendLine().AppendLine(fields[i-3].Split(' ')[0]+" — "+state).AppendLine("Przed: "+old[i]).AppendLine("Po: "+data[i]);
                }
                e.Result=report.ToString();
            };
            scan.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                scan.Dispose();
                if(e.Error!=null){MessageBox.Show(e.Error.Message);return;}
                string result=(string)e.Result;
                if(before){MessageBox.Show(result);return;}
                ShowComparison191(result);
            };
            scan.RunWorkerAsync();
        }
        private void ShowComparison191(string result){
                Form win=new Form{Text="Raport techniczny",Width=940,Height=700,MinimumSize=new Size(540,410),Padding=new Padding(16),BackColor=Color.FromArgb(26,39,57),Font=new Font("Segoe UI",11)};
                TextBox editor=new TextBox{Dock=DockStyle.Fill,Multiline=true,ScrollBars=ScrollBars.Vertical,MaxLength=2000000,Text="Pomiar     "+DateTime.Now.ToString("d")+"\r\n\r\nWykonane prace\r\n\r\nZalecenia\r\n\r\n"+result};
                FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(0,10,0,0)};
                Button add=new Button{Text="Dołącz wynik TXT",AutoSize=true};
                Button txt=new Button{Text="Zapisz TXT",AutoSize=true};
                Button pdf=new Button{Text="Zapisz PDF",AutoSize=true,BackColor=Color.Turquoise};
                bar.Controls.Add(add);bar.Controls.Add(txt);bar.Controls.Add(pdf);
                win.Controls.Add(editor);win.Controls.Add(bar);
                win.Controls.Add(new Label{Dock=DockStyle.Top,Height=72,ForeColor=Color.White,Text="Raport końcowy   /   Sprzęt i temperatury\r\nUzupełnij opis. Możesz dołączyć drugi wynik TXT. Sprawdź zgodność sprzętu."});
                bool dirty=false;
                editor.TextChanged+=delegate{dirty=true;};
                add.Click+=delegate{
                    using(var pick=new OpenFileDialog{Filter="Wynik KCS|*.txt"}){
                        if(pick.ShowDialog(win)!=DialogResult.OK)return;
                        try{editor.AppendText("\r\n\r\n"+System.IO.File.ReadAllText(pick.FileName));}
                        catch(Exception ex){MessageBox.Show(win,ex.Message);}
                    }
                };
                txt.Click+=delegate{
                    using(var pick=new SaveFileDialog{Filter="Tekst|*.txt",FileName="Raport_serwisowy.txt"}){
                        if(pick.ShowDialog(win)!=DialogResult.OK)return;
                        try{System.IO.File.WriteAllText(pick.FileName,editor.Text,System.Text.Encoding.UTF8);dirty=false;}
                        catch(Exception ex){MessageBox.Show(win,ex.Message);}
                    }
                };
                pdf.Click+=delegate{SaveComparison191(editor.Text);};
                win.FormClosing+=delegate(object sender,FormClosingEventArgs e){
                    if(dirty)e.Cancel=MessageBox.Show(win,"Zamknąć bez zapisania zmian w edytowalnym TXT?","Raport",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes;
                };
                win.Show();
        }
        private void ShowThermalMonitor()
        {
            if(thermalWindow!=null && !thermalWindow.IsDisposed){
                if(thermalWindow.WindowState==FormWindowState.Minimized)thermalWindow.WindowState=FormWindowState.Normal;
                thermalWindow.Activate();return;
            }
            Form view=new Form();
            thermalWindow=view;
            Queue<string> history=new Queue<string>();
            Button export=new Button{AutoSize=true,Enabled=false,Text="Eksport CSV"};
            Button resetStats=new Button{AutoSize=true,Text="Wyzeruj min i maks"};
            export.Click+=delegate{
                using(SaveFileDialog dlg=new SaveFileDialog{Filter="CSV|*.csv",FileName="Temperatury_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".csv"}){
                    if(dlg.ShowDialog(view)!=DialogResult.OK)return;
                    try{
                        using(var writer=new System.IO.StreamWriter(dlg.FileName,false,new System.Text.UTF8Encoding(true))){
                            writer.WriteLine("Czas;Czujnik;Teraz °C;Minimum °C;Maksimum °C;Próg °C;Stan");
                            foreach(string line in history)writer.WriteLine(line);
                        }
                        MessageBox.Show(view,"Zapisano wpisów: "+history.Count);
                    }catch(Exception ex){MessageBox.Show(view,ex.Message);}
                }
            };
            view.Text="Temperatury i alarmy • pomiar podczas otwarcia okna";
            view.Size=new Size(990,590);view.MinimumSize=new Size(720,410);
            FlowLayoutPanel controls=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};
            NumericUpDown[] limits=new NumericUpDown[3];
            int[] initial={cpuWarning,gpuWarning,hotWarning};
            string[] names={"CPU","GPU","Hot Spot"};
            for(int i=0;i<3;i++){
                controls.Controls.Add(new Label{AutoSize=true,Text=names[i]+" °C"});
                limits[i]=new NumericUpDown{Minimum=30,Maximum=125,Value=initial[i],Width=65};
                controls.Controls.Add(limits[i]);
            }
            Button save=new Button{AutoSize=true,Text="Zapisz progi"};
            controls.Controls.Add(save);controls.Controls.Add(export);controls.Controls.Add(resetStats);
            Label status=new Label{Dock=DockStyle.Top,Height=50,Text="Oczekiwanie na czujniki…"};
            ListView table=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true};
            string[] headers={"Czujnik","Teraz °C","Min °C","Maks °C","Próg °C","Stan"};
            foreach(string header in headers)table.Columns.Add(header,header=="Czujnik"?390:105);
            Label note=new Label{Dock=DockStyle.Bottom,Height=50,Text="Źródło: WMI LibreHardwareMonitor lub OpenHardwareMonitor. Progi są ustawieniami powiadomień. Dobierz je do sprzętu. Historia przekroczeń jest w centrum powiadomień. Przy zamykaniu można zapisać ostatnie 100 000 wpisów CSV i podsumowanie HTML w Dokumentach."};
            DateTime statsStart=DateTime.Now;
            resetStats.Click+=delegate{statsStart=DateTime.Now;};
            Button thermalPdf=new Button{Text="Raport PDF",AutoSize=true};
            controls.Controls.Add(thermalPdf);
            string archiveRoot=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"KCS","Temperatury");
            CheckBox autoArchive=new CheckBox{AutoSize=true,Checked=true,Text="Zapisz CSV i HTML przy zamknięciu"};
            Button browseArchive=new Button{AutoSize=true,Text="Folder raportów"};
            controls.Controls.Add(autoArchive);controls.Controls.Add(browseArchive);
            browseArchive.Click+=delegate{
                try{
                    System.IO.Directory.CreateDirectory(archiveRoot);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(archiveRoot){UseShellExecute=true});
                }catch(Exception ex){MessageBox.Show(view,ex.Message);}
            };
            view.FormClosing+=delegate(object sender,FormClosingEventArgs closing){
                if(closing.Cancel||history.Count==0||!autoArchive.Checked)return;
                try{
                    string folder=System.IO.Path.Combine(archiveRoot,DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,6));
                    System.IO.Directory.CreateDirectory(folder);
                    var encoding=new System.Text.UTF8Encoding(true);
                    using(var output=new System.IO.StreamWriter(System.IO.Path.Combine(folder,"Pomiary.csv"),false,encoding)){
                        output.WriteLine("Czas;Czujnik;Teraz °C;Minimum °C;Maksimum °C;Próg °C;Stan");
                        foreach(string record in history)output.WriteLine(record);
                    }
                    using(var output=new System.IO.StreamWriter(System.IO.Path.Combine(folder,"Raport.html"),false,encoding)){
                        output.WriteLine("<!doctype html><html lang='pl'><meta charset='utf-8'><title>Temperatury sprzętu</title><style>body{font:16px Segoe UI,sans-serif;margin:4%;color:#193146}table{border-collapse:collapse;width:100%}th,td{text-align:left;padding:10px;border-bottom:1px solid #ccd6df}th{background:#e2f3f5}tr{break-inside:avoid}</style><h1>Temperatury sprzętu</h1>");
                        output.WriteLine("<p>"+System.Net.WebUtility.HtmlEncode(Environment.MachineName)+" • Statystyki od "+statsStart.ToString("g")+" do "+DateTime.Now.ToString("g")+"</p><p>CSV zawiera "+history.Count+" wpisów (limit 100 000). Zerowanie minimum i maksimum nie usuwa wcześniejszych wpisów.</p><table><thead><tr>");
                        foreach(string heading in headers)output.WriteLine("<th>"+System.Net.WebUtility.HtmlEncode(heading)+"</th>");
                        output.WriteLine("</tr></thead><tbody>");
                        foreach(ListViewItem sensorRow in table.Items){
                            output.Write("<tr>");
                            foreach(ListViewItem.ListViewSubItem cell in sensorRow.SubItems)output.Write("<td>"+System.Net.WebUtility.HtmlEncode(cell.Text)+"</td>");
                            output.WriteLine("</tr>");
                        }
                        output.WriteLine("</tbody></table></html>");
                    }
                    AppendLog("Zapisano raport temperatur • "+folder);
                }catch(Exception ex){
                    closing.Cancel=MessageBox.Show(view,"Nie udało się zapisać całego raportu. "+ex.Message+Environment.NewLine+"Zamknąć mimo błędu? Wybierz Nie, aby zachować sesję.", "Raport temperatur",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes;
                }
            };
            thermalPdf.Click+=delegate{
                if(table.Items.Count==0){MessageBox.Show(view,"Poczekaj na pierwszy pomiar.");return;}
                using(SaveFileDialog dialog=new SaveFileDialog{Filter="Raport PDF|*.pdf",FileName="Temperatury_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".pdf"}){
                    if(dialog.ShowDialog(view)!=DialogResult.OK)return;
                    try{
                        List<string> entries=new List<string>();
                        foreach(ListViewItem it in table.Items)
                            entries.Add(it.Text+Environment.NewLine+"Ostatni odczyt "+it.SubItems[1].Text+" °C     Min "+it.SubItems[2].Text+"     Maks "+it.SubItems[3].Text+"     Próg "+it.SubItems[4].Text+"     "+it.SubItems[5].Text);
                        string period=Environment.MachineName+"   •   Statystyki od "+statsStart.ToString("g")+" do "+DateTime.Now.ToString("g");
                        int index=0,pageNumber=0;
                        using(var doc=new System.Drawing.Printing.PrintDocument())
                        using(Font title=new Font("Segoe UI",16,FontStyle.Bold))
                        using(Font body=new Font("Segoe UI",10)){
                            doc.PrinterSettings.PrinterName="Microsoft Print to PDF";
                            if(!doc.PrinterSettings.IsValid)throw new InvalidOperationException("Włącz funkcję Windows Microsoft Print to PDF.");
                            doc.PrinterSettings.PrintToFile=true;
                            doc.PrinterSettings.PrintFileName=dialog.FileName;
                            doc.PrintController=new System.Drawing.Printing.StandardPrintController();
                            doc.PrintPage+=delegate(object sender,System.Drawing.Printing.PrintPageEventArgs ev){
                                Rectangle area=ev.MarginBounds;
                                Graphics g=ev.Graphics;
                                float y=area.Top;
                                g.DrawString("Komputerowe Centrum Serwisu",body,Brushes.Teal,area.Left,y);
                                g.DrawString("Temperatury sprzętu",title,Brushes.Black,area.Left,y+22);
                                g.DrawString(period,body,Brushes.Black,area.Left,y+65);
                                y+=110;
                                int first=index;
                                while(index<entries.Count){
                                    float h=g.MeasureString(entries[index],body,area.Width).Height+16;
                                    if(y+h>area.Bottom-40){
                                        if(first==index)throw new InvalidOperationException("Za mały format strony.");
                                        break;
                                    }
                                    g.DrawString(entries[index],body,Brushes.Black,new RectangleF(area.Left,y,area.Width,h));
                                    y+=h;index++;
                                    g.DrawLine(Pens.LightGray,area.Left,y-8,area.Right,y-8);
                                }
                                g.DrawString("Wartości w °C. Progi ustawia użytkownik.     Strona "+(++pageNumber),body,Brushes.DimGray,area.Left,area.Bottom-25);
                                ev.HasMorePages=index<entries.Count;
                            };
                            doc.Print();
                            AppendLog("Raport temperatur przekazany do PDF • "+dialog.FileName);
                        }
                    }catch(Exception ex){MessageBox.Show(view,ex.Message);}
                }
            };
            Panel graph=new Panel{Dock=DockStyle.Bottom,Height=165,BackColor=Color.FromArgb(24,32,46)};
            Dictionary<string,Queue<KeyValuePair<DateTime,double>>> traces=new Dictionary<string,Queue<KeyValuePair<DateTime,double>>>();
            Button toggle=new Button{AutoSize=true,Text="Ukryj wykres"};
            controls.Controls.Add(toggle);
            toggle.Click+=delegate{graph.Visible=!graph.Visible;toggle.Text=graph.Visible?"Ukryj wykres":"Pokaż wykres";};
            view.Resize+=delegate{graph.Height=Math.Max(90,Math.Min(260,view.ClientSize.Height/3));graph.Invalidate();};
            table.SelectedIndexChanged+=delegate{graph.Invalidate();};
            table.MultiSelect=true;table.HideSelection=false;
            controls.Controls.Add(new Label{AutoSize=true,Text="Wykres: Ctrl + klik, do 3 czujników"});
            graph.Paint+=delegate(object sender,PaintEventArgs args){
                Graphics g=args.Graphics;
                int w=graph.Width-65,h=graph.Height-53;
                if(w<40||h<20)return;
                if(table.SelectedItems.Count==0){g.DrawString("Wybierz czujnik w tabeli, aby zobaczyć ostatnie 5 minut.",graph.Font,Brushes.White,10,10);return;}
                Color[] palette203={Color.Turquoise,Color.Gold,Color.HotPink};
                int series203=Math.Min(3,table.SelectedItems.Count);
                for(int n203=0;n203<series203;n203++){
                    ListViewItem sensor203=table.SelectedItems[n203];
                    int width203=graph.Width/series203;
                    string label203=sensor203.Text+"   "+sensor203.SubItems[1].Text+" °C";
                    if(series203==1)label203+="    •    pomarańczowa linia oznacza próg";
                    TextRenderer.DrawText(g,label203,graph.Font,new Rectangle(n203*width203+5,1,width203-10,24),palette203[n203],TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
                }
                for(int tick=0;tick<=150;tick+=50){
                    float y=28+h*(150-tick)/150f;
                    g.DrawLine(Pens.SlateGray,45,y,45+w,y);
                    g.DrawString(tick.ToString(),graph.Font,Brushes.White,4,y-8);
                }
                int threshold;
                if(series203==1&&int.TryParse(table.SelectedItems[0].SubItems[4].Text,out threshold)){
                    float y=28+h*(150-threshold)/150f;
                    g.DrawLine(Pens.Orange,45,y,45+w,y);
                }
                g.DrawString("−5 min",graph.Font,Brushes.White,45,h+30);
                g.DrawString("teraz",graph.Font,Brushes.White,w,h+30);
                DateTime now=DateTime.UtcNow,last=DateTime.MinValue;
                PointF prev=PointF.Empty;
                for(int n203=0;n203<series203;n203++){
                    string id=table.SelectedItems[n203].Tag as string;
                    if(id==null||!traces.ContainsKey(id))continue;
                    last=DateTime.MinValue;
                    using(Pen line=new Pen(palette203[n203],2))
                    using(SolidBrush point203=new SolidBrush(palette203[n203])){
                    foreach(KeyValuePair<DateTime,double> pt in traces[id]){
                        double age=(now-pt.Key).TotalSeconds;
                        if(age>300||double.IsNaN(pt.Value)){last=DateTime.MinValue;continue;}
                        PointF pos=new PointF(45+w*(float)(1-age/300),28+h*(float)(1-pt.Value/150));
                        if((pt.Key-last).TotalSeconds<10)g.DrawLine(line,prev,pos);
                        g.FillEllipse(point203,pos.X-2,pos.Y-2,4,4);
                        prev=pos;last=pt.Key;
                    }
                    }
                }
            };
            view.Controls.Add(table);view.Controls.Add(graph);view.Controls.Add(status);view.Controls.Add(controls);view.Controls.Add(note);
            save.Click+=delegate{
                cpuWarning=(int)limits[0].Value;gpuWarning=(int)limits[1].Value;hotWarning=(int)limits[2].Value;
                SaveConfig();status.Text="Nowe progi obowiązują od następnego odczytu.";
            };
            Dictionary<string,ListViewItem> rows=new Dictionary<string,ListViewItem>();
            Dictionary<string,double> low=new Dictionary<string,double>(),high=new Dictionary<string,double>();
            resetStats.Click+=delegate{
                low.Clear();high.Clear();
                foreach(ListViewItem item in rows.Values)item.SubItems[2].Text=item.SubItems[3].Text="—";
                status.Text="Nowe minimum i maksimum od następnego pomiaru. Historia CSV zachowana.";
            };
            HashSet<string> alarms=new HashSet<string>();
            System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=3000};
            BackgroundWorker worker=new BackgroundWorker();
            worker.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=ReadThermalSamples();};
            worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                if(view.IsDisposed){worker.Dispose();return;}
                foreach(ListViewItem row in rows.Values){
                    row.SubItems[1].Text="—";row.SubItems[5].Text="Brak odczytu";row.ForeColor=Color.DimGray;
                }
                if(e.Error!=null){status.Text=e.Error.Message;return;}
                List<ThermalSample> samples=(List<ThermalSample>)e.Result;
                List<string> warnings=new List<string>();
                int active=0;
                foreach(ThermalSample sample in samples){
                    string key=sample.Key;
                    double value=sample.Degrees;
                    int limit=sample.Group=="CPU"?cpuWarning:sample.Group=="GPU"?gpuWarning:hotWarning;
                    if(!rows.ContainsKey(key)){
                        low[key]=high[key]=value;
                        rows[key]=table.Items.Add(new ListViewItem(new string[]{sample.Caption,"","","","",""}));
                    }
                    if(!low.ContainsKey(key))low[key]=high[key]=value;
                    low[key]=Math.Min(low[key],value);high[key]=Math.Max(high[key],value);
                    if(value>=limit && alarms.Add(key))warnings.Add(sample.Caption+" "+value.ToString("0.0")+" °C (próg "+limit+" °C)");
                    if(value<=limit-3)alarms.Remove(key);
                    bool alarm=alarms.Contains(key);
                    if(alarm)active++;
                    ListViewItem row=rows[key];
                    row.SubItems[1].Text=value.ToString("0.0");
                    row.SubItems[2].Text=low[key].ToString("0.0");
                    row.SubItems[3].Text=high[key].ToString("0.0");
                    row.SubItems[4].Text=limit.ToString();
                    row.SubItems[5].Text=alarm?"Alarm":"Poniżej progu";
                    row.ForeColor=alarm?Color.Firebrick:Color.DarkGreen;
                }
                DateTime instant=DateTime.UtcNow;
                foreach(KeyValuePair<string,ListViewItem> pair in rows){
                    pair.Value.Tag=pair.Key;
                    if(!traces.ContainsKey(pair.Key))traces[pair.Key]=new Queue<KeyValuePair<DateTime,double>>();
                    var points=traces[pair.Key];
                    double reading;
                    if(!double.TryParse(pair.Value.SubItems[1].Text,out reading))reading=double.NaN;
                    points.Enqueue(new KeyValuePair<DateTime,double>(instant,reading));
                    while(points.Count>0 && (instant-points.Peek().Key).TotalSeconds>300)points.Dequeue();
                }
                if(table.SelectedItems.Count==0 && table.Items.Count>0)table.Items[0].Selected=true;
                graph.Invalidate();
                string stamp=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                foreach(ListViewItem item in rows.Values){
                    string label=item.Text.Replace("\"","\"\"").TrimStart();
                    if(label.Length>0 && "=+-@".IndexOf(label[0])>=0)label="'"+label;
                    history.Enqueue(stamp+";\""+label+"\";"+item.SubItems[1].Text+";"+item.SubItems[2].Text+";"+item.SubItems[3].Text+";"+item.SubItems[4].Text+";"+item.SubItems[5].Text);
                    if(history.Count>100000)history.Dequeue();
                }
                export.Enabled=history.Count>0;
                export.Text="Eksport CSV ("+history.Count+")";
                status.Text=samples.Count==0?"Brak odczytów CPU i GPU. Sprawdź dostępność czujników WMI.":DateTime.Now.ToString("HH:mm:ss")+" • aktywne czujniki: "+samples.Count+" • alarmy: "+active+" • bez odczytu: "+(rows.Count-samples.Count);
                if(warnings.Count>0){
                    string message=String.Join(Environment.NewLine,warnings.ToArray());
                    AppendLog("Alarm temperatury • "+message);
                    NotifyUser("WARN","Przekroczenie progu temperatury",message,true);
                    System.Media.SystemSounds.Exclamation.Play();
                }
            };
            timer.Tick+=delegate{
                if(!worker.IsBusy)worker.RunWorkerAsync();
                else status.Text="Odczyt trwa. Tabela pokazuje ostatni zakończony pomiar.";
            };
            view.Disposed+=delegate{timer.Dispose();if(!worker.IsBusy)worker.Dispose();};
            view.Show(this);timer.Start();worker.RunWorkerAsync();
        }

        private HardwareSnapshot ReadHardwareSnapshot()
        {
            HardwareSnapshot h=new HardwareSnapshot();
            try {
                double cpuLoadTotal=0;int cpuLoadSamples=0;
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\cimv2","SELECT Name,NumberOfCores,NumberOfLogicalProcessors,LoadPercentage FROM Win32_Processor",5)) {
                    foreach(ManagementObject o in q.Get()) {
                        if(String.IsNullOrWhiteSpace(h.Cpu) || h.Cpu=="Niedostępne") {
                            h.Cpu=Convert.ToString(o["Name"]);
                            h.Cores=Convert.ToString(o["NumberOfCores"])+" rdzeni / "+Convert.ToString(o["NumberOfLogicalProcessors"])+" wątków";
                        }
                        double load; if(Double.TryParse(Convert.ToString(o["LoadPercentage"]),NumberStyles.Any,CultureInfo.InvariantCulture,out load)) {cpuLoadTotal+=load;cpuLoadSamples++;}
                    }
                }
                if(cpuLoadSamples>0)h.readings194[0]=(double)cpuLoadTotal/cpuLoadSamples;
                if(cpuLoadSamples>0)h.CpuLoad=Math.Round(cpuLoadTotal/cpuLoadSamples,0).ToString(CultureInfo.InvariantCulture)+"% (średnia WMI wszystkich gniazd)";
            } catch(Exception ex){h.Cpu="Błąd WMI: "+ex.Message;h.CpuLoad="Niedostępne";}
            try {
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\cimv2","SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem",5)) {
                    foreach(ManagementObject o in q.Get()) {
                        double total=Convert.ToDouble(o["TotalVisibleMemorySize"])/1048576.0;
                        double free=Convert.ToDouble(o["FreePhysicalMemory"])/1048576.0;
                        if(total>0)h.readings194[1]=100.0*(total-free)/total;
                        h.Ram=String.Format(CultureInfo.InvariantCulture,"{0:0.0} GB / {1:0.0} GB użyte ({2:0.0}% wolne)",total-free,total,total<=0?0:free/total*100);
                        break;
                    }
                }
            } catch(Exception ex){h.Ram="Błąd odczytu RAM: "+ex.Message;}
            try {
                List<ManagementObject> adapters=new List<ManagementObject>();
                List<string> adapterLines=new List<string>();
                ManagementObject selected=null;
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\cimv2","SELECT Name,AdapterRAM,DriverVersion,DriverDate,VideoProcessor,PNPDeviceID,Status FROM Win32_VideoController",6)) {
                    foreach(ManagementObject o in q.Get()) {
                        adapters.Add(o);
                        string name=Convert.ToString(o["Name"]);
                        string pnp=Convert.ToString(o["PNPDeviceID"]);
                        bool virtualAdapter=IsVirtualVideoAdapter(name,pnp);
                        if(selected==null && !virtualAdapter)selected=o;
                        ulong ram=0;try{ram=Convert.ToUInt64(o["AdapterRAM"]);}catch{}
                        string ramText=AdapterCapacity(pnp,ram);
                        adapterLines.Add((virtualAdapter?"[WIRTUALNY / ZDALNY] ":"[ADAPTER GRAFICZNY] ")+name+" | VRAM: "+ramText+" | sterownik: "+Convert.ToString(o["DriverVersion"])+" | status: "+Convert.ToString(o["Status"])+" | PNP: "+pnp);
                    }
                }
                if(selected==null && adapters.Count>0)selected=adapters[0];
                if(selected!=null) {
                    string name=Convert.ToString(selected["Name"]);
                    string pnp=Convert.ToString(selected["PNPDeviceID"]);
                    bool virtualAdapter=IsVirtualVideoAdapter(name,pnp);
                    string driver=Convert.ToString(selected["DriverVersion"]);
                    ulong ram=0;try{ram=Convert.ToUInt64(selected["AdapterRAM"]);}catch{}
                    h.Gpu=String.IsNullOrWhiteSpace(name)?"Adapter bez nazwy":name;
                    if(!String.IsNullOrWhiteSpace(driver))h.Gpu+=" | sterownik "+driver;
                    h.GpuPhysicalStatus=virtualAdapter?"Nie potwierdzono fizycznego GPU — wykryty adapter wirtualny/zdalny":"Wykryto adapter nieoznaczony jako wirtualny; fizyczność wymaga potwierdzenia sprzętowego";
                    h.Vram=AdapterCapacity(pnp,ram);
                    h.GpuDetails="STATUS: "+h.GpuPhysicalStatus+Environment.NewLine+String.Join(Environment.NewLine,adapterLines.ToArray());
                } else {
                    h.Gpu="Nie wykryto adaptera w Win32_VideoController";h.Vram="Brak danych";h.GpuPhysicalStatus="Brak danych";
                    h.GpuDetails="WMI nie zwróciło adaptera graficznego. Sprawdź Menedżer urządzeń oraz dxdiag.";
                }
                foreach(ManagementObject o in adapters)try{o.Dispose();}catch{}
            } catch(Exception ex){h.Gpu="Błąd WMI GPU: "+ex.Message;h.GpuDetails="Błąd odczytu Win32_VideoController: "+ex.Message;}
            try {
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\WMI","SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature",5)) {
                    List<string> temps=new List<string>();
                    foreach(ManagementObject o in q.Get()) {
                        double raw=Convert.ToDouble(o["CurrentTemperature"]);
                        double c=raw/10.0-273.15;
                        if(c>-20 && c<150)temps.Add(c.ToString("0.0",CultureInfo.InvariantCulture)+"°C");
                    }
                    if(temps.Count>0)h.CpuTemperature=String.Join(", ",temps.ToArray())+" (strefa ACPI)";
                }
            } catch {h.CpuTemperature="Brak odczytu strefy ACPI";}
            string components=ReadComponentTemperatures();
            h.CpuTemperature=(components.Length==0?"CPU/GPU: brak odczytu":components)+" | "+h.CpuTemperature;
            try {
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\cimv2","SELECT Manufacturer,SMBIOSBIOSVersion,ReleaseDate FROM Win32_BIOS",5)) {
                    foreach(ManagementObject o in q.Get()){h.Bios=Convert.ToString(o["Manufacturer"])+" "+Convert.ToString(o["SMBIOSBIOSVersion"]);break;}
                }
            } catch {}
            try {
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\cimv2","SELECT Manufacturer,Product FROM Win32_BaseBoard",5)) {
                    foreach(ManagementObject o in q.Get()){h.Board=Convert.ToString(o["Manufacturer"])+" "+Convert.ToString(o["Product"]);break;}
                }
            } catch {}
            try {
                List<string> disks=new List<string>();
                using(ManagementObjectSearcher q=CreateTimedWmiSearcher("root\\cimv2","SELECT Model,Status,Size,InterfaceType FROM Win32_DiskDrive",5)) {
                    foreach(ManagementObject o in q.Get()) {
                        double gb=0;try{gb=Convert.ToDouble(o["Size"])/1073741824.0;}catch{}
                        disks.Add(Convert.ToString(o["Model"])+" | "+gb.ToString("0.0",CultureInfo.InvariantCulture)+" GB | "+Convert.ToString(o["InterfaceType"])+" | Status="+Convert.ToString(o["Status"]));
                    }
                }
                h.Disks=disks.Count==0?"Nie wykryto dysków":String.Join("; ",disks.ToArray());
            } catch(Exception ex){h.Disks="Błąd dysków: "+ex.Message;}
            try {
                List<string> drives=new List<string>();
                List<string> concise=new List<string>();
                foreach(DriveInfo d in DriveInfo.GetDrives())try{
                    if(d.IsReady && d.DriveType==DriveType.Fixed) {
                        double free=d.AvailableFreeSpace/1073741824.0,total=d.TotalSize/1073741824.0;
                        double pct=total<=0?0:free/total*100.0;
                        string full=d.Name+" wolne "+free.ToString("0.0",CultureInfo.InvariantCulture)+" / "+total.ToString("0.0",CultureInfo.InvariantCulture)+" GB ("+pct.ToString("0",CultureInfo.InvariantCulture)+"%)";
                        drives.Add(full);
                        concise.Add(d.Name.TrimEnd('\\')+": "+free.ToString("0",CultureInfo.InvariantCulture)+" / "+total.ToString("0",CultureInfo.InvariantCulture)+" GB wolne");
                    }
                }catch{}
                h.Drives=drives.Count==0?"Nie wykryto gotowych woluminów stałych":String.Join("; ",drives.ToArray());
                int visible=Math.Min(2,concise.Count);
                h.DriveSummary=concise.Count==0?"Brak gotowych woluminów":String.Join(" | ",concise.GetRange(0,visible).ToArray())+(concise.Count>visible?" | +"+(concise.Count-visible)+" wol.":"");
            } catch(Exception ex){h.Drives="Błąd odczytu woluminów: "+ex.Message;h.DriveSummary="Błąd odczytu woluminów";}
            try {h.Tpm=ReadTpmSpec();}catch{}
            try {h.Firmware=ReadFirmwareType();h.SecureBoot=ReadSecureBoot();}catch{}
            try{
                var drive194=new System.IO.DriveInfo(System.IO.Path.GetPathRoot(Environment.SystemDirectory));
                if(drive194.TotalSize>0)h.readings194[3]=100.0*(drive194.TotalSize-drive194.TotalFreeSpace)/drive194.TotalSize;
            }catch{}
            try{
                var sums194=new Dictionary<string,double>();
                using(var query194=new ManagementObjectSearcher("SELECT Name,UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine"))
                using(var rows194=query194.Get()){
                    foreach(ManagementBaseObject item194 in rows194){
                        string id194=Convert.ToString(item194["Name"]);
                        int start194=id194.IndexOf("luid_",StringComparison.OrdinalIgnoreCase);
                        if(start194<0||item194["UtilizationPercentage"]==null)continue;
                        id194=id194.Substring(start194);
                        double prior194;
                        sums194.TryGetValue(id194,out prior194);
                        sums194[id194]=prior194+Convert.ToDouble(item194["UtilizationPercentage"]);
                    }
                }
                foreach(double load194 in sums194.Values)h.readings194[2]=Math.Max(h.readings194[2],Math.Min(100,load194));
            }catch{}
            return h;
        }

        private Label[] labels194=new Label[4];
        private ProgressBar[] bars194=new ProgressBar[4];
        private void DrawMeters194(HardwareSnapshot snapshot){
            string[] names={"Obciążenie CPU","Zajęta RAM","GPU • maks. obciążenie silnika","Zajęty dysk systemowy"};
            for(int i=0;i<4;i++){
                if(bars194[i]==null||bars194[i].IsDisposed)continue;
                double v=snapshot==null?-1:snapshot.readings194[i];
                bool valid=v>=0&&v<=100;
                labels194[i].Text=names[i]+"   "+(valid?v.ToString("0.0")+"%":"— brak danych");
                var series218=samples218[i];series218.Add(valid?v:Double.NaN);
                if(series218.Count>60)series218.RemoveAt(0);
                if(charts218[i]!=null&&!charts218[i].IsDisposed)charts218[i].Invalidate();
                bars194[i].Visible=false;
                bars194[i].Value=valid?(int)Math.Round(v):0;
            }
        }
        private void RefreshDashboardHardware()
        {
            if(dashCpuLabel==null || dashCpuLabel.IsDisposed)return;
            if(dashboardWorker!=null && dashboardWorker.IsBusy)
            {
                if(!dashboardTimeoutReported && dashboardLastStart!=DateTime.MinValue &&
                   (DateTime.Now-dashboardLastStart).TotalSeconds>18)
                {
                    dashboardTimeoutReported=true;
                    string wait="ODCZYT OPÓŹNIONY: provider WMI/sterownik nie odpowiada. Sprawdź moduł Diagnostyka PC.";
                    dashCpuLabel.Text=wait;
                    if(dashUpdatedLabel!=null)dashUpdatedLabel.Text="STATUS: odczyt sprzętu trwa ponad 18 s.";
                    AppendLog("Hardware Monitor: odczyt WMI/ACPI trwa ponad 18 sekund.");
                }
                return;
            }
            dashboardLastStart=DateTime.Now;
            dashboardTimeoutReported=false;
            if(dashUpdatedLabel!=null)dashUpdatedLabel.Text="STATUS: odczytywanie danych...";
            dashboardWorker=new BackgroundWorker();
            dashboardWorker.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=ReadHardwareSnapshot();};
            dashboardWorker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                if(e.Error!=null)
                {
                    string msg=e.Error.GetBaseException().Message;
                    DrawMeters194(null);if(dashCpuLabel!=null && !dashCpuLabel.IsDisposed)dashCpuLabel.Text="CPU: BŁĄD ODCZYTU — "+msg;
                    if(dashRamLabel!=null && !dashRamLabel.IsDisposed)dashRamLabel.Text="RAM: odczyt przerwany.";
                    if(dashGpuLabel!=null && !dashGpuLabel.IsDisposed)dashGpuLabel.Text="GPU: odczyt przerwany.";
                    if(dashStorageLabel!=null && !dashStorageLabel.IsDisposed)dashStorageLabel.Text="DYSKI: odczyt przerwany.";
                    if(dashSensorLabel!=null && !dashSensorLabel.IsDisposed)dashSensorLabel.Text="CZUJNIKI: odczyt przerwany.";
                    if(dashFirmwareLabel!=null && !dashFirmwareLabel.IsDisposed)dashFirmwareLabel.Text="BIOS / PŁYTA: odczyt przerwany.";
                    if(dashUpdatedLabel!=null && !dashUpdatedLabel.IsDisposed)dashUpdatedLabel.Text="STATUS: błąd WMI/ACPI — sprawdź dziennik.";
                    AppendLog("Hardware monitor: "+msg);
                    return;
                }
                HardwareSnapshot h=(HardwareSnapshot)e.Result;
                if(dashCpuLabel==null||dashCpuLabel.IsDisposed)return;
                DrawMeters194(h);dashCpuLabel.Text="CPU: "+h.Cpu+" | "+h.Cores+" | obciążenie "+h.CpuLoad;
                dashRamLabel.Text="RAM: "+h.Ram;
                dashGpuLabel.Text="GPU: "+h.Gpu+" | VRAM: "+h.Vram;
                dashStorageLabel.Text="DYSKI: "+h.DriveSummary;
                if(dashboardMetricTip!=null) {
                    dashboardMetricTip.SetToolTip(dashCpuLabel,"CPU: "+h.Cpu+Environment.NewLine+h.Cores+Environment.NewLine+"Obciążenie: "+h.CpuLoad);
                    dashboardMetricTip.SetToolTip(dashRamLabel,"Pamięć: "+h.Ram);
                    dashboardMetricTip.SetToolTip(dashGpuLabel,h.GpuDetails+Environment.NewLine+"VRAM: "+h.Vram);
                    dashboardMetricTip.SetToolTip(dashStorageLabel,"Woluminy: "+h.Drives+Environment.NewLine+"Dyski fizyczne: "+h.Disks);
                }
                dashSensorLabel.Text=h.CpuTemperature;
                if(dashboardMetricTip!=null)dashboardMetricTip.SetToolTip(dashSensorLabel,h.CpuTemperature);
                dashFirmwareLabel.Text="BIOS: "+h.Bios+" | PŁYTA: "+h.Board;
                if(dashUpdatedLabel!=null && !dashUpdatedLabel.IsDisposed)
                    dashUpdatedLabel.Text="OSTATNI ODCZYT: "+DateTime.Now.ToString("HH:mm:ss");
                AppendLog("Odświeżono podgląd sprzętu na pulpicie.");
            };
            dashboardWorker.RunWorkerAsync();
        }

        private Panel FindPage(string name)
        {
            foreach(Control c in content.Controls)if(c.Name==name)return c as Panel;
            return null;
        }

        private void BuildMigration()
        {
            if(FindPage("Migracja")!=null)return;
            Panel p=NewPage("Migracja","Migracja Windows");
            Panel choice=Card(p,"KREATOR WYBORU DOCELOWEGO SYSTEMU",10,8,950,270);
            LabelAt(choice,"System docelowy",18,46,130,24);
            targetBox=ComboAt(choice,new string[]{"Windows 11","Windows 10","Windows 8.1","Windows 8","Windows 7"},150,42,220);
            if(targetBox.Items.Contains(savedTarget))targetBox.SelectedItem=savedTarget;
            LabelAt(choice,"Kanał Windows",400,46,130,24);
            windowsChannelBox=ComboAt(choice,new string[]{"Stable / normalny","Release Preview","Beta","Experimental (obecnie Dev)","Dev (etykieta historyczna)","Canary (etykieta historyczna)"},530,42,385);
            if(windowsChannelBox.Items.Contains(savedWindowsChannel))windowsChannelBox.SelectedItem=savedWindowsChannel;
            LabelAt(choice,"Kanał programu",18,88,130,24);
            programChannelBox=ComboAt(choice,new string[]{"Stable / wersja normalna","Beta / wersja testowa"},150,84,220);
            if(programChannelBox.Items.Contains(savedProgramChannel))programChannelBox.SelectedItem=savedProgramChannel;
            LabelAt(choice,"Tryb instalacji",400,88,130,24);
            installationModeBox=ComboAt(choice,new string[]{"Aktualizacja — zachowaj aplikacje i pliki","Czysta instalacja z USB — usuwa programy i może usunąć dane"},530,84,385);
            if(installationModeBox.Items.Contains(savedInstallMode))installationModeBox.SelectedItem=savedInstallMode;
            LabelAt(choice,"Edycja",18,130,130,24);
            migrationEditionBox=ComboAt(choice,new string[]{"Zachowaj obecną edycję","Home","Pro","Education","Enterprise","Enterprise LTSC","Workstation","Automatycznie z ISO"},150,126,220);
            if(migrationEditionBox.Items.Contains(savedEdition))migrationEditionBox.SelectedItem=savedEdition;
            LabelAt(choice,"Architektura",400,130,130,24);
            migrationArchBox=ComboAt(choice,new string[]{"Zachowaj obecną architekturę","x64","ARM64","x86 (starsze systemy)"},530,126,385);
            if(migrationArchBox.Items.Contains(savedArchitecture))migrationArchBox.SelectedItem=savedArchitecture;
            LabelAt(choice,"Język instalacji",18,172,130,24);
            migrationLanguageBox=ComboAt(choice,new string[]{"Taki sam jak obecny","Polski (pl-PL)","English (en-US)","Deutsch (de-DE)","Inny — wybierz na stronie Microsoft"},150,168,330);
            if(migrationLanguageBox.Items.Contains(savedLanguage))migrationLanguageBox.SelectedItem=savedLanguage;
            LabelAt(choice,"Wydanie / build",500,170,125,24);
            migrationReleaseLabel=LabelAt(choice,savedRelease,625,168,290,42);
            ButtonAt(choice,"Zapisz wybór",18,218,145,delegate{SaveConfig();AppendLog("Zapisano pełny wybór docelowego Windows.");});
            ButtonAt(choice,"Otwórz oficjalne ISO",172,218,190,delegate{OpenOfficialDownload();});
            ButtonAt(choice,"Pokaż trasę migracji",370,218,205,delegate{ShowMigrationRoute();});
            ButtonAt(choice,"Diagnostyka sprzętu",583,218,190,delegate{ShowPage("Diagnostyka PC");});
            ButtonAt(choice,"Katalog wydań",780,218,135,delegate{ShowPage("Katalog Windows");});

            Panel media=Card(p,"NOŚNIK INSTALACYJNY — ISO / SETUP.EXE",10,295,950,175);
            TextBox isoBox=TextAt(media,18,44,690,26,selectedIso);
            ButtonAt(media,"Wybierz ISO",720,40,195,delegate{SelectIso(isoBox);});
            ButtonAt(media,"Oblicz SHA-256",18,80,180,delegate{HashSelectedIso();});
            ButtonAt(media,"Zamontuj i sprawdź obraz",208,80,230,delegate{MountSelectedIsoAndInspect();});
            setupPathBox=TextAt(media,18,122,690,26,selectedSetup);
            ButtonAt(media,"Wskaż setup.exe ręcznie",720,118,195,delegate{ChooseSetup();});
            isoStatusLabel=LabelAt(media,"ISO: nie wybrano. Możesz wskazać ISO albo setup.exe z zamontowanego nośnika.",18,148,900,22);

            Panel gate=Card(p,"BRAMA BEZPIECZEŃSTWA — KEEP ALL",10,485,950,175);
            migrationResultLabel=LabelAt(gate,"Najpierw wykonaj i zweryfikuj pełną kopię plików oraz obraz systemu na innym dysku.",18,45,900,42);
            scanButton=ButtonAt(gate,"1. SPRAWDŹ ZGODNOŚĆ",18,100,220,delegate{RunCompatibilityScan();});
            launchButton=ButtonAt(gate,"2. URUCHOM AKTUALIZACJĘ",255,100,300,delegate{LaunchUpgrade();});
            launchButton.Enabled=false;
            ButtonAt(gate,"Instrukcja czystej instalacji",575,100,250,delegate{ShowCleanInstallGuide();});
            LabelAt(gate,"Keep All jest domyślny. Jeśli Setup nie oferuje „Zachowaj pliki osobiste i aplikacje”, anuluj instalację.",18,142,900,24);
            targetBox.SelectedIndexChanged+=delegate{InvalidateScan();savedTarget=targetBox.Text;SaveConfig();};
            windowsChannelBox.SelectedIndexChanged+=delegate{InvalidateScan();savedWindowsChannel=windowsChannelBox.Text;SaveConfig();};
            programChannelBox.SelectedIndexChanged+=delegate{savedProgramChannel=programChannelBox.Text;SaveConfig();};
            migrationEditionBox.SelectedIndexChanged+=delegate{InvalidateScan();savedEdition=migrationEditionBox.Text;SaveConfig();};
            migrationArchBox.SelectedIndexChanged+=delegate{InvalidateScan();savedArchitecture=migrationArchBox.Text;SaveConfig();};
            migrationLanguageBox.SelectedIndexChanged+=delegate{InvalidateScan();savedLanguage=migrationLanguageBox.Text;SaveConfig();};
            installationModeBox.SelectedIndexChanged+=delegate{
                InvalidateScan();savedInstallMode=installationModeBox.Text;SaveConfig();
                bool keep=installationModeBox.SelectedIndex==0;
                scanButton.Enabled=keep;
                launchButton.Enabled=keep && HasVerifiedBackup() && scanPassed;
                if(!keep)migrationResultLabel.Text="Czysta instalacja nie jest trybem Keep All. Może usunąć programy i dane — wykonaj obraz systemu i uruchom komputer z USB.";
            };
            RefreshBackupStatus();
        }


        private void SelectIso(TextBox pathBox)
        {
            OpenFileDialog d=new OpenFileDialog();d.Title="Wybierz oficjalny obraz ISO Windows";
            d.Filter="Obrazy ISO (*.iso)|*.iso|Wszystkie pliki (*.*)|*.*";d.Multiselect=false;
            if(d.ShowDialog()!=DialogResult.OK)return;
            selectedIso=d.FileName;savedIsoPath=selectedIso;lastIsoHash="";selectedSetup="";if(setupPathBox!=null)setupPathBox.Text="";
            if(pathBox!=null)pathBox.Text=selectedIso;
            if(isoStatusLabel!=null)isoStatusLabel.Text="ISO wybrane. Oblicz SHA-256 lub zamontuj obraz, aby odczytać edycje.";
            if(catalogImageInfoBox!=null)catalogImageInfoBox.Text="Wybrany plik: "+selectedIso+"\r\nRozmiar: "+new FileInfo(selectedIso).Length.ToString("N0")+" B";
            SaveConfig();InvalidateScan();AppendLog("Wybrano ISO: "+selectedIso);
        }

        private void HashSelectedIso()
        {
            if(String.IsNullOrEmpty(selectedIso)||!File.Exists(selectedIso)){MessageBox.Show("Najpierw wskaż plik ISO.");return;}
            if(isoHashWorker!=null && isoHashWorker.IsBusy){MessageBox.Show("Obliczanie SHA-256 już trwa.");return;}
            isoHashWorker=new BackgroundWorker();string file=selectedIso;
            isoHashWorker.DoWork+=delegate(object sender,DoWorkEventArgs e){
                using(FileStream fs=File.OpenRead(file))using(SHA256 sha=SHA256.Create()){
                    byte[] hash=sha.ComputeHash(fs);StringBuilder b=new StringBuilder();foreach(byte x in hash)b.Append(x.ToString("x2"));e.Result=b.ToString();
                }
            };
            isoHashWorker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
                if(e.Error!=null){AppendLog("Błąd SHA-256 ISO: "+e.Error.Message);if(isoStatusLabel!=null)isoStatusLabel.Text="Nie udało się obliczyć SHA-256.";return;}
                lastIsoHash=Convert.ToString(e.Result);string line="SHA-256: "+lastIsoHash;
                if(isoStatusLabel!=null)isoStatusLabel.Text=line+" — porównaj z wartością Microsoft, jeśli opublikowana.";
                if(catalogImageInfoBox!=null)catalogImageInfoBox.AppendText("\r\n"+line);
                AppendLog("ISO SHA-256: "+lastIsoHash);
            };
            if(isoStatusLabel!=null)isoStatusLabel.Text="Obliczanie SHA-256 ISO — przy dużym pliku może potrwać...";
            if(catalogImageInfoBox!=null)catalogImageInfoBox.AppendText("\r\nObliczanie SHA-256...");
            isoHashWorker.RunWorkerAsync();
        }

        private string CaptureExternal(string exe,string arguments,out int exitCode)
        {
            exitCode=-1;
            try {
                ProcessStartInfo pi=new ProcessStartInfo();pi.FileName=exe;pi.Arguments=arguments;pi.UseShellExecute=false;
                pi.CreateNoWindow=true;pi.RedirectStandardOutput=true;pi.RedirectStandardError=true;
                Process pr=Process.Start(pi);StringBuilder output=new StringBuilder();
                pr.OutputDataReceived+=delegate(object sender,DataReceivedEventArgs a){if(a.Data!=null)lock(output)output.AppendLine(a.Data);};
                pr.ErrorDataReceived+=delegate(object sender,DataReceivedEventArgs a){if(a.Data!=null)lock(output)output.AppendLine(a.Data);};
                pr.BeginOutputReadLine();pr.BeginErrorReadLine();pr.WaitForExit();
                lock(output){exitCode=pr.ExitCode;return output.ToString();}
            } catch(Exception ex){exitCode=-1;return ex.ToString();}
        }
        private string QuotePowerShell(string value){return "'"+(value??"").Replace("'","''")+"'";}
        private string QuoteCmd(string value){return "\""+(value??"").Replace("\"","\\\"")+"\"";}

        private void MountSelectedIsoAndInspect()
        {
            if(String.IsNullOrEmpty(selectedIso)||!File.Exists(selectedIso)){MessageBox.Show("Wybierz ISO przed montowaniem.");return;}
            string psExe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"WindowsPowerShell\\v1.0\\powershell.exe");
            if(!File.Exists(psExe)){MessageBox.Show("Brak Windows PowerShell. Zamontuj ISO w Eksploratorze i wskaż setup.exe ręcznie.");return;}
            string script="$ErrorActionPreference='Stop'; $img=Mount-DiskImage -ImagePath "+QuotePowerShell(selectedIso)+" -PassThru; $vol=$img | Get-Volume | Where-Object { $_.DriveLetter } | Select-Object -First 1; if($vol){Write-Output ($vol.DriveLetter + ':')} else {exit 3}";
            string command=Convert.ToBase64String(Encoding.Unicode.GetBytes(script));int exitCode;
            string output=CaptureExternal(psExe,"-NoProfile -ExecutionPolicy Bypass -EncodedCommand "+command,out exitCode);
            string drive="";
            if(exitCode==0)foreach(string line in output.Split(new string[]{"\r\n","\n"},StringSplitOptions.RemoveEmptyEntries)){string v=line.Trim();if(Regex.IsMatch(v,"^[A-Z]:$",RegexOptions.IgnoreCase)){drive=v;break;}}
            if(String.IsNullOrEmpty(drive)){
                string message="Nie udało się automatycznie zamontować ISO. Zamontuj obraz ręcznie w Eksploratorze i wskaż setup.exe.\r\n"+output;
                if(isoStatusLabel!=null)isoStatusLabel.Text="Nie udało się zamontować ISO — wskaż setup.exe ręcznie.";
                if(catalogImageInfoBox!=null)catalogImageInfoBox.AppendText("\r\n"+message);AppendLog(message);MessageBox.Show(message,"Montowanie ISO");return;
            }
            string root=drive+@"\";string setup=Path.Combine(root,"setup.exe");
            if(File.Exists(setup)){selectedSetup=setup;if(setupPathBox!=null)setupPathBox.Text=setup;InvalidateScan();}
            string image=Path.Combine(root,"sources","install.wim");if(!File.Exists(image))image=Path.Combine(root,"sources","install.esd");
            int wimCode=-1;string wimInfo="";
            if(File.Exists(image)){string dism=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"dism.exe");wimInfo=CaptureExternal(dism,"/Get-WimInfo /WimFile:"+QuoteCmd(image),out wimCode);}
            else wimInfo="Nie znaleziono install.wim/install.esd. Nośnik może używać plików install.swm lub innego układu.";
            string report="ISO: "+selectedIso+"\r\nNapęd: "+drive+"\r\nsetup.exe: "+(File.Exists(setup)?setup:"NIE ZNALEZIONO")+"\r\nWIM/ESD: "+(File.Exists(image)?image:"NIE ZNALEZIONO")+"\r\nKod DISM: "+wimCode+"\r\n\r\n"+wimInfo;
            if(catalogImageInfoBox!=null)catalogImageInfoBox.Text=report;
            if(isoStatusLabel!=null)isoStatusLabel.Text="ISO zamontowane jako "+drive+". "+(File.Exists(setup)?"Znaleziono setup.exe.":"Brak setup.exe.");
            AppendLog("Zamontowano ISO jako "+drive+"; setup="+File.Exists(setup)+"; WIM/ESD="+File.Exists(image));
            if(File.Exists(setup))MessageBox.Show("ISO zamontowane: "+drive+"\r\nZnaleziono setup.exe i przypisano go do modułu Migracja. Sprawdź listę edycji w raporcie.","ISO gotowe");
        }

        private void ShowCleanInstallGuide()
        {
            string msg="TRYB CZYSTEJ INSTALACJI\r\n\r\nCzysta instalacja nie jest trybem Keep All i może usunąć programy, ustawienia i dane na partycji docelowej.\r\n\r\n1. Wykonaj kopię plików i pełny obraz dysku.\r\n2. Przygotuj USB oficjalnym narzędziem Microsoft.\r\n3. Uruchom komputer z USB przez menu Boot.\r\n4. Sprawdź właściwy dysk i partycję.\r\n5. Nie usuwaj partycji, jeśli nie wiesz, do czego służą.\r\n\r\nProgram nie wykonuje automatycznego formatowania.";
            MessageBox.Show(msg,"Czysta instalacja — ostrzeżenie",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }

        private void BuildBackup()
        {
            if(FindPage("Kopia zapasowa")!=null)return;
            Panel p=NewPage("Kopia zapasowa","Kopia zapasowa");
            Panel dest=Card(p,"Dysk zewnętrzny / lokalizacja kopii",10,8,950,115);
            backupPathBox=TextAt(dest,18,46,690,27,"");
            ButtonAt(dest,"Wybierz folder",720,42,195,delegate{
                FolderBrowserDialog d=new FolderBrowserDialog(); d.Description="Wybierz folder na innym, zewnętrznym dysku.";
                if(d.ShowDialog()==DialogResult.OK)backupPathBox.Text=d.SelectedPath;
            });
            Panel options=Card(p,"Zakres kopii",10,140,950,160);
            backupRoamingCheck=CheckAt(options,"Dołącz ustawienia aplikacji z AppData\\Roaming",18,34,470,true);
            verifyHashCheck=CheckAt(options,"Weryfikuj SHA-256 każdego skopiowanego pliku",18,60,520,true);
            backupDiskConfirmCheck=CheckAt(options,"Potwierdzam: to INNY fizyczny dysk niż dysk Windows",18,86,620,false);
            backupBrowserCheck=CheckAt(options,"Dołącz profile Chrome / Edge / Firefox (cookies, sesje i dane logowania — poufne)",18,112,650,false);
            ButtonAt(options,"Dodaj folder",700,34,105,delegate{AddCustomFolder();});
            ButtonAt(options,"Usuń folder",815,34,105,delegate{RemoveCustomFolder();});
            LabelAt(options,"Kopie przeglądarek przechowuj wyłącznie na własnym, zaszyfrowanym nośniku.",18,137,900,20);
            Panel action=Card(p,"Pełna kopia przed aktualizacją",10,320,950,160);
            LabelAt(action,"Krok A: kopia danych profilu i wybranych folderów. Krok B: obraz krytycznych partycji Windows przez wbadmin.",18,45,900,40);
            backupButton=ButtonAt(action,"UTWÓRZ PEŁNĄ KOPIĘ ZAPASOWĄ",18,95,330,delegate{StartFullBackup();});
            progress=new ProgressBar(); progress.Location=new Point(365,100); progress.Size=new Size(550,25);
            progress.Style=ProgressBarStyle.Blocks; action.Controls.Add(progress);
            backupStateLabel=LabelAt(action,"Kopia nie została jeszcze wykonana.",18,130,900,24);
            Panel note=Card(p,"Ważne",10,500,950,115);
            LabelAt(note,"Pełny obraz systemu wymaga obsługi wbadmin i osobnego dysku. Jeśli wbadmin nie jest dostępny (np. część starszych Windows XP), tryb zachowania wszystkiego nie odblokuje aktualizacji. Sama kopia dokumentów nie zachowa zainstalowanych programów.",18,45,900,55);
            RefreshBackupStatus();
        }

        private readonly List<string> restoreFolders=new List<string>();
        private ComboBox restoreHistory;
        private Button restorePreview, restoreVerify, restoreBrowseTarget;
        private Label restoreHint;
        private void UpdateRestoreControls()
        {
            if(restoreHint==null || restoreHint.IsDisposed || restoreButton==null || restoreButton.IsDisposed)return;
            bool separate=restoreModeBox.SelectedIndex==1;
            bool source=restorePathBox.Text.Trim().Length>0;
            bool ready=!isBusy && source && (!separate || restoreTargetBox.Text.Trim().Length>0);
            restoreTargetBox.Enabled=restoreBrowseTarget.Enabled=separate && !isBusy;
            restorePreview.Enabled=restoreVerify.Enabled=restoreButton.Enabled=ready;
            restoreHint.Text=!source?"Wybierz folder kopii zawierający plik Backup.xml.":
                separate && restoreTargetBox.Text.Trim().Length==0?"Wskaż folder docelowy.":
                overwriteCheck.Checked?"Włączono nadpisywanie istniejących plików.":
                "Nadpisywanie jest wyłączone. Przed przywróceniem możesz sprawdzić kopię.";
        }

        private void BuildRestore()
        {
            if(FindPage("Przywracanie")!=null)return;
            Panel p=NewPage("Przywracanie","Przywracanie");
            int available=(int)(content.ClientSize.Width/layoutScale)-50;
            bool compact=available<950;
            int w=compact?Math.Max(460,available):950;
            int modeY=compact?250:140;
            int imageY=modeY+(compact?412:235);
            int toolsY=imageY+(compact?260:188);
            int buttonW=(w-50)/2,rightX=w-18-buttonW;
            Panel src=Card(p,"Wybierz kopię",10,8,w,compact?226:115);
            restorePathBox=TextAt(src,18,46,compact?w-36:690,27,"");
            ButtonAt(src,"Wybierz folder kopii",compact?18:720,compact?80:42,compact?w-36:195,delegate{
                FolderBrowserDialog d=new FolderBrowserDialog();d.Description="Wskaż folder NaprawaPC_Backup zawierający Backup.xml.";
                if(d.ShowDialog()==DialogResult.OK) { restorePathBox.Text=d.SelectedPath; InspectRestore(false); }
            });
            LabelAt(src,"Ostatnie kopie",18,compact?134:81,120,23);
            restoreHistory=ComboAt(src,new string[0],142,compact?130:78,compact?w-162:566);
            ButtonAt(src,"Szukaj kopii USB / NAS",compact?18:720,compact?170:84,compact?w-36:195,compact?42:27,delegate{if(!isBusy)FindBackupFolders();});
            restoreHistory.Items.AddRange(restoreFolders.ToArray());
            restoreHistory.SelectionChangeCommitted+=delegate{
                restorePathBox.Text=Convert.ToString(restoreHistory.SelectedItem);
            };
            Panel mode=Card(p,"Opcje przywracania plików",10,modeY,w,compact?395:218);
            LabelAt(mode,"Tryb",18,47,80,24);
            restoreModeBox=ComboAt(mode,new string[]{"Oryginalne lokalizacje (scalanie)","Wybrany folder (bezpieczny podgląd)"},100,43,compact?w-122:330);
            LabelAt(mode,"Folder do podglądu",compact?18:450,compact?126:47,240,24);
            restoreTargetBox=TextAt(mode,compact?18:450,compact?155:75,compact?w-170:330,26,Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
            restoreBrowseTarget=ButtonAt(mode,"Wybierz",compact?w-143:790,compact?150:71,125,delegate{
                FolderBrowserDialog td=new FolderBrowserDialog();td.Description="Wybierz osobny folder docelowy do przywrócenia.";
                if(td.ShowDialog()==DialogResult.OK)restoreTargetBox.Text=td.SelectedPath;
            });
            overwriteCheck=CheckAt(mode,"Nadpisuj istniejące pliki (domyślnie wyłączone)",18,88,compact?w-36:400,false);
            restorePreview=ButtonAt(mode,"Podgląd przywracania",18,compact?213:120,compact?buttonW:202,delegate{InspectRestore(false);});
            restoreVerify=ButtonAt(mode,"Sprawdź kopię",compact?rightX:231,compact?213:120,compact?buttonW:190,delegate{InspectRestore(true);});
            restoreButton=ButtonAt(mode,"PRZYWRÓĆ PLIKI",compact?18:450,compact?270:120,compact?buttonW:240,delegate{InspectRestore(false,true);});
            restoreButton.Name="RestorePrimary";
            ButtonAt(mode,"Wznów…",compact?rightX:705,compact?270:120,compact?buttonW:205,delegate{ResumeRestoreSession();});
            restoreHint=LabelAt(mode,"",18,compact?324:173,w-50,compact?62:32);
            restorePathBox.TextChanged+=delegate{UpdateRestoreControls();};
            restoreTargetBox.TextChanged+=delegate{UpdateRestoreControls();};
            restoreModeBox.SelectedIndexChanged+=delegate{UpdateRestoreControls();};
            overwriteCheck.CheckedChanged+=delegate{UpdateRestoreControls();};
            UpdateRestoreControls();
            ButtonAt(p,"Szukaj plików i porównaj wersje",compact?10:380,compact?toolsY+54:toolsY,compact?w:355,delegate{if(!isBusy)BrowseBackupFiles();});
            ButtonAt(p,"Historia, wersje kopii i raporty",10,toolsY,compact?w:355,delegate{if(!isBusy)RestoreTools167();});
            Panel image=Card(p,"Przywracanie pełnego obrazu systemu",10,imageY,w,compact?242:170);
            LabelAt(image,"Pełnego obrazu systemu nie można bezpiecznie odtworzyć z działającego Windows. Uruchom komputer z nośnika odzyskiwania Windows, wybierz Napraw komputer → Rozwiąż problemy → Odzyskiwanie obrazu systemu (nazwa zależy od wersji).",18,48,w-50,compact?120:62);
            ButtonAt(image,"Instrukcja odzyskiwania obrazu",18,compact?184:118,compact?buttonW:260,delegate{ShowImageRestoreGuide();});
            ButtonAt(image,"Otwórz folder backupów",compact?rightX:292,compact?184:118,compact?buttonW:220,delegate{OpenDataFolder();});
        }

        private void LoadToolList(XmlDocument doc,string key,List<string> tools)
        {
            tools.Clear();
            XmlNode node=doc.SelectSingleNode("/Settings/"+key);
            if(node==null)return;
            foreach(string id in node.InnerText.Split('|'))
                if(IsKnownPageId(id) && !tools.Contains(id))tools.Add(id);
        }
        private void FillToolPicker(ComboBox box,List<string> tools)
        {
            if(box==null || box.IsDisposed)return;
            box.Items.Clear();
            foreach(string id in tools)box.Items.Add(GetPolishModuleName(id));
            if(tools.Count==0)box.Items.Add(tools==pinnedTools?"Brak ulubionych — przypnij moduł z ostatnio otwieranych":"Brak ostatnio otwieranych modułów");
            box.Enabled=tools.Count>0;
            box.SelectedIndex=0;
        }
        private ComboBox ToolPicker(Panel panel,string caption,int left,int width,List<string> tools)
        {
            LabelAt(panel,caption,left,40,width,22);
            ComboBox box=ComboAt(panel,new string[0],left,68,width-12);
            int actionWidth=(width-22)/2;
            Button open=ButtonAt(panel,"Otwórz",left,99,actionWidth,delegate{
                int i=box.SelectedIndex;if(i>=0 && i<tools.Count)ShowPage(tools[i]);
            });
            bool favorites=tools==pinnedTools;
            Button edit=ButtonAt(panel,favorites?"Odepnij":"Przypnij do ulubionych",left+actionWidth+10,99,actionWidth,delegate{
                int i=box.SelectedIndex;if(i<0 || i>=tools.Count)return;
                string id=tools[i];
                if(favorites)pinnedTools.Remove(id);
                else if(!pinnedTools.Contains(id))pinnedTools.Add(id);
                FillToolPicker(pinnedPicker,pinnedTools);
                if(!favorites)pinnedPicker.SelectedIndex=pinnedTools.IndexOf(id);
                SaveConfig();
            });
            EventHandler sync=delegate{
                open.Enabled=edit.Enabled=box.SelectedIndex>=0 && box.SelectedIndex<tools.Count;
            };
            box.SelectedIndexChanged+=sync;
            FillToolPicker(box,tools);sync(box,EventArgs.Empty);
            return box;
        }
        private void EnableFlexibleCards(Panel page)
        {
            if(page.Tag!=null || page.AutoScrollPosition.X!=0)return;
            int extent=0;
            Dictionary<Control,Rectangle> bounds=new Dictionary<Control,Rectangle>();
            foreach(Control control in page.Controls){
                if(!(control is NeonCardPanel) && !(control is Button) && !(control is Label))return;
                extent=Math.Max(extent,control.Right);
                bounds.Add(control,control.Bounds);
                foreach(Control child in control.Controls){
                    if(child.Dock!=DockStyle.None)return;
                    bounds.Add(child,child.Bounds);
                }
            }
            if(extent<=0)return;
            page.Tag="FlexibleCards171";
            EventHandler resize=delegate{
                if(!page.Visible)return;
                double ratio=Math.Max(1.0,(page.ClientSize.Width-page.Padding.Right-18)/(double)extent);
                page.SuspendLayout();
                try{
                    foreach(KeyValuePair<Control,Rectangle> item in bounds){
                        Control c=item.Key;if(c.IsDisposed)continue;
                        Rectangle b=item.Value;int offset=c.Parent==page?page.AutoScrollPosition.X:0;
                        c.SetBounds(offset+(int)Math.Round(b.X*ratio),0,(int)Math.Round(b.Width*ratio),0,BoundsSpecified.X|BoundsSpecified.Width);
                    }
                }finally{page.ResumeLayout(false);}
            };
            page.SizeChanged+=resize;page.VisibleChanged+=resize;resize(page,EventArgs.Empty);
        }

        private void BuildTools()
        {
            if(FindPage("Narzędzia")!=null)return;
            Panel p=NewPage("Narzędzia","Narzędzia");
            Panel repairs=Card(p,"Narzędzia naprawcze Windows",10,8,950,130);
            ButtonAt(repairs,"DISM RestoreHealth",18,48,190,delegate{RunCommand("DISM.exe","/Online /Cleanup-Image /RestoreHealth");});
            ButtonAt(repairs,"SFC /scannow",220,48,170,delegate{RunCommand("sfc.exe","/scannow");});
            ButtonAt(repairs,"CHKDSK C: /scan",400,48,180,delegate{RunCommand("chkdsk.exe","C: /scan");});
            ButtonAt(repairs,"Reset Windows Update",590,48,200,delegate{ResetWindowsUpdate();});
            ButtonAt(repairs,"Punkt przywracania",800,48,140,delegate{CreateRestorePoint();});
            Panel bypass=Card(p,"Windows 11 — sprzęt nieobsługiwany (eksperymentalne)",10,155,950,170);
            LabelAt(bypass,"Metoda nie zmienia sprzętu w zgodny i nie gwarantuje aktualizacji. Microsoft może odmówić wsparcia i aktualizacji. Używaj tylko po pełnej kopii obrazu systemu.",18,45,900,42);
            ButtonAt(bypass,"Otwórz pełny moduł obejścia W11",18,100,300,delegate{ShowPage("Windows 11 Bypass");});
            ButtonAt(bypass,"Przygotuj LabConfig USB",330,100,220,delegate{CreateLabConfig();});
            Panel download=Card(p,"Kanały i informacje",10,340,950,120);
            ButtonAt(download,"Windows 11 ISO",18,48,170,delegate{OpenUrl("https://www.microsoft.com/software-download/windows11");});
            ButtonAt(download,"Windows 10 ISO",200,48,170,delegate{OpenUrl("https://www.microsoft.com/software-download/windows10");});
            ButtonAt(download,"Windows Insider",382,48,180,delegate{OpenUrl("https://www.microsoft.com/windowsinsider");});
        }


        private void BuildUsbPage()
        {
            if(FindPage("Kreator USB")!=null)return;
            Panel p=NewPage("Kreator USB","Kreator USB / Rescue");
            Panel official=Card(p,"OFICJALNE NARZĘDZIA TWORZENIA NOŚNIKA",10,8,950,170);
            LabelAt(official,"Wybierz wersję Windows i uruchom oficjalne narzędzie Microsoft. Nie zapisujemy obrazu na pendrive automatycznie i nie formatujemy nośnika bez Twojej decyzji.",18,45,900,45);
            ButtonAt(official,"Windows 11 — ISO / MCT",18,100,220,delegate{OpenUrl("https://www.microsoft.com/software-download/windows11");});
            ButtonAt(official,"Windows 10 — ISO / MCT",250,100,220,delegate{OpenUrl("https://www.microsoft.com/software-download/windows10");});
            ButtonAt(official,"Windows Insider ISO",482,100,205,delegate{OpenUrl("https://www.microsoft.com/software-download/windowsinsiderpreviewiso");});
            ButtonAt(official,"Analizuj ISO",700,100,215,delegate{ShowPage("Katalog Windows");});

            Panel drives=Card(p,"WYKRYTE DYSKI WYMIENNE",10,195,950,170);
            usbDriveBox=ComboAt(drives,new string[]{"Kliknij Odśwież"},18,48,480);
            ButtonAt(drives,"Odśwież dyski",510,44,170,delegate{RefreshUsbDrives();});
            ButtonAt(drives,"Otwórz wybrany dysk",692,44,220,delegate{OpenSelectedUsb();});
            LabelAt(drives,"Media Creation Tool może skasować zawartość wybranego pendrive. Sprawdź literę, pojemność i wykonaj kopię danych z USB.",18,95,900,42);

            Panel recovery=Card(p,"NOŚNIK RATUNKOWY I ODZYSKIWANIE",10,390,950,155);
            LabelAt(recovery,"Pełne odtworzenie obrazu systemu wymaga uruchomienia środowiska odzyskiwania Windows. Nie odtwarzaj obrazu na niewłaściwy dysk — może to nadpisać partycje.",18,45,900,46);
            ButtonAt(recovery,"Instrukcja odtwarzania obrazu",18,100,245,delegate{ShowImageRestoreGuide();});
            ButtonAt(recovery,"Otwórz kopie zapasowe",275,100,220,delegate{ShowPage("Kopia zapasowa");});
            Panel winpe=Card(p,"WINPE RESCUE BUILDER — WYMAGA WINDOWS ADK + WINPE ADD-ON",10,565,950,155);
            LabelAt(winpe,"Przygotowanie nośnika WinPE z ADK. Wybrany pendrive zostanie sformatowany i wyczyszczony. Funkcja działa tylko po zainstalowaniu oficjalnych Windows ADK i WinPE Add-on.",18,45,900,48);
            ButtonAt(winpe,"SPRAWDŹ ADK / UTWÓRZ WINPE USB",18,105,330,delegate{BuildWinPeUsb();});
            ButtonAt(winpe,"Dokumentacja Microsoft ADK",365,105,250,delegate{OpenUrl("https://learn.microsoft.com/windows-hardware/get-started/adk-install");});
            RefreshUsbDrives();
        }

        private void RefreshUsbDrives()
        {
            if(usbDriveBox==null)return;
            usbDriveBox.Items.Clear();
            string system=Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System));
            foreach(DriveInfo d in DriveInfo.GetDrives()) {
                try {
                    if(!d.IsReady)continue;
                    if(d.DriveType==DriveType.Removable || (d.DriveType==DriveType.Fixed && !String.Equals(d.RootDirectory.FullName,system,StringComparison.OrdinalIgnoreCase))) {
                        string label=d.Name+"  "+d.VolumeLabel+"  "+Math.Round(d.TotalSize/1073741824.0,1).ToString("0.0")+" GB  ["+d.DriveType+"]";
                        usbDriveBox.Items.Add(label);
                    }
                } catch {}
            }
            if(usbDriveBox.Items.Count>0)usbDriveBox.SelectedIndex=0;
            else usbDriveBox.Items.Add("Nie wykryto gotowego dysku wymiennego.");
            AppendLog("Odświeżono wykrywanie dysków USB/dodatkowych woluminów.");
        }

        private void OpenSelectedUsb()
        {
            if(usbDriveBox==null || usbDriveBox.SelectedItem==null)return;
            Match m=Regex.Match(Convert.ToString(usbDriveBox.SelectedItem),"^([A-Z]:)",RegexOptions.IgnoreCase);
            if(!m.Success){MessageBox.Show("Nie wybrano gotowego dysku.");return;}
            try{Process.Start("explorer.exe",m.Groups[1].Value+"\\");}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }

        private void BuildReportsPage()
        {
            if(FindPage("Raporty serwisowe")!=null)return;
            Panel p=NewPage("Raporty serwisowe","Raporty techniczne");
            Panel report=Card(p,"RAPORT KOMPUTERA / MIGRACJI / KOPII ZAPASOWEJ",10,8,950,185);
            LabelAt(report,"Raport obejmuje system i kompilację, model komputera, CPU, RAM, firmware, status kopii, wybrane ISO, SHA-256.",18,45,900,45);
            ButtonAt(report,"Eksport HTML",18,105,160,delegate{ExportHtmlReport();});
            ButtonAt(report,"Eksport TXT",190,105,160,delegate{ExportTextReport();});
            ButtonAt(report,"Eksport PDF",362,105,160,delegate{ExportPdfReport();});
            ButtonAt(report,"Otwórz folder danych",534,105,220,delegate{OpenDataFolder();});
            Panel note=Card(p,"RAPORT TECHNICZNY",10,215,950,135);
            LabelAt(note,"Raport HTML można otworzyć w przeglądarce i wydrukować jako PDF (Ctrl+P → Zapisz jako PDF). Raport pozostaje lokalnie na komputerze — nie jest wysyłany na serwer.",18,45,900,55);
        }

        private string BuildServiceReport()
        {
            StringBuilder b=new StringBuilder();
            b.AppendLine("KOMPUTEROWE CENTRUM SERWISU — CENTRUM MIGRACJI I NAPRAW");
            b.AppendLine("Raport techniczny: "+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            b.AppendLine("Komputer: "+Environment.MachineName);
            b.AppendLine("Windows: "+GetOsCaption());
            b.AppendLine("Wersja kompilacji Windows: "+GetBuild());
            b.AppendLine("Architektura systemu: "+GetArchitecture());
            b.AppendLine("Wariant systemu: "+GetEditionId());
            b.AppendLine("Backup zweryfikowany: "+(HasVerifiedBackup()?"TAK":"NIE"));
            b.AppendLine("ISO: "+selectedIso);
            b.AppendLine("SHA-256 ISO: "+lastIsoHash);
            b.AppendLine("Wybrany instalator: "+selectedSetup);
            try {
                HardwareSnapshot h=ReadHardwareSnapshot();
                b.AppendLine("CPU: "+h.Cpu+" | "+h.Cores+" | load="+h.CpuLoad);
                b.AppendLine("RAM: "+h.Ram);
                b.AppendLine("GPU: "+h.Gpu+" | VRAM="+h.Vram);
                b.AppendLine("Status rozpoznania GPU: "+h.GpuPhysicalStatus);
                b.AppendLine("Szczegóły wszystkich adapterów GPU:");b.AppendLine(h.GpuDetails);
                b.AppendLine("Temperatury: "+h.CpuTemperature);
                b.AppendLine("BIOS: "+h.Bios+" | Płyta: "+h.Board);
                b.AppendLine("Dyski fizyczne: "+h.Disks);
                b.AppendLine("Podsumowanie woluminów: "+h.DriveSummary);
                b.AppendLine("Pełny odczyt woluminów: "+h.Drives);
                b.AppendLine("TPM: "+h.Tpm+" | Firmware: "+h.Firmware+" | Secure Boot: "+h.SecureBoot);
            } catch(Exception ex){b.AppendLine("WMI error: "+ex.Message);}
            return b.ToString();
        }

        private void ExportHtmlReport()
        {
            SaveFileDialog d=new SaveFileDialog();d.Title="Zapisz raport techniczny";d.Filter="Raport HTML (*.html)|*.html";
            d.FileName="Raport_NaprawaPC_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".html";
            if(d.ShowDialog()!=DialogResult.OK)return;
            string safe=System.Security.SecurityElement.Escape(BuildServiceReport());
            string page="<!doctype html><html><head><meta charset='utf-8'><title>Raport — KOMPUTEROWE CENTRUM SERWISU</title><style>body{font-family:Segoe UI,Arial;background:#081321;color:#eaf6ff;padding:30px}h1{color:#00aeef}pre{white-space:pre-wrap;background:#14263d;padding:22px;border:1px solid #345779;border-radius:8px}button{padding:10px 20px}</style></head><body><h1>KOMPUTEROWE CENTRUM SERWISU — RAPORT TECHNICZNY</h1><button onclick='window.print()'>Drukuj / Zapisz jako PDF</button><pre>"+safe+"</pre></body></html>";
            try{File.WriteAllText(d.FileName,page,new UTF8Encoding(true));AppendLog("Zapisano raport HTML: "+d.FileName);Process.Start(d.FileName);}
            catch(Exception ex){MessageBox.Show("Nie udało się zapisać raportu: "+ex.Message);}
        }

        private void ExportTextReport()
        {
            SaveFileDialog d=new SaveFileDialog();d.Title="Zapisz raport TXT";d.Filter="Raport tekstowy (*.txt)|*.txt";
            d.FileName="Raport_NaprawaPC_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt";
            if(d.ShowDialog()!=DialogResult.OK)return;
            try{File.WriteAllText(d.FileName,BuildServiceReport(),Encoding.UTF8);AppendLog("Zapisano raport TXT: "+d.FileName);Process.Start("notepad.exe",d.FileName);}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }

        private void ImportDriversFromFolder()
        {
            if(GetFamily()!="10" && GetFamily()!="11") {MessageBox.Show("Import sterowników przez PnPUtil w tej wersji wymaga Windows 10/11.");return;}
            if(!IsAdmin()) {MessageBox.Show("Uruchom EXE jako administrator.");return;}
            FolderBrowserDialog d=new FolderBrowserDialog();d.Description="Wskaż rozpakowany folder sterowników zawierający pliki .INF.";
            if(d.ShowDialog()!=DialogResult.OK)return;
            string[] inf=Directory.GetFiles(d.SelectedPath,"*.inf",SearchOption.AllDirectories);
            if(inf.Length==0){MessageBox.Show("Nie znaleziono plików .INF.");return;}
            string preview="Znaleziono plików INF: "+inf.Length+"\r\nFolder: "+d.SelectedPath+"\r\n\r\nPierwsze pliki:\r\n";
            for(int i=0;i<Math.Min(inf.Length,12);i++)preview+=Path.GetFileName(inf[i])+"\r\n";
            preview+="\r\nPnPUtil doda pakiety i spróbuje zainstalować pasujące sterowniki. Kontynuować?";
            if(MessageBox.Show(preview,"Potwierdź import sterowników",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            string log=Path.Combine(dataRoot,"DriverImport_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".log");
            int code=RunExternal("pnputil.exe","/add-driver \""+Path.Combine(d.SelectedPath,"*.inf")+"\" /subdirs /install",log);
            AppendLog("Import sterowników: kod "+code+"; INF="+inf.Length+"; log="+log);
            MessageBox.Show("Kod PnPUtil: "+code+"\r\nLog: "+log,"Import sterowników");
        }

        private void BuildLogPage()
        {
            if(FindPage("Dziennik operacji")!=null)return;
            Panel p=NewPage("Dziennik operacji","Dziennik operacji");
            logBox=new TextBox(); logBox.Multiline=true; logBox.ReadOnly=true; logBox.ScrollBars=ScrollBars.Vertical;
            logBox.Font=new Font("Consolas",9F); logBox.BackColor=Color.FromArgb(7,13,23); logBox.ForeColor=Color.FromArgb(190,235,220);
            logBox.Dock=DockStyle.Fill;p.Controls.Add(logBox);
            operationSummary=new Label();operationSummary.Dock=DockStyle.Top;operationSummary.Height=UY(66);
            operationSummary.AutoEllipsis=true;p.Controls.Add(operationSummary);RefreshOperationSummary();
            FlowLayoutPanel actions=new FlowLayoutPanel();actions.Dock=DockStyle.Bottom;actions.AutoSize=true;
            p.Controls.Add(actions);
            if(logHistory.Count>0) {
                logBox.Lines=logHistory.ToArray();
                logBox.SelectionStart=logBox.TextLength;
                logBox.ScrollToCaret();
            }
            ButtonAt(actions,"Otwórz folder danych",0,0,210,delegate{OpenDataFolder();});
            ButtonAt(actions,"Porównaj raporty TXT / CSV",0,0,250,delegate{CompareTextReports();});
        }

        private void RefreshOperationSummary()
        {
            if(operationSummary!=null && !operationSummary.IsDisposed)
                operationSummary.Text=(isBusy?"W trakcie":"Stan")+" • "+operationDetail+Environment.NewLine+
                    "Ostatni błąd: "+(operationError.Length==0?"brak w tej sesji":operationError);
        }
        private void CompareTextReports()
        {
            using(OpenFileDialog picker=new OpenFileDialog()){
                picker.Filter="Raport tekstowy (*.txt;*.csv;*.log)|*.txt;*.csv;*.log";
                picker.Title="Wybierz raport przed naprawą";if(picker.ShowDialog(this)!=DialogResult.OK)return;
                string before=picker.FileName;picker.FileName="";picker.Title="Wybierz raport po naprawie";
                if(picker.ShowDialog(this)!=DialogResult.OK)return;
                try{
                    SortedDictionary<string,int> counts=new SortedDictionary<string,int>(StringComparer.Ordinal);
                    string[] paths={before,picker.FileName};
                    for(int i=0;i<paths.Length;i++){string path=paths[i];
                        using(StreamReader reader=new StreamReader(path,true)){
                            string line;while((line=reader.ReadLine())!=null){
                                int count;counts.TryGetValue(line,out count);counts[line]=count+(i==0?-1:1);
                            }
                        }
                    }
                    StringBuilder result=new StringBuilder();
                    foreach(KeyValuePair<string,int> row in counts)if(row.Value!=0)
                        result.AppendLine((row.Value>0?"Dodano":"Usunięto")+" ("+Math.Abs(row.Value)+")  "+row.Key);
                    using(Form view=new Form()){
                        view.Text="Porównanie raportów • "+Path.GetFileName(before)+" → "+Path.GetFileName(picker.FileName);
                        view.Size=new Size(840,530);TextBox body=new TextBox();body.Multiline=true;body.ReadOnly=true;
                        body.ScrollBars=ScrollBars.Both;body.WordWrap=false;body.Dock=DockStyle.Fill;
                        body.Text=result.Length==0?"Oba raporty zawierają te same wiersze.":result.ToString();
                        view.Controls.Add(body);view.ShowDialog(this);
                    }
                }catch(Exception ex){MessageBox.Show(this,ex.Message,"Porównanie raportów");}
            }
        }
        private void BuildCatalogPage()
        {
            if(FindPage("Katalog Windows")!=null)return;
            Panel p=NewPage("Katalog Windows","Katalog Windows");
            Panel c=Card(p,"KATALOG SYSTEMÓW / WYDAŃ / KOMPILACJI",10,8,950,270);
            LabelAt(c,"Rodzina systemu",18,46,145,24);
            catalogFamilyBox=ComboAt(c,new string[]{"Windows 11","Windows 10","Windows 8.1","Windows 8","Windows 7"},165,42,220);
            LabelAt(c,"Wydanie / kompilacja",415,46,165,24);
            catalogReleaseBox=ComboAt(c,new string[]{""},585,42,330);
            LabelAt(c,"Edycja",18,91,145,24);
            catalogEditionBox=ComboAt(c,new string[]{"Automatycznie z ISO","Home","Pro","Education","Enterprise","Enterprise LTSC","IoT Enterprise LTSC"},165,87,220);
            LabelAt(c,"Architektura",415,91,165,24);
            catalogArchBox=ComboAt(c,new string[]{"x64","ARM64","x86 (starsze systemy)"},585,87,330);
            LabelAt(c,"Język",18,136,145,24);
            catalogLanguageBox=ComboAt(c,new string[]{"Polski (pl-PL)","English (en-US)","Wybór języka na stronie Microsoft"},165,132,300);
            catalogStatusLabel=LabelAt(c,"Dane wydaniowe: Microsoft Release Health, stan 10.11.2026. 26H1 jest dla wybranych nowych urządzeń, nie jako feature update obecnych PC. ISO pobiera się z oficjalnego portalu.",485,132,430,40);
            ButtonAt(c,"Oficjalne ISO",18,180,160,delegate{OpenCatalogSource();});
            ButtonAt(c,"Release Health",188,180,165,delegate{OpenUrl("https://learn.microsoft.com/pl-pl/windows/release-health/");});
            ButtonAt(c,"Windows Insider",363,180,165,delegate{OpenUrl("https://www.microsoft.com/software-download/windowsinsiderpreviewiso");});
            ButtonAt(c,"Media Creation Tool",538,180,185,delegate{OpenCatalogMediaTool();});
            ButtonAt(c,"Użyj w migracji",733,180,182,delegate{UseCatalogSelection();});
            ButtonAt(c,"Wybierz ISO do analizy",18,222,220,delegate{SelectCatalogIso();});

            Panel image=Card(p,"ANALIZA WYBRANEGO ISO",10,295,950,205);
            catalogImageInfoBox=new TextBox();catalogImageInfoBox.Multiline=true;catalogImageInfoBox.ReadOnly=true;
            catalogImageInfoBox.ScrollBars=ScrollBars.Vertical;catalogImageInfoBox.Font=new Font("Consolas",8.5F);
            catalogImageInfoBox.BackColor=Color.FromArgb(7,13,23);catalogImageInfoBox.ForeColor=Color.FromArgb(200,235,220);
            catalogImageInfoBox.Location=new Point(18,45);catalogImageInfoBox.Size=new Size(895,130);image.Controls.Add(catalogImageInfoBox);
            ButtonAt(image,"Zamontuj i odczytaj edycje",18,145,245,delegate{MountSelectedIsoAndInspect();});
            ButtonAt(image,"Oblicz SHA-256",275,145,175,delegate{HashSelectedIso();});

            Panel note=Card(p,"WAŻNE — RZECZYWISTE ŹRÓDŁA",10,515,950,135);
            LabelAt(note,"Microsoft generuje czasowe linki do ISO po wyborze edycji/języka. Program otwiera oficjalny katalog, a następnie analizuje wskazany plik ISO. Nie tworzy własnych, niezweryfikowanych linków.",18,45,900,45);
            LabelAt(note,"Windows 11 26H2 jest bieżącym wydaniem na stronie Microsoft. Windows 10 22H2 zakończył standardowe wsparcie 14.10.2025; dalsze aktualizacje wymagają odpowiedniej ścieżki ESU lub edycji LTSC.",18,90,900,32);
            catalogFamilyBox.SelectedIndexChanged+=delegate{RefreshCatalogReleases();};
            catalogReleaseBox.SelectedIndexChanged+=delegate{SaveConfig();};
            RefreshCatalogReleases();
        }

        private void RefreshCatalogReleases()
        {
            if(catalogFamilyBox==null || catalogReleaseBox==null)return;
            string f=catalogFamilyBox.Text;string[] items;
            if(f=="Windows 11")items=new string[]{
                "26H2 — build 26300.9974 (2026-11-10; stabilny)",
                "26H1 — build 28000.3501 (2026-11-10; tylko wybrane nowe urządzenia — nie dla istniejących PC)",
                "25H2 — build 26200.9974 (2026-11-10)",
                "24H2 — build 26100.9974 (2026-11-10; Home/Pro zakończone 2026-10-13)",
                "23H2 — build 22631.7711 (2026-11-10; wsparcie zakończone dla Home/Pro/Enterprise/Education)",
                "Insider Beta — dostępność zależna od rejestracji",
                "Insider Experimental — dawniej Dev; najwcześniejsze kompilacje"};
            else if(f=="Windows 10")items=new string[]{
                "22H2 — build 19045.7846 (2026-11-10; ESU — wymagana kwalifikacja)",
                "Enterprise LTSC 2021 — build 19044.7846 (2026-11-10)",
                "Enterprise LTSC 2019 — build 17763.9487 (2026-11-10)",
                "Enterprise LTSB 2016 — build 14393.9688 (2026-11-10; lifecycle edition-specific)"};
            else if(f=="Windows 8.1")items=new string[]{"Windows 8.1 — build 9600 (oryginalny nośnik wymagany)"};
            else if(f=="Windows 8")items=new string[]{"Windows 8 — build 9200 (oryginalny nośnik wymagany)"};
            else items=new string[]{"Windows 7 SP1 — build 7601 (oryginalny nośnik wymagany)"};
            catalogReleaseBox.Items.Clear();foreach(string item in items)catalogReleaseBox.Items.Add(item);
            if(catalogReleaseBox.Items.Count>0)catalogReleaseBox.SelectedIndex=0;
        }

        private void OpenCatalogSource()
        {
            string family=catalogFamilyBox==null?"Windows 11":catalogFamilyBox.Text;
            if(family=="Windows 10")OpenUrl("https://www.microsoft.com/software-download/windows10");
            else if(family=="Windows 11") {
                string release=catalogReleaseBox==null?"":catalogReleaseBox.Text;
                if(release.IndexOf("Insider",StringComparison.OrdinalIgnoreCase)>=0)OpenUrl("https://www.microsoft.com/software-download/windowsinsiderpreviewiso");
                else OpenUrl("https://www.microsoft.com/software-download/windows11");
            } else MessageBox.Show("Dla Windows 7/8/8.1 użyj własnego legalnego nośnika i licencji. Microsoft nie udostępnia już ogólnego publicznego katalogu tych starych ISO.","Starszy Windows");
        }
        private void OpenCatalogMediaTool()
        {
            if(catalogFamilyBox!=null && catalogFamilyBox.Text=="Windows 10")OpenUrl("https://www.microsoft.com/software-download/windows10");
            else OpenUrl("https://www.microsoft.com/software-download/windows11");
        }
        private void UseCatalogSelection()
        {
            if(FindPage("Migracja")==null)BuildMigration();
            if(targetBox!=null && catalogFamilyBox!=null && targetBox.Items.Contains(catalogFamilyBox.Text))targetBox.SelectedItem=catalogFamilyBox.Text;
            if(catalogReleaseBox!=null) {
                savedRelease=catalogReleaseBox.Text;
                if(migrationReleaseLabel!=null)migrationReleaseLabel.Text=savedRelease;
            }
            if(windowsChannelBox!=null && catalogReleaseBox!=null) {
                string pick=catalogReleaseBox.Text;
                if(pick.IndexOf("Beta",StringComparison.OrdinalIgnoreCase)>=0)windowsChannelBox.SelectedItem="Beta";
                else if(pick.IndexOf("Experimental",StringComparison.OrdinalIgnoreCase)>=0)windowsChannelBox.SelectedItem="Experimental (obecnie Dev)";
                else windowsChannelBox.SelectedItem="Stable / normalny";
            }
            if(migrationEditionBox!=null && catalogEditionBox!=null) {
                string ed=catalogEditionBox.Text;
                migrationEditionBox.SelectedItem=ed=="Automatycznie z ISO"?"Automatycznie z ISO":ed;
            }
            if(migrationArchBox!=null && catalogArchBox!=null) {
                string ar=catalogArchBox.Text;
                if(ar=="x64")migrationArchBox.SelectedItem="x64";
                else if(ar=="ARM64")migrationArchBox.SelectedItem="ARM64";
                else migrationArchBox.SelectedItem="x86 (starsze systemy)";
            }
            if(migrationLanguageBox!=null && catalogLanguageBox!=null) {
                if(catalogLanguageBox.Text.StartsWith("Polski"))migrationLanguageBox.SelectedItem="Polski (pl-PL)";
                else if(catalogLanguageBox.Text.StartsWith("English"))migrationLanguageBox.SelectedItem="English (en-US)";
                else migrationLanguageBox.SelectedItem="Inny — wybierz na stronie Microsoft";
            }
            AppendLog("Katalog → migracja: "+catalogFamilyBox.Text+" / "+catalogReleaseBox.Text+" / "+catalogEditionBox.Text+" / "+catalogArchBox.Text+" / "+catalogLanguageBox.Text);
            SaveConfig();ShowPage("Migracja");if(migrationReleaseLabel!=null)migrationReleaseLabel.Text=savedRelease;
        }
        private void SelectCatalogIso(){SelectIso(null);}

        private void BuildDiagnosticsPage()
        {
            if(FindPage("Diagnostyka PC")!=null)return;
            Panel p=NewPage("Diagnostyka PC","Diagnostyka PC");
            Panel hardware=Card(p,"Automatyczne wykrywanie sprzętu",10,8,950,170);
            LabelAt(hardware,"CPU, rdzenie, RAM, model komputera, BIOS/UEFI, Secure Boot, TPM, dyski, wolne miejsce i architektura.",18,48,900,40);
            ButtonAt(hardware,"Skanuj komputer",18,100,200,delegate{RunHardwareDiagnostic();});
            ButtonAt(hardware,"Odśwież diagnostykę",230,100,205,delegate{RunHardwareDiagnostic();});
            Panel compatibility=Card(p,"Wstępna zgodność Windows 11",10,195,950,155);
            LabelAt(compatibility,"Sprawdzane są podstawowe sygnały sprzętowe. To nie zastępuje oficjalnej listy obsługiwanych procesorów ani testu instalatora Microsoft.",18,48,900,42);
            ButtonAt(compatibility,"Sprawdź TPM / Secure Boot / RAM",18,100,280,delegate{RunHardwareDiagnostic();});
            Panel actions=Card(p,"Serwis i sterowniki",10,365,950,150);
            ButtonAt(actions,"Eksport sterowników (Windows 10/11)",18,48,300,delegate{ExportDrivers();});
            ButtonAt(actions,"Otwórz Menedżer urządzeń",330,48,230,delegate{RunCommand("mmc.exe","devmgmt.msc");});
            ButtonAt(actions,"Otwórz Zarządzanie dyskami",572,48,230,delegate{RunCommand("mmc.exe","diskmgmt.msc");});
            ButtonAt(actions,"Windows 11 — obejście wymagań",18,96,300,delegate{ShowPage("Windows 11 Bypass");});
            ButtonAt(actions,"Importuj sterowniki z folderu INF",330,96,300,delegate{ImportDriversFromFolder();});
        }

        private void RunHardwareDiagnostic()
        {
            try {
                StringBuilder report=new StringBuilder();
                report.AppendLine("KOMPUTEROWE CENTRUM SERWISU - RAPORT DIAGNOSTYCZNY");
                report.AppendLine("Data: "+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                report.AppendLine("System: "+GetOsCaption());
                report.AppendLine("Wydanie/build: "+GetBuild());
                report.AppendLine("Architektura: "+GetArchitecture());
                report.AppendLine("Komputer: "+Environment.MachineName);
                using(ManagementObjectSearcher q=new ManagementObjectSearcher("SELECT Name,NumberOfCores,NumberOfLogicalProcessors,MaxClockSpeed FROM Win32_Processor")) {
                    foreach(ManagementObject o in q.Get()) report.AppendLine("CPU: "+Convert.ToString(o["Name"])+" | rdzenie: "+Convert.ToString(o["NumberOfCores"])+" | wątki: "+Convert.ToString(o["NumberOfLogicalProcessors"]));
                }
                using(ManagementObjectSearcher q=new ManagementObjectSearcher("SELECT Manufacturer,Model,TotalPhysicalMemory FROM Win32_ComputerSystem")) {
                    foreach(ManagementObject o in q.Get())report.AppendLine("Producent/model: "+Convert.ToString(o["Manufacturer"])+" "+Convert.ToString(o["Model"])+" | RAM: "+Math.Round(Convert.ToDouble(o["TotalPhysicalMemory"])/1073741824.0,1)+" GB");
                }
                using(ManagementObjectSearcher q=new ManagementObjectSearcher("SELECT Manufacturer, SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS")) {
                    foreach(ManagementObject o in q.Get())report.AppendLine("BIOS: "+Convert.ToString(o["Manufacturer"])+" | "+Convert.ToString(o["SMBIOSBIOSVersion"]));
                }
                string firmware="Nieznany";
                try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control")){object x=k==null?null:k.GetValue("PEFirmwareType");if(x!=null)firmware=Convert.ToInt32(x)==2?"UEFI":Convert.ToInt32(x)==1?"Legacy BIOS":"Nieznany";}}catch{}
                report.AppendLine("Firmware: "+firmware);
                string secure="Nieznany";
                try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\SecureBoot\State")){object x=k==null?null:k.GetValue("UEFISecureBootEnabled");if(x!=null)secure=Convert.ToInt32(x)==1?"Włączony":"Wyłączony";}}catch{}
                report.AppendLine("Secure Boot: "+secure);
                string tpm="Nie wykryto / brak dostępu";
                try {using(ManagementObjectSearcher q=new ManagementObjectSearcher(@"root\CIMV2\Security\MicrosoftTpm","SELECT IsEnabled_InitialValue,IsActivated_InitialValue,SpecVersion FROM Win32_Tpm")){foreach(ManagementObject o in q.Get())tpm="TPM: "+Convert.ToString(o["SpecVersion"])+" | enabled: "+Convert.ToString(o["IsEnabled_InitialValue"])+" | active: "+Convert.ToString(o["IsActivated_InitialValue"]);}}catch{}
                report.AppendLine(tpm);
                foreach(DriveInfo d in DriveInfo.GetDrives()) {
                    try {if(d.IsReady)report.AppendLine("Dysk "+d.Name+" | typ: "+d.DriveType+" | wolne: "+Math.Round(d.AvailableFreeSpace/1073741824.0,1)+" GB / razem: "+Math.Round(d.TotalSize/1073741824.0,1)+" GB");}catch{}
                }
                report.AppendLine();
                report.AppendLine("UWAGA: to raport wstępny. Ostateczna zgodność wymaga sprawdzenia listy procesorów Microsoft i Windows Setup.");
                string path=Path.Combine(dataRoot,"Raport_sprzetu_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt");
                File.WriteAllText(path,report.ToString(),Encoding.UTF8);
                AppendLog("Wygenerowano raport diagnostyczny: "+path);
                MessageBox.Show(report.ToString()+"\n\nZapisano: "+path,"Diagnostyka komputera",MessageBoxButtons.OK,MessageBoxIcon.Information);
            } catch(Exception ex){MessageBox.Show("Diagnostyka nie powiodła się: "+ex.Message);AppendLog("Błąd diagnostyki: "+ex.Message);}
        }


        private void BuildWin11BypassPage()
        {
            if(FindPage("Windows 11 Bypass")!=null)return;
            Panel p=NewPage("Windows 11 Bypass","Windows 11 — obejście wymagań");
            Panel overview=Card(p,"CENTRUM ZGODNOŚCI WINDOWS 11",10,8,950,125);
            LabelAt(overview,"Wykryj blokady sprzętowe i wybierz właściwą metodę. Moduł rozdziela aktualizację z Windows 10 od instalacji z USB.",18,46,900,38);
            LabelAt(overview,"MOSETUP: upgrade z Win10 przy TPM 1.2+; LABCONFIG: instalator USB / czysta instalacja.",18,82,900,28);

            Panel diag=Card(p,"1. WYKRYJ BLOKADY SPRZĘTOWE",10,145,950,145);
            ButtonAt(diag,"SKANUJ WYMAGANIA W11",18,48,235,delegate{RefreshWin11Requirements();});
            ButtonAt(diag,"Specyfikacja Microsoft",270,48,220,delegate{OpenUrl("https://www.microsoft.com/pl-pl/windows/windows-11-specifications");});
            ButtonAt(diag,"Lista obsługiwanych CPU",505,48,220,delegate{OpenUrl("https://learn.microsoft.com/windows-hardware/design/minimum/supported/windows-11-supported-processors");});
            ButtonAt(diag,"PC Health Check",740,48,175,delegate{OpenUrl("https://aka.ms/GetPCHealthCheckApp");});
            LabelAt(diag,"CPU, RAM, rozmiar dysku, TPM, UEFI, Secure Boot i architektura. Lista zatwierdzonych procesorów oraz pełna zgodność GPU/WDDM wymagają weryfikacji Microsoft.",18,96,900,35);

            Panel methods=Card(p,"2. WYBIERZ SPOSÓB OBEJŚCIA",10,305,950,175);
            LabelAt(methods,"Metoda",18,48,70,24);
            win11BypassMethodBox=ComboAt(methods,new string[]{
                "A — Windows 10 → Windows 11 (MoSetup / próba zachowania aplikacji)",
                "B — USB / czysta instalacja (LabConfig / bez zachowania programów)"
            },95,44,815);
            ButtonAt(methods,"ZASTOSUJ WYBRANĄ METODĘ",18,92,300,delegate{RunSelectedWin11Bypass();});
            ButtonAt(methods,"COFNIJ ZMIANĘ MOSETUP",330,92,250,delegate{UndoMoSetupBypass();});
            ButtonAt(methods,"Instrukcja TPM / Secure Boot",592,92,318,delegate{ShowFirmwareGuide();});
            LabelAt(methods,"Tryb A wymaga pełnej kopii i Windows 10. Tryb B przygotowuje plik do instalatora USB i jest przeznaczony do czystej instalacji.",18,137,900,30);

            Panel report=Card(p,"3. RAPORT WYMAGAŃ / WYNIK SKANU",10,495,950,300);
            win11BypassReportBox=new TextBox();
            win11BypassReportBox.Multiline=true;win11BypassReportBox.ReadOnly=true;win11BypassReportBox.ScrollBars=ScrollBars.Vertical;
            win11BypassReportBox.WordWrap=true;win11BypassReportBox.Font=new Font("Consolas",8.5F);
            win11BypassReportBox.BackColor=Color.FromArgb(7,13,23);win11BypassReportBox.ForeColor=Color.FromArgb(200,235,220);
            win11BypassReportBox.Location=new Point(18,45);win11BypassReportBox.Size=new Size(895,230);report.Controls.Add(win11BypassReportBox);
            RefreshWin11Requirements();
        }

        private void RunSelectedWin11Bypass()
        {
            if(win11BypassMethodBox==null)return;
            if(win11BypassMethodBox.SelectedIndex==0)ApplyMoSetupBypass();
            else CreateLabConfigToUsb();
        }

        private string ReadFirmwareType()
        {
            try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control")) {
                object v=k==null?null:k.GetValue("PEFirmwareType");
                if(v!=null){int n=Convert.ToInt32(v);if(n==2)return "UEFI";if(n==1)return "Legacy BIOS";}
            }} catch {}
            return "Nieznany";
        }
        private string ReadSecureBoot()
        {
            try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\SecureBoot\State")) {
                object v=k==null?null:k.GetValue("UEFISecureBootEnabled");
                if(v!=null)return Convert.ToInt32(v)==1?"Włączony":"Wyłączony";
            }} catch {}
            return "Nieznany / niedostępny";
        }
        private string ReadTpmSpec()
        {
            try {using(ManagementObjectSearcher q=new ManagementObjectSearcher(@"root\CIMV2\Security\MicrosoftTpm","SELECT SpecVersion,IsEnabled_InitialValue,IsActivated_InitialValue FROM Win32_Tpm")) {
                foreach(ManagementObject o in q.Get())return "TPM "+Convert.ToString(o["SpecVersion"])+"; enabled="+Convert.ToString(o["IsEnabled_InitialValue"])+"; active="+Convert.ToString(o["IsActivated_InitialValue"]);
            }} catch {}
            return "Nie wykryto TPM przez WMI";
        }
        private bool HasTpmAtLeast12(string report)
        {
            return !String.IsNullOrEmpty(report) && (report.IndexOf("1.2",StringComparison.OrdinalIgnoreCase)>=0 || report.IndexOf("2.0",StringComparison.OrdinalIgnoreCase)>=0);
        }
        private void AddRequirement(StringBuilder b,ref int pass,ref int fail,ref int unknown,string name,bool ok,bool known)
        {
            if(!known){unknown++;b.AppendLine("[NIEZNANE] "+name);}
            else if(ok){pass++;b.AppendLine("[OK] "+name);}
            else{fail++;b.AppendLine("[BRAK] "+name);}
        }
        private void RefreshWin11Requirements()
        {
            if(win11BypassReportBox==null)return;
            StringBuilder b=new StringBuilder();int pass=0,fail=0,unknown=0;
            b.AppendLine("KOMPUTEROWE CENTRUM SERWISU — KONTROLA WYMAGAŃ WINDOWS 11");
            b.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+" | "+Environment.MachineName);
            b.AppendLine("System: "+GetOsCaption()+" | build: "+GetBuild()+" | arch: "+GetArchitecture());
            string cpu="Nieznany";int cores=0,mhz=0;
            try {using(ManagementObjectSearcher q=new ManagementObjectSearcher("SELECT Name,NumberOfCores,MaxClockSpeed FROM Win32_Processor")) {
                foreach(ManagementObject o in q.Get()){cpu=Convert.ToString(o["Name"]);cores+=Convert.ToInt32(o["NumberOfCores"]);mhz=Math.Max(mhz,Convert.ToInt32(o["MaxClockSpeed"]));}
            }} catch {}
            double ram=0;try {using(ManagementObjectSearcher q=new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem")) {foreach(ManagementObject o in q.Get())ram=Convert.ToDouble(o["TotalPhysicalMemory"])/1073741824.0;}}catch{}
            double total=0,free=0;try {DriveInfo d=new DriveInfo(Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)));if(d.IsReady){total=d.TotalSize/1073741824.0;free=d.AvailableFreeSpace/1073741824.0;}}catch{}
            string firmware=ReadFirmwareType(),secure=ReadSecureBoot(),tpm=ReadTpmSpec(),arch=GetArchitecture();
            b.AppendLine();
            AddRequirement(b,ref pass,ref fail,ref unknown,"CPU: "+cpu+"; rdzenie="+cores+"; max="+mhz+" MHz",cores>=2&&mhz>=1000,cores>0&&mhz>0);
            AddRequirement(b,ref pass,ref fail,ref unknown,"RAM: "+Math.Round(ram,1)+" GB",ram>=4.0,ram>0);
            AddRequirement(b,ref pass,ref fail,ref unknown,"Dysk systemowy: "+Math.Round(total,1)+" GB total; "+Math.Round(free,1)+" GB wolne",total>=64,total>0);
            AddRequirement(b,ref pass,ref fail,ref unknown,"Firmware: "+firmware,firmware=="UEFI",firmware!="Nieznany");
            AddRequirement(b,ref pass,ref fail,ref unknown,"Secure Boot: "+secure,secure=="Włączony",secure!="Nieznany / niedostępny");
            bool tpm20=tpm.IndexOf("2.0",StringComparison.OrdinalIgnoreCase)>=0;
            AddRequirement(b,ref pass,ref fail,ref unknown,tpm,tpm20,tpm.IndexOf("Nie wykryto TPM",StringComparison.OrdinalIgnoreCase)<0);
            bool archOk=arch.IndexOf("64",StringComparison.OrdinalIgnoreCase)>=0||arch.IndexOf("ARM64",StringComparison.OrdinalIgnoreCase)>=0;
            AddRequirement(b,ref pass,ref fail,ref unknown,"Architektura: "+arch,archOk,!String.IsNullOrEmpty(arch));
            b.AppendLine();
            b.AppendLine("CPU NA LIŚCIE MICROSOFT: sprawdź ręcznie linkiem powyżej — sama nazwa procesora nie potwierdza kwalifikacji.");
            b.AppendLine("GPU / DirectX 12 / WDDM 2.0: sprawdź DXDIAG i sterownik producenta.");
            b.AppendLine("WYNIK: OK="+pass+" | BRAK="+fail+" | NIEZNANE="+unknown);
            b.AppendLine("MoSetup: aktualizacja z Windows 10; wymagany TPM 1.2+; nie omija braku TPM, Secure Boot ani wszystkich blokad.");
            b.AppendLine("LabConfig: instalator USB; może pominąć część kontroli wstępnych, ale to nie zachowuje zainstalowanych programów i nie gwarantuje startu na bardzo starym CPU.");
            b.AppendLine("Instalacja na nieobsługiwanym sprzęcie nie jest wspierana przez Microsoft; aktualizacje nie są gwarantowane.");
            win11BypassReportBox.Text=b.ToString();
            string path=Path.Combine(dataRoot,"Windows11_Requirements_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt");
            File.WriteAllText(path,b.ToString(),Encoding.UTF8);
            AppendLog("Raport Windows 11: "+path+" | OK="+pass+" BRAK="+fail+" NIEZNANE="+unknown);
        }

        private void ApplyMoSetupBypass()
        {
            if(GetFamily()!="10"){MessageBox.Show("MoSetup dotyczy aktualizacji z Windows 10 do Windows 11.");return;}
            if(!HasVerifiedBackup()){MessageBox.Show("Najpierw wykonaj pełną, zweryfikowaną kopię danych i obrazu systemu.");ShowPage("Kopia zapasowa");return;}
            if(!HasTpmAtLeast12(ReadTpmSpec())){MessageBox.Show("MoSetup wymaga co najmniej TPM 1.2. Nie wykryto takiego TPM; ta metoda nie jest obejściem całkowitego braku TPM.");return;}
            if(!IsAdmin()){MessageBox.Show("Uruchom program jako administrator.");return;}
            if(MessageBox.Show("Ustawię AllowUpgradesWithUnsupportedTPMOrCPU=1 dla aktualizacji z Windows 10. Wymagany jest co najmniej TPM 1.2. To nie omija wszystkich blokad i nie zapewnia wsparcia ani aktualizacji. Kontynuować?","MOSETUP — OBEJŚCIE EKSPERYMENTALNE",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            try {
                string snapshot=Path.Combine(dataRoot,"MoSetup_SNAPSHOT_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt");
                bool keyExists=false,valueExists=false;object old=null;RegistryValueKind kind=RegistryValueKind.DWord;
                using(RegistryKey parent=Registry.LocalMachine.OpenSubKey(@"SYSTEM\Setup",false)) {
                    if(parent!=null)using(RegistryKey k=parent.OpenSubKey("MoSetup",false)) {
                        if(k!=null){keyExists=true;old=k.GetValue("AllowUpgradesWithUnsupportedTPMOrCPU",null);valueExists=old!=null;if(valueExists)kind=k.GetValueKind("AllowUpgradesWithUnsupportedTPMOrCPU");}
                    }
                }
                string data="KeyExisted="+keyExists+"\r\nValueExisted="+valueExists+"\r\nValue="+(old==null?"":Convert.ToString(old))+"\r\nKind="+kind.ToString()+"\r\n";
                File.WriteAllText(snapshot,data,Encoding.UTF8);
                using(RegistryKey k=Registry.LocalMachine.CreateSubKey(@"SYSTEM\Setup\MoSetup"))k.SetValue("AllowUpgradesWithUnsupportedTPMOrCPU",1,RegistryValueKind.DWord);
                InvalidateScan();
                AppendLog("Zastosowano MoSetup. Snapshot: "+snapshot);
                MessageBox.Show("MoSetup przygotowane. Wróć do Migracja Windows, wybierz ISO Windows 11 i wykonaj ponowny skan. Jeśli skan nie przejdzie, program nie wymusi instalacji.","MoSetup gotowe");
            } catch(Exception ex){AppendLog("Błąd MoSetup: "+ex.Message);MessageBox.Show(ex.Message);}
        }

        private void UndoMoSetupBypass()
        {
            if(!IsAdmin()){MessageBox.Show("Uruchom program jako administrator.");return;}
            string[] files=Directory.GetFiles(dataRoot,"MoSetup_SNAPSHOT_*.txt");
            if(files.Length==0){MessageBox.Show("Brak migawki MoSetup do cofnięcia.");return;}
            Array.Sort(files,StringComparer.OrdinalIgnoreCase);string file=files[files.Length-1];
            if(MessageBox.Show("Przywrócić poprzednią wartość z pliku:\n"+file+"?","Cofnij MoSetup",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            try {
                bool had=false;string value="";string kind="DWord";
                foreach(string line in File.ReadAllLines(file)){if(line.StartsWith("ValueExisted="))had=Convert.ToBoolean(line.Substring(13));else if(line.StartsWith("Value="))value=line.Substring(6);else if(line.StartsWith("Kind="))kind=line.Substring(5);}
                using(RegistryKey k=Registry.LocalMachine.CreateSubKey(@"SYSTEM\Setup\MoSetup")) {
                    if(had){RegistryValueKind vk=RegistryValueKind.DWord;try{vk=(RegistryValueKind)Enum.Parse(typeof(RegistryValueKind),kind,true);}catch{};object val=value;if(vk==RegistryValueKind.DWord){int n=0;Int32.TryParse(value,out n);val=n;}k.SetValue("AllowUpgradesWithUnsupportedTPMOrCPU",val,vk);}
                    else k.DeleteValue("AllowUpgradesWithUnsupportedTPMOrCPU",false);
                }
                InvalidateScan();AppendLog("Cofnięto MoSetup z: "+file);MessageBox.Show("Przywrócono poprzednią wartość MoSetup.");
            } catch(Exception ex){MessageBox.Show("Nie udało się cofnąć: "+ex.Message);}
        }

        private void CreateLabConfigToUsb()
        {
            if(MessageBox.Show(
                "OBEJŚCIE WINDOWS 11 — INSTALACJA Z USB\r\n\r\n" +
                "Ta operacja przygotowuje ustawienia pomijające część kontroli instalatora. Nie gwarantuje uruchomienia Windows 11 ani działania sterowników. Czysta instalacja może usunąć aplikacje, ustawienia i dane z wybranej partycji.\r\n\r\n" +
                "Wykonuj ją na własną odpowiedzialność i wyłącznie po sprawdzeniu kopii całego dysku.\r\n\r\nCzy świadomie kontynuujesz?",
                "Ostrzeżenie — własna odpowiedzialność", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if(!HasVerifiedBackup()){MessageBox.Show("Najpierw wykonaj pełny, zweryfikowany backup. Instalacja z USB może usunąć programy i ustawienia.");ShowPage("Kopia zapasowa");return;}
            FolderBrowserDialog d=new FolderBrowserDialog();d.Description="Wybierz katalog główny pendrive Windows 11.";
            if(d.ShowDialog()!=DialogResult.OK)return;
            string folder=d.SelectedPath;
            if(!File.Exists(Path.Combine(folder,"setup.exe"))&&!Directory.Exists(Path.Combine(folder,"sources"))) {
                if(MessageBox.Show("Folder nie wygląda na katalog główny instalacyjnego USB. Zapisać plik mimo to?","Niepotwierdzony nośnik",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            }
            string reg="Windows Registry Editor Version 5.00\r\n\r\n[HKEY_LOCAL_MACHINE\\SYSTEM\\Setup\\LabConfig]\r\n"+
                "\"BypassTPMCheck\"=dword:00000001\r\n"+
                "\"BypassSecureBootCheck\"=dword:00000001\r\n"+
                "\"BypassRAMCheck\"=dword:00000001\r\n"+
                "\"BypassCPUCheck\"=dword:00000001\r\n";
            string path=Path.Combine(folder,"LabConfig.reg");
            File.WriteAllText(path,reg,Encoding.Unicode);
            string guide=Path.Combine(folder,"LabConfig_INSTRUKCJA.txt");
            File.WriteAllText(guide,"WINDOWS 11 LABCONFIG — TRYB EKSPERYMENTALNY\r\n\r\n"+
                "1. Ta metoda jest do użycia z instalatora USB, nie jest aktualizacją zachowującą wszystkie programy.\r\n"+
                "2. Uruchom komputer z USB. Na ekranie instalatora naciśnij Shift+F10.\r\n"+
                "3. Wpisz regedit → Plik → Importuj → wybierz LabConfig.reg z pendrive (sprawdź literę dysku).\r\n"+
                "4. Wróć do instalatora. Metoda nie omija wszystkich blokad ani wymagań instrukcji CPU.\r\n\r\n"+
                "Czysta instalacja może usunąć programy, ustawienia i dane na partycji docelowej. Pełna kopia jest obowiązkowa. Microsoft nie gwarantuje wsparcia ani aktualizacji dla nieobsługiwanego sprzętu.\r\n",Encoding.UTF8);
            AppendLog("Zapisano LabConfig.reg na USB: "+path);
            MessageBox.Show("Zapisano LabConfig.reg i instrukcję na wskazanym nośniku. To metoda instalacji z USB — nie zachowuje wszystkich programów i ustawień.","LabConfig gotowe",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }

        private void ShowFirmwareGuide()
        {
            MessageBox.Show("Jeżeli TPM jest wykryty, ale wyłączony, sprawdź w UEFI opcję Intel PTT lub AMD fTPM. Secure Boot wymaga trybu UEFI; przed zmianą trybu Legacy/UEFI sprawdź GPT/MBR i wykonaj kopię. Program nie przełącza BIOS/UEFI automatycznie.","TPM / Secure Boot — instrukcja",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void BuildModesPage()
        {
            if(FindPage("Tryby i kanały")!=null)return;
            Panel p=NewPage("Tryby i kanały","Tryby i kanały");
            Panel app=Card(p,"Kanał aktualizacji programu",10,8,950,140);
            ComboBox c=ComboAt(app,new string[]{"Stable / wersja normalna","Beta / wersja testowa"},18,48,300);
            if(c.Items.Contains(savedProgramChannel))c.SelectedItem=savedProgramChannel;
            c.SelectedIndexChanged+=delegate{savedProgramChannel=c.Text;SaveConfig();};
            LabelAt(app,"Wybór kanału Stable/Beta jest zapisywany. Automatyczny updater aplikacji wymaga serwera publikacji i manifestu; w tej wersji to preferencja, nie aktywny updater.",340,48,570,52);
            Panel win=Card(p,"Kanał systemu Windows / Insider",10,165,950,175);
            ComboBox w=ComboAt(win,new string[]{"Stable / normalny","Release Preview","Beta","Experimental (dawniej Dev / Canary)","Dev (etykieta historyczna)","Canary (etykieta historyczna)"},18,48,390);
            if(w.Items.Contains(savedWindowsChannel))w.SelectedItem=savedWindowsChannel;
            w.SelectedIndexChanged+=delegate{savedWindowsChannel=w.Text;SaveConfig();};
            LabelAt(win,"Dostępność kanałów Insider zależy od rejestracji urządzenia, konta Microsoft, wybranej kompilacji i polityk organizacji.",430,48,480,50);
            ButtonAt(win,"Otwórz program Windows Insider",18,100,280,delegate{OpenUrl("https://www.microsoft.com/windowsinsider");});
            Panel safety=Card(p,"Zasady bezpieczeństwa",10,360,950,130);
            LabelAt(safety,"Program nie wykonuje automatycznego downgrade, nie kasuje danych i nie omija aktywacji. Tryb Keep All blokuje migracje, których instalator nie potrafi przeprowadzić z zachowaniem aplikacji i ustawień.",18,48,900,55);
        }

        private void ShowMigrationRoute()
        {
            string source=GetFamily();
            string target=targetBox==null?"11":targetBox.Text.Replace("Windows ","");
            string route="";
            if(source=="XP")route="XP → Windows 7: wymaga czystej/niestandardowej instalacji. Nie można zachować wszystkich programów. XP → Windows 10/11: brak obsługiwanej ścieżki Keep All.";
            else if(source=="Vista")route="Vista → nowszy Windows: brak bezpiecznej trasy zachowującej wszystkie aplikacje. Wymagana kopia i osobna instalacja.";
            else if(source=="7")route=target=="10"?"Windows 7 SP1 → Windows 10: skan zgodności, zgodna edycja/język/architektura. Zachowanie aplikacji musi potwierdzić Setup.":"Windows 7 → Windows 11: bezpośrednia trasa Keep All zablokowana; rozważ etap przez Windows 10, jeśli zgodny.";
            else if(source=="8")route="Windows 8 → Windows 8.1 Update, dopiero potem ocena dalszej migracji.";
            else if(source=="8.1")route=target=="10"?"Windows 8.1 → Windows 10: skan zgodności i potwierdzenie opcji zachowania aplikacji.":"Windows 8.1 → Windows 11 bezpośrednio zablokowane; rozważ etap przez Windows 10, jeśli zgodny.";
            else if(source=="10")route=target=="11"?"Windows 10 → Windows 11: aktualizacja w miejscu tylko po pozytywnym skanie, zgodności sprzętu i opcji zachowania aplikacji.":"Wybrano downgrade lub inny cel — tryb Keep All blokuje operację.";
            else if(source=="11")route=target=="11"?"Windows 11 → nowsze wydanie: sprawdź kanał, kompilację i dostępność aktualizacji w Windows Setup.":"Downgrade Windows 11 → starszy system nie jest aktualizacją Keep All.";
            MessageBox.Show("System źródłowy: "+GetOsCaption()+"\nCel: Windows "+target+"\n\n"+route+"\n\nWykonaj pełną kopię systemu przed dalszymi krokami.","Plan migracji",MessageBoxButtons.OK,MessageBoxIcon.Information);
            AppendLog("Wyświetlono plan migracji: "+source+" -> "+target);
        }

        private void ExportDrivers()
        {
            if(GetFamily()!="10" && GetFamily()!="11") {
                MessageBox.Show("Eksport sterowników przez pnputil jest dostępny w tym module dla Windows 10/11. Na starszym Windows użyj narzędzia producenta lub dedykowanego rozwiązania.","Ograniczenie wersji Windows");return;
            }
            string folder=Path.Combine(dataRoot,"Drivers_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));Directory.CreateDirectory(folder);
            string log=Path.Combine(folder,"export.log");
            int code=RunExternal("pnputil.exe","/export-driver * \""+folder+"\"",log);
            AppendLog("Eksport sterowników — kod "+code+", folder: "+folder);
            MessageBox.Show("Kod eksportu: "+code+"\nFolder: "+folder,"Eksport sterowników");
        }

        private void ResetWindowsUpdate()
        {
            if(GetFamily()!="10" && GetFamily()!="11") {
                MessageBox.Show("Reset Windows Update z tego modułu jest przeznaczony dla Windows 10/11.","Ograniczenie systemu");return;
            }
            if(MessageBox.Show("Zatrzymam usługi Windows Update i zmienię nazwę folderów SoftwareDistribution oraz catroot2 na kopie .old. Nie usuwam ich. Kontynuować?","Reset komponentów Windows Update",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            string cmd="net stop wuauserv & net stop bits & net stop cryptsvc & if exist %windir%\\SoftwareDistribution ren %windir%\\SoftwareDistribution SoftwareDistribution.old & if exist %windir%\\System32\\catroot2 ren %windir%\\System32\\catroot2 catroot2.old & net start cryptsvc & net start bits & net start wuauserv";
            try {ProcessStartInfo pi=new ProcessStartInfo("cmd.exe","/k "+cmd);pi.UseShellExecute=true;pi.Verb="runas";Process.Start(pi);AppendLog("Uruchomiono reset komponentów Windows Update.");}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }

        private void CreateRestorePoint()
        {
            if(MessageBox.Show("Utworzyć punkt przywracania przed zmianami? Dostępność zależy od włączonej Ochrony systemu.","Punkt przywracania",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            string ps="Checkpoint-Computer -Description 'NaprawaPC przed aktualizacją Windows' -RestorePointType MODIFY_SETTINGS";
            try {ProcessStartInfo pi=new ProcessStartInfo("powershell.exe","-NoProfile -ExecutionPolicy Bypass -Command \""+ps+"\"");pi.UseShellExecute=true;pi.Verb="runas";Process.Start(pi);AppendLog("Uruchomiono tworzenie punktu przywracania.");}
            catch(Exception ex){MessageBox.Show("Nie udało się utworzyć punktu przywracania: "+ex.Message);}
        }

        private void ApplyInterfaceStyle()
        {
            if(sidebar==null || header==null || content==null)return;
            currentInterfaceStyle=NormalizeInterfaceStyle(currentInterfaceStyle);
            if(currentInterfaceStyle=="FUTURYSTYCZNY")
            {
                sidebar.Width=250;header.Height=120;sidebar.BackColor=Color.FromArgb(7,12,28);header.BackColor=Color.FromArgb(8,13,31);content.BackColor=Color.FromArgb(4,8,19);
                if(navFlow!=null)navFlow.Padding=new Padding(8,12,8,18);
            }
            else if(currentInterfaceStyle=="SZKLANY")
            {
                sidebar.Width=292;header.Height=126;sidebar.BackColor=Color.FromArgb(25,37,52);header.BackColor=Color.FromArgb(24,36,51);content.BackColor=Color.FromArgb(12,20,31);
                if(navFlow!=null)navFlow.Padding=new Padding(12,12,12,18);
            }
            else
            {
                sidebar.Width=276;header.Height=116;sidebar.BackColor=Color.FromArgb(15,24,37);header.BackColor=Color.FromArgb(17,26,39);content.BackColor=Color.FromArgb(7,12,21);
                if(navFlow!=null)navFlow.Padding=new Padding(10,10,10,18);
            }
            foreach(Button b in navButtons)
            {
                b.Height=currentInterfaceStyle=="SZKLANY"?48:currentInterfaceStyle=="FUTURYSTYCZNY"?42:45;
                b.Font=currentInterfaceStyle=="FUTURYSTYCZNY"?new Font("Segoe UI",9.0F,FontStyle.Bold):currentInterfaceStyle=="SZKLANY"?new Font("Segoe UI",9.4F,FontStyle.Regular):new Font("Segoe UI",9.2F,FontStyle.Regular);
            }
            ApplyInterfaceStyleRecursive(this);UpdateNavigationWidths();
            if(interfaceStyleBox!=null && interfaceStyleBox.SelectedItem==null)interfaceStyleBox.SelectedItem=currentInterfaceStyle;
            if(headerClockLabel!=null)headerClockLabel.Font=currentInterfaceStyle=="FUTURYSTYCZNY"?new Font("Segoe UI",15F,FontStyle.Bold):new Font("Segoe UI",13F,FontStyle.Bold);
            if(pageTitle!=null)pageTitle.Font=new Font("Segoe UI",currentInterfaceStyle=="SZKLANY"?9.8F:9.2F,FontStyle.Bold);
            // Force every custom-painted surface to redraw after a style switch; this prevents stale/ghosted frames.
            header.Invalidate(true);sidebar.Invalidate(true);content.Invalidate(true);Invalidate(true);PerformLayout();UpdateNavState();
        }

        private void ApplyInterfaceStyleRecursive(Control parent)
        {
            if(parent==null)return;
            foreach(Control c in parent.Controls)
            {
                NeonCardPanel card=c as NeonCardPanel;
                if(card!=null){card.InterfaceStyle=currentInterfaceStyle;card.Invalidate(true);}
                PremiumButton premium=c as PremiumButton;
                if(premium!=null){premium.InterfaceStyle=currentInterfaceStyle;premium.Invalidate();}
                Button nav=c as Button;
                if(nav!=null && navButtons.Contains(nav))
                {
                    if(currentInterfaceStyle=="SZKLANY")
                    {
                        nav.BackColor=Color.FromArgb(21,35,53);nav.FlatAppearance.BorderSize=1;
                        nav.FlatAppearance.BorderColor=Color.FromArgb(55,120,155);
                    }
                    else if(currentInterfaceStyle=="FUTURYSTYCZNY")
                    {
                        nav.BackColor=Color.FromArgb(5,12,31);nav.FlatAppearance.BorderSize=1;
                        nav.FlatAppearance.BorderColor=Color.FromArgb(45,84,170);
                    }
                    else
                    {
                        nav.BackColor=Color.FromArgb(6,22,39);nav.FlatAppearance.BorderSize=0;
                    }
                    nav.Invalidate();
                }
                if(c.HasChildren)ApplyInterfaceStyleRecursive(c);
            }
        }

        private void ApplyTheme()
        {
            Theme t=GetCurrentTheme();if(t==null)return;
            BackColor=t.Back;
            if(sidebar!=null)
            {
                sidebar.BackColor=currentInterfaceStyle=="SZKLANY"?Color.FromArgb(29,44,61):currentInterfaceStyle=="FUTURYSTYCZNY"?Color.FromArgb(7,12,28):Color.FromArgb(15,24,37);
                sidebar.Invalidate();
            }
            if(header!=null)
            {
                header.BackColor=currentInterfaceStyle=="SZKLANY"?Color.FromArgb(32,47,65):currentInterfaceStyle=="FUTURYSTYCZNY"?Color.FromArgb(8,13,31):Color.FromArgb(17,26,39);
                header.Invalidate();
            }
            if(content!=null)content.BackColor=t.Back;
            ApplyThemeRecursive(this,t);
            if(pageTitle!=null)pageTitle.ForeColor=Color.FromArgb(112,235,255);
            if(topStatusLabel!=null && !String.IsNullOrEmpty(topStatusLabel.Text))
                topStatusLabel.ForeColor=topStatusLabel.Text.IndexOf("BRAK",StringComparison.OrdinalIgnoreCase)>=0?Color.FromArgb(255,190,82):Color.FromArgb(61,232,166);
            UpdateNavState();
        }

        private void StyleModernComboBox(ComboBox cb,Theme t)
        {
            if(cb==null)return;
            cb.BackColor=Color.FromArgb(22,33,47);cb.ForeColor=Color.FromArgb(231,239,245);cb.FlatStyle=FlatStyle.Flat;
            if(!styledComboBoxes.Contains(cb))
            {
                styledComboBoxes.Add(cb);cb.DrawMode=DrawMode.OwnerDrawFixed;cb.ItemHeight=22;
                cb.DrawItem+=delegate(object sender,DrawItemEventArgs e){
                    ComboBox box=sender as ComboBox;if(box==null)return;
                    bool selected=(e.State&DrawItemState.Selected)==DrawItemState.Selected;
                    Theme activeTheme=GetCurrentTheme();
                    Color back=selected?(activeTheme==null?Color.FromArgb(42,75,94):activeTheme.Accent):Color.FromArgb(18,31,46);
                    Color fore=selected?Color.White:Color.FromArgb(226,236,243);
                    using(SolidBrush brush=new SolidBrush(back))e.Graphics.FillRectangle(brush,e.Bounds);
                    string display=e.Index>=0?Convert.ToString(box.Items[e.Index]):(box.SelectedIndex>=0?Convert.ToString(box.Items[box.SelectedIndex]):box.Text);
                    Rectangle textBounds=e.Bounds; if(e.Index<0)textBounds.Width=Math.Max(0,textBounds.Width-22);
                    TextRenderer.DrawText(e.Graphics,display,box.Font,textBounds,fore,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
                    if(e.Index<0){int cx=e.Bounds.Right-12,cy=e.Bounds.Top+e.Bounds.Height/2;using(SolidBrush arrow=new SolidBrush(fore)){Point[] tri=new Point[]{new Point(cx-4,cy-2),new Point(cx+4,cy-2),new Point(cx,cy+3)};e.Graphics.FillPolygon(arrow,tri);}}
                    e.DrawFocusRectangle();
                };
            }
        }

        private NeonCardPanel FindNearestCard(Control control)
        {
            Control current=control==null?null:control.Parent;
            while(current!=null)
            {
                NeonCardPanel card=current as NeonCardPanel;
                if(card!=null)return card;
                current=current.Parent;
            }
            return null;
        }

        private void ApplyThemeRecursive(Control parent,Theme t)
        {
            foreach(Control c in parent.Controls)
            {
                NeonCardPanel card=c as NeonCardPanel;
                if(card!=null){card.BackColor=parent.BackColor;card.SetColors(ControlPaint.Light(t.Panel,0.22F),t.Panel,t.Accent);card.Invalidate(true);}
                Panel genericPanel=c as Panel;
                if(genericPanel!=null && card==null && genericPanel!=sidebar && genericPanel!=header && genericPanel!=content)
                    genericPanel.BackColor=genericPanel.Dock==DockStyle.Fill?t.Back:Color.FromArgb(32,36,47);
                PremiumButton premium=c as PremiumButton;
                if(premium!=null){premium.AccentColor=t.Accent;premium.ForeColor=Color.White;premium.Invalidate();}
                Button b=c as Button;
                if(b!=null && !(b is PremiumButton) && !navButtons.Contains(b))
                {
                    b.ForeColor=Color.FromArgb(235,242,247);b.FlatStyle=FlatStyle.Flat;
                    if(currentInterfaceStyle=="FUTURYSTYCZNY")
                    {
                        b.BackColor=Color.FromArgb(9,19,37);b.FlatAppearance.BorderColor=Color.FromArgb(165,t.Accent);
                        b.FlatAppearance.BorderSize=1;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(24,48,78);
                        b.FlatAppearance.MouseDownBackColor=Color.FromArgb(32,73,108);
                    }
                    else if(currentInterfaceStyle=="SZKLANY")
                    {
                        b.BackColor=Color.FromArgb(38,54,70);b.FlatAppearance.BorderColor=Color.FromArgb(125,205,224,235);
                        b.FlatAppearance.BorderSize=1;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(54,75,94);
                        b.FlatAppearance.MouseDownBackColor=Color.FromArgb(62,90,108);
                    }
                    else
                    {
                        b.BackColor=Color.FromArgb(32,46,59);b.FlatAppearance.BorderColor=Color.FromArgb(78,111,129);
                        b.FlatAppearance.BorderSize=1;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(47,68,82);
                        b.FlatAppearance.MouseDownBackColor=Color.FromArgb(55,83,96);
                    }
                    b.Font=new Font("Segoe UI",Math.Max(8.6F,b.Font.Size),FontStyle.Bold);
                }
                TextBox tb=c as TextBox;
                if(tb!=null){tb.BackColor=Color.FromArgb(31,35,45);tb.ForeColor=t.Text;tb.BorderStyle=BorderStyle.FixedSingle;}
                RichTextBox rtb=c as RichTextBox;
                if(rtb!=null){rtb.BackColor=Color.FromArgb(31,35,45);rtb.ForeColor=t.Text;rtb.BorderStyle=BorderStyle.FixedSingle;}
                ComboBox cb=c as ComboBox;
                if(cb!=null)StyleModernComboBox(cb,t);
                ListBox lb=c as ListBox;
                if(lb!=null){lb.BackColor=Color.FromArgb(31,35,45);lb.ForeColor=t.Text;lb.BorderStyle=BorderStyle.FixedSingle;}
                ListView lv=c as ListView;
                if(lv!=null){lv.BackColor=Color.FromArgb(31,35,45);lv.ForeColor=t.Text;lv.BorderStyle=BorderStyle.FixedSingle;}
                DataGridView dgv=c as DataGridView;
                if(dgv!=null)
                {
                    dgv.BackgroundColor=Color.FromArgb(31,35,45);dgv.GridColor=Color.FromArgb(58,64,77);
                    dgv.EnableHeadersVisualStyles=false;dgv.DefaultCellStyle.BackColor=Color.FromArgb(5,23,40);
                    dgv.AlternatingRowsDefaultCellStyle.BackColor=t.Panel;
                    dgv.DefaultCellStyle.ForeColor=t.Text;dgv.DefaultCellStyle.SelectionBackColor=Color.FromArgb(0,94,143);
                    dgv.DefaultCellStyle.SelectionForeColor=Color.White;dgv.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(7,55,87);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;dgv.RowHeadersDefaultCellStyle.BackColor=Color.FromArgb(7,55,87);
                }
                CheckedListBox clb=c as CheckedListBox;
                if(clb!=null){clb.BackColor=Color.FromArgb(31,35,45);clb.ForeColor=t.Text;}
                CheckBox chk=c as CheckBox;
                if(chk!=null)
                {
                    NeonCardPanel parentCard=FindNearestCard(chk);
                    chk.UseVisualStyleBackColor=false;
                    chk.FlatStyle=FlatStyle.Flat;
                    chk.BackColor=parentCard==null?t.Back:parentCard.SurfaceColorAt(chk.Top+chk.Height/2);
                    chk.ForeColor=t.Text;
                    chk.Invalidate();
                }
                RadioButton rb=c as RadioButton;
                if(rb!=null)
                {
                    NeonCardPanel parentCard=FindNearestCard(rb);
                    rb.UseVisualStyleBackColor=false;
                    rb.FlatStyle=FlatStyle.Flat;
                    rb.BackColor=parentCard==null?t.Back:parentCard.SurfaceColorAt(rb.Top+rb.Height/2);
                    rb.ForeColor=t.Text;
                    rb.Invalidate();
                }
                GroupBox gb=c as GroupBox;
                if(gb!=null){gb.BackColor=c.Parent==null?t.Panel:c.Parent.BackColor;gb.ForeColor=Color.FromArgb(92,228,255);}
                DateTimePicker dtp=c as DateTimePicker;
                if(dtp!=null){dtp.CalendarForeColor=t.Text;dtp.CalendarMonthBackground=Color.FromArgb(31,35,45);dtp.CalendarTitleBackColor=Color.FromArgb(7,55,87);dtp.CalendarTitleForeColor=Color.White;}
                NumericUpDown nud=c as NumericUpDown;
                if(nud!=null){nud.BackColor=Color.FromArgb(31,35,45);nud.ForeColor=t.Text;}
                Label lab=c as Label;
                if(lab!=null && card==null && lab.Parent is NeonCardPanel) lab.BackColor=t.Panel;
                if(lab!=null && lab!=pageTitle && lab!=topStatusLabel)
                    lab.ForeColor=String.Equals(Convert.ToString(lab.Tag),"CardTitle",StringComparison.Ordinal)?t.Accent:t.Text;
                if(c.HasChildren)ApplyThemeRecursive(c,t);
            }
        }

        private bool ShowRiskDisclaimer()
        {
            string consentFile = Path.Combine(dataRoot, "Security", "risk-disclaimer-accepted.txt");
            try
            {
                if (File.Exists(consentFile)) return true;
            }
            catch {}

            string warning =
                "WAŻNE OSTRZEŻENIE — KOMPUTEROWE CENTRUM SERWISU • CENTRUM MIGRACJI I NAPRAW\r\n\r\n" +
                "Korzystasz z programu na własną odpowiedzialność. Program może wykonywać operacje administracyjne dotyczące Windows, rejestru, sterowników, rozruchu, partycji, kopii zapasowych i instalacji systemu.\r\n\r\n" +
                "Błędny wybór obrazu ISO, edycji, dysku, partycji, sterownika lub opcji instalacji może spowodować utratę danych, uszkodzenie systemu, brak możliwości uruchomienia komputera albo konieczność ponownej instalacji.\r\n\r\n" +
                "Obejścia wymagań Windows 11 są eksperymentalne. Nie gwarantują zgodności sprzętu, poprawnego działania, wsparcia Microsoft ani otrzymywania aktualizacji.\r\n\r\n" +
                "Wykonaj i sprawdź pełną kopię obrazu systemu na osobnym fizycznym nośniku. Przed operacjami na partycjach, BCD, rejestrze, sterownikach lub instalatorze sprawdź każdy wybór. W razie wątpliwości anuluj.\r\n\r\n" +
                "Program nie jest produktem Microsoft. W zakresie dopuszczalnym przez obowiązujące prawo autor nie odpowiada za utratę danych, uszkodzenie systemu, sprzętu ani skutki niewłaściwego użycia.\r\n\r\n" +
                "Czy zapoznałeś się z ostrzeżeniem i akceptujesz używanie programu na własną odpowiedzialność?";
            DialogResult answer = MessageBox.Show(warning, "Ostrzeżenie i akceptacja ryzyka",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return false;

            try
            {
                string dir = Path.GetDirectoryName(consentFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(consentFile,
                    "Accepted=" + DateTime.Now.ToString("o") + Environment.NewLine +
                    "Application=KOMPUTEROWE CENTRUM SERWISU - CENTRUM MIGRACJI I NAPRAW - FIX237" + Environment.NewLine,
                    Encoding.UTF8);
                AppendLog("Zaakceptowano ostrzeżenie o używaniu programu na własną odpowiedzialność.");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się zapisać potwierdzenia. Program zostanie zamknięty.\r\n\r\n" + ex.Message,
                    "Nie można zapisać akceptacji", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string GetOsCaption()
        {
            string product="";
            try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion")) {
                if(k!=null)product=Convert.ToString(k.GetValue("ProductName",""));
            }} catch {}
            Version v=Environment.OSVersion.Version;
            if(v.Major==10) {
                int build=GetBuildNumber();
                if(build>=22000)return "Windows 11";
                return String.IsNullOrEmpty(product)?"Windows 10":product;
            }
            if(!String.IsNullOrEmpty(product))return product;
            if(v.Major==5)return "Windows XP";
            if(v.Major==6 && v.Minor==0)return "Windows Vista";
            if(v.Major==6 && v.Minor==1)return "Windows 7";
            if(v.Major==6 && v.Minor==2)return "Windows 8";
            if(v.Major==6 && v.Minor==3)return "Windows 8.1";
            return "Nieznany Windows " + v.ToString();
        }
        private int GetBuildNumber()
        {
            try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion")) {
                if(k!=null){object o=k.GetValue("CurrentBuildNumber",k.GetValue("CurrentBuild","0"));int b;if(Int32.TryParse(Convert.ToString(o),out b))return b;}
            }} catch {}
            return 0;
        }
        private string GetBuild()
        {
            try {using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion")) {
                if(k!=null)return Convert.ToString(k.GetValue("DisplayVersion",k.GetValue("ReleaseId",GetBuildNumber().ToString())))+" / "+GetBuildNumber();
            }} catch {}
            return Environment.OSVersion.Version.ToString();
        }
        private string GetArchitecture()
        {
            string a=Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432");
            if(String.IsNullOrEmpty(a))a=Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE");
            return String.IsNullOrEmpty(a)? "Nieznana":a;
        }
        private string GetEditionId()
        {
            try{using(RegistryKey k=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion")){if(k!=null)return Convert.ToString(k.GetValue("EditionID","Unknown"));}}catch{}
            return "Unknown";
        }
        private string GetFamily()
        {
            Version v=Environment.OSVersion.Version;
            if(v.Major==5)return "XP";
            if(v.Major==6 && v.Minor==0)return "Vista";
            if(v.Major==6 && v.Minor==1)return "7";
            if(v.Major==6 && v.Minor==2)return "8";
            if(v.Major==6 && v.Minor==3)return "8.1";
            if(v.Major==10)return GetBuildNumber()>=22000?"11":"10";
            return "Unknown";
        }

        private bool IsAdmin()
        {
            try {
                System.Security.Principal.WindowsPrincipal p = new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent());
                return p.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            } catch { return false; }
        }

        private void LoadPersistentLog()
        {
            try{if(File.Exists(activityLogPath)){string[] lines=File.ReadAllLines(activityLogPath);int start=Math.Max(0,lines.Length-1500);for(int i=start;i<lines.Length;i++)logHistory.Add(lines[i]);}}catch{}
        }
        private void AppendLog(string text)
        {
            if(this.IsHandleCreated && this.InvokeRequired) {
                try { this.BeginInvoke(new Action<string>(AppendLog),text); } catch {}
                return;
            }
            string line="["+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"] "+text;
            logHistory.Add(line);
            try {
                if(File.Exists(activityLogPath) && new FileInfo(activityLogPath).Length>2097152) {
                    string old=activityLogPath+".old";if(File.Exists(old))File.Delete(old);File.Move(activityLogPath,old);
                }
                File.AppendAllText(activityLogPath,line+Environment.NewLine,Encoding.UTF8);
            } catch {}
            if(text!=null && (text.IndexOf("BŁĄD",StringComparison.OrdinalIgnoreCase)>=0 ||
                              text.IndexOf("ERROR",StringComparison.OrdinalIgnoreCase)>=0 ||
                              text.IndexOf("FAIL",StringComparison.OrdinalIgnoreCase)>=0))
                {operationError=text;RefreshOperationSummary();NotifyUser("ERROR","Wykryto błąd",text,false);}
            if(logBox==null || logBox.IsDisposed)return;
            logBox.AppendText(line+Environment.NewLine);
            logBox.SelectionStart=logBox.TextLength;
            logBox.ScrollToCaret();
        }
        private void SetBusy(bool busy,string status)
        {
            isBusy=busy;operationDetail=status??"";RefreshOperationSummary();
            if(backupButton!=null)backupButton.Enabled=!busy;
            UpdateRestoreControls();
            if(scanButton!=null)scanButton.Enabled=!busy;
            if(progress!=null)progress.Style=busy?ProgressBarStyle.Marquee:ProgressBarStyle.Blocks;
            if(backupStateLabel!=null)backupStateLabel.Text=status;
        }
        private string LastBackupSetting()
        {
            try {XmlDocument d;string error;if(TryLoadXmlDocument(configPath,out d,out error) && IsValidSettingsDocument(d,out error)){XmlNode n=d.SelectSingleNode("/Settings/LastManifest");if(n!=null)return n.InnerText;}}catch{}
            return "";
        }
        private bool IsKnownPageId(string id)
        {
            if(String.IsNullOrWhiteSpace(id))return false;
            string[] ids=new string[]{
                "Pulpit","Migracja","Kopia zapasowa","Przywracanie","Katalog Windows","Diagnostyka PC","Narzędzia","Tryby i kanały","Dziennik operacji","Windows 11 Bypass","Kreator USB","Raporty serwisowe","Sterowniki PRO","Naprawa Windows","Analiza BSOD","Aktualizator PRO","Monitor sprzętu","Zdrowie dysków","Kontrola integralności","Konfiguracja PRO","Raport przed migracją","Partycje i UEFI","Kontrola narzędzi","Plan migracji PRO","Obraz systemu PRO","Boot Manager PRO","Zgodność sterowników","Centrum zadań","Licencja Windows","Kopia rejestru","Naprawa sieci","Windows Update PRO","Dziennik zdarzeń","Naprawa offline","Radio online","Windows Performance","Application Migration","Security Center","Rollback Manager","Benchmark CPU RAM","NVMe SSD Doctor","PC Rescue Center","RAM Test PRO","Quality Control PRO","Powiadomienia PRO","Backup Scheduler PRO","AI Service Assistant","Driver Repository PRO","Wi-Fi Analyzer PRO","Windows File Recovery","App Compatibility Center","Migration Intelligence PRO","Backup Recovery ULTIMATE","Hardware Intelligence PRO","Windows Compatibility DB","Universal Boot Repair","Driver Download Center","Operation Recovery Center","Migracja PC PRO","Zdrowie PC","Porównanie PC","Spis programów"};
            foreach(string candidate in ids)if(String.Equals(candidate,id,StringComparison.OrdinalIgnoreCase))return true;
            return false;
        }

        private bool TryLoadXmlDocument(string path,out XmlDocument document,out string error)
        {
            document=null;error="";
            try
            {
                FileInfo info=new FileInfo(path);
                if(!info.Exists)throw new FileNotFoundException("Plik XML nie istnieje.",path);
                long maximumBytes=String.Equals(Path.GetFullPath(path),Path.GetFullPath(configPath),StringComparison.OrdinalIgnoreCase)?1024L*1024L:64L*1024L*1024L;
                if(info.Length>maximumBytes)throw new InvalidDataException("Plik XML przekracza bezpieczny limit "+(maximumBytes/(1024L*1024L))+" MB.");
                XmlReaderSettings settings=new XmlReaderSettings();
                settings.DtdProcessing=DtdProcessing.Prohibit;
                settings.XmlResolver=null;
                settings.MaxCharactersInDocument=maximumBytes;
                XmlDocument parsed=new XmlDocument();parsed.XmlResolver=null;
                using(XmlReader reader=XmlReader.Create(path,settings))parsed.Load(reader);
                if(parsed.DocumentElement==null)throw new InvalidDataException("Dokument XML nie ma elementu głównego.");
                document=parsed;return true;
            }
            catch(Exception ex){error=ex.GetBaseException().Message;return false;}
        }

        private bool IsValidSettingsDocument(XmlDocument document,out string error)
        {
            error="";
            if(document==null || document.DocumentElement==null || document.DocumentElement.Name!="Settings")
            {error="Nieprawidłowy element główny konfiguracji; oczekiwano Settings.";return false;}
            string[] allowed=new string[]{"ConfigSchemaVersion","DesignVersion","Theme","InterfaceStyle","ProgramChannel","WindowsChannel","Target","LastManifest","Edition","Architecture","Language","InstallMode","SelectedIso","Release","LastPage","RecentTools","PinnedTools","RestoreFolders","FoldedGroups","CpuWarning","GpuWarning","HotWarning","TilePoints","TileOrder","WindowWidth","WindowHeight","WindowX","WindowY","WindowMaximized","LastSavedUtc","CustomBackupRoots"};
            HashSet<string> encountered=new HashSet<string>(StringComparer.Ordinal);
            foreach(XmlNode child in document.DocumentElement.ChildNodes)
            {
                if(child.NodeType!=XmlNodeType.Element)continue;
                bool known=false;foreach(string key in allowed)if(child.Name==key){known=true;break;}
                if(!known){error="Nieznane pole konfiguracji: "+child.Name;return false;}
                if(!encountered.Add(child.Name)){error="Powtórzone pole konfiguracji: "+child.Name;return false;}
                if(child.InnerText!=null && child.InnerText.Length>8192){error="Wartość konfiguracji jest zbyt długa: "+child.Name;return false;}
                if(child.Name=="ConfigSchemaVersion" && child.InnerText!="1" && child.InnerText!="2"){error="Nieobsługiwana wersja schematu konfiguracji: "+child.InnerText;return false;}
                if(child.Name=="CustomBackupRoots")
                {
                    int count=0;foreach(XmlNode rootNode in child.ChildNodes)
                    {
                        if(rootNode.NodeType!=XmlNodeType.Element)continue;
                        if(rootNode.Name!="Root"){error="Nieznany element w CustomBackupRoots: "+rootNode.Name;return false;}
                        if(++count>40){error="Konfiguracja zawiera zbyt wiele dodatkowych folderów kopii.";return false;}
                        if(rootNode.InnerText.Length>1024){error="Ścieżka dodatkowego folderu jest zbyt długa.";return false;}
                    }
                }
            }
            return true;
        }

        private bool IsWellFormedXmlFile(string path)
        {
            XmlDocument parsed;string error;
            return TryLoadXmlDocument(path,out parsed,out error);
        }

        private bool FilesAreEqual(string first,string second)
        {
            try
            {
                FileInfo a=new FileInfo(first),b=new FileInfo(second);if(a.Length!=b.Length)return false;
                using(FileStream fa=File.OpenRead(first))using(FileStream fb=File.OpenRead(second))
                {
                    byte[] ba=new byte[65536],bb=new byte[65536];int ra,rb;
                    do{ra=fa.Read(ba,0,ba.Length);rb=fb.Read(bb,0,bb.Length);if(ra!=rb)return false;for(int i=0;i<ra;i++)if(ba[i]!=bb[i])return false;}while(ra>0);
                }
                return true;
            }
            catch{return false;}
        }

        private void TrimXmlBackups(string path,int keep)
        {
            if(keep<1)return;
            try
            {
                string directory=Path.GetDirectoryName(path);if(String.IsNullOrEmpty(directory)||!Directory.Exists(directory))return;
                string pattern=Path.GetFileName(path)+".backup_*.xml";
                List<string> files=new List<string>(Directory.GetFiles(directory,pattern));
                files.Sort(delegate(string a,string b){return File.GetLastWriteTimeUtc(b).CompareTo(File.GetLastWriteTimeUtc(a));});
                for(int i=keep;i<files.Count;i++)try{File.Delete(files[i]);}catch{}
            }
            catch{}
        }

        private bool SettingsAreEquivalentIgnoringTimestamp(string first,string second)
        {
            try
            {
                XmlDocument a;string errorA;XmlDocument b;string errorB;
                if(!TryLoadXmlDocument(first,out a,out errorA) || !IsValidSettingsDocument(a,out errorA))return false;
                if(!TryLoadXmlDocument(second,out b,out errorB) || !IsValidSettingsDocument(b,out errorB))return false;
                XmlNode aStamp=a.SelectSingleNode("/Settings/LastSavedUtc");if(aStamp!=null)aStamp.ParentNode.RemoveChild(aStamp);
                XmlNode bStamp=b.SelectSingleNode("/Settings/LastSavedUtc");if(bStamp!=null)bStamp.ParentNode.RemoveChild(bStamp);
                return String.Equals(a.DocumentElement.OuterXml,b.DocumentElement.OuterXml,StringComparison.Ordinal);
            }
            catch{return false;}
        }

        // All persistent XML is written to a sibling temporary file, validated, then atomically swapped.
        // A valid previous generation is retained before replacement; invalid originals are renamed, never silently discarded.
        private void SaveXmlSafely(XmlDocument document,string path,int keepBackups)
        {
            if(document==null || document.DocumentElement==null)throw new InvalidDataException("Nie można zapisać pustego dokumentu XML.");
            lock(xmlPersistenceLock)
            {
                string directory=Path.GetDirectoryName(path);
                if(String.IsNullOrEmpty(directory))throw new InvalidDataException("Brak folderu docelowego dla XML.");
                Directory.CreateDirectory(directory);
                string temporary=path+".tmp_"+Guid.NewGuid().ToString("N");
                try
                {
                    XmlWriterSettings writerSettings=new XmlWriterSettings();
                    writerSettings.Encoding=new UTF8Encoding(false);writerSettings.Indent=true;writerSettings.CloseOutput=false;
                    using(FileStream stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                    {
                        using(XmlWriter writer=XmlWriter.Create(stream,writerSettings)){document.Save(writer);writer.Flush();}
                        stream.Flush(true);
                    }
                    XmlDocument check;string validationError;
                    if(!TryLoadXmlDocument(temporary,out check,out validationError))throw new InvalidDataException("Nowy plik XML nie przeszedł walidacji: "+validationError);
                    bool same=File.Exists(path) && (FilesAreEqual(path,temporary) || (String.Equals(Path.GetFullPath(path),Path.GetFullPath(configPath),StringComparison.OrdinalIgnoreCase) && SettingsAreEquivalentIgnoringTimestamp(path,temporary)));
                    if(same){File.Delete(temporary);return;}
                    if(File.Exists(path))
                    {
                        if(IsWellFormedXmlFile(path))
                        {
                            string backup=path+".backup_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff",CultureInfo.InvariantCulture)+".xml";
                            File.Copy(path,backup,false);
                        }
                        else
                        {
                            string corrupt=path+".corrupt_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff",CultureInfo.InvariantCulture)+".xml";
                            File.Move(path,corrupt);
                        }
                        try{File.Replace(temporary,path,null);}
                        catch
                        {
                            string displaced=path+".replace_"+Guid.NewGuid().ToString("N");
                            if(File.Exists(path))File.Move(path,displaced);
                            try
                            {
                                File.Move(temporary,path);
                                if(File.Exists(displaced))File.Delete(displaced);
                            }
                            catch
                            {
                                if(!File.Exists(path) && File.Exists(displaced))File.Move(displaced,path);
                                throw;
                            }
                        }
                    }
                    else File.Move(temporary,path);
                    TrimXmlBackups(path,keepBackups);
                }
                finally{try{if(File.Exists(temporary))File.Delete(temporary);}catch{}}
            }
        }

        private List<string> GetConfigBackupCandidates()
        {
            List<string> files=new List<string>();
            try
            {
                string dir=Path.GetDirectoryName(configPath);
                if(Directory.Exists(dir))files.AddRange(Directory.GetFiles(dir,Path.GetFileName(configPath)+".backup_*.xml"));
                files.Sort(delegate(string a,string b){return File.GetLastWriteTimeUtc(b).CompareTo(File.GetLastWriteTimeUtc(a));});
            }
            catch{}
            return files;
        }

        private string CreateConfigBackupSnapshot()
        {
            if(!File.Exists(configPath))return "";
            XmlDocument current;string error;
            if(!TryLoadXmlDocument(configPath,out current,out error) || !IsValidSettingsDocument(current,out error))
                throw new InvalidDataException("Bieżąca konfiguracja nie jest poprawna — nie utworzono kopii: "+error);
            string backup=configPath+".backup_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff",CultureInfo.InvariantCulture)+".xml";
            File.Copy(configPath,backup,false);TrimXmlBackups(configPath,12);return backup;
        }

        private void CopyFileAtomically(string source,string destination)
        {
            string directory=Path.GetDirectoryName(destination);Directory.CreateDirectory(directory);
            string temporary=destination+".import_"+Guid.NewGuid().ToString("N");
            try
            {
                File.Copy(source,temporary,false);
                if(File.Exists(destination))
                {
                    string displaced=destination+".replace_"+Guid.NewGuid().ToString("N");
                    try{File.Replace(temporary,destination,null);}
                    catch
                    {
                        File.Move(destination,displaced);
                        try{File.Move(temporary,destination);File.Delete(displaced);}
                        catch{if(!File.Exists(destination)&&File.Exists(displaced))File.Move(displaced,destination);throw;}
                    }
                }
                else File.Move(temporary,destination);
            }
            finally{try{if(File.Exists(temporary))File.Delete(temporary);}catch{}}
        }

        private void ApplySavedWindowState()
        {
            try
            {
                if(savedWindowMaximized){WindowState=FormWindowState.Maximized;return;}
                Rectangle work=Screen.PrimaryScreen==null?new Rectangle(0,0,1600,900):Screen.PrimaryScreen.WorkingArea;
                int width=Math.Max(1200,Math.Min(savedWindowWidth,Math.Max(1200,work.Width)));
                int height=Math.Max(760,Math.Min(savedWindowHeight,Math.Max(760,work.Height)));
                int x=savedWindowX,y=savedWindowY;
                if(x<work.Left || y<work.Top || x+100>work.Right || y+100>work.Bottom){x=work.Left+(work.Width-width)/2;y=work.Top+(work.Height-height)/2;}
                Location=new Point(x,y);Size=new Size(width,height);WindowState=FormWindowState.Normal;
            }
            catch{WindowState=FormWindowState.Maximized;}
        }

        private void CaptureWindowStateForConfig()
        {
            if(isCapturingWindowState)return;
            isCapturingWindowState=true;
            try
            {
                savedWindowMaximized=WindowState==FormWindowState.Maximized;
                Rectangle bounds=WindowState==FormWindowState.Normal?Bounds:RestoreBounds;
                if(bounds.Width>=1200)savedWindowWidth=bounds.Width;
                if(bounds.Height>=760)savedWindowHeight=bounds.Height;
                savedWindowX=bounds.X;savedWindowY=bounds.Y;
            }
            finally{isCapturingWindowState=false;}
        }

        private void SaveConfig()
        {
            try
            {
                CaptureWindowStateForConfig();
                XmlDocument d=new XmlDocument();XmlElement root=d.CreateElement("Settings");d.AppendChild(root);
                AddXml(d,root,"ConfigSchemaVersion","2");
                AddXml(d,root,"Theme",currentTheme);
                AddXml(d,root,"InterfaceStyle",currentInterfaceStyle);
                AddXml(d,root,"DesignVersion","FIX060");
                AddXml(d,root,"ProgramChannel",programChannelBox==null?savedProgramChannel:programChannelBox.Text);
                AddXml(d,root,"WindowsChannel",windowsChannelBox==null?savedWindowsChannel:windowsChannelBox.Text);
                AddXml(d,root,"Target",targetBox==null?savedTarget:targetBox.Text);
                AddXml(d,root,"LastManifest",lastManifest);
                AddXml(d,root,"Edition",migrationEditionBox==null?savedEdition:migrationEditionBox.Text);
                AddXml(d,root,"Architecture",migrationArchBox==null?savedArchitecture:migrationArchBox.Text);
                AddXml(d,root,"Language",migrationLanguageBox==null?savedLanguage:migrationLanguageBox.Text);
                AddXml(d,root,"InstallMode",installationModeBox==null?savedInstallMode:installationModeBox.Text);
                AddXml(d,root,"SelectedIso",selectedIso);
                AddXml(d,root,"Release",migrationReleaseLabel==null?savedRelease:migrationReleaseLabel.Text);
                AddXml(d,root,"TilePoints",tilePoints.ToString(CultureInfo.InvariantCulture));
                AddXml(d,root,"TileOrder",String.Join("|",tileOrder.ToArray()));
                AddXml(d,root,"CpuWarning",cpuWarning.ToString());
                AddXml(d,root,"GpuWarning",gpuWarning.ToString());
                AddXml(d,root,"HotWarning",hotWarning.ToString());
                AddXml(d,root,"FoldedGroups",String.Join("|",foldedGroups.ToArray()));
                AddXml(d,root,"RestoreFolders",String.Join("|",restoreFolders.ToArray()));
                AddXml(d,root,"RecentTools",String.Join("|",recentTools.ToArray()));
                AddXml(d,root,"PinnedTools",String.Join("|",pinnedTools.ToArray()));
                AddXml(d,root,"LastPage",IsKnownPageId(activePage)?activePage:"Pulpit");
                AddXml(d,root,"WindowWidth",savedWindowWidth.ToString(CultureInfo.InvariantCulture));
                AddXml(d,root,"WindowHeight",savedWindowHeight.ToString(CultureInfo.InvariantCulture));
                AddXml(d,root,"WindowX",savedWindowX.ToString(CultureInfo.InvariantCulture));
                AddXml(d,root,"WindowY",savedWindowY.ToString(CultureInfo.InvariantCulture));
                AddXml(d,root,"WindowMaximized",savedWindowMaximized?"1":"0");
                AddXml(d,root,"LastSavedUtc",DateTime.UtcNow.ToString("o",CultureInfo.InvariantCulture));
                XmlElement roots=d.CreateElement("CustomBackupRoots");root.AppendChild(roots);
                foreach(string folder in customRoots)
                {
                    if(String.IsNullOrWhiteSpace(folder) || !Path.IsPathRooted(folder))continue;
                    XmlElement item=d.CreateElement("Root");item.InnerText=folder;roots.AppendChild(item);
                }
                SaveXmlSafely(d,configPath,12);
                configLoadStatus="Konfiguracja zapisana i zweryfikowana";
            }
            catch(Exception ex){AppendLog("Nie zapisano konfiguracji: "+ex.GetBaseException().Message);}
        }

        private void LoadConfig()
        {
            XmlDocument d=null;string error="";bool recovered=false;
            if(!TryLoadXmlDocument(configPath,out d,out error) || !IsValidSettingsDocument(d,out error))
            {
                if(File.Exists(configPath))AppendLog("Konfiguracja główna jest uszkodzona lub nieprawidłowa: "+error+". Próbuję odzyskać kopię.");
                foreach(string candidate in GetConfigBackupCandidates())
                {
                    XmlDocument backup;string backupError;
                    if(!TryLoadXmlDocument(candidate,out backup,out backupError) || !IsValidSettingsDocument(backup,out backupError))continue;
                    try
                    {
                        SaveXmlSafely(backup,configPath,12);
                        d=backup;recovered=true;configLoadStatus="Odzyskano z kopii: "+Path.GetFileName(candidate);
                        AppendLog("Odzyskano konfigurację z kopii bezpieczeństwa: "+candidate);
                        break;
                    }
                    catch(Exception ex){AppendLog("Nie udało się przywrócić kopii konfiguracji "+candidate+": "+ex.Message);}
                }
            }
            if(d==null)
            {
                customRoots.Clear();configLoadStatus=File.Exists(configPath)?"Uszkodzona konfiguracja — zastosowano bezpieczne ustawienia domyślne":"Pierwsze uruchomienie — utworzono konfigurację";
                if(File.Exists(configPath))AppendLog("Nie znaleziono poprawnej kopii konfiguracji. Plik zostanie zachowany jako uszkodzony, a ustawienia domyślne zostaną zapisane.");
                SaveConfig();return;
            }
            try
            {
                XmlNode design=d.SelectSingleNode("/Settings/DesignVersion");
                bool applyNewDesign=design==null || design.InnerText!="FIX060";
                XmlNode n=d.SelectSingleNode("/Settings/Theme");if(n!=null)currentTheme=NormalizeThemeName(n.InnerText);
                n=d.SelectSingleNode("/Settings/InterfaceStyle");if(n!=null)currentInterfaceStyle=NormalizeInterfaceStyle(n.InnerText);
                n=d.SelectSingleNode("/Settings/ProgramChannel");if(n!=null)savedProgramChannel=n.InnerText;
                n=d.SelectSingleNode("/Settings/WindowsChannel");if(n!=null)savedWindowsChannel=n.InnerText;
                n=d.SelectSingleNode("/Settings/Target");if(n!=null)savedTarget=n.InnerText;
                n=d.SelectSingleNode("/Settings/LastManifest");if(n!=null)lastManifest=n.InnerText;
                n=d.SelectSingleNode("/Settings/Edition");if(n!=null)savedEdition=n.InnerText;
                n=d.SelectSingleNode("/Settings/Architecture");if(n!=null)savedArchitecture=n.InnerText;
                n=d.SelectSingleNode("/Settings/Language");if(n!=null)savedLanguage=n.InnerText;
                n=d.SelectSingleNode("/Settings/InstallMode");if(n!=null)savedInstallMode=n.InnerText;
                n=d.SelectSingleNode("/Settings/SelectedIso");if(n!=null)savedIsoPath=n.InnerText;
                n=d.SelectSingleNode("/Settings/Release");if(n!=null)savedRelease=n.InnerText;
                XmlNode fontSetting=d.SelectSingleNode("/Settings/TilePoints");
                int points;
                if(fontSetting!=null && Int32.TryParse(fontSetting.InnerText,out points) && (points==9 || points==11 || points==13 || points==15))tilePoints=points;
                XmlNode orderSetting=d.SelectSingleNode("/Settings/TileOrder");
                tileOrder.Clear();
                if(orderSetting!=null)tileOrder.AddRange(orderSetting.InnerText.Split('|'));
                cpuWarning=ReadWarning(d,"CpuWarning",90);
                gpuWarning=ReadWarning(d,"GpuWarning",85);
                hotWarning=ReadWarning(d,"HotWarning",100);
                XmlNode groupsNode=d.SelectSingleNode("/Settings/FoldedGroups");
                foldedGroups.Clear();
                if(groupsNode!=null)foldedGroups.AddRange(groupsNode.InnerText.Split(new char[]{'|'},StringSplitOptions.RemoveEmptyEntries));
                FilterNavigation();
                XmlNode history=d.SelectSingleNode("/Settings/RestoreFolders");
                restoreFolders.Clear();
                if(history!=null)foreach(string path in history.InnerText.Split('|'))
                    if(path.Length>0 && restoreFolders.Count<8)restoreFolders.Add(path);
                LoadToolList(d,"RecentTools",recentTools);
                LoadToolList(d,"PinnedTools",pinnedTools);
                n=d.SelectSingleNode("/Settings/LastPage");if(n!=null && IsKnownPageId(n.InnerText))savedLastPage=n.InnerText;
                int parsed;
                n=d.SelectSingleNode("/Settings/WindowWidth");if(n!=null && Int32.TryParse(n.InnerText,out parsed))savedWindowWidth=Math.Max(1200,Math.Min(7680,parsed));
                n=d.SelectSingleNode("/Settings/WindowHeight");if(n!=null && Int32.TryParse(n.InnerText,out parsed))savedWindowHeight=Math.Max(760,Math.Min(4320,parsed));
                n=d.SelectSingleNode("/Settings/WindowX");if(n!=null && Int32.TryParse(n.InnerText,out parsed))savedWindowX=parsed;
                n=d.SelectSingleNode("/Settings/WindowY");if(n!=null && Int32.TryParse(n.InnerText,out parsed))savedWindowY=parsed;
                n=d.SelectSingleNode("/Settings/WindowMaximized");if(n!=null)savedWindowMaximized=n.InnerText=="1" || n.InnerText.Equals("true",StringComparison.OrdinalIgnoreCase);
                customRoots.Clear();
                foreach(XmlNode item in d.SelectNodes("/Settings/CustomBackupRoots/Root"))
                {
                    string folder=(item.InnerText??"").Trim();
                    if(folder.Length>0 && folder.Length<=1024 && Path.IsPathRooted(folder) && !customRoots.Contains(folder) && customRoots.Count<40)customRoots.Add(folder);
                }
                if(recovered || applyNewDesign)SaveConfig();
                else configLoadStatus="Konfiguracja prawidłowa";
            }
            catch(Exception ex){configLoadStatus="Błąd wczytywania konfiguracji: "+ex.GetBaseException().Message;AppendLog(configLoadStatus);}
        }

        private void AddXml(XmlDocument d,XmlElement parent,string name,string value)
        {
            XmlElement e=d.CreateElement(name);e.InnerText=value??"";parent.AppendChild(e);
        }

        private void RefreshBackupStatus()
        {
            bool ok=HasVerifiedBackup();
            string text=ok?"Kopia zweryfikowana: pliki + obraz systemu.":"Brak kompletnej, zweryfikowanej kopii. Aktualizacja jest zablokowana.";
            if(backupStateLabel!=null)backupStateLabel.Text=text;
            if(migrationResultLabel!=null)migrationResultLabel.Text=ok?"Kopia gotowa. Nadal wymagany jest pozytywny skan zgodności.":"Najpierw wykonaj pełną kopię plików oraz obraz systemu na innym dysku.";
            if(launchButton!=null)launchButton.Enabled=ok && scanPassed;
            RefreshTopStatus(ok);
        }
        private void RefreshTopStatus(bool backupReady)
        {
            if(topStatusLabel==null)return;
            if(backupReady) {
                topStatusLabel.Text="● KOPIA ZWERYFIKOWANA";
                topStatusLabel.ForeColor=Color.FromArgb(110,230,185);
            } else {
                topStatusLabel.Text="● BRAK KOPII — MIGRACJA ZABLOKOWANA";
                topStatusLabel.ForeColor=Color.FromArgb(255,178,92);
            }
        }
        private bool HasVerifiedBackup()
        {
            string path=lastManifest;
            if(String.IsNullOrEmpty(path))path=LastBackupSetting();
            if(String.IsNullOrEmpty(path)||!File.Exists(path))return false;
            try {
                XmlDocument d=new XmlDocument();d.Load(path);
                XmlElement r=d.DocumentElement;
                bool files=Convert.ToBoolean(r.GetAttribute("FileBackupComplete"));
                bool image=Convert.ToBoolean(r.GetAttribute("SystemImageComplete"));
                int errors=Convert.ToInt32(r.GetAttribute("ErrorCount"));
                string imageTarget=r.GetAttribute("SystemImageTarget");
                string imageRoot=imageTarget.TrimEnd('\\')+Path.DirectorySeparatorChar;
                return files && image && errors==0 && Directory.Exists(imageRoot) &&
                    Directory.Exists(Path.Combine(imageRoot,"WindowsImageBackup"));
            } catch{return false;}
        }

        private List<BackupRoot> GetBackupRoots()
        {
            List<BackupRoot> roots=new List<BackupRoot>();
            AddRootIfExists(roots,Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"Documents");
            AddRootIfExists(roots,Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Desktop");
            AddRootIfExists(roots,Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),"Pictures");
            AddRootIfExists(roots,Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),"Music");
            string profile=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            AddRootIfExists(roots,Path.Combine(profile,"Videos"),"Videos");
            AddRootIfExists(roots,Path.Combine(profile,"Downloads"),"Downloads");
            if(backupRoamingCheck!=null && backupRoamingCheck.Checked)
                AddRootIfExists(roots,Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"AppData_Roaming");
            if(backupBrowserCheck!=null && backupBrowserCheck.Checked) {
                string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string roaming=Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                AddRootIfExists(roots,Path.Combine(local,"Google","Chrome","User Data"),"Browser_Chrome");
                AddRootIfExists(roots,Path.Combine(local,"Microsoft","Edge","User Data"),"Browser_Edge");
                AddRootIfExists(roots,Path.Combine(roaming,"Mozilla","Firefox"),"Browser_Firefox");
            }
            AddRootIfExists(roots,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Favorites"),"Favorites");
            AddRootIfExists(roots,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Saved Games"),"Saved_Games");
            foreach(string c in customRoots)AddRootIfExists(roots,c,"Custom_"+roots.Count);
            return roots;
        }
        private void AddRootIfExists(List<BackupRoot> roots,string path,string name)
        {
            if(String.IsNullOrEmpty(path)||!Directory.Exists(path))return;
            foreach(BackupRoot r in roots)if(String.Equals(r.Source,path,StringComparison.OrdinalIgnoreCase))return;
            BackupRoot b=new BackupRoot();b.Source=path;b.Relative=Path.Combine("Files",name);roots.Add(b);
        }
        private void AddCustomFolder()
        {
            FolderBrowserDialog d=new FolderBrowserDialog();d.Description="Wybierz dodatkowy folder do kopii zapasowej.";
            if(d.ShowDialog()==DialogResult.OK) {
                string selected=Path.GetFullPath(d.SelectedPath);
                if(customRoots.Contains(selected)){MessageBox.Show("Ten folder jest już na liście kopii.");return;}
                if(customRoots.Count>=40){MessageBox.Show("Można dodać maksymalnie 40 dodatkowych folderów.");return;}
                customRoots.Add(selected);
                SaveConfig();
                AppendLog("Dodano folder dodatkowy: "+selected);
            }
        }
        private void RemoveCustomFolder()
        {
            if(customRoots.Count>0){string s=customRoots[customRoots.Count-1];customRoots.RemoveAt(customRoots.Count-1);SaveConfig();AppendLog("Usunięto ostatni folder dodatkowy: "+s);}
        }


        private List<string> GetPhysicalDiskIds(string driveRoot)
        {
            List<string> ids=new List<string>();
            try {
                string device=driveRoot.TrimEnd('\\');
                string query="SELECT * FROM Win32_LogicalDisk WHERE DeviceID='"+device.Replace("'","''")+"'";
                using(ManagementObjectSearcher searcher=new ManagementObjectSearcher(query)) {
                    foreach(ManagementObject logical in searcher.Get()) {
                        foreach(ManagementObject part in logical.GetRelated("Win32_DiskPartition")) {
                            foreach(ManagementObject disk in part.GetRelated("Win32_DiskDrive")) {
                                string id=Convert.ToString(disk["DeviceID"]);
                                if(!String.IsNullOrEmpty(id) && !ids.Contains(id))ids.Add(id);
                            }
                        }
                    }
                }
            } catch(Exception ex) { AppendLog("WMI: nie udało się ustalić dysku fizycznego: "+ex.Message); }
            return ids;
        }

        private void StartFullBackup()
        {
            if(isBusy)return;
            string dest=backupPathBox==null?"":backupPathBox.Text.Trim();
            if(String.IsNullOrEmpty(dest)||!Directory.Exists(dest)) {
                MessageBox.Show("Wybierz istniejący folder na zewnętrznym dysku.","Brak lokalizacji kopii",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
            }
            string destRoot=Path.GetPathRoot(Path.GetFullPath(dest));
            string sysRoot=Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System));
            if(String.Equals(destRoot,sysRoot,StringComparison.OrdinalIgnoreCase)) {
                MessageBox.Show("Kopia musi trafić na inny dysk fizyczny niż systemowy. Wybierz np. dysk USB lub drugi dysk wewnętrzny.","Niebezpieczna lokalizacja",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
            }
            if(backupDiskConfirmCheck==null || !backupDiskConfirmCheck.Checked) {
                MessageBox.Show("Potwierdź, że kopia trafia na INNY fizyczny dysk niż dysk Windows.","Potwierdzenie dysku zewnętrznego",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
            }
            List<string> systemDiskIds=GetPhysicalDiskIds(sysRoot);
            List<string> backupDiskIds=GetPhysicalDiskIds(destRoot);
            if(systemDiskIds.Count>0 && backupDiskIds.Count>0) {
                foreach(string id in systemDiskIds) {
                    if(backupDiskIds.Contains(id)) {
                        MessageBox.Show("WMI wykryło ten sam fizyczny dysk dla Windows i kopii. Wybierz inny dysk.","Ten sam dysk fizyczny",MessageBoxButtons.OK,MessageBoxIcon.Error);return;
                    }
                }
            } else if(MessageBox.Show("Nie można ustalić dysku fizycznego przez WMI. Potwierdzasz, że to osobny nośnik USB/NAS?","Nieznany dysk",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            if(!IsAdmin()) {
                MessageBox.Show("Uruchom program jako administrator, aby wykonać obraz systemu.","Wymagane uprawnienia",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
            }
            if(backupBrowserCheck!=null && backupBrowserCheck.Checked) {
                int running=0;
                string[] browserNames=new string[]{"chrome","msedge","firefox"};
                foreach(string name in browserNames)try{running+=Process.GetProcessesByName(name).Length;}catch{}
                if(running>0 && MessageBox.Show("Wykryto uruchomioną przeglądarkę. Aby uniknąć niespójnej kopii profili, zamknij Chrome/Edge/Firefox przed rozpoczęciem.\r\n\r\nKontynuować mimo uruchomionych przeglądarek?","Profile przeglądarek",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            }
            List<BackupRoot> roots=GetBackupRoots();
            if(roots.Count==0){MessageBox.Show("Nie znaleziono folderów do skopiowania.");return;}
            string folder=Path.Combine(dest,"NaprawaPC_Backup_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            if(MessageBox.Show("Zostaną wykonane:\n1. Kopia wybranych danych i profilu z kontrolą SHA-256.\n2. Eksport ustawień rejestru i listy programów.\n3. Pełny obraz krytycznych partycji przez wbadmin.\n\nObraz systemu wymaga miejsca na zewnętrznym dysku i może potrwać długo. Kontynuować?","Pełna kopia przed aktualizacją",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            BackupJob job=new BackupJob();job.Destination=folder;job.TargetDrive=destRoot.TrimEnd('\\');job.Roots=roots;job.Verify=verifyHashCheck.Checked;job.SystemDrive=Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)).TrimEnd('\\');
            worker=new BackgroundWorker();worker.WorkerReportsProgress=true;worker.DoWork+=BackupDoWork;worker.ProgressChanged+=WorkerProgress;worker.RunWorkerCompleted+=BackupCompleted;
            SetBusy(true,"Trwa tworzenie kopii. Nie wyłączaj komputera.");
            worker.RunWorkerAsync(job);
        }

        private class BackupJob
        {
            public string Destination,TargetDrive,SystemDrive;
            public List<BackupRoot> Roots;
            public bool Verify;
        }
        private void BackupDoWork(object sender,DoWorkEventArgs e)
        {
            BackupJob job=(BackupJob)e.Argument;
            BackupResult result=new BackupResult();result.Folder=job.Destination;result.Manifest=Path.Combine(job.Destination,"Backup.xml");result.ImageTarget=job.TargetDrive;
            result.Inventory.AppendChild(result.Inventory.CreateElement("Files"));
            List<string> errors=new List<string>();List<BackupRoot> copiedRoots=new List<BackupRoot>();
            Directory.CreateDirectory(job.Destination);
            BackgroundWorker bw=(BackgroundWorker)sender;
            int count=0;bool filesOk=true;
            for(int i=0;i<job.Roots.Count;i++) {
                BackupRoot src=job.Roots[i];
                string target=Path.Combine(job.Destination,src.Relative);
                try {
                    CopyDirectory(src.Source,target,job.Verify,ref count,errors,bw,result);
                    BackupRoot map=new BackupRoot();map.Source=src.Source;map.Relative=src.Relative;copiedRoots.Add(map);
                    bw.ReportProgress(0,"Skopiowano folder: "+src.Source);
                } catch(Exception ex){filesOk=false;errors.Add(src.Source+": "+ex.Message);}
            }
            result.Copied=count;result.Errors=errors.Count;result.FileComplete=filesOk && errors.Count==0;
            ExportRegistryAndSoftware(job.Destination,bw);
            string imageLog=Path.Combine(job.Destination,"SystemImage.log");
            result.ImageComplete=RunWbadmin(job.TargetDrive,job.SystemDrive,imageLog,bw);
            result.Summary="Pliki: "+count+"; błędy: "+errors.Count+"; obraz systemu: "+(result.ImageComplete?"OK":"NIEUDANY / NIEDOSTĘPNY");
            WriteBackupManifest(result,copiedRoots,errors);
            e.Result=result;
        }

        private void CopyDirectory(string source,string dest,bool verify,ref int copied,List<string> errors,BackgroundWorker bw,BackupResult result)
        {
            Directory.CreateDirectory(dest);
            string[] files;
            try{files=Directory.GetFiles(source);}catch(Exception ex){errors.Add("Folder "+source+": "+ex.Message);return;}
            foreach(string file in files) {
                try {
                    string target=Path.Combine(dest,Path.GetFileName(file));
                    File.Copy(file,target,true);
                    FileInfo fi=new FileInfo(file);File.SetLastWriteTimeUtc(target,fi.LastWriteTimeUtc);
                    try{File.SetCreationTimeUtc(target,fi.CreationTimeUtc);File.SetAttributes(target,fi.Attributes & ~(FileAttributes.Directory|FileAttributes.ReparsePoint));}catch{}
                    XmlElement entry = result.Inventory.CreateElement("File");
                    entry.SetAttribute("Path",Path.GetFullPath(target).Substring(Path.GetFullPath(result.Folder).TrimEnd(Path.DirectorySeparatorChar).Length + 1));
                    entry.SetAttribute("Size",new FileInfo(target).Length.ToString(CultureInfo.InvariantCulture));
                    if(verify) {
                        string h1=HashFile(file);string h2=HashFile(target);
                        if(!String.Equals(h1,h2,StringComparison.OrdinalIgnoreCase))throw new IOException("SHA-256 nie jest zgodny: "+file);
                        entry.SetAttribute("SHA256",h2);
                    }
                    result.Inventory.DocumentElement.AppendChild(entry);
                    copied++;
                    if(copied%25==0)bw.ReportProgress(0,"Zweryfikowano plików: "+copied);
                } catch(Exception ex){errors.Add(file+": "+ex.Message);}
            }
            string[] dirs;
            try{dirs=Directory.GetDirectories(source);}catch(Exception ex){errors.Add("Podfoldery "+source+": "+ex.Message);return;}
            foreach(string dir in dirs) {
                try {
                    DirectoryInfo di=new DirectoryInfo(dir);
                    if((di.Attributes & FileAttributes.ReparsePoint)==FileAttributes.ReparsePoint)continue;
                    CopyDirectory(dir,Path.Combine(dest,di.Name),verify,ref copied,errors,bw,result);
                } catch(Exception ex){errors.Add(dir+": "+ex.Message);}
            }
        }

        private static string HashFile(string path)
        {
            using(FileStream fs=File.OpenRead(path))
            using(SHA256 sha=SHA256.Create()) {
                byte[] hash=sha.ComputeHash(fs);StringBuilder sb=new StringBuilder();
                for(int i=0;i<hash.Length;i++)sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        private void ExportRegistryAndSoftware(string folder,BackgroundWorker bw)
        {
            string reg=Path.Combine(folder,"Registry");Directory.CreateDirectory(reg);
            RunExternal("reg.exe","export HKCU\\Software \""+Path.Combine(reg,"HKCU-Software.reg")+"\" /y",Path.Combine(reg,"HKCU.log"));
            RunExternal("reg.exe","export HKLM\\SOFTWARE \""+Path.Combine(reg,"HKLM-Software.reg")+"\" /y",Path.Combine(reg,"HKLM.log"));
            StringBuilder apps=new StringBuilder();apps.AppendLine("DisplayName;DisplayVersion;Publisher");
            ReadUninstallKey(Registry.LocalMachine,@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",apps);
            ReadUninstallKey(Registry.CurrentUser,@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",apps);
            File.WriteAllText(Path.Combine(folder,"InstalledPrograms.csv"),apps.ToString(),Encoding.UTF8);
            bw.ReportProgress(0,"Zapisano kopię kluczy ustawień i listę zainstalowanych programów.");
        }
        private void ReadUninstallKey(RegistryKey hive,string path,StringBuilder output)
        {
            try {
                using(RegistryKey k=hive.OpenSubKey(path)) {
                    if(k==null)return;
                    foreach(string name in k.GetSubKeyNames()) {
                        using(RegistryKey app=k.OpenSubKey(name)) {
                            if(app==null)continue;
                            string dn=Convert.ToString(app.GetValue("DisplayName",""));
                            if(String.IsNullOrEmpty(dn))continue;
                            string dv=Convert.ToString(app.GetValue("DisplayVersion","")).Replace("; ",", ");
                            string pub=Convert.ToString(app.GetValue("Publisher","")).Replace("; ",", ");
                            output.AppendLine(dn.Replace("; ",", ")+";"+dv+";"+pub);
                        }
                    }
                }
            } catch {}
        }


        private string GetFixedVolumeList(string backupTarget)
        {
            List<string> volumes=new List<string>();
            try {
                foreach(DriveInfo drive in DriveInfo.GetDrives()) {
                    try {
                        if(!drive.IsReady || drive.DriveType!=DriveType.Fixed)continue;
                        string root=drive.RootDirectory.FullName.TrimEnd('\\');
                        if(String.Equals(root,backupTarget,StringComparison.OrdinalIgnoreCase))continue;
                        if(!volumes.Contains(root))volumes.Add(root);
                    } catch {}
                }
            } catch {}
            string system=Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)).TrimEnd('\\');
            if(!volumes.Contains(system))volumes.Add(system);
            return String.Join(",",volumes.ToArray());
        }

        private bool RunWbadmin(string targetDrive,string systemDrive,string logFile,BackgroundWorker bw)
        {
            string exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"wbadmin.exe");
            if(!File.Exists(exe)) {
                File.WriteAllText(logFile,"wbadmin.exe nie jest dostępny w tym systemie. Wykonano tylko kopię plików; tryb zachowania wszystkiego pozostaje zablokowany.",Encoding.UTF8);
                bw.ReportProgress(0,"Brak wbadmin — nie można utworzyć pełnego obrazu systemu.");
                return false;
            }
            if(String.Equals(targetDrive,systemDrive,StringComparison.OrdinalIgnoreCase)) {
                File.WriteAllText(logFile,"Dysk docelowy jest tym samym dyskiem co Windows. Odmowa wykonania obrazu.",Encoding.UTF8);
                return false;
            }
            string includes=GetFixedVolumeList(targetDrive);
            if(String.IsNullOrEmpty(includes))includes=systemDrive;
            string args="start backup -backupTarget:"+targetDrive+" -include:"+includes+" -allCritical -quiet";
            bw.ReportProgress(0,"Uruchamiam wbadmin — tworzenie obrazu systemu. To może potrwać wiele godzin.");
            int code=RunExternal(exe,args,logFile);
            if(code==0 && Directory.Exists(Path.Combine(targetDrive+Path.DirectorySeparatorChar,"WindowsImageBackup"))) {
                string verifyLog=logFile+".verify";
                int verifyCode=RunExternal(exe,"get versions -backupTarget:"+targetDrive,verifyLog);
                if(verifyCode==0) {
                    bw.ReportProgress(0,"wbadmin potwierdził dostępność wersji kopii systemu.");
                    return true;
                }
                bw.ReportProgress(0,"Obraz utworzono, ale wbadmin get versions nie potwierdził jego odczytu.");
            }
            bw.ReportProgress(0,"wbadmin nie potwierdził powodzenia. Sprawdź SystemImage.log.");
            return false;
        }

        private int RunExternal(string exe,string args,string logFile)
        {
            try {
                ProcessStartInfo pi=new ProcessStartInfo();pi.FileName=exe;pi.Arguments=args;pi.UseShellExecute=false;
                pi.CreateNoWindow=true;pi.RedirectStandardOutput=true;pi.RedirectStandardError=true;
                Process p=Process.Start(pi);
                StringBuilder captured=new StringBuilder();
                p.OutputDataReceived+=delegate(object sender,DataReceivedEventArgs a){if(a.Data!=null)lock(captured)captured.AppendLine(a.Data);};
                p.ErrorDataReceived+=delegate(object sender,DataReceivedEventArgs a){if(a.Data!=null)lock(captured)captured.AppendLine(a.Data);};
                p.BeginOutputReadLine();p.BeginErrorReadLine();p.WaitForExit();
                string output;lock(captured)output=captured.ToString();
                File.WriteAllText(logFile,"COMMAND: "+exe+" "+args+"\r\nEXIT: "+p.ExitCode+"\r\n"+output,Encoding.UTF8);
                return p.ExitCode;
            } catch(Exception ex){try{File.WriteAllText(logFile,ex.ToString());}catch{}return -1;}
        }

        private void WriteBackupManifest(BackupResult r,List<BackupRoot> roots,List<string> errors)
        {
            XmlDocument d=new XmlDocument();XmlElement root=d.CreateElement("NaprawaPCBackup");
            root.SetAttribute("Version","1");root.SetAttribute("Created",DateTime.Now.ToString("o"));
            root.SetAttribute("FileBackupComplete",r.FileComplete.ToString());
            root.SetAttribute("SystemImageComplete",r.ImageComplete.ToString());
            root.SetAttribute("FilesCopied",r.Copied.ToString());root.SetAttribute("ErrorCount",r.Errors.ToString());
            root.SetAttribute("SystemImageTarget",r.ImageTarget);root.SetAttribute("Computer",Environment.MachineName);
            d.AppendChild(root);
            XmlElement list=d.CreateElement("Roots");root.AppendChild(list);
            foreach(BackupRoot x in roots) {
                XmlElement n=d.CreateElement("Root");n.SetAttribute("Source",x.Source);n.SetAttribute("Relative",x.Relative);list.AppendChild(n);
            }
            root.AppendChild(d.ImportNode(r.Inventory.DocumentElement,true));
            XmlElement errs=d.CreateElement("Errors");root.AppendChild(errs);
            foreach(string err in errors) {XmlElement n=d.CreateElement("Error");n.InnerText=err;errs.AppendChild(n);}
            SaveXmlSafely(d,r.Manifest,5);
        }

        private void BackupCompleted(object sender,RunWorkerCompletedEventArgs e)
        {
            SetBusy(false,"");
            if(e.Error!=null){AppendLog("BŁĄD kopii: "+e.Error.Message);MessageBox.Show(e.Error.Message,"Błąd kopii");return;}
            BackupResult r=(BackupResult)e.Result;
            lastManifest=r.Manifest;
            SaveConfig();
            bool ok=HasVerifiedBackup();
            string s=ok?"KOPIA PEŁNA I ZWERYFIKOWANA":"KOPIA NIEKOMPLETNA — AKTUALIZACJA ZABLOKOWANA";
            if(backupStateLabel!=null)backupStateLabel.Text=s+" | "+r.Summary;
            AppendLog(s+" | "+r.Summary);
            RefreshBackupStatus();
            if(!ok)MessageBox.Show("Kopia plików i/lub obraz systemu nie zostały w pełni potwierdzone.\n\nAktualizacja pozostaje zablokowana.\n\nSprawdź folder:\n"+r.Folder,"Kopia niekompletna",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            else MessageBox.Show("Kopia plików została zweryfikowana SHA-256, a wbadmin potwierdził obraz systemu.\n\nDopiero teraz można przejść do skanowania zgodności.","Kopia gotowa",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void WorkerProgress(object sender,ProgressChangedEventArgs e)
        {
            string s=Convert.ToString(e.UserState);
            operationDetail=s;RefreshOperationSummary();AppendLog(s);
            if(backupStateLabel!=null)backupStateLabel.Text=s;
        }

        private static string RestoreDestination(XmlNode node, RestoreJob job)
        {
            string original = node.Attributes["Source"].Value;
            if (job.Original) return original;
            if (String.IsNullOrWhiteSpace(job.Target) || !Path.IsPathRooted(job.Target))
                throw new IOException("Wybierz pełną ścieżkę folderu docelowego.");
            return Path.Combine(job.Target, Path.GetFileName(original));
        }

        private static string RestoreSource(string folder, XmlNode node)
        {
            string prefix = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string path = Path.GetFullPath(Path.Combine(prefix, node.Attributes["Relative"].Value));
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Folder plików wskazany w manifeście leży poza kopią.");
            return path;
        }

        private sealed class RestoreInspection
        {
            public int Found, NewFiles, Skipped, Compared;
            public string ManifestHash,BackupDate;
            public readonly List<RestoreFile> Files=new List<RestoreFile>();
            public readonly List<string> Replacements = new List<string>();
            public readonly List<string> Problems = new List<string>();
            public readonly List<string> Targets = new List<string>();
            public readonly Dictionary<string,long> Required = new Dictionary<string,long>(StringComparer.OrdinalIgnoreCase);
            public readonly Dictionary<string,XmlElement> Expected = new Dictionary<string,XmlElement>(StringComparer.OrdinalIgnoreCase);
            public readonly HashSet<string> Planned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            public string Summary;
        }

        private void InspectRestore(bool verify, bool choose = false)
        {
            if (isBusy) return;
            string manifest;
            try { manifest=Path.Combine(restorePathBox.Text.Trim(),"Backup.xml"); }
            catch(ArgumentException){MessageBox.Show("Ścieżka folderu kopii zawiera niedozwolone znaki.");return;}
            if (!File.Exists(manifest)) { MessageBox.Show("Wskaż folder zawierający Backup.xml."); return; }
            RestoreJob job = new RestoreJob();
            job.Manifest = Path.GetFullPath(manifest);
            job.Original = restoreModeBox.SelectedIndex == 0;
            job.Target = restoreTargetBox.Text;
            job.Overwrite = overwriteCheck.Checked;
            BackgroundWorker scan = new BackgroundWorker();
            scan.DoWork += delegate(object sender, DoWorkEventArgs args) { args.Result = InspectBackupFiles(job, verify); };
            scan.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args) {
                SetBusy(false, "");
                scan.Dispose();
                if (args.Error != null) { MessageBox.Show(args.Error.Message, "Odczyt kopii"); return; }
                RestoreInspection result = (RestoreInspection)args.Result;
                if(result.Problems.Count==0){
                    string path=Path.GetDirectoryName(job.Manifest);
                    restoreFolders.RemoveAll(delegate(string previous){return String.Equals(path,previous,StringComparison.OrdinalIgnoreCase);});
                    restoreFolders.Insert(0,path);if(restoreFolders.Count>8)restoreFolders.RemoveAt(8);
                    restoreHistory.Items.Clear();restoreHistory.Items.AddRange(restoreFolders.ToArray());SaveConfig();
                }
                if (choose) { ChooseRestoreFiles(result,job); return; }
                using (Form dialog = new Form()) {
                    dialog.Text = verify ? "Wynik sprawdzania kopii" : "Podgląd przywracania";
                    dialog.StartPosition = FormStartPosition.CenterParent;
                    dialog.Size = new Size(760,480);
                    TabControl tabs = new TabControl(); tabs.Dock = DockStyle.Fill; dialog.Controls.Add(tabs);
                    AddInspectionTab(tabs,"Podsumowanie",result.Summary);
                    if (!verify) AddInspectionTab(tabs,"Do nadpisania (" + result.Replacements.Count + ")",String.Join(Environment.NewLine,result.Replacements.ToArray()));
                    if (result.Problems.Count > 0) AddInspectionTab(tabs,"Problemy (" + result.Problems.Count + ")",String.Join(Environment.NewLine,result.Problems.ToArray()));
                    if (!verify) {
                        Button select=new Button();select.Text="Wybierz pliki do przywrócenia…";select.Dock=DockStyle.Bottom;select.Height=36;
                        select.Click+=delegate { dialog.DialogResult=DialogResult.OK; };dialog.Controls.Add(select);
                    }
                    if(dialog.ShowDialog(this)==DialogResult.OK && !verify)ChooseRestoreFiles(result,job);
                }
            };
            SetBusy(true, verify ? "Sprawdzanie kopii…" : "Obliczanie podglądu…");
            scan.RunWorkerAsync();
        }

        private static void AddInspectionTab(TabControl tabs, string title, string text)
        {
            TabPage tab = new TabPage(title);
            TextBox view = new TextBox(); view.Multiline = true; view.ReadOnly = true;
            view.ScrollBars = ScrollBars.Both; view.WordWrap = false; view.Dock = DockStyle.Fill;
            view.Text = text; tab.Controls.Add(view); tabs.TabPages.Add(tab);
        }

        private static RestoreInspection InspectBackupFiles(RestoreJob job, bool verify)
        {
            RestoreInspection r = new RestoreInspection();
            string folder = Path.GetDirectoryName(job.Manifest);
            XmlDocument doc = new XmlDocument(); doc.XmlResolver = null; doc.Load(job.Manifest);
            XmlNodeList roots = doc.SelectNodes("/NaprawaPCBackup/Roots/Root");
            if (roots.Count == 0) throw new IOException("Manifest nie zawiera folderów plików.");
            r.ManifestHash=HashFile(job.Manifest);DateTime created; r.BackupDate=DateTime.TryParse(doc.DocumentElement.GetAttribute("Created"),out created)?created.ToString("yyyy-MM-dd"):File.GetLastWriteTime(job.Manifest).ToString("yyyy-MM-dd");
            bool indexed = doc.SelectSingleNode("/NaprawaPCBackup/Files") != null;
            if (indexed)
                foreach (XmlElement entry in doc.SelectNodes("/NaprawaPCBackup/Files/File"))
                    r.Expected.Add(entry.GetAttribute("Path"),entry);
            string sidecar = Path.Combine(folder,"NaprawaPC_SHA256_INDEX.txt");
            if (File.Exists(sidecar)) {
                foreach (string line in File.ReadLines(sidecar)) {
                    if (String.IsNullOrWhiteSpace(line)) continue;
                    int split = line.IndexOf(" *",StringComparison.Ordinal);
                    if (split != 64 || !Regex.IsMatch(line.Substring(0,64),"^[a-fA-F0-9]{64}$")) {
                        r.Problems.Add("Nieprawidłowy wpis indeksu SHA-256."); continue;
                    }
                    string path = line.Substring(split + 2);
                    foreach (XmlNode root in roots) {
                        string prefix = root.Attributes["Relative"].Value.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                        if (!path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)) continue;
                        XmlElement item;
                        if (!r.Expected.TryGetValue(path,out item)) {
                            item = doc.CreateElement("File"); r.Expected.Add(path,item);
                        }
                        item.SetAttribute("IndexSHA256",line.Substring(0,64)); break;
                    }
                }
            }
            if (String.Equals(doc.DocumentElement.GetAttribute("FileBackupComplete"),"false",StringComparison.OrdinalIgnoreCase))
                r.Problems.Add("Tworzenie kopii plików zakończyło się błędami.");
            foreach (XmlNode root in roots) {
                try {
                    string src = RestoreSource(folder,root);
                    string dst = verify ? "" : RestoreDestination(root,job);
                    if (!verify && !r.Targets.Contains(dst)) r.Targets.Add(dst);
                    InspectRestoreTree(src,dst,folder,job.Overwrite,verify,indexed,r);
                } catch (Exception ex) { r.Problems.Add(ex.Message); }
            }
            if(verify) foreach (string missing in r.Expected.Keys) r.Problems.Add("Brak pliku lub dostępu: " + missing);
            int count;
            if (Int32.TryParse(doc.DocumentElement.GetAttribute("FilesCopied"),out count) && count != r.Found)
                r.Problems.Add("Liczba plików w manifeście: " + count + ", znaleziono: " + r.Found);
            StringBuilder summary = new StringBuilder();
            summary.AppendLine("Kopia: " + folder);
            if (verify) {
                summary.AppendLine("Znalezione pliki: " + r.Found);
                summary.AppendLine("Pliki porównane z zapisaną sumą SHA-256: " + r.Compared);
                if (!indexed) summary.AppendLine("Starsza kopia: sprawdzono możliwość odczytu. Manifest nie zawiera spisu plików ani sum kontrolnych.");
            } else {
                summary.AppendLine("Foldery docelowe: " + String.Join(", ",r.Targets.ToArray()));
                summary.AppendLine("Do skopiowania: " + (r.NewFiles + r.Replacements.Count) + "  |  w tym do nadpisania: " + r.Replacements.Count + "  |  pominięte: " + r.Skipped);
                foreach (KeyValuePair<string,long> volume in r.Required) {
                    string free;
                    try { free = new DriveInfo(volume.Key).AvailableFreeSpace.ToString("N0") + " B"; }
                    catch { free = "brak odczytu"; }
                    summary.AppendLine(volume.Key + "  •  dane do zapisu: " + volume.Value.ToString("N0") + " B  •  dostępne: " + free);
                }
            }
            summary.AppendLine("Liczba problemów: " + r.Problems.Count);
            r.Summary = summary.ToString(); return r;
        }

        private static void InspectRestoreTree(string src,string dst,string folder,bool overwrite,bool verify,bool indexed,RestoreInspection r)
        {
            foreach (string file in Directory.GetFiles(src)) {
                try {
                    r.Found++;
                    FileInfo info = new FileInfo(file);
                    if (verify) {
                        string rel = file.Substring(folder.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
                        XmlElement entry;
                        bool known = r.Expected.TryGetValue(rel,out entry);
                        if (known) r.Expected.Remove(rel);
                        else if (indexed) r.Problems.Add("Plik spoza spisu: " + rel);
                        string digest = HashFile(file);
                        if (known) {
                            if (entry.HasAttribute("Size") && entry.GetAttribute("Size") != info.Length.ToString(CultureInfo.InvariantCulture)) r.Problems.Add("Inny rozmiar: " + rel);
                            string expected = entry.GetAttribute("SHA256");
                            string external = entry.GetAttribute("IndexSHA256");
                            if (expected.Length > 0 || external.Length > 0) {
                                r.Compared++;
                                if ((expected.Length > 0 && !String.Equals(digest,expected,StringComparison.OrdinalIgnoreCase)) || (external.Length > 0 && !String.Equals(digest,external,StringComparison.OrdinalIgnoreCase))) r.Problems.Add("Niezgodna suma SHA-256: " + rel);
                            }
                        }
                    } else {
                        string target = Path.Combine(dst,info.Name);
                        string volume = Path.GetPathRoot(Path.GetFullPath(target));
                        if (!r.Required.ContainsKey(volume)) r.Required.Add(volume,0);
                        if (Directory.Exists(target)) { r.Problems.Add("Folder zamiast pliku: " + target); continue; }
                        string relative=file.Substring(folder.TrimEnd(Path.DirectorySeparatorChar).Length+1);
                        XmlElement entry;
                        string expected="";
                        if(r.Expected.TryGetValue(relative,out entry)){
                            expected=entry.GetAttribute("SHA256");
                            if(expected.Length==0)expected=entry.GetAttribute("IndexSHA256");
                        }
                        r.Files.Add(new RestoreFile{Source=file,Target=target,Size=info.Length,ExpectedHash=expected});
                        bool exists = File.Exists(target) || r.Planned.Contains(target);
                        if (exists && !overwrite) { r.Skipped++; continue; }
                        if (exists) r.Replacements.Add(target); else r.NewFiles++;
                        r.Planned.Add(target); r.Required[volume] += info.Length;
                    }
                } catch (Exception ex) { r.Problems.Add(file + ": " + ex.Message); }
            }
            foreach (string dir in Directory.GetDirectories(src)) {
                try {
                    if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) continue;
                    InspectRestoreTree(dir,verify ? "" : Path.Combine(dst,Path.GetFileName(dir)),folder,overwrite,verify,indexed,r);
                } catch (Exception ex) { r.Problems.Add(dir + ": " + ex.Message); }
            }
        }

        private class RestoreJob { public string Manifest,Target; public bool Original,Overwrite; }
        private class RestoreFile {
            public string Source, Target, ExpectedHash;
            public long Size;
            public override string ToString() { return Source; }
        }

        private string RestoreSessions {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"KomputeroweCentrumSerwisu","Przywracanie"); }
        }

        private void ChooseRestoreFiles(RestoreInspection inspection, RestoreJob job)
        {
            using (Form form = new Form())
            using (CheckedListBox files = new CheckedListBox()) {
                if(inspection.Problems.Count>0 && MessageBox.Show("Problemy podczas odczytu planu: "+inspection.Problems.Count+"\n"+inspection.Problems[0]+"\nKontynuować z dostępnymi plikami?","Podgląd niepełny",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            form.Text = "Wybierz pliki do przywrócenia"; form.Size = new Size(1050,660);
                form.StartPosition = FormStartPosition.CenterParent;
                files.Dock = DockStyle.Fill; files.CheckOnClick = true; files.HorizontalScrollbar = true;
                files.BeginUpdate();
                foreach (RestoreFile file in inspection.Files) files.Items.Add(file,true);
                files.EndUpdate();
                FlowLayoutPanel tools = new FlowLayoutPanel(); tools.Dock = DockStyle.Top; tools.AutoSize = true;
                Button all = new Button(), none = new Button(), folder = new Button();
                all.Text = "Wszystkie"; none.Text = "Odznacz"; folder.Text = "Zaznacz folder…"; folder.AutoSize = true;
                all.Click += delegate { for(int i=0;i<files.Items.Count;i++) files.SetItemChecked(i,true); };
                none.Click += delegate { for(int i=0;i<files.Items.Count;i++) files.SetItemChecked(i,false); };
                folder.Click += delegate {
                    using(FolderBrowserDialog picker = new FolderBrowserDialog()) {
                        picker.SelectedPath = Path.GetDirectoryName(job.Manifest);
                        if(picker.ShowDialog(form)!=DialogResult.OK) return;
                        string prefix = picker.SelectedPath.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
                        for(int i=0;i<files.Items.Count;i++)
                            files.SetItemChecked(i,((RestoreFile)files.Items[i]).Source.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
                    }
                };
                tools.Controls.AddRange(new Control[]{all,none,folder});
                Dictionary<string,string> overrides=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);ExtraSelectionTools(tools,files,overrides,form);
                FlowLayoutPanel options = new FlowLayoutPanel(); options.Dock = DockStyle.Bottom; options.AutoSize = true;
                ComboBox conflict = new ComboBox(); conflict.DropDownStyle = ComboBoxStyle.DropDownList;
                conflict.Items.AddRange(new object[]{"Pomiń istniejące","Nadpisz istniejące","Zachowaj obie wersje"});
                conflict.SelectedIndex = job.Overwrite ? 1 : 0; conflict.Width = 165;
                DateTimePicker retention=new DateTimePicker();retention.Format=DateTimePickerFormat.Short;retention.Width=116;retention.ShowCheckBox=true;retention.Value=DateTime.Today.AddDays(30);retention.Checked=false;
                CheckBox trial=new CheckBox();trial.AutoSize=true;trial.Text="Próbne odtworzenie";options.Controls.Add(trial);
                options.Controls.Add(new Label(){Text="Retencja do",AutoSize=true});options.Controls.Add(retention);
                Button start = new Button(); start.Text = "Przywróć wybrane"; start.AutoSize = true;
                options.Controls.AddRange(new Control[]{new Label(){Text="Przy konflikcie",AutoSize=true},conflict,start});
                long selectedSize=0; foreach(RestoreFile file in inspection.Files) selectedSize+=file.Size;
                Label total = new Label(); total.AutoSize=true; total.Text="Wybrano: "+selectedSize.ToString("N0")+" B";
                tools.Controls.Add(total);
                Label comparison=new Label();comparison.Dock=DockStyle.Bottom;comparison.Height=54;comparison.AutoEllipsis=true;
                files.SelectedIndexChanged+=delegate {
                    RestoreFile item=files.SelectedItem as RestoreFile;if(item==null)return;
                    try{
                        FileInfo source=new FileInfo(item.Source),target=new FileInfo(item.Target);
                        comparison.Text="Kopia: "+source.Length.ToString("N0")+" B, "+source.LastWriteTime.ToString("g")+"   →   "+item.Target
                            +Environment.NewLine+(target.Exists?"Plik docelowy: "+target.Length.ToString("N0")+" B, "+target.LastWriteTime.ToString("g"):"Nowy plik");
                    }catch(IOException ex){comparison.Text=ex.Message;}catch(UnauthorizedAccessException ex){comparison.Text=ex.Message;}
                };

                files.ItemCheck += delegate(object sender,ItemCheckEventArgs args) {
                    if(args.CurrentValue!=args.NewValue) selectedSize+=((RestoreFile)files.Items[args.Index]).Size*(args.NewValue==CheckState.Checked?1L:-1L);
                    total.Text="Wybrano: "+selectedSize.ToString("N0")+" B";
                };
                start.Click += delegate {
                    if(files.CheckedItems.Count==0)return;
                    if(MessageBox.Show(form,"Przywrócić pliki: "+files.CheckedItems.Count+" ("+selectedSize.ToString("N0")+" B)?\n"+conflict.Text,"Potwierdź przywracanie",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
                    try {
                        XmlDocument plan=new XmlDocument(); XmlElement root=plan.CreateElement("Restore");plan.AppendChild(root);
                        root.SetAttribute("date",inspection.BackupDate);
                        root.SetAttribute("manifest",job.Manifest);root.SetAttribute("manifestHash",inspection.ManifestHash);
                        root.SetAttribute("mode",conflict.SelectedIndex.ToString());
                        root.SetAttribute("sourceMedium",VolumeIdentity(Path.GetPathRoot(job.Manifest)));
                        if(retention.Checked)root.SetAttribute("until",retention.Value.ToString("yyyy-MM-dd"));
                        string testRoot=null;
                        if(trial.Checked){string parent=PickFolder("Wybierz miejsce próbnego odtworzenia");if(parent==null)return;testRoot=Path.Combine(parent,"KCS-Proba-"+Guid.NewGuid().ToString("N"));}
                        Dictionary<string,string> media=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
                        foreach(RestoreFile item in files.CheckedItems) {
                            XmlElement row=plan.CreateElement("File");
                            string target=testRoot==null?item.Target:Path.Combine(testRoot,item.Source.Substring(Path.GetDirectoryName(job.Manifest).TrimEnd(Path.DirectorySeparatorChar).Length+1));
                            string drive=Path.GetPathRoot(target);if(!media.ContainsKey(drive))media[drive]=VolumeIdentity(drive);
                            row.SetAttribute("medium",media[drive]);row.SetAttribute("src",item.Source);row.SetAttribute("dst",target);
                            if(overrides.ContainsKey(item.Source))row.SetAttribute("mode",overrides[item.Source]);
                            row.SetAttribute("hash",item.ExpectedHash??"");root.AppendChild(row);
                        }
                        Directory.CreateDirectory(RestoreSessions);
                        string preflight=MediaPreflight(root,new Dictionary<int,string[]>());
                        if(MessageBox.Show(form,preflight+"\nUruchomić zapis?","Nośniki docelowe i miejsce",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                        string path=Path.Combine(RestoreSessions,DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")+".xml");
                        SaveXmlSafely(plan,path,0);form.Close();RunRestoreSession(path);
                    } catch(Exception ex){MessageBox.Show(ex.Message);}
                };
                form.Controls.Add(files);form.Controls.Add(comparison);form.Controls.Add(tools);form.Controls.Add(options);form.ShowDialog(this);
            }
        }

        private static string PhysicalMediaName(string root)
        {
            if(root.StartsWith(@"\\"))return "Udział sieciowy "+root;
            try{
                DriveInfo drive=new DriveInfo(root);if(drive.DriveType==DriveType.Network)return "Udział sieciowy "+VolumeIdentity(root);
                string device=root.Substring(0,2);
                using(var partitions=new ManagementObjectSearcher("ASSOCIATORS OF {Win32_LogicalDisk.DeviceID='"+device+"'} WHERE AssocClass=Win32_LogicalDiskToPartition")){
                    foreach(ManagementObject part in partitions.Get()){
                        using(var disks=new ManagementObjectSearcher("ASSOCIATORS OF {"+part.Path.RelativePath+"} WHERE AssocClass=Win32_DiskDriveToDiskPartition")){
                            foreach(ManagementObject disk in disks.Get())return Convert.ToString(disk["Model"])+"  |  S/N "+Convert.ToString(disk["SerialNumber"]);
                        }
                    }
                }return drive.VolumeLabel;
            }catch{return "Model niedostępny";}
        }
        private static string FileIssue(string path)
        {
            try {
                FileAttributes attr=File.GetAttributes(path);
                if((attr & FileAttributes.Offline)!=0 || (((int)attr & 0x00440000)!=0))return "Plik na żądanie. Pobierz zawartość lokalnie przed odzyskaniem: "+path;
            }catch(UnauthorizedAccessException){return "Brak dostępu do "+path;}catch(IOException){}
            return "";
        }
        private static string LockedVolumeHint(string path)
        {
            try{
                string root=Path.GetPathRoot(path);
                if(root.Length<2||root[1]!=':')return "";
                using(var q=new ManagementObjectSearcher(@"root\CIMV2\Security\MicrosoftVolumeEncryption","SELECT * FROM Win32_EncryptableVolume WHERE DriveLetter='"+root.Substring(0,2)+"'"))
                    foreach(ManagementObject v in q.Get())using(var state=v.InvokeMethod("GetLockStatus",null,null)){
                        if(state!=null && Convert.ToUInt32(state["LockStatus"])==1)return " Wolumin BitLocker jest zablokowany.";
                    }
            }catch{}
            return "";
        }
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
        private static extern bool GetVolumeNameForVolumeMountPoint(string mount,StringBuilder name,int length);
        [DllImport("mpr.dll",CharSet=CharSet.Unicode)]
        private static extern int WNetGetConnection(string drive,StringBuilder remote,ref int length);
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
        private static extern bool GetDiskFreeSpaceEx(string directory,out ulong available,out ulong capacity,out ulong free);

        private static string VolumeIdentity(string root)
        {
            root=Path.GetPathRoot(Path.GetFullPath(root));
            if(root.StartsWith(@"\\"))return root.TrimEnd('\\');
            StringBuilder value=new StringBuilder(2048);int length=value.Capacity;
            if(WNetGetConnection(root.Substring(0,2),value,ref length)==0)return value.ToString().TrimEnd('\\');
            if(GetVolumeNameForVolumeMountPoint(root,value,value.Capacity))return value.ToString();
            throw new IOException("Nie można rozpoznać nośnika "+root+LockedVolumeHint(root));
        }
        private static string MountedPath(string path,string identity)
        {
            if(String.IsNullOrEmpty(identity))return path;
            string root=Path.GetPathRoot(path);
            try{if(String.Equals(VolumeIdentity(root),identity,StringComparison.OrdinalIgnoreCase))return path;}catch(IOException){}
            string relative=path.Substring(root.Length).TrimStart('\\');
            if(identity.StartsWith(@"\\") && !identity.StartsWith(@"\\?\"))return Path.Combine(identity,relative);
            foreach(DriveInfo drive in DriveInfo.GetDrives()){
                try{if(drive.IsReady && String.Equals(VolumeIdentity(drive.Name),identity,StringComparison.OrdinalIgnoreCase))return Path.Combine(drive.Name,relative);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
            throw new IOException("Podłącz nośnik zapisany dla "+root+" ("+identity+").");
        }
        private static string MediaPreflight(XmlElement plan,Dictionary<int,string[]> checkpoints,string sessionPath=null)
        {
            Dictionary<string,long> used=new Dictionary<string,long>(),peak=new Dictionary<string,long>();
            Dictionary<string,string> roots=new Dictionary<string,string>();
            int i=0;
            foreach(XmlElement f in plan.SelectNodes("File")){
                string[] mark;bool known=checkpoints.TryGetValue(i++,out mark);
                if(known && (mark[1]=="DONE"||mark[1]=="SKIP"))continue;
                string dst=MountedPath(f.GetAttribute("dst"),f.GetAttribute("medium"));
                string src=MountedPath(f.GetAttribute("src"),plan.GetAttribute("sourceMedium"));
                string mode=f.HasAttribute("mode")?f.GetAttribute("mode"):plan.GetAttribute("mode");
                FileInfo dest=new FileInfo(dst);if(mode=="0" && dest.Exists)continue;
                string root=Path.GetPathRoot(dst),id=f.GetAttribute("medium");if(id.Length==0)id=VolumeIdentity(root);
                if(!used.ContainsKey(id)){used[id]=0;peak[id]=0;roots[id]=root;}
                long bytes=new FileInfo(src).Length;
                long allocated=0;
                if(sessionPath!=null){
                    string staging=Path.Combine(Path.GetDirectoryName(dst),".kcs-"+Path.GetFileNameWithoutExtension(sessionPath)+"-"+(i-1)+".part");
                    if(File.Exists(staging))allocated=Math.Min(bytes,new FileInfo(staging).Length);
                }
                bytes-=allocated;
                peak[id]=Math.Max(peak[id],checked(used[id]+bytes));
                used[id]+=bytes-(mode=="1" && dest.Exists?dest.Length:0);
            }
            StringBuilder report=new StringBuilder();
            foreach(string id in peak.Keys){
                ulong avail,cap,free;string root=roots[id];
                if(!GetDiskFreeSpaceEx(root.EndsWith("\\")?root:root+"\\",out avail,out cap,out free))throw new IOException("Nie można odczytać wolnego miejsca: "+root);
                report.AppendLine(PhysicalMediaName(root)+"  |  "+root+"  "+id+"\r\nPojemność "+cap.ToString("N0")+" B, wolne "+avail.ToString("N0")+" B, wymagane do "+peak[id].ToString("N0")+" B.");
                if((ulong)peak[id]>avail)throw new IOException("Za mało miejsca. "+report);
            }
            return report.ToString();
        }
        private static void TransferBlocks(string source,string stage,BackgroundWorker task)
        {
            const int block=4*1024*1024;
            byte[] input=new byte[block],prior=new byte[block];
            using(FileStream src=new FileStream(source,FileMode.Open,FileAccess.Read,FileShare.Read))
            using(FileStream partial=new FileStream(stage,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
                if(partial.Length>src.Length)partial.SetLength(0);
                Stopwatch timer=Stopwatch.StartNew();long written=0,last=-1000;
                while(src.Position<src.Length){
                    if(task!=null && task.CancellationPending)throw new OperationCanceledException();
                    int size=(int)Math.Min(block,src.Length-src.Position);long at=src.Position;
                    ReadBlock(src,input,size);
                    bool match=partial.Length-at>=size;
                    if(match){
                        ReadBlock(partial,prior,size);
                        for(int k=0;k<size;k++)if(prior[k]!=input[k]){match=false;break;}
                    }
                    if(!match){partial.Position=at;partial.SetLength(at);partial.Write(input,0,size);written+=size;}
                    if(task!=null && timer.ElapsedMilliseconds-last>=750){
                        last=timer.ElapsedMilliseconds;double speed=written/Math.Max(.001,timer.Elapsed.TotalSeconds);
                        task.ReportProgress(0,Path.GetFileName(source)+"  "+(src.Position/1048576.0).ToString("F1")+" / "+(src.Length/1048576.0).ToString("F1")+" MiB  •  "+(speed/1048576).ToString("F1")+" MiB/s"+(speed>0?"  •  ok. "+Math.Ceiling((src.Length-src.Position)/speed)+" s":""));
                    }
                }
                partial.Flush(true);
            }
        }
        private static void ReadBlock(Stream stream,byte[] buffer,int length)
        {
            int done=0;while(done<length){int read=stream.Read(buffer,done,length-done);if(read==0)throw new EndOfStreamException();done+=read;}
        }
        private static Button ActionButton(FlowLayoutPanel bar,string title,Action action)
        {
            Button b=new Button();b.Text=title;b.AutoSize=true;
            b.Click+=delegate{try{action();}catch(Exception ex){MessageBox.Show(ex.Message,title);}};
            bar.Controls.Add(b);return b;
        }
        private string PickFolder(string title)
        {
            using(FolderBrowserDialog d=new FolderBrowserDialog()){d.Description=title;return d.ShowDialog(this)==DialogResult.OK?d.SelectedPath:null;}
        }
        private void WorkResult(string title,Func<string> operation)
        {
            if(isBusy)return;BackgroundWorker w=new BackgroundWorker();SetBusy(true,title);
            w.DoWork+=delegate(object sender,DoWorkEventArgs args){args.Result=operation();};
            w.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs args){
                SetBusy(false,"");w.Dispose();
                if(args.Error!=null){MessageBox.Show(args.Error.Message,title);return;}
                using(Form f=new Form()){f.Text=title;f.Size=new Size(800,490);f.StartPosition=FormStartPosition.CenterParent;
                    TextBox t=new TextBox();t.Dock=DockStyle.Fill;t.Multiline=true;t.ReadOnly=true;t.ScrollBars=ScrollBars.Both;t.WordWrap=false;t.Text=(string)args.Result;f.Controls.Add(t);f.ShowDialog(this);}
            };w.RunWorkerAsync();
        }
        private static IEnumerable<string> SnapshotFiles(string path)
        {
            foreach(string file in Directory.GetFiles(path)){
                if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException("Plik wymaga sprawdzenia lokalnego lub pobrania z chmury: "+file);
                yield return file;
            }
            foreach(string sub in Directory.GetDirectories(path)){
                if((File.GetAttributes(sub)&FileAttributes.ReparsePoint)!=0)throw new IOException("Folder zawiera odsyłacz: "+sub);
                foreach(string file in SnapshotFiles(sub))yield return file;
            }
        }
        private const string StoreMarker="KCS-167-store-v1";
        private void AddSnapshot()
        {
            string source=PickFolder("Wybierz folder danych");if(source==null)return;
            string parent=PickFolder("Wybierz dysk lub folder przechowywania wersji");if(parent==null)return;
            string vault=Path.Combine(parent,"KCS-Wersje");
            string prefix=source.TrimEnd('\\')+"\\";
            if((vault+"\\").StartsWith(prefix,StringComparison.OrdinalIgnoreCase)||prefix.StartsWith(vault+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("Wybierz osobne miejsce na kopie.");
            WorkResult("Kopia przyrostowa",delegate{
                if(Directory.Exists(vault) && !File.Exists(Path.Combine(vault,StoreMarker)))throw new IOException("Istniejący katalog nie jest magazynem KCS.");
                Directory.CreateDirectory(vault);File.WriteAllText(Path.Combine(vault,StoreMarker),StoreMarker);
                using(FileStream guard=new FileStream(Path.Combine(vault,"store.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
                    string blobs=Path.Combine(vault,"objects");Directory.CreateDirectory(blobs);
                    XmlDocument d=new XmlDocument();XmlElement root=d.CreateElement("Snapshot");d.AppendChild(root);root.SetAttribute("source",source);root.SetAttribute("time",DateTime.Now.ToString("s"));
                    long added=0,total=0;
                    foreach(string file in SnapshotFiles(source)){
                        string hash=HashFile(file),blob=Path.Combine(blobs,hash);long size=new FileInfo(file).Length;
                        if(!File.Exists(blob)){
                            string tmp=blob+"."+Guid.NewGuid().ToString("N")+".tmp";
                            try{File.Copy(file,tmp,false);File.SetAttributes(tmp,FileAttributes.Normal);if(HashFile(tmp)!=hash)throw new IOException("Źródło zmieniło się: "+file);File.Move(tmp,blob);added+=size;}
                            finally{if(File.Exists(tmp))File.Delete(tmp);}
                        }else if(new FileInfo(blob).Length!=size || HashFile(blob)!=hash)throw new IOException("Uszkodzony obiekt: "+blob);
                        XmlElement row=d.CreateElement("File");row.SetAttribute("name",file.Substring(prefix.Length));row.SetAttribute("hash",hash);row.SetAttribute("size",size.ToString());root.AppendChild(row);total+=size;
                    }
                    string name=DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8)+".snapshot.xml";
                    SaveXmlSafely(d,Path.Combine(vault,name),0);
                    return name+"\r\nDane wersji: "+total.ToString("N0")+" B\r\nNowo zapisane: "+added.ToString("N0")+" B";
                }
            });
        }
        private string PickSnapshot()
        {
            using(OpenFileDialog d=new OpenFileDialog()){d.Filter="Wersja kopii KCS|*.snapshot.xml";return d.ShowDialog(this)==DialogResult.OK?d.FileName:null;}
        }
        private static Dictionary<string,string> ReadSnapshot(string path)
        {
            XmlDocument d=new XmlDocument();d.XmlResolver=null;d.Load(path);
            if(d.DocumentElement.Name!="Snapshot")throw new InvalidDataException("Nieprawidłowa wersja kopii.");
            Dictionary<string,string> files=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach(XmlElement e in d.DocumentElement.SelectNodes("File")){
                string rel=e.GetAttribute("name"),hash=e.GetAttribute("hash");
                if(rel.Length==0 || Path.IsPathRooted(rel)||rel.Contains(":")||Array.IndexOf(rel.Replace('/','\\').Split('\\'),"..")>=0||!Regex.IsMatch(hash,"^[a-f0-9]{64}$"))throw new InvalidDataException("Nieprawidłowy wpis wersji.");
                files.Add(rel,hash);
            }
            return files;
        }
        private void CompareSnapshots()
        {
            string a=PickSnapshot();if(a==null)return;string b=PickSnapshot();if(b==null)return;
            WorkResult("Różnice między wersjami",delegate{
                var first=ReadSnapshot(a);var second=ReadSnapshot(b);StringBuilder text=new StringBuilder();
                foreach(var file in second){string old;if(!first.TryGetValue(file.Key,out old))text.AppendLine("+ "+file.Key);else if(old!=file.Value)text.AppendLine("Zmieniony: "+file.Key);}
                foreach(string name in first.Keys)if(!second.ContainsKey(name))text.AppendLine("Brak w drugiej kopii: "+name);
                return text.Length==0?"Wersje mają identyczną zawartość.":text.ToString();
            });
        }
        private void RecoverSnapshot()
        {
            string path=PickSnapshot();if(path==null)return;var entries=ReadSnapshot(path);
            using(Form f=new Form()){
                f.Text="Pliki z wybranej wersji";f.Size=new Size(700,480);CheckedListBox list=new CheckedListBox();list.Dock=DockStyle.Fill;list.CheckOnClick=true;
                foreach(string name in entries.Keys)list.Items.Add(name,true);FlowLayoutPanel actions=new FlowLayoutPanel();actions.AutoSize=true;actions.Dock=DockStyle.Bottom;
                ActionButton(actions,"Odznacz wszystkie",delegate{for(int i=0;i<list.Items.Count;i++)list.SetItemChecked(i,false);});
                ActionButton(actions,"Odtwórz wybrane",delegate{
                    if(list.CheckedItems.Count==0)return;string target=PickFolder("Wybierz miejsce na nowy folder odtworzenia");if(target==null)return;
                    List<string> selected=new List<string>();foreach(string name in list.CheckedItems)selected.Add(name);
                    string output=Path.Combine(target,"Odtworzone-"+Guid.NewGuid().ToString("N"));f.Close();
                    WorkResult("Odtworzenie wersji",delegate{
                        foreach(string name in selected){
                            string dst=Path.GetFullPath(Path.Combine(output,name));
                            if(!dst.StartsWith(output+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("Nieprawidłowy cel.");
                            Directory.CreateDirectory(Path.GetDirectoryName(dst));string blob=Path.Combine(Path.GetDirectoryName(path),"objects",entries[name]);string tmp=dst+"."+Guid.NewGuid().ToString("N")+".part";
                            try{File.Copy(blob,tmp,false);if(HashFile(tmp)!=entries[name])throw new IOException("Niezgodna suma: "+name);File.Move(tmp,dst);}finally{if(File.Exists(tmp))File.Delete(tmp);}
                        }return "Odtworzono "+selected.Count+" plików do "+output;
                    });
                });f.Controls.Add(list);f.Controls.Add(actions);f.ShowDialog(this);
            }
        }
        private void ReviewRetention167(string session)
        {
            XmlDocument plan=new XmlDocument();plan.XmlResolver=null;plan.Load(session);
            var root=plan.DocumentElement; DateTime until;
            if(!DateTime.TryParse(root.GetAttribute("until"),out until)||until.Date>DateTime.Today)throw new IOException("Termin przeglądu jeszcze nie upłynął lub nie został ustawiony.");
            string manifest=MountedPath(root.GetAttribute("manifest"),root.GetAttribute("sourceMedium"));
            if(!String.Equals(HashFile(manifest),root.GetAttribute("manifestHash"),StringComparison.OrdinalIgnoreCase))throw new IOException("Manifest kopii zmienił się.");
            string folder=Path.GetDirectoryName(manifest),name=Path.GetFileName(folder);
            if(String.IsNullOrEmpty(name)||String.Equals(folder.TrimEnd('\\'),Path.GetPathRoot(folder).TrimEnd('\\'),StringComparison.OrdinalIgnoreCase))throw new IOException("Wybierz katalog konkretnej kopii.");
            XmlDocument backup=new XmlDocument();backup.XmlResolver=null;backup.Load(manifest);
            if(backup.DocumentElement.Name!="NaprawaPCBackup")throw new IOException("Niepoprawny katalog kopii.");
            using(Form f=new Form()){
                f.Text="Retencja — przegląd zawartości";f.Size=new Size(800,500);
                ListBox list=new ListBox();list.Dock=DockStyle.Fill;list.HorizontalScrollbar=true;
                foreach(string item in Directory.GetFileSystemEntries(folder))list.Items.Add(item);
                FlowLayoutPanel actions=new FlowLayoutPanel();actions.AutoSize=true;actions.Dock=DockStyle.Bottom;
                ActionButton(actions,"Otwórz folder",delegate{Process.Start("explorer.exe","\""+folder+"\"");});
                ActionButton(actions,"Przenieś kopię do przeglądu przed usunięciem",delegate{
                    string target=folder+".do-usuniecia-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    if(MessageBox.Show(f,"Przenieść cały wskazany katalog?\n"+folder+"\nNowa lokalizacja: "+target+"\nWznowienie z dotychczasowej ścieżki będzie wymagało przywrócenia nazwy folderu.","Zatwierdź zmianę lokalizacji",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
                    Directory.Move(folder,target);File.WriteAllText(session+".retencja",target);f.Close();
                });
                f.Controls.Add(list);f.Controls.Add(actions);f.ShowDialog(this);
            }
        }
        private void RestoreTools167()
        {
            using(Form f=new Form()){
                f.Text="Kopie i sesje odzyskiwania";f.Size=new Size(850,525);f.StartPosition=FormStartPosition.CenterParent;
                ListBox list=new ListBox();list.Dock=DockStyle.Fill;list.HorizontalScrollbar=true;
                FlowLayoutPanel bar=new FlowLayoutPanel();bar.Dock=DockStyle.Bottom;bar.AutoSize=true;
                Directory.CreateDirectory(RestoreSessions);
                List<string> paths=new List<string>();
                foreach(string path in Directory.GetFiles(RestoreSessions,"*.xml")){
                    try{
                        XmlDocument d=new XmlDocument();d.XmlResolver=null;d.Load(path);var root=d.DocumentElement;if(root.Name!="Restore")continue;
                        string state=File.Exists(path+".status")?File.ReadAllText(path+".status"):"Do sprawdzenia";
                        DateTime until;string retention=DateTime.TryParse(root.GetAttribute("until"),out until)&&until.Date<=DateTime.Today?"  •  termin retencji minął":"";
                        paths.Add(path);list.Items.Add(File.GetLastWriteTime(path).ToString("g")+"  "+state+retention);
                    }catch(IOException){}catch(XmlException){}
                }
                Func<string> pick=delegate{if(list.SelectedIndex<0)throw new IOException("Wybierz sesję.");return paths[list.SelectedIndex];};
                ActionButton(bar,"Wznów / ponów błędne",delegate{string p=pick();f.Close();RunRestoreSession(p);});
                ActionButton(bar,"Otwórz raport",delegate{string p=pick()+".raport.txt";if(!File.Exists(p))throw new IOException("Brak raportu.");Process.Start("notepad.exe","\""+p+"\"");});
                ActionButton(bar,"Raport odzyskiwania PDF",delegate{string p=pick();XmlDocument d=new XmlDocument();d.XmlResolver=null;d.Load(p+".wynik");var x=d.DocumentElement;
                    RestoreOutcome r=new RestoreOutcome();r.Source=x.GetAttribute("src");r.Destination=x.GetAttribute("dst");r.TargetVolumes=x.GetAttribute("volumes");r.Total=Int32.Parse(x.GetAttribute("total"));r.Done=Int32.Parse(x.GetAttribute("done"));r.Skipped=Int32.Parse(x.GetAttribute("skip"));r.Errors=Int32.Parse(x.GetAttribute("errors"));r.Session=p;DateTime finished;if(DateTime.TryParse(x.GetAttribute("finished"),out finished))r.Finished=finished;
                    r.Details.AddRange(File.ReadAllLines(p+".raport.txt"));ShowRestoreOutcome(r);});
                ActionButton(bar,"Przegląd retencji",delegate{ReviewRetention167(pick());});
                ActionButton(bar,"Nowa wersja przyrostowa",delegate{f.Close();AddSnapshot();});
                ActionButton(bar,"Porównaj wersje",delegate{f.Close();CompareSnapshots();});
                ActionButton(bar,"Odtwórz wersję",delegate{f.Close();RecoverSnapshot();});
                f.Controls.Add(list);f.Controls.Add(bar);f.ShowDialog(this);
            }
        }
        private static void SaveOutcome167(string session,RestoreOutcome r)
        {
            r.Session=session;XmlDocument d=new XmlDocument();var x=d.CreateElement("Result");d.AppendChild(x);
            x.SetAttribute("finished",r.Finished.ToString("o"));x.SetAttribute("src",r.Source);x.SetAttribute("dst",r.Destination);x.SetAttribute("volumes",r.TargetVolumes);
            x.SetAttribute("total",r.Total.ToString());x.SetAttribute("done",r.Done.ToString());x.SetAttribute("skip",r.Skipped.ToString());x.SetAttribute("errors",r.Errors.ToString());
            string output=session+".wynik",tmp=output+"."+Guid.NewGuid().ToString("N")+".tmp";try{d.Save(tmp);if(File.Exists(output))File.Replace(tmp,output,null);else File.Move(tmp,output);}finally{if(File.Exists(tmp))File.Delete(tmp);}File.WriteAllText(session+".status",r.Done+r.Skipped==r.Total && r.Errors==0?"Zakończona":"Wymaga uwagi");
        }

        private void ExtraSelectionTools(FlowLayoutPanel bar,CheckedListBox files,Dictionary<string,string> overrides,Form owner)
        {
            ComboBox type=new ComboBox();type.DropDownStyle=ComboBoxStyle.DropDownList;
            type.Items.AddRange(new object[]{"Wszystkie typy","Zdjęcia","Dokumenty","Poczta","Projekty"});type.SelectedIndex=0;
            TextBox term=new TextBox();DateTimePicker from=new DateTimePicker(),to=new DateTimePicker();
            foreach(var date in new DateTimePicker[]{from,to}){date.Format=DateTimePickerFormat.Short;date.ShowCheckBox=true;date.Checked=false;date.Width=112;}
            bar.Controls.Add(type);bar.Controls.Add(new Label(){Text="Nazwa",AutoSize=true});bar.Controls.Add(term);bar.Controls.Add(new Label(){Text="Od / do",AutoSize=true});bar.Controls.Add(from);bar.Controls.Add(to);
            string[] patterns={"",".jpg.jpeg.png.heic.tif.tiff.raw.dng.webp.",".pdf.doc.docx.xls.xlsx.odt.txt.rtf.",".eml.pst.ost.mbox.msg.",".cs.cpp.py.sln.dwg.psd.blend."};
            ActionButton(bar,"Zaznacz według filtra",delegate{
                for(int i=0;i<files.Items.Count;i++){RestoreFile item=(RestoreFile)files.Items[i];var fi=new FileInfo(item.Source);string ext=fi.Extension.ToLowerInvariant();
                    bool matches=fi.Name.IndexOf(term.Text,StringComparison.OrdinalIgnoreCase)>=0 && (type.SelectedIndex==0 || (ext.Length>1 && patterns[type.SelectedIndex].Contains(ext+".")));
                    files.SetItemChecked(i,matches && (!from.Checked || fi.LastWriteTime.Date>=from.Value.Date) && (!to.Checked || fi.LastWriteTime.Date<=to.Value.Date));}
            });
            string preset=Path.Combine(RestoreSessions,"filtr.txt");
            ActionButton(bar,"Zapisz filtr",delegate{Directory.CreateDirectory(RestoreSessions);File.WriteAllLines(preset,new string[]{type.SelectedIndex.ToString(),term.Text,from.Checked?from.Value.ToString("yyyy-MM-dd"):"",to.Checked?to.Value.ToString("yyyy-MM-dd"):""});});
            ActionButton(bar,"Wczytaj filtr",delegate{string[] v=File.ReadAllLines(preset);type.SelectedIndex=Int32.Parse(v[0]);term.Text=v[1];DateTime date;from.Checked=DateTime.TryParse(v[2],out date);if(from.Checked)from.Value=date;to.Checked=DateTime.TryParse(v[3],out date);if(to.Checked)to.Value=date;});
            ActionButton(bar,"Konflikty i decyzje",delegate{
                List<RestoreFile> items=new List<RestoreFile>();foreach(RestoreFile item in files.CheckedItems)if(File.Exists(item.Target))items.Add(item);
                if(items.Count==0){MessageBox.Show("Wybrane pliki nie mają konfliktów.");return;}
                using(Form dialog=new Form()){
                    dialog.Text="Porównanie konfliktów";dialog.Size=new Size(900,520);
                    ListBox lst=new ListBox();lst.Dock=DockStyle.Fill;lst.HorizontalScrollbar=true;FlowLayoutPanel actions=new FlowLayoutPanel();actions.Dock=DockStyle.Bottom;actions.AutoSize=true;
                    foreach(var item in items){var a=new FileInfo(item.Source);var b=new FileInfo(item.Target);
                        lst.Items.Add((a.LastWriteTimeUtc>b.LastWriteTimeUtc?"Kopia nowsza":a.LastWriteTimeUtc<b.LastWriteTimeUtc?"Kopia starsza":"Ta sama data")+" | "+a.Length+" / "+b.Length+" B | "+item.Target);}
                    ActionButton(actions,"Porównaj SHA-256",delegate{if(lst.SelectedIndex<0)return;var item=items[lst.SelectedIndex];WorkResult("SHA-256",delegate{return HashFile(item.Source)==HashFile(item.Target)?"Identyczna zawartość":"Różna zawartość";});});
                    string[] labels={"Pomiń","Nadpisz","Zachowaj obie"};for(int k=0;k<labels.Length;k++){int mode=k;ActionButton(actions,labels[k],delegate{if(lst.SelectedIndex<0)return;var item=items[lst.SelectedIndex];overrides[item.Source]=mode.ToString();lst.Items[lst.SelectedIndex]=labels[mode]+" | "+item.Target;});}
                    dialog.Controls.Add(lst);dialog.Controls.Add(actions);dialog.ShowDialog(owner);
                }
            });
        }

        private void ResumeRestoreSession()
        {
            if(isBusy)return;
            Directory.CreateDirectory(RestoreSessions);
            using(OpenFileDialog dlg=new OpenFileDialog()) {
                dlg.InitialDirectory=RestoreSessions;dlg.Filter="Sesje przywracania|*.xml";
                if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                if(!String.Equals(Path.GetDirectoryName(dlg.FileName),RestoreSessions,StringComparison.OrdinalIgnoreCase))return;
                RunRestoreSession(dlg.FileName);
            }
        }
        private void RunRestoreSession(string path)
        {
            BackgroundWorker task=new BackgroundWorker(); task.WorkerReportsProgress=true;task.WorkerSupportsCancellation=true;
            Form progressForm=new Form();progressForm.Text="Przywracanie danych";progressForm.Size=new Size(640,155);Label line=new Label();line.Dock=DockStyle.Fill;
            Button pause=new Button();pause.Dock=DockStyle.Bottom;pause.Text="Pauza i zapis postępu";pause.Click+=delegate{task.CancelAsync();pause.Enabled=false;};
            progressForm.Controls.Add(line);progressForm.Controls.Add(pause);progressForm.Show(this);
            progressForm.FormClosing+=delegate{if(task.IsBusy)task.CancelAsync();};
            task.ProgressChanged+=delegate(object sender,ProgressChangedEventArgs p){if(!line.IsDisposed)line.Text=Convert.ToString(p.UserState);};
            task.ProgressChanged+=WorkerProgress;
            task.DoWork+=delegate(object sender,DoWorkEventArgs args){args.Result=ExecuteRestoreSession(path,task);};
            task.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs args){
                SetBusy(false,"");progressForm.Dispose();task.Dispose();
                if(args.Error!=null){MessageBox.Show(args.Error.Message+"\nPo usunięciu przyczyny kliknij Wznów.","Przywracanie zatrzymane");return;}
                var outcome=(RestoreOutcome)args.Result;ShowRestoreOutcome(outcome);
            };
            SetBusy(true,"Przywracanie danych…");task.RunWorkerAsync();
        }

        private class RestoreOutcome {
            public int Done,Skipped,Errors;
            public DateTime Finished=DateTime.Now;public string Session,Source,Destination,TargetVolumes; public int Total;
            public readonly List<string> Details=new List<string>();
        }
        private static RestoreOutcome ExecuteRestoreSession(string path,BackgroundWorker task)
        {
            using(FileStream guard=new FileStream(path+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
                XmlDocument plan=new XmlDocument();plan.XmlResolver=null;plan.Load(path);
                XmlElement root=plan.DocumentElement;
                string manifest=MountedPath(root.GetAttribute("manifest"),root.GetAttribute("sourceMedium"));
                if(!String.Equals(HashFile(manifest),root.GetAttribute("manifestHash"),StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Podłącz tę samą kopię. Zmienił się manifest Backup.xml.");
                RestoreOutcome result=new RestoreOutcome();
                result.Source=Path.GetDirectoryName(manifest);HashSet<string> destinations=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                XmlNodeList rows=root.SelectNodes("File"); string mode=root.GetAttribute("mode");
                result.Total=rows.Count; HashSet<string> volumes=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach(XmlElement row in rows)volumes.Add(Path.GetPathRoot(row.GetAttribute("dst")));
                result.TargetVolumes=String.Join(", ",new List<string>(volumes).ToArray());
                string journal=path+".progress";
                Dictionary<int,string[]> checkpoints=new Dictionary<int,string[]>();
                if(File.Exists(journal))foreach(string line in File.ReadLines(journal)){
                    string[] fields=line.Split('|');int index;
                    if(fields.Length==4 && Int32.TryParse(fields[0],out index))checkpoints[index]=fields;
                }
                MediaPreflight(root,checkpoints,path);
                Stopwatch sessionClock=Stopwatch.StartNew();
                double previousUpdate=0;
                if(task!=null)task.ReportProgress(0,"Zaplanowano: "+rows.Count+" plików. Wpisy w dzienniku: "+checkpoints.Count);
                for(int i=0;i<rows.Count;i++){
                    XmlElement row=(XmlElement)rows[i];
                    string src=MountedPath(row.GetAttribute("src"),root.GetAttribute("sourceMedium")),dst=MountedPath(row.GetAttribute("dst"),row.GetAttribute("medium"));
                    mode=row.HasAttribute("mode")?row.GetAttribute("mode"):root.GetAttribute("mode");
                    if(task!=null && task.CancellationPending)break;
                    double seconds=sessionClock.Elapsed.TotalSeconds;
                    if(task!=null && i>0 && seconds>=3 && seconds-previousUpdate>=1){
                        previousUpdate=seconds;
                        double remaining=seconds*(rows.Count-i)/i;
                        string estimate=remaining<8640000?TimeSpan.FromSeconds(remaining).ToString("g"):"ponad 100 dni";
                        task.ReportProgress((int)(100.0*i/rows.Count),"Przetworzono "+i+" / "+rows.Count+" • pozostało orientacyjnie "+estimate+" (według liczby plików)");
                    }
                    destinations.Add(Path.GetDirectoryName(dst));
                    string stage=null;
                    try {
                        string backupPrefix=Path.GetFullPath(result.Source).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
                        if(!Path.GetFullPath(src).StartsWith(backupPrefix,StringComparison.OrdinalIgnoreCase) || Path.GetFullPath(dst).StartsWith(backupPrefix,StringComparison.OrdinalIgnoreCase))
                            throw new IOException("Nieprawidłowa lokalizacja źródła lub celu.");
                        string[] mark;
                        bool pending=checkpoints.TryGetValue(i,out mark);
                        if(pending){
                            dst=MountedPath(Encoding.UTF8.GetString(Convert.FromBase64String(mark[3])),row.GetAttribute("medium"));
                            if(mark[1]=="SKIP"){result.Skipped++;result.Details.Add("Pominięto: "+dst);continue;}
                            if(File.Exists(dst) && HashFile(dst)==mark[2]){result.Done++;result.Details.Add("Zweryfikowano: "+dst);continue;}
                            if(mark[1]=="DONE")throw new IOException("Poprzednio przywrócony plik uległ zmianie.");
                        }
                        File.GetAttributes(src);
                        if(!pending && File.Exists(dst)){
                            if(mode=="0"){RecordRestore(journal,i,"SKIP","",dst);result.Skipped++;result.Details.Add("Pominięto: "+dst);continue;}
                            if(mode=="2"){
                                string baseName=Path.Combine(Path.GetDirectoryName(dst),Path.GetFileNameWithoutExtension(dst)+" (z kopii "+root.GetAttribute("date")+")");
                                string ext=Path.GetExtension(dst);int suffix=1;dst=baseName+ext;
                                while(File.Exists(dst)||Directory.Exists(dst))dst=baseName+" "+(++suffix)+ext;
                            }
                        }
                        Directory.CreateDirectory(Path.GetDirectoryName(dst));
                        stage=Path.Combine(Path.GetDirectoryName(dst),".kcs-"+Path.GetFileNameWithoutExtension(path)+"-"+i+".part");
                        string issue=FileIssue(src);if(issue.Length>0)throw new IOException(issue);
                        TransferBlocks(src,stage,task);
                        string digest=HashFile(stage),expected=row.GetAttribute("hash");
                        if(digest!=HashFile(src) || (expected.Length>0 && !String.Equals(expected,digest,StringComparison.OrdinalIgnoreCase)))
                            throw new IOException("Niezgodna suma SHA-256.");
                        RecordRestore(journal,i,"READY",digest,dst);
                        MountedPath(dst,row.GetAttribute("medium"));File.SetLastWriteTimeUtc(stage,File.GetLastWriteTimeUtc(src));
                        if(mode=="1" && File.Exists(dst))File.Replace(stage,dst,null);else File.Move(stage,dst);
                        stage=null;RecordRestore(journal,i,"DONE",digest,dst);result.Done++;result.Details.Add("Odzyskano: "+dst);
                    } catch(OperationCanceledException){break;} catch(Exception ex){
                        int code=Marshal.GetHRForException(ex) & 65535;
                        string why=ex is UnauthorizedAccessException?"Brak uprawnień":code==32?"Plik zajęty":code==112?"Brak miejsca":code==53||code==64?"Utracono połączenie NAS":code==206?"Za długa ścieżka":code==21?"Nośnik niedostępny lub zablokowany":"Błąd odczytu lub zapisu";
                        result.Errors++;result.Details.Add(why+LockedVolumeHint(src)+": "+src+" — "+ex.Message);
                        if(!Directory.Exists(result.Source) || !Directory.Exists(Path.GetPathRoot(dst)))break;
                    }
                    if(task!=null && previousUpdate==0 && i%25==0)task.ReportProgress(0,"Przywracanie: "+(i+1)+" / "+rows.Count);
                }
                result.Destination=String.Join(", ",new List<string>(destinations).ToArray());
                string report="Przywrócono: "+result.Done+"; pominięto: "+result.Skipped+"; błędy: "+result.Errors+"\r\n"+String.Join("\r\n",result.Details.ToArray());
                File.WriteAllText(path+".raport.txt",report,Encoding.UTF8);SaveOutcome167(path,result);
                return result;
            }
        }
        private static void RecordRestore(string journal,int index,string state,string digest,string destination)
        {
            string line=index+"|"+state+"|"+digest+"|"+Convert.ToBase64String(Encoding.UTF8.GetBytes(destination));
            using(FileStream stream=new FileStream(journal,FileMode.Append,FileAccess.Write,FileShare.Read)){
                byte[] bytes=Encoding.UTF8.GetBytes("\n"+line+"\n");stream.Write(bytes,0,bytes.Length);stream.Flush(true);
            }
        }

        private void ShowRestoreOutcome(RestoreOutcome result)
        {
            string summary="Data: "+result.Finished.ToString("dd-MM-yyyy HH:mm")+"\r\nOdzyskane: "+result.Done+"\r\nPominięte: "+result.Skipped+"\r\nBłędy: "+result.Errors+"\r\nPozostało do odzyskania: "+(result.Total-result.Done-result.Skipped);
            using(Form form=new Form()){
                form.Text="Protokół odzyskania danych";form.Size=new Size(720,490);form.StartPosition=FormStartPosition.CenterParent;
                TextBox text=new TextBox();text.Multiline=true;text.ReadOnly=true;text.ScrollBars=ScrollBars.Vertical;text.Dock=DockStyle.Fill;
                text.Text=summary+"\r\n"+String.Join("\r\n",result.Details.ToArray());
                FlowLayoutPanel actions=new FlowLayoutPanel();actions.Dock=DockStyle.Bottom;actions.AutoSize=true;
                CheckBox details=new CheckBox();details.AutoSize=true;details.Text="Dołącz nazwy i pełne ścieżki";
                CheckedListBox checks=new CheckedListBox();checks.Dock=DockStyle.Top;checks.Height=85;checks.CheckOnClick=true;
                string[] checksAvailable={"Otwarto wybrane dokumenty","Sprawdzono zdjęcia","Sprawdzono pocztę lub projekt"};
                string checkPath=result.Session+".lista-odbioru";
                string[] recorded=File.Exists(checkPath)?File.ReadAllLines(checkPath):new string[0];
                foreach(string check in checksAvailable)checks.Items.Add(check,Array.IndexOf(recorded,check)>=0);
                checks.ItemCheck+=delegate(object o,ItemCheckEventArgs args){
                    List<string> next=new List<string>();
                    for(int j=0;j<checks.Items.Count;j++)if(j==args.Index?args.NewValue==CheckState.Checked:checks.GetItemChecked(j))next.Add((string)checks.Items[j]);
                    try{File.WriteAllLines(checkPath,next.ToArray());}catch(IOException ex){MessageBox.Show(ex.Message);}
                };form.Controls.Add(checks);
                Button csv=new Button();csv.Text="Pominięte pliki (CSV)";csv.AutoSize=true;csv.Enabled=result.Skipped>0;
                actions.Controls.Add(csv);
                csv.Click+=delegate{
                    using(SaveFileDialog save=new SaveFileDialog()){
                        save.Filter="Plik CSV|*.csv";save.FileName="Pominiete-pliki.csv";
                        if(save.ShowDialog(form)!=DialogResult.OK)return;
                        try{
                            List<string> rows=new List<string>();rows.Add("Ścieżka;Powód");
                            foreach(string line in result.Details)if(line.StartsWith("Pominięto: ",StringComparison.Ordinal)){
                                string path=line.Substring("Pominięto: ".Length);
                                rows.Add("\""+path.Replace("\"","\"\"")+"\";Plik docelowy istniał i wybrano pomijanie");
                            }
                            File.WriteAllLines(save.FileName,rows.ToArray(),new UTF8Encoding(true));
                        }catch(IOException ex){MessageBox.Show(ex.Message);}catch(UnauthorizedAccessException ex){MessageBox.Show(ex.Message);}
                    }
                };
                Button pdf=new Button();pdf.AutoSize=true;pdf.Text="Zapisz protokół PDF";
                pdf.Click+=delegate{
                    try{
                        using(SaveFileDialog save=new SaveFileDialog()){
                            save.Filter="Dokument PDF|*.pdf";save.FileName="Protokol-odzyskania-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".pdf";
                            if(save.ShowDialog(form)!=DialogResult.OK)return;
                            string body="KOMPUTEROWE CENTRUM SERWISU\r\nProtokół odzyskania danych\r\n\r\n"+summary+"\r\nŹródło: "+(details.Checked?result.Source:Path.GetPathRoot(result.Source))+"\r\n";
                            if(File.Exists(checkPath))body+="Kontrola plików: "+String.Join(", ",File.ReadAllLines(checkPath))+"\r\n";
                            if(details.Checked)body+="Cel: "+result.Destination+"\r\n"+String.Join("\r\n",result.Details.ToArray());
                            else body+="Nośniki docelowe: "+result.TargetVolumes;
                            using(System.Drawing.Printing.PrintDocument doc=new System.Drawing.Printing.PrintDocument())
                            using(Font font=new Font("Segoe UI",11)){
                                doc.PrinterSettings.PrinterName="Microsoft Print to PDF";
                                if(!doc.PrinterSettings.IsValid)throw new IOException("Włącz funkcję Windows Microsoft Print to PDF.");
                                doc.PrinterSettings.PrintToFile=true;doc.PrinterSettings.PrintFileName=save.FileName;
                                doc.PrintController=new System.Drawing.Printing.StandardPrintController();
                                int offset=0;
                                doc.PrintPage+=delegate(object o,System.Drawing.Printing.PrintPageEventArgs page){
                                    int chars,lines;string rest=body.Substring(offset);
                                    page.Graphics.MeasureString(rest,font,page.MarginBounds.Size,StringFormat.GenericTypographic,out chars,out lines);
                                    if(chars<1)throw new IOException("Brak miejsca na stronie PDF.");
                                    page.Graphics.DrawString(rest.Substring(0,chars),font,Brushes.Black,page.MarginBounds,StringFormat.GenericTypographic);
                                    offset+=chars;page.HasMorePages=offset<body.Length;
                                };doc.Print();
                            }
                        }
                    }catch(Exception ex){MessageBox.Show(ex.Message,"Zapis PDF");}
                };
                actions.Controls.Add(details);actions.Controls.Add(pdf);form.Controls.Add(text);form.Controls.Add(actions);form.ShowDialog(this);
            }
        }
        private void ShowImageRestoreGuide()
        {
            string text="PRZYWRACANIE PEŁNEGO OBRAZU SYSTEMU\r\n\r\n"+
            "1. Podłącz dysk z folderem WindowsImageBackup.\r\n"+
            "2. Przygotuj nośnik instalacyjny/odzyskiwania tej samej lub zgodnej wersji Windows.\r\n"+
            "3. Uruchom komputer z tego nośnika.\r\n"+
            "4. Wybierz Napraw komputer → Rozwiąż problemy / Opcje odzyskiwania → Odzyskiwanie obrazu systemu (nazwy zależą od wersji).\r\n"+
            "5. Wskaż obraz na dysku zewnętrznym i dokładnie sprawdź wybrany dysk docelowy.\r\n\r\n"+
            "UWAGA: odtworzenie obrazu przywraca cały stan systemu z chwili kopii i może nadpisać obecne partycje. Nie uruchamiaj przywracania, jeśli nie rozumiesz, które dyski zostaną zmienione.\r\n\r\n"+
            "Windows XP nie ma wbudowanego wbadmin obrazu systemu. Dla XP użyj zweryfikowanego obrazu utworzonego narzędziem do klonowania/backup obrazu dysku i jego środowiska startowego.";
            MessageBox.Show(text,"Instrukcja przywracania obrazu",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void LoadLastBackup()
        {
            string p=LastBackupSetting();
            if(!String.IsNullOrEmpty(p) && File.Exists(p))lastManifest=p;
            RefreshBackupStatus();
        }

        private void ChooseSetup()
        {
            OpenFileDialog d=new OpenFileDialog();d.Title="Wybierz setup.exe z oficjalnego nośnika Windows";
            d.Filter="Windows Setup (setup.exe)|setup.exe|Wszystkie pliki (*.*)|*.*";
            d.FileName="setup.exe";
            if(d.ShowDialog()==DialogResult.OK) {
                selectedSetup=d.FileName;
                if(setupPathBox!=null)setupPathBox.Text=selectedSetup;
                InvalidateScan();AppendLog("Wybrano instalator: "+selectedSetup);
            }
        }
        private void InvalidateScan()
        {
            scanPassed=false;scannedSetup="";scannedTarget="";
            if(launchButton!=null)launchButton.Enabled=false;
            if(migrationResultLabel!=null)migrationResultLabel.Text="Zmienił się cel lub kanał. Wykonaj ponownie skan zgodności.";
        }
        private bool StrictRoute(out string reason)
        {
            reason="";string src=GetFamily();string dst=targetBox==null?"11":targetBox.Text.Replace("Windows ","");
            if(installationModeBox!=null && installationModeBox.SelectedIndex!=0) {reason="Wybrano czystą instalację. To nie jest tryb Keep All — użyj instrukcji USB po pełnym backupie.";return false;}
            if(migrationEditionBox!=null && migrationEditionBox.Text!="Zachowaj obecną edycję" && migrationEditionBox.Text!="Automatycznie z ISO") {
                string current=GetEditionId(),wanted=migrationEditionBox.Text;
                bool same=(wanted=="Pro" && current.IndexOf("Professional",StringComparison.OrdinalIgnoreCase)>=0) ||
                          (wanted=="Home" && (current.IndexOf("Core",StringComparison.OrdinalIgnoreCase)>=0 || current.IndexOf("Home",StringComparison.OrdinalIgnoreCase)>=0)) ||
                          (wanted=="Enterprise" && current.IndexOf("Enterprise",StringComparison.OrdinalIgnoreCase)>=0) ||
                          (wanted=="Education" && current.IndexOf("Education",StringComparison.OrdinalIgnoreCase)>=0);
                if(!same){reason="Keep All wymaga zachowania obecnej edycji. Bieżący EditionID="+current+", wybrano="+wanted+".";return false;}
            }
            if(migrationArchBox!=null && migrationArchBox.Text!="Zachowaj obecną architekturę") {
                string current=GetArchitecture().ToUpperInvariant(),wanted=migrationArchBox.Text.ToUpperInvariant();
                if((wanted=="X64" && current.IndexOf("64")<0)||(wanted=="ARM64" && current.IndexOf("ARM64")<0)||(wanted.StartsWith("X86") && current.IndexOf("86")<0)) {
                    reason="Keep All nie obsługuje zmiany architektury w tym kreatorze. Wybierz zachowanie obecnej architektury.";return false;
                }
            }
            if(migrationLanguageBox!=null && migrationLanguageBox.Text!="Taki sam jak obecny" && migrationLanguageBox.Text!="Inny — wybierz na stronie Microsoft") {
                string current=CultureInfo.CurrentUICulture.Name;
                string wanted=migrationLanguageBox.Text.IndexOf("pl-PL",StringComparison.OrdinalIgnoreCase)>=0?"pl-PL":"en-US";
                if(!String.Equals(current,wanted,StringComparison.OrdinalIgnoreCase)){reason="Keep All wymaga zgodnego języka. Bieżący język UI="+current+", wybrano="+wanted+".";return false;}
            }
            if(src=="XP"||src=="Vista"){reason="XP/Vista → nowszy Windows nie zachowuje zainstalowanych programów i ustawień. Brak bezpiecznej trasy Keep All.";return false;}
            if(src=="7") {
                if(dst=="10" && Environment.OSVersion.ServicePack.Contains("1")){reason="Windows 7 SP1 → Windows 10 może być aktualizacją w miejscu. Edycja/język/architektura muszą być zgodne.";return true;}
                reason=dst=="11"?"Windows 7 → Windows 11 bezpośrednio jest zablokowane. Najpierw sprawdź Windows 10.":"Windows 7 wymaga SP1 i obsługiwanej ścieżki do Windows 10.";return false;
            }
            if(src=="8"){reason="Windows 8 musi najpierw przejść do Windows 8.1. Bezpośrednia instalacja jest zablokowana.";return false;}
            if(src=="8.1") {
                if(dst=="10"){reason="Windows 8.1 → Windows 10 może być aktualizacją w miejscu, jeśli Setup oferuje zachowanie aplikacji.";return true;}
                reason="Windows 8.1 → Windows 11 bezpośrednio jest zablokowane. Najpierw przejście przez Windows 10.";return false;
            }
            if(dst=="11" && savedRelease.IndexOf("26H1",StringComparison.OrdinalIgnoreCase)>=0) {
                reason="Windows 11 26H1 jest wydaniem dla wybranych nowych urządzeń i nie jest przeznaczone jako aktualizacja funkcjonalna istniejących komputerów. Wybierz 26H2/25H2 lub właściwy obraz dla nowego urządzenia.";return false;
            }
            if(src=="10" && dst=="11"){reason="Windows 10 → Windows 11: wymagana zgodność i pozytywny skan Setup.";return true;}
            if(src=="11" && dst=="11"){reason="Windows 11 → nowsza kompilacja: wymagana zgodność kanału, edycji, języka i pozytywny skan Setup.";return true;}
            reason="Wybrana ścieżka jest downgrade lub nie ma potwierdzonej aktualizacji w miejscu.";return false;
        }

        private string GetMigrationFingerprint()
        {
            return (targetBox==null?"":targetBox.Text)+"|"+(windowsChannelBox==null?"":windowsChannelBox.Text)+"|"+
                   (migrationEditionBox==null?"":migrationEditionBox.Text)+"|"+(migrationArchBox==null?"":migrationArchBox.Text)+"|"+
                   (migrationLanguageBox==null?"":migrationLanguageBox.Text)+"|"+(installationModeBox==null?"":installationModeBox.Text)+"|"+savedRelease+"|"+selectedSetup;
        }
        private void RunCompatibilityScan()
        {
            if(isBusy)return;
            if(String.IsNullOrEmpty(selectedSetup) || !File.Exists(selectedSetup)) {MessageBox.Show("Wskaż setup.exe.");return;}
            if(!HasVerifiedBackup()){MessageBox.Show("Najpierw wykonaj i zweryfikuj pełną kopię: dane + obraz systemu na innym dysku.","Brak kopii");ShowPage("Kopia zapasowa");return;}
            string reason;
            if(!StrictRoute(out reason)){migrationResultLabel.Text=reason;MessageBox.Show(reason,"Migracja zablokowana");return;}
            if(GetFamily()=="XP"||GetFamily()=="Vista")return;
            string logs=Path.Combine(dataRoot,"Compat_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));Directory.CreateDirectory(logs);
            AppendLog("Skanuję zgodność Windows Setup...");
            int code=RunExternal(selectedSetup,"/auto upgrade /quiet /compat scanonly /copylogs \""+logs+"\"",Path.Combine(logs,"scan.log"));
            string hex="0x"+unchecked((uint)code).ToString("X8");
            scanPassed=(hex=="0xC1900210");
            scannedSetup=selectedSetup;scannedTarget=GetMigrationFingerprint();
            migrationResultLabel.Text=scanPassed?"Skan bez blokad. Potwierdź w Setup opcję „Zachowaj pliki osobiste i aplikacje”.":"Skan nie potwierdził bezpiecznej aktualizacji: "+hex;
            launchButton.Enabled=scanPassed && HasVerifiedBackup();
            AppendLog("Kod skanu zgodności: "+hex+" | logi: "+logs);
            if(!scanPassed)MessageBox.Show("Kod: "+hex+"\nAktualizacja pozostaje zablokowana.","Skan niezaliczony");
        }
        private void LaunchUpgrade()
        {
            if(!HasVerifiedBackup()){MessageBox.Show("Brak zweryfikowanej pełnej kopii.");return;}
            if(!scanPassed || scannedSetup!=selectedSetup || scannedTarget!=GetMigrationFingerprint()) {
                MessageBox.Show("Skan zgodności jest nieaktualny lub niezaliczony. Uruchom go ponownie.");return;
            }
            string reason;if(!StrictRoute(out reason)){MessageBox.Show(reason);return;}
            if(MessageBox.Show("UWAGA: aktualizację wykonujesz na własną odpowiedzialność. Wybierz WYŁĄCZNIE „Zachowaj pliki osobiste i aplikacje”. Jeśli tej opcji brakuje lub jest wyszarzona, anuluj instalację.\n\nNawet pełna kopia nie daje gwarancji braku utraty danych przy awarii sprzętu, zasilania lub błędzie Setup.\n\nKontynuować?","Ostatnie potwierdzenie — KEEP ALL",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
            try {Process.Start(selectedSetup);AppendLog("Uruchomiono Windows Setup. Użytkownik musi sprawdzić opcję zachowania aplikacji.");}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }

        private void OpenOfficialDownload()
        {
            string target=targetBox==null?"Windows 11":targetBox.Text;
            string ch=windowsChannelBox==null?"Stable / normalny":windowsChannelBox.Text;
            string url;
            if(ch.IndexOf("Stable",StringComparison.OrdinalIgnoreCase)>=0)
                url=target=="Windows 10"?"https://www.microsoft.com/software-download/windows10":"https://www.microsoft.com/software-download/windows11";
            else if(target=="Windows 7" || target=="Windows 8" || target=="Windows 8.1") {
                MessageBox.Show("Dla Windows 7/8/8.1 użyj własnego oryginalnego nośnika i licencji. Program nie podaje nieoficjalnych obrazów.","Starsze wydanie Windows");return;
            } else url="https://www.microsoft.com/software-download/windowsinsiderpreviewiso";
            OpenUrl(url);
        }
        private void OpenUrl(string url)
        {
            try{Process.Start(url);}catch(Exception ex){AppendLog("Nie otwarto strony: "+ex.Message);}
        }

        private void CreateLabConfig()
        {
            CreateLabConfigToUsb();
        }
        private void SetMoSetup()
        {
            ApplyMoSetupBypass();
        }

        private void RunCommand(string exe,string args)
        {
            try {
                ProcessStartInfo pi=new ProcessStartInfo(exe,args);pi.UseShellExecute=true;pi.Verb="runas";
                Process.Start(pi);AppendLog("Uruchomiono: "+exe+" "+args);
            }catch(Exception ex){MessageBox.Show(ex.Message);}
        }
        private void OpenDataFolder(){try{Process.Start("explorer.exe",dataRoot);}catch{}}
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
