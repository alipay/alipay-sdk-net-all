using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// OrderParams Data Structure.
    /// </summary>
    [Serializable]
    public class OrderParams : AopObject
    {
        /// <summary>
        /// 外部订单号，用于幂等
        /// </summary>
        [XmlElement("biz_order_no")]
        public string BizOrderNo { get; set; }

        /// <summary>
        /// 商户的pid
        /// </summary>
        [XmlElement("merchant_pid")]
        public string MerchantPid { get; set; }

        /// <summary>
        /// 订单金额，单位：元
        /// </summary>
        [XmlElement("order_amount")]
        public string OrderAmount { get; set; }
    }
}
