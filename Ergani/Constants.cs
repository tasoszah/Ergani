using System.Collections.Generic;
using System.Collections.Immutable;

namespace Ergani
{
    /// <summary>
    /// Constants
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// Maps the <see cref="UserType"/>s to their related <see cref="string"/>s
        /// </summary>
        public static IReadOnlyDictionary<UserType, string> UserTypeToStringMapper { get; } = new Dictionary<UserType, string>()
        {
            { UserType.External, "01" },
            { UserType.ERGANI, "02" },
            { UserType.EFKA, "03" }
        }.ToImmutableDictionary();

        /// <summary>
        /// Maps the <see cref="ServiceCode"/>s to their related <see cref="string"/>s
        /// </summary>
        public static IReadOnlyDictionary<ServiceCode, string> ServiceCodeToStringMapper { get; } = new Dictionary<ServiceCode, string>()
        {
            { ServiceCode.EX_BASE_01, "EX_BASE_01" },
            { ServiceCode.EX_BASE_02, "EX_BASE_02" },
            { ServiceCode.EX_BASE_03, "EX_BASE_03" },
            { ServiceCode.EX_BASE_04, "EX_BASE_04" },
        }.ToImmutableDictionary();


        /// <summary>
        /// Maps the <see cref="CheckInAction"/>s to their related <see cref="string"/>s
        /// </summary>
        public static IReadOnlyDictionary<CheckInAction, string> CheckInActionToStringMapper { get; } = new Dictionary<CheckInAction, string>()
        {
            { CheckInAction.Arrival, "0" },
            { CheckInAction.Departure, "1" }
        }.ToImmutableDictionary();

        /// <summary>
        /// Maps the <see cref="ParameterType"/>s to their related <see cref="string"/>s
        /// </summary>
        public static IReadOnlyDictionary<ParameterType, string> ParameterTypeToStringMapper { get; } = new Dictionary<ParameterType, string>()
        {
            { ParameterType.Text, "ParameterType" },
            { ParameterType.Date, "Date" },
            { ParameterType.Int, "Int" },
            { ParameterType.Decimal, "Decimal" },
            { ParameterType.ListString, "ListString" },
            { ParameterType.ListInt, "ListInt" },
            { ParameterType.ListStringDate, "ListStringDate" },
            { ParameterType.XML, "XML" },
            { ParameterType.MIME, "MIME" }
        }.ToImmutableDictionary();

        /// <summary>
        /// Maps the <see cref="ParameterName"/>s to their related <see cref="string"/>s
        /// </summary>
        public static IReadOnlyDictionary<ParameterName, string> ParameterNameToStringMapper { get; } = new Dictionary<ParameterName, string>()
        {
            { ParameterName.ReportYear, "ReportYear" },
            { ParameterName.ReportMonth, "ReportMonth" },
        }.ToImmutableDictionary();
    }
}
