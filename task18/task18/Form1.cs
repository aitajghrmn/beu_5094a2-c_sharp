using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace task18
{
    public partial class Form1 : Form
    {
        int score = 0;
        int timeLeft = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void MoveStar()
        {
            int minX = 0;
            int maxX = this.ClientSize.Width - button2.Width;
            int minY = panel1.Height;
            int maxY = this.ClientSize.Height - button2.Height;

            int newX = rnd.Next(minX, Math.Max(minX + 1, maxX));
            int newY = rnd.Next(minY, Math.Max(minY + 1, maxY));

            button2.Location = new Point(newX, newY);
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            score = 0;
            timeLeft = 30;

            label2.Text = score.ToString();
            label4.Text = timeLeft.ToString();

            button1.Enabled = false;
            button2.Visible = true;

            MoveStar();

            timer1.Start();
            timer2.Start();
        }

        
        private void timer2_Tick(object sender, EventArgs e)
        {
            MoveStar();
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            score++;
            label2.Text = score.ToString();

            timer2.Stop();
            MoveStar();
            timer2.Start();
        }

        
        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            label4.Text = timeLeft.ToString();

            if (timeLeft <= 0)
            {
                timer1.Stop();
                timer2.Stop();
                button2.Visible = false;
                button1.Enabled = true;

                MessageBox.Show("Oyun bitdi! Yekun xalınız: " + score, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}