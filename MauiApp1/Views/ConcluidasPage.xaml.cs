using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class ConcluidasPage : ContentPage
{
	public ConcluidasPage()
	{
		InitializeComponent();
        BindingContext = TarefasViewModel.Instance;
    }
}