using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Net;
using System.Net.NetworkInformation;
using System.Linq;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new OverlayForm());
    }
}

public class OverlayForm : Form
{
    [DllImport("user32.dll")]
    public static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
    private const int WS_EX_TOOLWINDOW = 0x80;

    public OverlayForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;
        this.ShowInTaskbar = false;

        this.Width = 450;
        this.Height = 200;

        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;

        Button btn = new Button();
        btn.Size = new Size(420, 150);
        btn.Location = new Point(10, 20);

        btn.Font = new Font("Consolas", 10, FontStyle.Bold);
        btn.TextAlign = ContentAlignment.MiddleLeft;

        btn.Text = GetSystemInfo();

        this.Controls.Add(btn);

        this.MouseDown += DragForm;
        btn.MouseDown += DragForm;

        this.KeyPreview = true;
        this.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        };
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= WS_EX_TOOLWINDOW;
            return cp;
        }
    }

    private void DragForm(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
    }

    private string GetSystemInfo()
    {
        string computerName = Environment.MachineName;
        string ipAddress = GetLocalIPv4();
        string macAddress = GetMacAddress();

        return "Computer: " + computerName + Environment.NewLine +
               "IP: " + ipAddress + Environment.NewLine +
               "MAC: " + macAddress;
    }

    private string GetLocalIPv4()
    {
        string ip = "Not Found";

        foreach (var addr in Dns.GetHostAddresses(Dns.GetHostName()))
        {
            if (addr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                ip = addr.ToString();
                break;
            }
        }
        return ip;
    }

    private string GetMacAddress()
    {
        var nic = NetworkInterface.GetAllNetworkInterfaces()
                  .FirstOrDefault(n =>
                      n.OperationalStatus == OperationalStatus.Up &&
                      n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

        if (nic != null)
            return string.Join(":", nic.GetPhysicalAddress()
                         .GetAddressBytes()
                         .Select(b => b.ToString("X2")));

        return "Not Found";
    }
}
