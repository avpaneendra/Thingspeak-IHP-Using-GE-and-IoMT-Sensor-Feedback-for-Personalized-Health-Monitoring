using System;
using System.Drawing;
using System.Windows.Forms;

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
    bool dragging = false;
    Point dragStart;

    public OverlayForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Width = 400;
        this.Height = 300;

        // TRUE TRANSPARENT BACKGROUND
        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;

        this.Paint += DrawSomething;

        this.MouseDown += (s, e) =>
        {
            dragging = true;
            dragStart = e.Location;
        };

        this.MouseMove += (s, e) =>
        {
            if (dragging)
            {
                this.Left += e.X - dragStart.X;
                this.Top += e.Y - dragStart.Y;
            }
        };

        this.MouseUp += (s, e) => dragging = false;

        this.KeyPreview = true;
        this.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        };
    }

    private void DrawSomething(object sender, PaintEventArgs e)
    {
        // Draw a semi-transparent blue circle
        using (Brush b = new SolidBrush(Color.FromArgb(180, 0, 0, 255)))
        {
            e.Graphics.SmoothingMode = 
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            e.Graphics.FillEllipse(b, 50, 50, 200, 200);
        }
    }
}
