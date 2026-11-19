using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayEbppEbppTransferTransferbillkeyModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayEbppEbppTransferTransferbillkeyModifyModel : AopObject
    {
        /// <summary>
        /// 户号信息
        /// </summary>
        [XmlElement("bill_key")]
        public string BillKey { get; set; }

        /// <summary>
        /// 户号所属的出账机构
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 用于标记支付宝用户在应用下的唯一标识
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 户名
        /// </summary>
        [XmlElement("owner_name")]
        public string OwnerName { get; set; }

        /// <summary>
        /// 户号二级键信息
        /// </summary>
        [XmlElement("second_level_keys")]
        public string SecondLevelKeys { get; set; }

        /// <summary>
        /// 三方地址
        /// </summary>
        [XmlElement("third_party_address")]
        public string ThirdPartyAddress { get; set; }

        /// <summary>
        /// 支付宝用户的userId。
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
