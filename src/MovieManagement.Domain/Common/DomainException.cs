using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Domain.Common;

public sealed class DomainException(string message) : Exception(message);

