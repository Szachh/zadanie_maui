namespace zadanie_maui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            double ilosc = Convert.ToDouble(ocena.Value.ToString());
            ilosc = Math.Round(ilosc);
            Kwota.Text = $"{ilosc} / 10";
        }
        private void guzik_Clicked(object sender, EventArgs e)
        {
            double ilosc = Convert.ToDouble(ocena.Value.ToString());
            ilosc=Math.Round(ilosc);
            string prelegent = "";
            string adres_mejl = "Brak adresu e-mail";
            if (Jan_Kowalski.IsChecked) {
                prelegent = "Jan Kowalski";
            }
            if (Anna_Nowak.IsChecked)
            {
                prelegent = "Anna Nowak";
            }
            if (Piotr_Zajac.IsChecked)
            {
                prelegent = "Piotr Zając";
            }
            if (mejl.Text != null)
            {
                adres_mejl = mejl.Text;            
            }
            mejl.Text = null;
            DisplayAlert("Dziękujemy za opinię", $"Sesja prelegenta {prelegent} została oceniona na {ilosc}/10\nTwój e-mail: {adres_mejl}", "Super!");

        }
    }
}
