using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace message
{
    public partial class bubble : UserControl
    {
        public bubble()
        {
            InitializeComponent();
        } 
        public bubble(string message,string time,msgtype messagetype)
        {
            InitializeComponent();
            lblmessage.Text = message;
            lbltime.Text = time;
            if (messagetype.ToString() == "In")
            {
                this.BackColor = Color.FromArgb(0, 164, 147);
            }
            else
            {
                this.BackColor = Color.Gray;
            }
            Setheight();
        }
        void Setheight()
        {
            Size maxSize=new Size(495,int.MaxValue);
            Graphics g=CreateGraphics();
            SizeF size = g.MeasureString(lblmessage.Text, lblmessage.Font, lblmessage.Width);

            lblmessage.Height = int.Parse(Math.Round(size.Height + 2,0).ToString());
            lbltime.Top = lblmessage.Bottom + 10;
            this.Height = lbltime.Bottom + 10;

        }
       

        private void bubble_Resize(object sender, EventArgs e)
        {
            Setheight();
        }
    }
    public enum msgtype
    {
        In, Out
    }
}
