using NumberPlateApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NumberPlateApp.Data.Interfaces;

public interface ICheck
{
    public bool CheckNumberPlate(string numberPlate);

    public bool CheckNumberPlate(Numberplate n);
}
