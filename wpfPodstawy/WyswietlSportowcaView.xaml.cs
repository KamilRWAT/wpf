using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace wpfPodstawy
{
    /// <summary>
    /// Logika interakcji dla klasy WyswietlSportowcaView.xaml
    /// </summary>
    public partial class WyswietlSportowcaView : Window
    {
        public Sportowiec Sportowiec { get; set; }
        public WyswietlSportowcaView(Sportowiec sportowiec)
        {
            InitializeComponent();
            this.Sportowiec = sportowiec;
            DataContext = Sportowiec;
        }
    }
}
