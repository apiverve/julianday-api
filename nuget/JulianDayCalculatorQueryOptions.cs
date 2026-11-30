using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.JulianDayCalculator
{
    /// <summary>
    /// Query options for the Julian Day Calculator API
    /// </summary>
    public class JulianDayCalculatorQueryOptions
    {
        /// <summary>
        /// The Gregorian date in YYYY-MM-DD format. An ISO date-time (2024-03-15T18:00:00Z) is also accepted and sets the time used for julianDate; without Z or an offset the time is read as UT
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }
    }
}
