using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class BlockerListViewModel : ViewModelBase
{
    private readonly BlockerRepository _repo;
    private ObservableCollection<Blocker> _blockers = new();
    private Blocker? _selected;

    public ObservableCollection<Blocker> Blockers
    {
        get => _blockers;
        private set => Set(ref _blockers, value);
    }

    public Blocker? Selected
    {
        get => _selected;
        set { Set(ref _selected, value); OnPropertyChanged(nameof(HasSelection)); }
    }

    public bool HasSelection => _selected != null;

    public ICommand ResolveCommand { get; }

    public BlockerListViewModel()
    {
        _repo = new BlockerRepository(DatabaseBootstrap.GetConnectionString());
        ResolveCommand = new RelayCommand(ResolveSelected, () => HasSelection);
        Reload();
    }

    public BlockerListViewModel(BlockerRepository repo)
    {
        _repo = repo;
        ResolveCommand = new RelayCommand(ResolveSelected, () => HasSelection);
        Reload();
    }

    public void Reload()
    {
        Blockers = new ObservableCollection<Blocker>(_repo.GetOpen());
    }

    private void ResolveSelected()
    {
        if (_selected is null) return;
        try
        {
            _repo.Resolve(_selected.Id);
            Selected = null;
            Reload();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Resolve");
        }
    }
}
