using System.Windows;

namespace Çoklu_dil_çevirisi_uygulaması
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = App.MainVM;
        }
    }
}
