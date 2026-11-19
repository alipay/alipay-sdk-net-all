using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TopUpPointAssetInfo Data Structure.
    /// </summary>
    [Serializable]
    public class TopUpPointAssetInfo : AopObject
    {
        /// <summary>
        /// 充值金可抵扣金额，单位是元。
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 前置咨询唯一
        /// </summary>
        [XmlElement("pre_consult_id")]
        public string PreConsultId { get; set; }

        /// <summary>
        /// 可用充值金个数,单位是个数。
        /// </summary>
        [XmlElement("top_up_point_amount")]
        public long TopUpPointAmount { get; set; }
    }
}
