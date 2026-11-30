using DragonVu.Application.Features.Questions.Responses;
using DragonVu.Enums;
using LiteBus.Commands.Abstractions;
using Microsoft.AspNetCore.Http;

namespace DragonVu.Application.Features.Questions.Command.UpdateQuestion;

public sealed record UpdateQuestionCommand(
    int Id,
    string UserId,
    bool IsEditor,
    int SubjectId,
    QuizType QuizType,
    int CorrectAnswer,
    string? Text,
    string? AnswerA,
    string? AnswerB,
    string? AnswerC,
    string? AnswerD,
    string? Hint,
    IFormFile? Image,
    int? ChapterId = null) : ICommand<QuestionMutationResult>;
