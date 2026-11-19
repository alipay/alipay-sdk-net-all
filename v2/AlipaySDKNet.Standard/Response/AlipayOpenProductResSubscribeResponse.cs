using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenProductResSubscribeResponse.
    /// </summary>
    public class AlipayOpenProductResSubscribeResponse : AopResponse
    {
        /// <summary>
        /// 订阅成功后返回的订阅订单号
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }
    }
}
