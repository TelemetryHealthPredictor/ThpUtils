using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ThpUtils.Naming
{
    public class NamingDataBuilder
    {
        public static NamingData Build(IServiceProvider provider)
        {
            NamingSettings settings = provider.GetRequiredService<IOptions<NamingSettings>>().Value;

            string[] variableNames = CSVReader.Load(nameof(settings.VariablesPath),
                settings.VariablesPath, p => CSVReader.ReadStrings(p));

            return new NamingData()
            {
                ParameterNames = variableNames
            };
        }
    }
}
