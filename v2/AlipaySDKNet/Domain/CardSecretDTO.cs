using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CardSecretDTO Data Structure.
    /// </summary>
    [Serializable]
    public class CardSecretDTO : AopObject
    {
        /// <summary>
        /// 卡号信息
        /// </summary>
        [XmlElement("virtual_card_no")]
        public string VirtualCardNo { get; set; }

        /// <summary>
        /// 卡密码
        /// </summary>
        [XmlElement("virtual_card_password")]
        public string VirtualCardPassword { get; set; }
    }
}
