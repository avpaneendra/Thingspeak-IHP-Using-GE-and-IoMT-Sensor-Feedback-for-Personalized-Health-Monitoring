using System;
using System.Drawing;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();

        try
        {
            Image img = Image.FromFile("o.gif");
            MessageBox.Show("Image loaded successfully!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Image failed to load:\n" + ex.Message);
        }
    }
}
