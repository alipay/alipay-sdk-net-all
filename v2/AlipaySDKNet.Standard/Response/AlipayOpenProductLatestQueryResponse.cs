using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenProductLatestQueryResponse.
    /// </summary>
    public class AlipayOpenProductLatestQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("abilities")]
        [XmlArrayItem("ability_item")]
        public List<AbilityItem> Abilities { get; set; }

        /// <summary>
        /// 交互协议
        /// </summary>
        [XmlElement("interaction_protocol")]
        public string InteractionProtocol { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("mini_apps")]
        [XmlArrayItem("mini_app_info")]
        public List<MiniAppInfo> MiniApps { get; set; }

        /// <summary>
        /// 产品编码
        /// </summary>
        [XmlElement("product_code")]
        public string ProductCode { get; set; }

        /// <summary>
        /// 产品版本
        /// </summary>
        [XmlElement("product_version")]
        public string ProductVersion { get; set; }
    }
}
