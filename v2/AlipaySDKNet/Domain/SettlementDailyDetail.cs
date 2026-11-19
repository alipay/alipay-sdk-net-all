using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SettlementDailyDetail Data Structure.
    /// </summary>
    [Serializable]
    public class SettlementDailyDetail : AopObject
    {
        /// <summary>
        /// 结算金额（元），高精度展示，最高返回7位小数
        /// </summary>
        [XmlElement("settlement_amount")]
        public string SettlementAmount { get; set; }

        /// <summary>
        /// 结算日期，格式：YYYY-MM-DD
        /// </summary>
        [XmlElement("settlement_date")]
        public string SettlementDate { get; set; }
    }
}
