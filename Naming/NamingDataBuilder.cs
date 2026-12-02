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

            string[] circularNames = CSVReader.Load(nameof(settings.CircularVariablesPath),
                settings.CircularVariablesPath, p => CSVReader.ReadStrings(p));

            EnsureKnown(circularNames, variableNames);

            return new NamingData()
            {
                ParameterNames = variableNames,
                CircularParameters = circularNames.ToHashSet()
            };
        }

        /// <summary>A misspelled name would otherwise be ignored, and that parameter would never be wrapped.</summary>
        private static void EnsureKnown(string[] circularNames, string[] variableNames)
        {
            string[] unknownNames = circularNames.Except(variableNames).ToArray();

            if (unknownNames.Length > 0)
                throw new InvalidDataException(
                    $"{nameof(NamingSettings.CircularVariablesPath)}: not in {nameof(NamingSettings.VariablesPath)}: " +
                    $"{string.Join(", ", unknownNames)}.");
        }
    }
}
