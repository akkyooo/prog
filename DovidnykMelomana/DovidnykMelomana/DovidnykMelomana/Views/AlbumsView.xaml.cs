using System.Windows.Controls;
using DovidnykMelomana.Models;
using DovidnykMelomana.ViewModels;

namespace DovidnykMelomana.Views;

public partial class AlbumsView : UserControl
{
    public AlbumsView()
    {
        InitializeComponent();
    }

    // SelectedItems таблиці не можна прив'язати напряму, тому передаємо вибір у ViewModel
    private void AlbumsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is AlbumsViewModel viewModel)
        {
            viewModel.SetSelectedAlbums(AlbumsGrid.SelectedItems.Cast<Album>());
        }
    }
}
