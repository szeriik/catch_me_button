using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CatchMe
{
	public partial class Form1 : Form
	{
		static Random rnd = new Random();
		double dist;
		private int escapeDistance = 100;
		private int escapeSpeed = 20;

		public Form1()
		{
			InitializeComponent();
		}

		private void btn_Escape_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Elkapta a gombot!", "Gratulálok Tanár úr!");

        }

		private void btn_Start_Click(object sender, EventArgs e)
		{

			btn_Escape.Location = new Point()
			{
				X = rnd.Next(panel2.Width - btn_Escape.Width),
				Y = rnd.Next(panel2.Height - btn_Escape.Height)
			};
            btn_Escape.Visible = true;
        }

		private void panel2_MouseMove(object sender, MouseEventArgs e)
		{
            dist = Math.Sqrt(
                Math.Pow((e.X - (btn_Escape.Location.X + btn_Escape.Width / 2)), 2) +
                Math.Pow((e.Y - (btn_Escape.Location.Y + btn_Escape.Height / 2)), 2)
            );

            this.Text = $"Távolság={dist:N2}";

            if (dist < escapeDistance)
            {
                EscapeFromMouse(e.Location);
            }

        }

        private void EscapeFromMouse(Point mouseLocation)
        {
            
            Point buttonCenter = new Point(
                btn_Escape.Location.X + btn_Escape.Width / 2,
                btn_Escape.Location.Y + btn_Escape.Height / 2
            );

            
            int dx = buttonCenter.X - mouseLocation.X;
            int dy = buttonCenter.Y - mouseLocation.Y;

            
            double length = Math.Sqrt(dx * dx + dy * dy);
            if (length > 0)
            {
                dx = (int)(dx / length * escapeSpeed);
                dy = (int)(dy / length * escapeSpeed);
            }

            
            int newX = btn_Escape.Location.X + dx;
            int newY = btn_Escape.Location.Y + dy;

            
            newX = Math.Max(0, Math.Min(panel2.Width - btn_Escape.Width, newX));
            newY = Math.Max(0, Math.Min(panel2.Height - btn_Escape.Height, newY));

            
            btn_Escape.Location = new Point(newX, newY);
        }
    }
}
