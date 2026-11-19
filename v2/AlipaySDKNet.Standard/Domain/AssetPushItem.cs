using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AssetPushItem Data Structure.
    /// </summary>
    [Serializable]
    public class AssetPushItem : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("attachment_list")]
        [XmlArrayItem("asset_file_v_o")]
        public List<AssetFileVO> AttachmentList { get; set; }

        /// <summary>
        /// 资产落库身份（资产级，可覆盖通用身份；为空以通用为准，不为空以此处为准）
        /// </summary>
        [XmlElement("identity")]
        public IngestIdentity Identity { get; set; }

        /// <summary>
        /// 源系统推送资产信息的原始字段字符串
        /// </summary>
        [XmlElement("source_data")]
        public string SourceData { get; set; }
    }
}
