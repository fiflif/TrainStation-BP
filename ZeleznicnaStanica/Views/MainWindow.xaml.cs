using System.Windows;
using ZeleznicnaStanica.ViewModels;

namespace ZeleznicnaStanica.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}