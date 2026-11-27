using LiteBus.Commands.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Command.UpdateCollege
{
    public record class UpdateCollegeCommand(int Id, string Name) : ICommand<bool>
    {
    }
}
