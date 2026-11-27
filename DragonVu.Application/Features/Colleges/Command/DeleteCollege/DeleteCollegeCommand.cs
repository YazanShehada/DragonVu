using LiteBus.Commands.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Command.DeleteCollege
{
    public record class DeleteCollegeCommand(int Id) : ICommand<bool>
    {

    }
}
