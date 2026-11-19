using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackcrowdSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackcrowdSyncModel : AopObject
    {
        /// <summary>
        /// 图灵ID
        /// </summary>
        [XmlElement("group_id")]
        public string GroupId { get; set; }

        /// <summary>
        /// open_id
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 新增/移除
        /// </summary>
        [XmlElement("operate_type")]
        public string OperateType { get; set; }

        /// <summary>
        /// user_id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
