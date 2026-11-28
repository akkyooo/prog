using System.Windows.Controls;
using DovidnykMelomana.ViewModels;

namespace DovidnykMelomana.Views;

public partial class GenresView : UserControl
{
    public GenresView()
    {
        InitializeComponent();
    }

    // SelectedItems таблиці не можна прив'язати напряму, тому передаємо вибір у ViewModel
    private void GenresGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is GenresViewModel viewModel)
        {
            viewModel.SetSelectedRows(GenresGrid.SelectedItems.Cast<GenreRow>());
        }
    }
}
