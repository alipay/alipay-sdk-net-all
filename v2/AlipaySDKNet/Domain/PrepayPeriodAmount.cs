using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PrepayPeriodAmount Data Structure.
    /// </summary>
    [Serializable]
    public class PrepayPeriodAmount : AopObject
    {
        /// <summary>
        /// 该周期金额（分、整数；贵方算好返回，含优惠策略等）
        /// </summary>
        [XmlElement("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// 月数（如 3/6/12，对齐 months_options）
        /// </summary>
        [XmlElement("months")]
        public long Months { get; set; }
    }
}
