using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Subjects.Command.UpdateSubject;

public sealed record UpdateSubjectCommand(int Id, string Name, int Year, int? CollegeId) : ICommand<bool>;
