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

    private TextBox inputBox;

    public OverlayForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;
        this.ShowInTaskbar = false;

        this.Width = 500;
        this.Height = 220;

        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;

        Label infoLabel = new Label();
        infoLabel.AutoSize = false;
        infoLabel.Size = new Size(480, 120);
        infoLabel.Location = new Point(10, 10);
        infoLabel.Font = new Font("Consolas", 10, FontStyle.Bold);
        infoLabel.Text = GetSystemInfo();

        inputBox = new TextBox();
        inputBox.Size = new Size(480, 30);
        inputBox.Location = new Point(10, 150);
        inputBox.Font = new Font("Consolas", 10);
        inputBox.KeyDown += CheckExitCommand;

        this.Controls.Add(infoLabel);
        this.Controls.Add(inputBox);

        this.MouseDown += DragForm;
        infoLabel.MouseDown += DragForm;

        inputBox.Focus();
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

    private void CheckExitCommand(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            string text = inputBox.Text.Trim().ToLower();

            if (text == "exit")
            {
                this.Close();
            }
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
        foreach (var addr in Dns.GetHostAddresses(Dns.GetHostName()))
        {
            if (addr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                return addr.ToString();
        }
        return "Not Found";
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
