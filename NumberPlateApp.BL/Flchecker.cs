using FluentValidation;
using FluentValidation.Validators;
using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NumberPlateApp.BL;

public class Flchecker : AbstractValidator<Numberplate> 
{
    public Flchecker()
    {
        RuleFor(numberplate => numberplate.LicensePlate)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Kennzeichen fehlt")
            .Must(platetext => platetext.Substring(0, 2).ToUpper() == "ZE")
            .WithMessage("Das Kennzeichen muss mit ZE beginnen")
            .MaximumLength(10).WithMessage("Das Kennzeichen ist zu lang");
                                   
    }
}