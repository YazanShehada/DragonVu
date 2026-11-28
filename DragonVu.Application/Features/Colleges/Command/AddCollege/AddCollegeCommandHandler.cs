using DragonVu.Data;
using DragonVu.Enums;
using DragonVu.Models;
using LiteBus.Commands.Abstractions;
using LiteBus.Messaging.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Command.AddCollege
{


    public class AddCollegeCommandHandler(AppDbContext context) : ICommandHandler<AddCollegeCommand, bool>
    {
        async Task<bool> IAsyncMessageHandler<AddCollegeCommand, bool>.HandleAsync(AddCollegeCommand message, CancellationToken cancellationToken)
        {

            var College = new College
            {
                Name = message.Name
            };

            await context.Colleges.AddAsync(College);

            var result = await context.SaveChangesAsync(cancellationToken);

            return result > 0 ? true : false;
        }
       

    }
}
