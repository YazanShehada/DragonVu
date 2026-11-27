using DragonVu.Application.Features.Colleges.Response;
using LiteBus.Queries.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DragonVu.Application.Features.Colleges.Query.GetColleges
{
    public record class GetCollegesQuery() : IQuery<List<CollegeResponse>>
    {
    }
}
