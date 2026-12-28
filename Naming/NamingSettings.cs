using System;
using System.Collections.Generic;
using System.Text;

namespace ThpUtils.Naming
{
    public class NamingSettings
    {
        public const string SectionName = "NamingSettings";

        public string VariablesPath { get; set; } = string.Empty;

        public string WrapAroundVariablesPath { get; set; } = string.Empty;
    }
}
