using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.Data.Models;
using FluentValidation.Results;

namespace NumberPlateApp.BL;

public class Checker : ICheck
{
    #region gestern
    public bool CheckNumberPlate(string numberPlate)
    {
        if (numberPlate?.Length > 2)
        {
            if (numberPlate.Substring(0, 2).ToUpper() == "ZE")
            {
                return true;
            }
        }
        
        return false;
        
    }
    #endregion

    private Flchecker _numberplateValidator = new Flchecker();

    public bool CheckNumberPlate(Numberplate n)
    {
        ValidationResult validationResult = _numberplateValidator.Validate(n);
        return validationResult.IsValid;
    }
}
