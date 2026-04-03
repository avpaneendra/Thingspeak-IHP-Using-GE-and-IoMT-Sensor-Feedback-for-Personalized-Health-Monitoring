using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new TestForm());
    }
}

public class TestForm : Form
{
    // Windows API for dragging
    [DllImport("user32.dll")]
    public static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    public TestForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;

        this.Width = 500;
        this.Height = 300;

        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;

        Button btn = new Button();
        btn.Text = "DRAG ME ANYWHERE";
        btn.Location = new Point(150, 100);
        btn.Size = new Size(200, 80);

        this.Controls.Add(btn);

        // Allow dragging from anywhere on form
        this.MouseDown += DragForm;
        btn.MouseDown += DragForm; // allow dragging from button too
    }

    private void DragForm(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
    }
}
