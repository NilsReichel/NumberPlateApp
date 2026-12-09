using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Options;
using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.Data.Models;
using NumberPlateApp.Lib.Messages;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;


namespace NumberPlateApp.Lib.ViewModels;

public partial class ListViewModel : ObservableObject
{
    private IRepository _repository;
    private bool _isLoaded = false;

    [ObservableProperty]
    ObservableCollection<Numberplate> _numberplates = new ObservableCollection<Numberplate>();

    [RelayCommand]
    public void Loeschen(Numberplate n)
    {
        Debug.WriteLine("Loeschen");
        Numberplates.Remove(n);
        _repository.Loeschen(n);
    }


    public ListViewModel(IRepository repository)
    {
        _repository = repository;
        System.Diagnostics.Debug.WriteLine("ctor ListViewModel....");

        WeakReferenceMessenger.Default.Register<ListViewModel, NumberplateAddadMessage>(this, (r, m) =>
        {
            Numberplates.Add(m.Value);
        });
    }

    [RelayCommand]
    private void load()
    {
        if (_isLoaded)
        {
            return;
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("ListViewModel loading....");

            List<Numberplate> items = _repository.Load();

            foreach (Numberplate item in items)
            {
                _numberplates.Add(item);
            }
            _isLoaded = true;
        }        
    }
}
