using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.Data.Models;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;


namespace NumberPlateApp.Lib.ViewModels;

public partial class ListViewModel : ObservableObject
{
    private IRepository _repository;
    private bool _isLoaded = false;

    [ObservableProperty]
    ObservableCollection<Numberplate> _numberplates = new ObservableCollection<Numberplate>();

    public ListViewModel(IRepository repository)
    {
        _repository = repository;
        System.Diagnostics.Debug.WriteLine("ctor ListViewModel....");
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
