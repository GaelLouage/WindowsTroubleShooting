using System.Diagnostics;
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
using WindowsTroubleShooting.Services.Classes;
using WindowsTroubleShooting.Services.Interfaces;

namespace WindowsTroubleShooting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ITroubleShootingService _troubleShootingService;

        public MainWindow(ITroubleShootingService troubleShootingService)
        {
            _troubleShootingService = troubleShootingService;
        }

        public MainWindow() : this(new TroubleShootingService())
        {
            InitializeComponent();
        }
       
        private void btnEventViewerLog_Click(object sender, RoutedEventArgs e)
        {
            _troubleShootingService.OpenMMC("eventvwr.msc");
        }

        private void btnPerformanceMonitor_Click(object sender, RoutedEventArgs e)
        {
            _troubleShootingService.OpenMMC("perfmon.msc");
        }

        private void btnResourceMonitor_Click(object sender, RoutedEventArgs e)
        {
            _troubleShootingService.OpenResourceMonitor();
        }

        private void btnMemoryDiagnositcChekcs_Click(object sender, RoutedEventArgs e)
        {
            _troubleShootingService.OpenMMC("mdsched.exe");
        }
    }
}