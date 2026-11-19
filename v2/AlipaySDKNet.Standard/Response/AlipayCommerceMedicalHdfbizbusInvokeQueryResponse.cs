using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalHdfbizbusInvokeQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalHdfbizbusInvokeQueryResponse : AopResponse
    {
        /// <summary>
        /// 返回的业务类型
        /// </summary>
        [XmlElement("result")]
        public string Result { get; set; }
    }
}
