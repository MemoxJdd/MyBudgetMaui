

namespace DemoMaui3
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void stepperControl_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            ValueLabel.Text = $"Seçili Değer: {e.NewValue}";
        }

        
         private void volumeSlider_ValueChanged(object sender, ValueChangedEventArgs e)

        {
            if (sliderValueLabel != null)
            {
                var volume = e.NewValue;
                sliderValueLabel.Text = $"Ses Seviyesi: {volume:F0}";
            }
        }

        private void DatePicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            updateSelectedTime();

        }

        private void OnTimeChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            updateSelectedTime();
        }

        private void updateSelectedTime()
        {
            if (DatePickerControl.Date != null && TimePickerControl.Time != null)
            {             
                

                DateTime dateTime = DatePickerControl.Date + TimePickerControl.Time;
                DisplayAlert("Tarih Seçildi", $"Seçilen Tarih: {dateTime:dd/MM/yyyy HH:mm} ", "Tamam");
            }
            else
            {
                // Handle the case where the controls are null
                DisplayAlert("Error", "DatePickerControl or TimePickerControl is not initialized.", "OK");
            }
        }
    }

}
