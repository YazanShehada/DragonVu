using DragonVu.Models;
using LiteBus.Queries.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Subjects.Queries.GetSubjectsByUserId
{
    public record GetSubjectsByUserIdQuery(string userId) : IQuery<IReadOnlyList<Subject>>;
}
