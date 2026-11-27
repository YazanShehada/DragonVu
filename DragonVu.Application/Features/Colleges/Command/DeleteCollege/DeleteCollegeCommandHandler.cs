using DragonVu.Data;
using LiteBus.Commands.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Command.DeleteCollege
{
    public class DeleteCollegeCommandHandler(AppDbContext context) : ICommandHandler<DeleteCollegeCommand, bool>
    {
        async public Task<bool> HandleAsync(DeleteCollegeCommand message, CancellationToken cancellationToken = default)
        {
           var college = await context.Colleges.FindAsync(message.Id);
            if (college == null)
            {
                return false;
            }
            context.Colleges.Remove(college);
            var result = await context.SaveChangesAsync(cancellationToken);
            return result > 0 ? true : false;
        }
    }
}
