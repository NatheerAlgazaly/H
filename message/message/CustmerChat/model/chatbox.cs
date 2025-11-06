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
    public partial class chatbox : UserControl
    {
        public chatbox()
        {
            InitializeComponent();

            bbl_old.Top = 0 - bbl_old.Height + 10;
        }

        int curtop = 10;

        int lst = 0;
        bubble bbl_old =new bubble();

        public void addInMessage(String message,string time)
        {
            bubble bbl = new bubble(message,time,msgtype.In);
            bbl.Location = bubble1.Location;
            bbl.Size = bubble1.Size;
            bbl.Anchor = bubble1.Anchor;
            bbl.Top = bbl_old.Bottom + 10;
            panel2.Controls.Add(bbl);


            panel2.VerticalScroll.Value = panel2.VerticalScroll.Maximum;

            bbl_old = bbl;

           
        } 
        public void addOutMessage(String message,string time)
        {
            bubble bbl = new bubble(message,time,msgtype.Out);
            bbl.Location = bubble1.Location; bbl.Left += 20;
            bbl.Size = bubble1.Size;
            bbl.Anchor = bubble1.Anchor;
            bbl.Top = bbl_old.Bottom + 10;
            panel2.Controls.Add(bbl);


          //  panel2.VerticalScroll.Value = panel2.VerticalScroll.Maximum;

            bbl_old = bbl;

           
        }

        private void send_Click(object sender, EventArgs e)
        {
            addInMessage("natheer when going", "00:00");
            addOutMessage("hkajsdh when going", "00:00");
            panel2.VerticalScroll.Value = panel2.VerticalScroll.Maximum;
        }
    }
}
