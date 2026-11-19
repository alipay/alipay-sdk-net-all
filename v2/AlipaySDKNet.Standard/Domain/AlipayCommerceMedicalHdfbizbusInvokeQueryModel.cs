using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalHdfbizbusInvokeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalHdfbizbusInvokeQueryModel : AopObject
    {
        /// <summary>
        /// 入参
        /// </summary>
        [XmlElement("query")]
        public string Query { get; set; }
    }
}
