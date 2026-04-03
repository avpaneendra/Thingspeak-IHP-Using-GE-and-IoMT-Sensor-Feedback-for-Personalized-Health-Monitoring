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
    private PictureBox picture;
    private bool dragging = false;
    private Point dragStart;

    public OverlayForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ShowInTaskbar = false;

        // Transparent form background
        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;

        // Load transparent GIF
        Image img = Image.FromFile("o.gif");

        picture = new PictureBox();
        picture.Image = img;
        picture.SizeMode = PictureBoxSizeMode.AutoSize;
        picture.BackColor = Color.Transparent;

        this.Controls.Add(picture);

        this.Width = img.Width;
        this.Height = img.Height;

        // Drag from image
        picture.MouseDown += StartDrag;
        picture.MouseMove += DoDrag;
        picture.MouseUp += StopDrag;

        this.KeyPreview = true;
        this.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        };
    }

    private void StartDrag(object sender, MouseEventArgs e)
    {
        dragging = true;
        dragStart = e.Location;
    }

    private void DoDrag(object sender, MouseEventArgs e)
    {
        if (dragging)
        {
            this.Left += e.X - dragStart.X;
            this.Top += e.Y - dragStart.Y;
        }
    }

    private void StopDrag(object sender, MouseEventArgs e)
    {
        dragging = false;
    }
}
