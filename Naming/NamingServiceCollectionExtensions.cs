using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ThpUtils.Naming
{
    public static class NamingServiceCollectionExtensions
    {
        public static IServiceCollection AddNaming(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<NamingSettings>()
                .Bind(configuration.GetSection(NamingSettings.SectionName))
                .Validate(
                    s => !string.IsNullOrWhiteSpace(s.VariablesPath),
                    $"{NamingSettings.SectionName}:{nameof(NamingSettings.VariablesPath)} is required.")
                .Validate(
                    s => !string.IsNullOrWhiteSpace(s.WrapAroundVariablesPath),
                    $"{NamingSettings.SectionName}:{nameof(NamingSettings.WrapAroundVariablesPath)} is required.")
                .ValidateOnStart();

            services.AddSingleton<NamingData>(NamingDataBuilder.Build);

            return services;
        }
    }
}
