using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewNotifyResponse.
    /// </summary>
    public class AlipayCommerceCareerJobinterviewNotifyResponse : AopResponse
    {
        /// <summary>
        /// 本次受理结果对应的平台面试订单号。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 原样返回本次请求中的商户业务流水号。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }
    }
}
