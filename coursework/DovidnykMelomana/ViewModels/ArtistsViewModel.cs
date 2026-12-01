using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using DovidnykMelomana.Models;
using DovidnykMelomana.Services;

namespace DovidnykMelomana.ViewModels;

/// Вкладка «Виконавці»: список виконавців і альбоми вибраного виконавця.

public class ArtistsViewModel : ViewModelBase
{
    private readonly CatalogService _catalog;
    private readonly IDialogService _dialogs;
    private string _searchText = string.Empty;
    private Artist? _selectedArtist;
    private IReadOnlyList<Artist> _selectedArtists = Array.Empty<Artist>();

    public ArtistsViewModel(CatalogService catalog, IDialogService dialogs)
    {
        _catalog = catalog;
        _dialogs = dialogs;

        ArtistsView = new ListCollectionView(_catalog.Artists) { Filter = FilterArtist };
        ArtistsView.SortDescriptions.Add(new SortDescription(nameof(Artist.Name), ListSortDirection.Ascending));

        AddCommand = new RelayCommand(Add);
        EditCommand = new RelayCommand(Edit, () => SelectedArtist != null && SelectedArtists.Count == 1);
        DeleteCommand = new RelayCommand(Delete, () => SelectedArtists.Count > 0);

        _catalog.CatalogChanged += (sender, e) =>
        {
            ArtistsView.Refresh();
            OnPropertyChanged(nameof(SelectedArtistAlbums));
            OnPropertyChanged(nameof(SelectedArtistSummary));
        };
    }

    public ICollectionView ArtistsView { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ArtistsView.Refresh();
            }
        }
    }

    public Artist? SelectedArtist
    {
        get => _selectedArtist;
        set
        {
            if (SetProperty(ref _selectedArtist, value))
            {
                OnPropertyChanged(nameof(SelectedArtistAlbums));
                OnPropertyChanged(nameof(SelectedArtistSummary));
            }
        }
    }

    public IReadOnlyList<Artist> SelectedArtists
    {
        get => _selectedArtists;
        private set
        {
            if (SetProperty(ref _selectedArtists, value))
            {
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public void SetSelectedArtists(IEnumerable<Artist> artists)
    {
        SelectedArtists = artists.Distinct().ToList();
    }

    public IEnumerable<Album> SelectedArtistAlbums =>
        SelectedArtist == null ? Enumerable.Empty<Album>() : _catalog.AlbumsOf(SelectedArtist).OrderBy(a => a.Year).ToList();

    public string SelectedArtistSummary
    {
        get
        {
            if (SelectedArtist == null)
            {
                return "Виберіть виконавця у списку ліворуч.";
            }

            var albums = _catalog.AlbumsOf(SelectedArtist).ToList();
            if (albums.Count == 0)
            {
                return "Альбомів цього виконавця в довіднику ще немає.";
            }

            var seconds = albums.Sum(a => a.TotalSeconds);
            return $"Альбомів: {albums.Count}; треків: {albums.Sum(a => a.TrackCount)}; загальна тривалість: {Track.FormatDuration(seconds)}";
        }
    }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    private bool FilterArtist(object item)
    {
        if (item is not Artist artist || string.IsNullOrWhiteSpace(SearchText))
        {
            return true;
        }

        var text = SearchText.Trim();
        return artist.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase) || artist.Country.Contains(text, StringComparison.CurrentCultureIgnoreCase);
    }

    private void Add()
    {
        var editor = new ArtistEditViewModel(_catalog, null);
        if (_dialogs.ShowArtistEditor(editor))
        {
            SelectedArtist = editor.Result;
        }
    }

    private void Edit()
    {
        if (SelectedArtist != null)
        {
            _dialogs.ShowArtistEditor(new ArtistEditViewModel(_catalog, SelectedArtist));
            ArtistsView.Refresh();
        }
    }

    private void Delete()
    {
        var artistsToDelete = SelectedArtists.ToList();
        if (artistsToDelete.Count == 0)
        {
            return;
        }

        var message = artistsToDelete.Count == 1 ? $"Видалити виконавця «{artistsToDelete[0].Name}»?" : $"Видалити вибраних виконавців ({artistsToDelete.Count})?";
        if (!_dialogs.Confirm(message))
        {
            return;
        }

        var errors = new List<string>();

        foreach (var artist in artistsToDelete)
        {
            var error = _catalog.DeleteArtist(artist);
            if (error != null)
            {
                errors.Add(error);
            }
        }

        var remainingArtists = artistsToDelete.Where(artist => _catalog.Artists.Contains(artist)).ToList();
        SelectedArtist = remainingArtists.FirstOrDefault();
        SetSelectedArtists(remainingArtists);

        if (errors.Count > 0)
        {
            _dialogs.ShowError(string.Join(Environment.NewLine + Environment.NewLine, errors));
        }
    }
}
