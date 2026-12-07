using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class PendentesPage : ContentPage
{
	public PendentesPage()
	{
		InitializeComponent();
        
        BindingContext = TarefasViewModel.Instance;
    }
}