// <copyright file="WeatherForecast.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web
{
    /// <summary>
    /// Sample weather forecast model included with the default ASP.NET Core template.
    /// </summary>
    public class WeatherForecast
    {
        /// <summary>Gets or sets the forecast date.</summary>
        public DateOnly Date { get; set; }

        /// <summary>Gets or sets the temperature in degrees Celsius.</summary>
        public int TemperatureC { get; set; }

        /// <summary>Gets the temperature converted to degrees Fahrenheit.</summary>
        public int TemperatureF => 32 + (int)(this.TemperatureC / 0.5556);

        /// <summary>Gets or sets a short summary of the forecast conditions.</summary>
        public string? Summary { get; set; }
    }
}
