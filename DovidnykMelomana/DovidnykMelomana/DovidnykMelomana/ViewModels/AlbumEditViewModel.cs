using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;
using System.Windows.Input;
using DovidnykMelomana.Models;
using DovidnykMelomana.Services;

namespace DovidnykMelomana.ViewModels;

/// Вікно додавання та редагування альбому. Працює з копією даних: модель змінюється лише після натискання «Зберегти» і успішної перевірки.

public class AlbumEditViewModel : EditViewModelBase
{
    private readonly CatalogService _catalog;
    private readonly Album? _original;

    private string _title = string.Empty;
    private Artist? _selectedArtist;
    private Genre? _selectedGenre;
    private string _yearText = DateTime.Now.Year.ToString();
    private int _rating;
    private string _format = "Цифровий";
    private bool _isListened;
    private string _notes = string.Empty;
    private TrackEditItem? _selectedTrack;

    public AlbumEditViewModel(CatalogService catalog, Album? album)
    {
        _catalog = catalog;
        _original = album;

        if (album != null)
        {
            _title = album.Title;
            _selectedArtist = catalog.FindArtist(album.ArtistId);
            _selectedGenre = catalog.FindGenre(album.GenreId);
            _yearText = album.Year.ToString();
            _rating = album.Rating;
            _format = album.Format;
            _isListened = album.IsListened;
            _notes = album.Notes;
            foreach (var track in album.Tracks)
            {
                Tracks.Add(TrackEditItem.From(track));
            }
        }

        AddTrackCommand = new RelayCommand(AddTrack);
        RemoveTrackCommand = new RelayCommand(RemoveTrack, () => SelectedTrack != null);
        MoveUpCommand = new RelayCommand(() => Move(-1), () => SelectedTrack != null && Tracks.IndexOf(SelectedTrack) > 0);
        MoveDownCommand = new RelayCommand(() => Move(1), () => SelectedTrack != null && Tracks.IndexOf(SelectedTrack) < Tracks.Count - 1);

        Tracks.CollectionChanged += Tracks_CollectionChanged;
        foreach (var track in Tracks)
        {
            track.PropertyChanged += Track_PropertyChanged;
        }
    }

    public override string WindowTitle => _original == null ? "Новий альбом" : $"Редагування: {_original.Title}";

    public Album? Result { get; private set; }

    public IEnumerable<Artist> Artists => _catalog.Artists.OrderBy(a => a.Name);
    public IEnumerable<Genre> Genres => _catalog.Genres.OrderBy(g => g.Name);
    public IEnumerable<string> Formats => Album.Formats;
    public IEnumerable<int> Ratings => Enumerable.Range(0, 6);

    public ObservableCollection<TrackEditItem> Tracks { get; } = new();

    public string Title
    {
        get => _title;
        set
        {
            SetProperty(ref _title, value);
            Validate();
        }
    }

    public Artist? SelectedArtist
    {
        get => _selectedArtist;
        set
        {
            SetProperty(ref _selectedArtist, value);
            Validate();
        }
    }

    public Genre? SelectedGenre
    {
        get => _selectedGenre;
        set
        {
            SetProperty(ref _selectedGenre, value);
            Validate();
        }
    }

    public string YearText
    {
        get => _yearText;
        set
        {
            SetProperty(ref _yearText, value);
            Validate();
        }
    }

    public int Rating
    {
        get => _rating;
        set => SetProperty(ref _rating, value);
    }

    public string Format
    {
        get => _format;
        set => SetProperty(ref _format, value);
    }

    public bool IsListened
    {
        get => _isListened;
        set => SetProperty(ref _isListened, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public TrackEditItem? SelectedTrack
    {
        get => _selectedTrack;
        set
        {
            if (SetProperty(ref _selectedTrack, value))
            {
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public string TracksSummary
    {
        get
        {
            var seconds = Tracks.Sum(t => t.Seconds);
            return $"Треків: {Tracks.Count}; тривалість: {Track.FormatDuration(seconds)}";
        }
    }

    public ICommand AddTrackCommand { get; }
    public ICommand RemoveTrackCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    protected override IEnumerable<string> ValidatedProperties => new[] { nameof(Title), nameof(SelectedArtist), nameof(SelectedGenre), nameof(YearText) };

    protected override string? ValidateProperty(string propertyName)
    {
        switch (propertyName)
        {
            case nameof(Title):
                if (string.IsNullOrWhiteSpace(Title))
                {
                    return "Вкажіть назву альбому.";
                }

                return Title.Trim().Length > 150 ? "Назва альбому задовга (до 150 символів)." : null;

            case nameof(SelectedArtist):
                return SelectedArtist == null ? "Виберіть виконавця." : null;

            case nameof(SelectedGenre):
                return SelectedGenre == null ? "Виберіть жанр." : null;

            case nameof(YearText):
                if (!int.TryParse(YearText, out var year))
                {
                    return "Рік має бути цілим числом.";
                }

                return year < 1900 || year > DateTime.Now.Year ? $"Рік виходу має бути в межах 1900–{DateTime.Now.Year}." : null;
        }

        return null;
    }

    protected override string? ValidateWhole()
    {
        if (_catalog.IsAlbumDuplicate(Title, SelectedArtist!.Id, _original?.Id ?? Guid.Empty))
        {
            return $"Альбом «{Title.Trim()}» виконавця {SelectedArtist.Name} уже є в довіднику.";
        }

        for (var i = 0; i < Tracks.Count; i++)
        {
            var error = Tracks[i].Error;
            if (!string.IsNullOrEmpty(error))
            {
                return $"Трек №{i + 1}: {error}";
            }
        }

        return null;
    }

    protected override void Apply()
    {
        var album = _original ?? new Album();
        album.Title = Title.Trim();
        album.ArtistId = SelectedArtist!.Id;
        album.GenreId = SelectedGenre!.Id;
        album.Year = int.Parse(YearText);
        album.Rating = Rating;
        album.Format = Format;
        album.IsListened = IsListened;
        album.Notes = Notes.Trim();
        album.Tracks = new ObservableCollection<Track>(Tracks.Select(t => t.ToTrack()));

        if (_original == null)
        {
            _catalog.AddAlbum(album);
        }
        else
        {
            CatalogService.RenumberTracks(album);
            _catalog.Save();
        }

        Result = album;
    }

    private void AddTrack()
    {
        var item = new TrackEditItem { Title = string.Empty, DurationText = string.Empty };
        Tracks.Add(item);
        SelectedTrack = item;
    }

    private void RemoveTrack()
    {
        if (SelectedTrack == null)
        {
            return;
        }

        Tracks.Remove(SelectedTrack);
        SelectedTrack = null;
    }

    private void Move(int offset)
    {
        if (SelectedTrack == null)
        {
            return;
        }

        int index = Tracks.IndexOf(SelectedTrack);
        int newIndex = index + offset;

        if (index < 0 || newIndex < 0 || newIndex >= Tracks.Count)
        {
            return;
        }

        Tracks.Move(index, newIndex);
    }

    private void Tracks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
        {
            foreach (TrackEditItem track in e.OldItems)
            {
                track.PropertyChanged -= Track_PropertyChanged;
            }
        }

        if (e.NewItems != null)
        {
            foreach (TrackEditItem track in e.NewItems)
            {
                track.PropertyChanged += Track_PropertyChanged;
            }
        }

        OnPropertyChanged(nameof(TracksSummary));
        CommandManager.InvalidateRequerySuggested();
    }

    private void Track_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TrackEditItem.DurationText))
        {
            OnPropertyChanged(nameof(TracksSummary));
        }
    }
}
