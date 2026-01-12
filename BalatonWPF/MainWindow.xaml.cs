using ConsoleApp12;
using System.Collections.ObjectModel;
using System.IO;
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

namespace BalatonWPF
{   
        /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
    static ObservableCollection <Epitmeny>epitmenyek= new ObservableCollection<Epitmeny>();
        static int Akategoria, Bkategoria,Ckategoria;
       
        public MainWindow()
        {
            InitializeComponent();
            cmbAdokat.Items.Add("A");
            cmbAdokat.Items.Add("B");
            cmbAdokat.Items.Add("C");
            cmbAdokat.SelectedIndex = 0;
            Feladat1();
            dtgAdatok.ItemsSource = epitmenyek;
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            StreamWriter mentes= new StreamWriter("modositottak.txt");
            foreach (var ept in epitmenyek)
            {
                mentes.WriteLine($"{ept.Adoszam} {ept.Utca} {ept.Hazszam} {ept.Sav} {ept.Alapterulet}");
            }
        }

        public static void Feladat1()
        {
            using (StreamReader sr = new StreamReader("epitmenyek.txt"))
            {
                string[] elsoSor = sr.ReadLine().Split(' ');
                Akategoria = int.Parse(elsoSor[0]);
                Bkategoria = int.Parse(elsoSor[1]);
                Ckategoria = int.Parse(elsoSor[2]);

                while (!sr.EndOfStream)
                {
                    string[] adat = sr.ReadLine().Split(' ');
                    int adoszam = int.Parse(adat[0]);
                    string utca = adat[1];
                    string hazszam = adat[2];
                    char sav = char.Parse(adat[3]);
                    int alapterulet = int.Parse(adat[4]);
                    Epitmeny epitmeny = new Epitmeny(adoszam, utca, hazszam, sav, alapterulet);
                    epitmenyek.Add(epitmeny);
                }
            }
        }

        private void btnMOdositgomb_Click(object sender, RoutedEventArgs e)
        {
            epitmenyek
            [dtgAdatok.SelectedIndex].SetSav("D");
            dtgAdatok.Items.Refresh();
        }
    }
}