using MauiApp1.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MauiApp1.ViewModels
{
    public class HomeViewModel
    {
        public ICommand IrParaPendentesCommand { get; }

        public ICommand IrParaConcluidasCommand { get; }


        public HomeViewModel()
        {
            IrParaPendentesCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(PendentesPage)));
            IrParaConcluidasCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(ConcluidasPage)));
        }
    }
}
