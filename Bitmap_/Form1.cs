namespace Bitmap_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(50, 50);
            Random rnd = new Random();
            for(int y = 0; y < bmp.Height; y++)
            {
                for(int x = 0; x < bmp.Width; x++)
                {
                    int renkR=255;
                    int renkG = 0;
                    int renkB =255;
                    bmp.SetPixel(x,y,Color.FromArgb(255,renkR,renkG,renkB));
                }
            } 
            pictureBox1.Image = bmp;
            pictureBox1.Image.Save("resmim.jpg");
        }
    }
}