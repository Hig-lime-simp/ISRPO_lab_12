using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISRPO_lab_12
{
    public partial class Сlicker : Form
    {
        private int hours, minutes, seconds, milliseconds,count;
        public Сlicker()
        {
            InitializeComponent();
            timer1.Interval = 10;
        }

        private void Сlicker_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            count++;
            label2.Text = $"{count}";
        }

        private void resetBTN_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            hours = minutes = seconds = milliseconds = 0;
            count = 0;
            label2.Text = "0";
            UpdateLabel();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            milliseconds += 15;
            if (milliseconds >= 1000) { milliseconds = 0; seconds++; }
            if (seconds >= 60) { seconds = 0; minutes++; }
            if (minutes >= 60) { minutes = 0; hours++; }
            label1.Text = string.Format("{0:00}:{1:00}:{2:00}:{3:00}", hours, minutes, seconds, milliseconds);
            UpdateLabel();
        }
        private void UpdateLabel()
        {
            label1.Text = $"{hours:00}:{minutes:00}:{seconds:00}:{milliseconds:000}";
        }
    }
}
