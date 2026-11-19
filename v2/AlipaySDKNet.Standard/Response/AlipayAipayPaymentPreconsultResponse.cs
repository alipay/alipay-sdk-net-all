using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayPaymentPreconsultResponse.
    /// </summary>
    public class AlipayAipayPaymentPreconsultResponse : AopResponse
    {
        /// <summary>
        /// 业务数据
        /// </summary>
        [XmlElement("business_data")]
        public string BusinessData { get; set; }

        /// <summary>
        /// 组件模板
        /// </summary>
        [XmlElement("template")]
        public AiPayConsultTemplate Template { get; set; }
    }
}
