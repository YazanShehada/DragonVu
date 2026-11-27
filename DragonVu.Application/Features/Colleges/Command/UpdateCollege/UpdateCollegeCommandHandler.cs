using DragonVu.Data;
using LiteBus.Commands.Abstractions;
using LiteBus.Messaging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Command.UpdateCollege
{
    public class UpdateCollegeCommandHandler(AppDbContext context) : ICommandHandler<UpdateCollegeCommand, bool>
    {
        async Task<bool> IAsyncMessageHandler<UpdateCollegeCommand, bool>.HandleAsync(UpdateCollegeCommand message, CancellationToken cancellationToken)
        {
           var College = await context.Colleges.FindAsync(message.Id);
            if (College == null)
            {
                return false;
            }
            College.Name = message.Name;
            var result = await context.SaveChangesAsync(cancellationToken);
            return result > 0 ? true : false;
        }
    }
}
