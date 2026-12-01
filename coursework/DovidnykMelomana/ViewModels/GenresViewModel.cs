using System.Windows.Input;
using DovidnykMelomana.Models;
using DovidnykMelomana.Services;

namespace DovidnykMelomana.ViewModels;

/// Вкладка «Жанри»: перелік жанрів із кількістю альбомів кожного жанру.

public class GenresViewModel : ViewModelBase
{
    private readonly CatalogService _catalog;
    private readonly IDialogService _dialogs;
    private GenreRow? _selectedRow;
    private IReadOnlyList<GenreRow> _selectedRows = Array.Empty<GenreRow>();

    public GenresViewModel(CatalogService catalog, IDialogService dialogs)
    {
        _catalog = catalog;
        _dialogs = dialogs;

        AddCommand = new RelayCommand(Add);
        EditCommand = new RelayCommand(Edit, () => SelectedRows.Count == 1);
        DeleteCommand = new RelayCommand(Delete, () => SelectedRows.Count > 0);

        _catalog.CatalogChanged += (sender, e) => OnPropertyChanged(nameof(Rows));
    }

    public IEnumerable<GenreRow> Rows => _catalog.Genres
            .OrderBy(g => g.Name)
            .Select(g => new GenreRow(g, _catalog.Albums.Count(a => a.GenreId == g.Id)))
            .ToList();

    public GenreRow? SelectedRow
    {
        get => _selectedRow;
        set => SetProperty(ref _selectedRow, value);
    }

    /// Усі вибрані рядки таблиці (таблиця підтримує вибір кількох жанрів).
    public IReadOnlyList<GenreRow> SelectedRows
    {
        get => _selectedRows;
        private set => SetProperty(ref _selectedRows, value);
    }

    public void SetSelectedRows(IEnumerable<GenreRow> rows) => SelectedRows = rows.ToList();

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    private void Add() => _dialogs.ShowGenreEditor(new GenreEditViewModel(_catalog, null));

    private void Edit()
    {
        if (SelectedRows.Count == 1)
        {
            _dialogs.ShowGenreEditor(new GenreEditViewModel(_catalog, SelectedRows[0].Genre));
        }
    }

    private void Delete()
    {
        // рядки таблиці перебудовуються після кожного видалення, тому беремо самі жанри
        var genres = SelectedRows.Select(row => row.Genre).ToList();
        if (genres.Count == 0)
        {
            return;
        }

        var message = genres.Count == 1 ? $"Видалити жанр «{genres[0].Name}»?" : $"Видалити вибрані жанри ({genres.Count})?";
        if (!_dialogs.Confirm(message))
        {
            return;
        }

        var errors = new List<string>();
        foreach (var genre in genres)
        {
            var error = _catalog.DeleteGenre(genre);
            if (error != null)
            {
                errors.Add(error);
            }
        }

        if (errors.Count > 0)
        {
            _dialogs.ShowError(string.Join(Environment.NewLine + Environment.NewLine, errors));
        }
    }
}

/// Рядок таблиці жанрів.
public record GenreRow(Genre Genre, int AlbumCount)
{
    public string Name => Genre.Name;
    public string Description => Genre.Description;
}
