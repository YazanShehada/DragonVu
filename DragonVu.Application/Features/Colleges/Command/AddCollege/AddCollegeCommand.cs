using LiteBus.Commands.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Command.AddCollege
{
    public  record AddCollegeCommand(string Name) : ICommand<bool>
    {
    }
}
