using System;
using System.Collections.Generic;
using System.Text;

namespace Application
{
    public sealed class NotFoundException(string type, object id) : Exception($"{type} record with identifier \'{id}\' could not be found.");

    public sealed class BusinessRuleException(string message) : Exception(message);

    public sealed class DuplicateException(string message) : Exception(message);
}
