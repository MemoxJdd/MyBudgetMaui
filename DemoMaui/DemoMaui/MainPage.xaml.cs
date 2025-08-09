namespace DemoMaui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void GirisYap(object sender, EventArgs e)
        {
            // NicName:Memox
            //Password:123456
            if (string.IsNullOrEmpty(EntryNickName.Text) || string.IsNullOrEmpty(EntryPassword.Text))
            {
                DisplayAlert("Uyarı", "Tüm Alanları Doldurunuz.", "Tamam");
                return;
            }

            if (EntryNickName.Text == "Memox" && EntryPassword.Text == "123456")
            {
                DisplayAlert($"Welcome: {EntryNickName.Text}", "Giriş Başarılı", "Tamam");
            }
            else
            {
                DisplayAlert("Giriş Başarısız", "Nicname yada password Yanlış Girildi.Lütfen Tekrar Deneyiniz.", "Tamam");
                EntryNickName.Text = "";
                EntryPassword.Text = "";
            }
        }
    }

}


