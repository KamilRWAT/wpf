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
    /// Logika interakcji dla klasy SportowcyView.xaml
    /// </summary>
    public partial class SportowcyView : Window
    {
        public List<Sportowiec> Sportowcy { get; set; }
        public SportowcyView(List<Sportowiec> sportowcy)
        {
            Sportowcy = sportowcy;

            DataContext = this;
            InitializeComponent();
        }
    }
}
