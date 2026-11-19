using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// VirtualInfoDTO Data Structure.
    /// </summary>
    [Serializable]
    public class VirtualInfoDTO : AopObject
    {
        /// <summary>
        /// 卡密信息
        /// </summary>
        [XmlArray("card_secret")]
        [XmlArrayItem("card_secret_d_t_o")]
        public List<CardSecretDTO> CardSecret { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        [XmlElement("virtual_use_jump_url")]
        public string VirtualUseJumpUrl { get; set; }
    }
}
