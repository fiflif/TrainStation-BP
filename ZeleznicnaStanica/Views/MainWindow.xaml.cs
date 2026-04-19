using System.Windows;
using System.Windows.Input;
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

//TODO: Split main view control panel/station.  