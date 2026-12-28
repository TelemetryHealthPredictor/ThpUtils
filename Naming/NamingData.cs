using System;
using System.Collections.Generic;
using System.Text;

namespace ThpUtils.Naming
{
    public class NamingData
    {
        public required string[] ParameterNames { get; init; }

        public required IReadOnlySet<string> WrapAroundParameters { get; init; }
    }
}
