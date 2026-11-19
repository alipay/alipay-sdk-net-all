using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalHdfVideoBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalHdfVideoBatchqueryModel : AopObject
    {
        /// <summary>
        /// 鉴权
        /// </summary>
        [XmlElement("auth")]
        public string Auth { get; set; }

        /// <summary>
        /// 鉴权参数
        /// </summary>
        [XmlElement("auth_params")]
        public string AuthParams { get; set; }

        /// <summary>
        /// 业务标识
        /// </summary>
        [XmlElement("biz")]
        public string Biz { get; set; }

        /// <summary>
        /// URL有效期（秒，默认3600）
        /// </summary>
        [XmlElement("expire_seconds")]
        public long ExpireSeconds { get; set; }

        /// <summary>
        /// 调用方用户ID
        /// </summary>
        [XmlElement("owner_id")]
        public long OwnerId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("video_id_list")]
        [XmlArrayItem("number")]
        public List<long> VideoIdList { get; set; }
    }
}
