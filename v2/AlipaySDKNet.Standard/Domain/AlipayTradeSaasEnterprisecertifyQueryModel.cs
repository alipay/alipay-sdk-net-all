using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSaasEnterprisecertifyQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSaasEnterprisecertifyQueryModel : AopObject
    {
        /// <summary>
        /// 创建企业认证链接时使用的客户幂等号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }
    }
}
