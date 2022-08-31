using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime ConvertToLocalUserDateTime(this DateTime dt)
        {
            // dt = DateTime.SpecifyKind(dt, DateTimeKind.Local);

            return TimeZoneInfo.ConvertTimeFromUtc(dt, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            // return ConvertToUserTime(dt, dt.Kind);


        }


        public static DateTime ConvertToUtcTime(this DateTime dt)
        {
            dt = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

            return TimeZoneInfo.ConvertTime(dt, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"), TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time")).ToUniversalTime();
            // return ConvertToUserTime(dt, dt.Kind);

        }

        private static DateTime ConvertToUserTime(DateTime dt, DateTimeKind sourceDateTimeKind)
        {
            dt = DateTime.SpecifyKind(dt, DateTimeKind.Local);
            var currentUserTimeZoneInfo = CurrentTimeZone;
            return TimeZoneInfo.ConvertTime(dt, currentUserTimeZoneInfo);
        }



        public static DateTime ConvertHostToLoalDateTime(this DateTime dt)
        {
            dt = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

            return TimeZoneInfo.ConvertTime(dt, TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time"), TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            // return ConvertToUserTime(dt, dt.Kind);

        }


        /// <summary>
        /// Gets or sets the current user time zone
        /// </summary>
        public static TimeZoneInfo CurrentTimeZone
        {
            get
            {
                return TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            }

        }
    }

    public static class HtmlContentExtension
    {
        public static string HtmlToPlainText(this string html)
        {
            const string tagWhiteSpace = @"(>|$)(\W|\n|\r)+<";//matches one or more (white space or line breaks) between '>' and '<'
            const string stripFormatting = @"<[^>]*(>|$)";//match any character between '<' and '>', even when end tag is missing
            const string lineBreak = @"<(br|BR)\s{0,1}\/{0,1}>";//matches: <br>,<br/>,<br />,<BR>,<BR/>,<BR />
            var lineBreakRegex = new System.Text.RegularExpressions.Regex(lineBreak, System.Text.RegularExpressions.RegexOptions.Multiline);
            var stripFormattingRegex = new System.Text.RegularExpressions.Regex(stripFormatting, System.Text.RegularExpressions.RegexOptions.Multiline);
            var tagWhiteSpaceRegex = new System.Text.RegularExpressions.Regex(tagWhiteSpace, System.Text.RegularExpressions.RegexOptions.Multiline);

            var text = html;
            //Decode html specific characters
            text = System.Net.WebUtility.HtmlDecode(text);
            //Remove tag whitespace/line breaks
            text = tagWhiteSpaceRegex.Replace(text, "><");
            //Replace <br /> with line breaks
            text = lineBreakRegex.Replace(text, Environment.NewLine);
            //Strip formatting
            text = stripFormattingRegex.Replace(text, string.Empty);

            return text;
        }
    }
}