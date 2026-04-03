using System;
using System.Drawing;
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
    public TestForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;

        this.Width = 500;
        this.Height = 300;

        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;

        Button btn = new Button();
        btn.Text = "TEST";
        btn.Location = new Point(150, 100);
        btn.Size = new Size(200, 80);

        this.Controls.Add(btn);
    }
}
