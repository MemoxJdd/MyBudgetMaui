

namespace SiteYonetimCalisma2907
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (SiteYonetimContext context = new SiteYonetimContext())
            {

                dgwuyeler.DataSource = context.Uyeler.ToList();
            }

        }
    }
}