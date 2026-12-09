using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Diagnostics;
using CommunityToolkit.Mvvm.Messaging;
using NumberPlateApp.Lib.Messages;


namespace NumberPlateApp.Lib.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private IRepository _repository;
    private ICheck _check;
    private Flchecker _numberplateValidator = new Flchecker();
    public MainViewModel(IRepository repository, ICheck checker)
    {
        _repository = repository;
        _check = checker;
    }

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Numberplate { get; set; } = string.Empty;

    partial void OnNumberplateChanged(string? value)
    {
        ErrorMessage = string.Empty;
    }

    partial void OnNameChanged(string? value)
    {        
        ErrorMessage = string.Empty;        
    }

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    [RelayCommand]
    private void Add()
    {
        NumberPlateApp.Data.Models.Numberplate n = new();
        n.Name = this.Name;
        n.LicensePlate = this.Numberplate;

        if (this._check.CheckNumberPlate(n))
        {
            bool result = _repository.Add(n);

            if (result)
            {
                Numberplate = string.Empty;
                Name = string.Empty;
                System.Diagnostics.Debug.WriteLine($"Added: {n.Name} - {n.LicensePlate}");
                ErrorMessage = string.Empty;

                WeakReferenceMessenger.Default.Send(new NumberplateAddadMessage(n));
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Failed to add: {n.Name} - {n.LicensePlate}");
            }
        }
        else
        {
            ErrorMessage = "Bitte korrigieren Sie Ihre Eingabe.";
            System.Diagnostics.Debug.WriteLine($"Invalid number plate: {this.Numberplate}");
        }
        
    }

    

}
