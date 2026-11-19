using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// OrderList Data Structure.
    /// </summary>
    [Serializable]
    public class OrderList : AopObject
    {
        /// <summary>
        /// 订单金额列表
        /// </summary>
        [XmlArray("order_amount_list")]
        [XmlArrayItem("string")]
        public List<string> OrderAmountList { get; set; }

        /// <summary>
        /// 收款商户的pid信息
        /// </summary>
        [XmlElement("partner_id")]
        public string PartnerId { get; set; }

        /// <summary>
        /// 商户风险等级
        /// </summary>
        [XmlElement("risk_level")]
        public string RiskLevel { get; set; }
    }
}
