using System.Windows.Controls;
using DovidnykMelomana.Models;
using DovidnykMelomana.ViewModels;

namespace DovidnykMelomana.Views;

public partial class ArtistsView : UserControl
{
    public ArtistsView()
    {
        InitializeComponent();
    }

    private void ArtistsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is ArtistsViewModel viewModel)
        {
            viewModel.SetSelectedArtists(ArtistsList.SelectedItems.Cast<Artist>());
        }
    }
}
