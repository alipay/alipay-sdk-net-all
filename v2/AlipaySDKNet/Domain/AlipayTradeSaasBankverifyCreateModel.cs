using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSaasBankverifyCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSaasBankverifyCreateModel : AopObject
    {
        /// <summary>
        /// 客户侧请求幂等号，同一商户应用内保持唯一
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 可选 HTTPS回跳地址，认证完成之后可以按照指定地址回跳
        /// </summary>
        [XmlElement("out_return_url")]
        public string OutReturnUrl { get; set; }
    }
}
