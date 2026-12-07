using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Text;

namespace MauiApp1.ViewModels
{
    public class TarefasViewModel:INotifyPropertyChanged
    {
        public static TarefasViewModel Instance { get; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        private string _novaTarefa = string.Empty;
        public string NovaTarefa
        {
            get => _novaTarefa;
            set
            {
                _novaTarefa = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NovaTarefa)));
            }
        }

        public ObservableCollection<string> Pendentes { get; } = new()
    {
        "Criar telas em .NET MAUI",
        "Revisar padrão MVVM",
        "Subir projeto no GitHub"
    };

        public ObservableCollection<string> Concluidas { get; } = new()
    {
        "Definir tema do aplicativo"
    };

        public ICommand AdicionarCommand { get; }
        public ICommand ConcluirCommand { get; }

        public TarefasViewModel()
        {
            AdicionarCommand = new Command(() =>
            {
                if (string.IsNullOrWhiteSpace(NovaTarefa)) return;
                Pendentes.Add(NovaTarefa.Trim());
                NovaTarefa = string.Empty;
            });

            ConcluirCommand = new Command<string>((tarefa) =>
            {
                if (string.IsNullOrEmpty(tarefa)) return;
                Pendentes.Remove(tarefa);
                Concluidas.Add(tarefa);
            });
        }
    }
}
