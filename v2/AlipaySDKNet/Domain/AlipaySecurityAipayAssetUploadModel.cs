using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySecurityAipayAssetUploadModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySecurityAipayAssetUploadModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("keys")]
        [XmlArrayItem("string")]
        public List<string> Keys { get; set; }

        /// <summary>
        /// 业务场景，主要用于标识资产来源
        /// </summary>
        [XmlElement("scene")]
        public string Scene { get; set; }

        /// <summary>
        /// 资产类型，标识资产的类型
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("values")]
        [XmlArrayItem("string")]
        public List<string> Values { get; set; }
    }
}
