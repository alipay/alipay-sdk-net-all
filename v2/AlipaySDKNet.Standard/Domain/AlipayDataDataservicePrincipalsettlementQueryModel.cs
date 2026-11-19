using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDataDataservicePrincipalsettlementQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDataDataservicePrincipalsettlementQueryModel : AopObject
    {
        /// <summary>
        /// 商家标志,唯一值,在广告投放平台商家详情获取。
        /// </summary>
        [XmlElement("principal_tag")]
        public string PrincipalTag { get; set; }

        /// <summary>
        /// 结算日期，格式：YYYY-MM-DD； "type=DAY"时：如填写，则指定查询某一天的；如不填写，则拉取结算月份每一天
        /// </summary>
        [XmlElement("settlement_date")]
        public string SettlementDate { get; set; }

        /// <summary>
        /// 结算月份，格式：YYYY-MM
        /// </summary>
        [XmlElement("settlement_month")]
        public string SettlementMonth { get; set; }

        /// <summary>
        /// 查询类型：DAY-天粒度，MONTH-月粒度。
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
