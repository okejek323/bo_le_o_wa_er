using System.Xml;

namespace bo_le_o_wa_er
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Kalkulator(object? sender, EventArgs e)
        {
            double waga = double.Parse(tlustosc.Text);
            double oblicz = waga * 0.03;


            if (Niska.IsChecked) { Wynik.Text = oblicz.ToString() + " L"; }
            else if (Średnia.IsChecked)
            {
                oblicz += 0.25;
                Wynik.Text = oblicz.ToString() + " L";
            }
            else if (Wysoka.IsChecked)
            {
                oblicz += 0.5;
                Wynik.Text = oblicz.ToString() + " L";
            }
        }
    }
}
