using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.Data.Models;
using System.Collections.ObjectModel;


namespace NumberPlateApp.Lib.ViewModels;

public partial class ListViewModel : ObservableObject
{
    private IRepository _repository;

    [ObservableProperty]
    ObservableCollection<Numberplate> _numberplates = new ObservableCollection<Numberplate>();

    public ListViewModel(IRepository repository)
    {
        _repository = repository;        
    }

    [RelayCommand]
    private void load()
    {
        System.Diagnostics.Debug.WriteLine("ListViewModel loading....");

        List<Numberplate> items = _repository.Load();

        foreach (Numberplate item in items)
        {
            _numberplates.Add(item);
        }
    }
}
