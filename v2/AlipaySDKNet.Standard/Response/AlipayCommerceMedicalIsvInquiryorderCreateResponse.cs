using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalIsvInquiryorderCreateResponse.
    /// </summary>
    public class AlipayCommerceMedicalIsvInquiryorderCreateResponse : AopResponse
    {
        /// <summary>
        /// 阿福互医订单号
        /// </summary>
        [XmlElement("order_id")]
        public string OrderId { get; set; }
    }
}
