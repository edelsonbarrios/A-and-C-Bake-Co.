using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public sealed record PagedResult<T>(
        IReadOnlyList<T> items,
        int page,
        int size,
        int totalCount
        );
}
