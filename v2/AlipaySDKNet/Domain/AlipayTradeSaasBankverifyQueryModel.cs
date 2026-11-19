using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeSaasBankverifyQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeSaasBankverifyQueryModel : AopObject
    {
        /// <summary>
        /// 创建打款认证链接时使用的客户幂等号，长度 1-64，仅允许 `[A-Za-z0-9_-]+`
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }
    }
}
