using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSaasEnterprisecertifyCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSaasEnterprisecertifyCreateModel : AopObject
    {
        /// <summary>
        /// 外部请求幂等单号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 认证完成后的客户回跳地址，对客字段名为 out_return_url
        /// </summary>
        [XmlElement("out_return_url")]
        public string OutReturnUrl { get; set; }
    }
}
