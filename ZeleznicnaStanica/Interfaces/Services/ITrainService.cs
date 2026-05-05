using System.Collections.ObjectModel;
using ZeleznicnaStanica.Models;

namespace ZeleznicnaStanica.Interfaces.Services;

public interface ITrainService
{
    ObservableCollection<TrainModel>   Trains        { get; }
    ObservableCollection<PendingTrain> PendingTrains { get; }
    bool AutoMode { get; set; }

    /// <summary>Spawns immediately onto the track (manual, no countdown).</summary>
    void SpawnTrain(TrainType type, TrainDirection direction, string origin, string destination);

    /// <summary>Adds to the arrival queue with a 15 s countdown (auto mode).</summary>
    void QueueTrain(TrainType type, TrainDirection direction, string origin, string destination);

    void Tick(StationState state);
    void RemoveAll();
}
