using System.Windows;
using PeopleProject;

namespace PeopleProject
{
    public partial class MainWindow : Window
    {
        private People peopleManager;

        public MainWindow()
        {
            InitializeComponent();
            peopleManager = new People();
        }

        private void UjSzemely_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtEletkor.Text, out int eletkor))
            {
                MessageBox.Show("Kérem, érvényes egész számot adjon meg életkorként.", "Beviteli hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                peopleManager.UjSzemely(eletkor);
                MessageBox.Show($"Sikeresen hozzáadva: {eletkor} év.", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);
                txtEletkor.Clear();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Hiba az adatok hozzáadásakor", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AtlagEletkor_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtMinEletkor.Text, out int minEletkor) || !int.TryParse(txtMaxEletkor.Text, out int maxEletkor))
            {
                MessageBox.Show("Kérem, érvényes egész számokat adjon meg a minimum és maximum életkorhoz.", "Beviteli hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                double atlag = peopleManager.AtlagEletkor(minEletkor, maxEletkor);

                lblAtlagEletkor.Content = $"{atlag:F2} év";
            }
            catch (ArgumentException ex)
            {
                lblAtlagEletkor.Content = "HIBA";
                MessageBox.Show(ex.Message, "Hiba a paraméterekben", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (InvalidOperationException ex)
            {
                lblAtlagEletkor.Content = "HIBA";
                MessageBox.Show(ex.Message, "Számítási hiba", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}