using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Libraries
{
    public static class Utilities
    {
        public static String convertDecimalToHoursMinutes(int time)
        {
            TimeSpan timespan = TimeSpan.FromMinutes(time);
            int hours = timespan.Hours + (timespan.Days * 24);
            int mins = timespan.Minutes;

            // Convert to hours and minutes
            String hourString = (hours > 0) ? string.Format("{0} " + pluraliseTime(hours, "hr"), hours) : "";
            String minString = (mins > 0) ? string.Format("{0} " + pluraliseTime(mins, "min"), mins) : "";

            // Add a space between the hours and minutes if necessary
            return (hours > 0 && mins > 0) ? hourString + " " + minString : hourString + minString;
        }

        /// <summary>Pluralise hour or minutes based on the amount of time</summary>
        /// <param name="num">The number of hours or minutes</param>
        /// <param name="word">The word to pluralise e.g. "hour" or "minute"</param>
        /// <returns> Returns correct English pluralisation e.g. 3 hours, 1 minute, 0 minutes</returns>
        public static String pluraliseTime(int num, String word)
        {
            return (num == 0 || num > 1) ? word + "s" : word;
        }

      
    }
}