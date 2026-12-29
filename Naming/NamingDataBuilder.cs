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
                settings.VariablesPath, path => CSVReader.ReadStrings(path));

            string[] wrapAroundNames = CSVReader.Load(nameof(settings.WrapAroundVariablesPath),
                settings.WrapAroundVariablesPath, path => CSVReader.ReadStrings(path));

            EnsureKnown(wrapAroundNames, variableNames);

            return new NamingData()
            {
                ParameterNames = variableNames,
                WrapAroundParameters = wrapAroundNames.ToHashSet()
            };
        }

        private static void EnsureKnown(string[] wrapAroundNames, string[] variableNames)
        {
            string[] unknownNames = wrapAroundNames.Except(variableNames).ToArray();

            if (unknownNames.Length > 0)
                throw new InvalidDataException(
                    $"{nameof(NamingSettings.WrapAroundVariablesPath)}: not in {nameof(NamingSettings.VariablesPath)}: " +
                    $"{string.Join(", ", unknownNames)}.");
        }
    }
}
