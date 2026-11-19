using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSaasFundQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSaasFundQueryModel : AopObject
    {
        /// <summary>
        /// SaaS客户ID。必须属于当前网关商户，且与资金流水所属账户关联的客户一致。
        /// </summary>
        [XmlElement("customer_id")]
        public string CustomerId { get; set; }

        /// <summary>
        /// SaaS入金资金流水号。接口返回该流水的当前状态，不因已认款、已退款或超过认款截止时间而隐藏。
        /// </summary>
        [XmlElement("fund_no")]
        public string FundNo { get; set; }
    }
}
