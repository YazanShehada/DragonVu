using DragonVu.Data;
using LiteBus.Commands.Abstractions;
using LiteBus.Messaging.Abstractions;

namespace DragonVu.Application.Features.Subjects.Command.UpdateSubject;

public sealed class UpdateSubjectCommandHandler(AppDbContext context)
    : ICommandHandler<UpdateSubjectCommand, bool>
{
    async Task<bool> IAsyncMessageHandler<UpdateSubjectCommand, bool>.HandleAsync(
        UpdateSubjectCommand message,
        CancellationToken cancellationToken)
    {
        var subject = await context.subjects.FindAsync(message.Id);
        if (subject == null)
        {
            return false;
        }

        subject.Name = message.Name;
        subject.Year = message.Year;
        subject.CollegeId = message.CollegeId;

        var result = await context.SaveChangesAsync(cancellationToken);
        return result > 0;
    }
}
