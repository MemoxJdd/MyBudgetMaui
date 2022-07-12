namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer3.Enabled = true;
            timer5.Enabled = true;

        }
        Random r=new Random();

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {//1. oyuncu raket
            int x = lblLeftRaket.Location.X;
            int y=lblLeftRaket.Location.Y;
            if (e.KeyCode == Keys.W) {
                y = y - 20;
                lblLeftRaket.Location = new Point(x, y);
            }
            if (e.KeyCode == Keys.S) {
                y = y + 20;
                lblLeftRaket.Location = new Point(x, y);

            }
            int u = lblrigtraket.Location.X;
            int v = lblrigtraket.Location.Y;
            if (e.KeyCode == Keys.P)
            {
                v = v - 20;
                lblrigtraket.Location = new Point(u, v);
            }
            if (e.KeyCode == Keys.L)
            {
                v = v + 20;
                lblrigtraket.Location = new Point(u, v);

            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            int top1=r.Next(10,15);
            pictureBox1.Left =pictureBox1.Left+ top1;
            if (lblLeftRaket.Bottom >= pictureBox1.Top && lblLeftRaket.Top <= pictureBox1.Bottom && lblLeftRaket.Right >=pictureBox1 .Left&&lblLeftRaket.Left<=pictureBox1.Right)
            { 
                timer1.Enabled = false;
                timer2.Enabled = true;
            }

        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            int top1 = r.Next(10, 15);
            pictureBox1.Left = pictureBox1.Left + top1;
            if (lblrigtraket.Top <= pictureBox1.Bottom && lblrigtraket.Bottom <= pictureBox1.Top && lblrigtraket.Right <= pictureBox1.Left && lblrigtraket.Left <= pictureBox1.Right) 
            {
            timer2.Enabled = false;timer1.Enabled = true;
            
            }
        }

        private void Timer4_Tick(object sender, EventArgs e)
        {
            int top1= r.Next(10, 15);
            pictureBox1.Top = pictureBox1.Top + top1;
            if (pictureBox1.Top > lblTop.Bottom)            
            {
            timer3.Enabled = false;timer4.Enabled = true;
            }
        }

        private void Timer3_Tick(object sender, EventArgs e)
        {
            int top1=r.Next(10, 15);
            pictureBox1.Top = pictureBox1.Top + top1;
            if (pictureBox1.Bottom < lbbot.Top) 
            {
            timer4.Enabled = false;timer3.Enabled = true;
            }

        }

        private void Timer5_Tick(object sender, EventArgs e)
        {
            if (pictureBox1.Left<=lblLeft.Right)
            {
                 timer5.Enabled = false;
                pictureBox1.Visible=false;
                MessageBox.Show("2. oyuncu kazandý");
            }
            if (pictureBox1.Right > lblright.Left)
            { 
                 timer5.Enabled=false;
                pictureBox1.Visible =false;
                MessageBox.Show("1. oyuncu kazandý");
            }

        }
    }
}