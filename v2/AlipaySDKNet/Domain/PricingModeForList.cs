using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PricingModeForList Data Structure.
    /// </summary>
    [Serializable]
    public class PricingModeForList : AopObject
    {
        /// <summary>
        /// 计费模式
        /// </summary>
        [XmlElement("billing_mode")]
        public string BillingMode { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [XmlElement("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 档位展示名称
        /// </summary>
        [XmlElement("display_name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// 时长包周期，周/月/季/年
        /// </summary>
        [XmlElement("duration_period")]
        public string DurationPeriod { get; set; }

        /// <summary>
        /// 金额，十进制，单位元
        /// </summary>
        [XmlElement("price")]
        public string Price { get; set; }

        /// <summary>
        /// 购买档位获得的额度，单位个
        /// </summary>
        [XmlElement("quota_amount")]
        public long QuotaAmount { get; set; }

        /// <summary>
        /// 额度单位
        /// </summary>
        [XmlElement("quota_unit")]
        public string QuotaUnit { get; set; }
    }
}
