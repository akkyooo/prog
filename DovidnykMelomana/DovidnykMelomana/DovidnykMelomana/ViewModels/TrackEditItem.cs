using System.ComponentModel;
using DovidnykMelomana.Models;

namespace DovidnykMelomana.ViewModels;

/// Рядок таблиці треків у вікні редагування альбому.
public class TrackEditItem : ObservableObject, IDataErrorInfo
{
    private string _title = string.Empty;
    private string _durationText = string.Empty;
    private bool _isDurationValid = true;
    private bool _isFavorite;

    public Guid Id { get; init; } = Guid.NewGuid();

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string DurationText
    {
        get => _durationText;
        set
        {
            if (SetProperty(ref _durationText, value))
            {
                _isDurationValid = Track.TryParseDuration(value, out var seconds);
                Seconds = seconds;
            }
        }
    }

    public int Seconds { get; private set; }

    public bool IsFavorite
    {
        get => _isFavorite;
        set => SetProperty(ref _isFavorite, value);
    }

    public string Error => this[nameof(Title)].Length > 0 ? this[nameof(Title)] : this[nameof(DurationText)];

    public string this[string columnName] => columnName switch
    {
        nameof(Title) when string.IsNullOrWhiteSpace(Title) => "назва треку не може бути порожньою.",
        nameof(DurationText) when !_isDurationValid => "тривалість вводиться у форматі хв:сс, наприклад 4:20.",
        _ => string.Empty
    };

    public static TrackEditItem From(Track track) => new()
    {
        Id = track.Id,
        Title = track.Title,
        DurationText = track.DurationSeconds > 0 ? track.DurationText : string.Empty,
        IsFavorite = track.IsFavorite
    };

    public Track ToTrack() => new()
    {
        Id = Id,
        Title = Title.Trim(),
        DurationSeconds = Seconds,
        IsFavorite = IsFavorite
    };
}
