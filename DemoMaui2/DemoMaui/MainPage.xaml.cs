namespace DemoMaui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                RadioButton radioButton = (RadioButton)sender;
                SelectedColor.Text = $"Seçilen Renk:{radioButton.Value}";




            }
        }

        private void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            switchStatusLabel.Text = e.Value ? "Bildirimler Açık " : "Bildrimler Kapalı";
        }

        private void onCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            var selectedCategories = new List<string>();

            if (sportCheckBox.IsChecked) selectedCategories.Add("Spor");
            if (sinemaCheckBox.IsChecked) selectedCategories.Add("Sinema");
            if (musicCheckBoks.IsChecked) selectedCategories.Add("Music");
            if (selectedCategories.Count > 0)
            {
                SelectedBoxes.Text = $"Seçilen Kategoriler:{string.Join(",", selectedCategories)}";

            }
            else
            {
                SelectedBoxes.Text = "Hiçbir Kategori Seçilmedi";
            }
        }
    }
}
