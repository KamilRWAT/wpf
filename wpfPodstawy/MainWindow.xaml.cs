using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace wpfPodstawy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Pilkarz Pilkarz { get; set; }
        public Sportowiec Sportowiec { get; set; }
        public string NazwaKlasyPilkarz { get; set; }
        public string NazwaKlasySportowiec { get; set; }
        Pilkarz pilkarz2;

        public MainWindow()
        {
            Pilkarz = new Pilkarz("Robert", "Lewandowski", 9, "Barcelona", 1988, new DateTime(2022, 7, 19), 200000);
            Sportowiec = new Sportowiec("Robert", "Lewandowski", 1988, 200000);
            pilkarz2 = new Pilkarz("Krzysztof", "Piątek", 9, "Legia Warszawa", 1988, new DateTime(2022, 7, 19), 150000);

            NazwaKlasyPilkarz = Pilkarz.GetType().Name;
            NazwaKlasySportowiec = Sportowiec.GetType().Name;
            
            DataContext = this;
            InitializeComponent();
            
            txtImiePilkarz.Text = pilkarz2.Imie;
            txtNazwiskoPilkarz.Text = pilkarz2.Nazwisko;
            txtWynagrodzeniePilkarz.Text = pilkarz2.Wynagrodzenie.ToString();
        }

        private void PodwyzkaButton_Click(object sender, RoutedEventArgs e)
        {
            Pilkarz.Podwyzka(1000);
            DataContext = null;
            DataContext = this;
        }
        private void PodwyzkaSportowiecButton_Click(object sender, RoutedEventArgs e)
        {
            Sportowiec.Podwyzka(Convert.ToDouble(txtPodwyzkaSportowiec.Text));
            DataContext = null;
            DataContext = this;
        }
        private void PodwyzkaPilkarzButton_Click(object sender, RoutedEventArgs e)
        {
            pilkarz2.Podwyzka(Convert.ToDouble(txtPodwyzkaPilkarz.Text));
            txtWynagrodzeniePilkarz.Text = pilkarz2.Wynagrodzenie.ToString();
        }
    }
}