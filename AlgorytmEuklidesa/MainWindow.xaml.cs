using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace TwojaAplikacja
{
    public partial class MainWindow : Window
    {
        private string wygenerowaneHaslo = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGeneruj_Click(object sender, RoutedEventArgs e)
        {
            int dlugosc = int.Parse(txtDlugoscHasla.Text);
            wygenerowaneHaslo = GenerujHaslo(dlugosc);
            MessageBox.Show($"Wygenerowane hasło: {wygenerowaneHaslo}", "Hasło");
        }

        private void btnZatwierdz_Click(object sender, RoutedEventArgs e)
        {
            string imie = txtImie.Text;
            string nazwisko = txtNazwisko.Text;
            string stanowisko = ((ComboBoxItem)cbStanowisko.SelectedItem)?.Content.ToString() ?? "Nie wybrano";

            MessageBox.Show($"Dane pracownika:\nImię: {imie}\nNazwisko: {nazwisko}\nStanowisko: {stanowisko}\nHasło: {wygenerowaneHaslo}", "Potwierdzenie");
        }

        private string GenerujHaslo(int dlugosc)
        {
            const string maleLitery = "abcdefghijklmnopqrstuvwxyz";
            const string duzeLitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string cyfry = "0123456789";
            const string znakiSpecjalne = "!@#$%^&*()_+-=";

            StringBuilder haslo = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < dlugosc; i++)
            {
                char znak = maleLitery[rnd.Next(maleLitery.Length)];

                if (cbLitery.IsChecked == true && i == 0)
                    znak = duzeLitery[rnd.Next(duzeLitery.Length)];

                if (cbCyfry.IsChecked == true && i == 1)
                    znak = cyfry[rnd.Next(cyfry.Length)];

                if (cbSpecjalne.IsChecked == true && i == 2)
                    znak = znakiSpecjalne[rnd.Next(znakiSpecjalne.Length)];

                haslo.Append(znak);
            }

            return haslo.ToString();
        }
    }
}
