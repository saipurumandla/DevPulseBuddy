using System.Collections.ObjectModel;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class NoteSearchViewModel : ViewModelBase
{
    private readonly NoteRepository _noteRepo;
    private ObservableCollection<Note> _results = new();
    private string _keyword = "";
    private DateTime? _fromDate;
    private DateTime? _toDate;

    public ObservableCollection<Note> Results
    {
        get => _results;
        private set => Set(ref _results, value);
    }

    public string Keyword
    {
        get => _keyword;
        set => Set(ref _keyword, value);
    }

    public DateTime? FromDate
    {
        get => _fromDate;
        set => Set(ref _fromDate, value);
    }

    public DateTime? ToDate
    {
        get => _toDate;
        set => Set(ref _toDate, value);
    }

    public ICommand SearchCommand { get; }

    public NoteSearchViewModel()
    {
        _noteRepo = new NoteRepository(DatabaseBootstrap.GetConnectionString());
        SearchCommand = new RelayCommand(RunSearch);
        RunSearch();
    }

    private void RunSearch()
    {
        var fromUtc = _fromDate.HasValue ? _fromDate.Value.Date.ToUniversalTime() : (DateTime?)null;
        var toUtc = _toDate.HasValue ? _toDate.Value.Date.AddDays(1).ToUniversalTime() : (DateTime?)null;

        var results = string.IsNullOrWhiteSpace(_keyword)
            ? _noteRepo.GetAll(fromUtc, toUtc)
            : _noteRepo.Search(_keyword.Trim(), fromUtc, toUtc);

        Results = new ObservableCollection<Note>(results);
    }
}
