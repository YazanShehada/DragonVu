using DragonVu.Data;
using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Chapters.Command.UpdateChapter;

public sealed class UpdateChapterCommandHandler : ICommandHandler<UpdateChapterCommand, bool>
{
    private readonly AppDbContext _context;

    public UpdateChapterCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HandleAsync(
        UpdateChapterCommand command,
        CancellationToken cancellationToken = default)
    {
        var chapter = await _context.Chapters.FindAsync([command.Id], cancellationToken);
        if (chapter is null)
        {
            return false;
        }

        chapter.SubjectId = command.SubjectId;
        chapter.Name = command.Name;
        chapter.Number = command.Number;

        var result = await _context.SaveChangesAsync(cancellationToken);
        return result > 0;
    }
}
