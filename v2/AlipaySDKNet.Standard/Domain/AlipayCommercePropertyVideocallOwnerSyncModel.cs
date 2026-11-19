using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommercePropertyVideocallOwnerSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommercePropertyVideocallOwnerSyncModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("user_list")]
        [XmlArrayItem("owner_white_v_o")]
        public List<OwnerWhiteVO> UserList { get; set; }
    }
}
