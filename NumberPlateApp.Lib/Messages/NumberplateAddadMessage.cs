using CommunityToolkit.Mvvm.Messaging.Messages;
using NumberPlateApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NumberPlateApp.Lib.Messages;

public class NumberplateAddadMessage : ValueChangedMessage<Numberplate>
{
    public NumberplateAddadMessage(Numberplate value) : base(value)
    {
    }
}
