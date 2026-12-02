using System;
using System.Collections.Generic;
using System.Text;

namespace ThpUtils.Naming
{
    public class NamingData
    {
        public required string[] ParameterNames { get; init; }

        /// <summary>Parameters that are angles from -180 to 180 degrees, where -180 and 180 are the same angle.</summary>
        public required IReadOnlySet<string> CircularParameters { get; init; }
    }
}
