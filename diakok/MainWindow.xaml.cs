using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace diakok
{
    public class Diak
    {
        [JsonPropertyName("név")]
        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }

        [JsonPropertyName("zsebpénz")]
        public int zsebpenz { get; set; }

        [JsonPropertyName("telefonTípus")]
        public string telefontipus { get; set; }

        public Diak(Nev név, string telefonszám, string emailcím, int zsebpenz, string telefontipus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpenz = zsebpenz;
            this.telefontipus = telefontipus;
        }
    }

    public class Nev
    {
        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }

        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }

        public override string ToString()
        {
            return vezetéknév + " " + keresztnév;
        }
    }

    public partial class MainWindow : Window
    {
        private List<Diak> diakok = new();

        public MainWindow()
        {
            InitializeComponent();
            telefontipus.Items.Add("iphone");
            telefontipus.Items.Add("android");
            telefontipus.Items.Add("egyéb");
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            try
            {
                string jsonfile = File.ReadAllText("diakok.json");
                diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile) ?? new List<Diak>();
                dataGrid.ItemsSource = diakok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(keresztnev.Text, vezeteknev.Text);
                Diak ujdiak = new Diak(
                    nev,
                    telefon.Text,
                    email.Text,
                    int.Parse(zsebpenz.Text),
                    telefontipus.Text);

                diakok.Add(ujdiak);
                dataGrid.ItemsSource = diakok;
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak diak)
            {
                diakok.Remove(diak);
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
        }

        private void betoltes(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak diak)
            {
                vezeteknev.Text = diak.név.vezetéknév;
                keresztnev.Text = diak.név.keresztnév;
                telefon.Text = diak.telefonszám;
                email.Text = diak.emailcím;
                zsebpenz.Text = "" + diak.zsebpenz;
                telefontipus.SelectedValue = diak.telefontipus;
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            torles(sender, e);
            hozzaadas(sender, e);
            vezeteknev.Text = "";
            keresztnev.Text = "";
            telefon.Text = "";
            email.Text = "";
            zsebpenz.Text = "";
            telefontipus.SelectedIndex = -1;
        }
    }
}