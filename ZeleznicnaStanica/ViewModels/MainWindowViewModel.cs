using CommunityToolkit.Mvvm.ComponentModel;

namespace ZeleznicnaStanica.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {   
        private readonly ControlPanelViewModel _controlPanelViewModel;
        private readonly TrackViewModel _trackViewModel;

        public ControlPanelViewModel ControlPanelViewModel { get => _controlPanelViewModel; }
        public TrackViewModel TrackViewModel { get => _trackViewModel; }

        public MainWindowViewModel(ControlPanelViewModel controlPanelViewModel, TrackViewModel trackViewModel)
        {
            _controlPanelViewModel = controlPanelViewModel;
            _trackViewModel = trackViewModel;
        }
    }
}