using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// OwnerWhiteVO Data Structure.
    /// </summary>
    [Serializable]
    public class OwnerWhiteVO : AopObject
    {
        /// <summary>
        /// Y:删除
        /// </summary>
        [XmlElement("delete_flag")]
        public string DeleteFlag { get; set; }

        /// <summary>
        /// 业主id
        /// </summary>
        [XmlElement("owner_id")]
        public string OwnerId { get; set; }
    }
}
