using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TopUpVoucherInfo Data Structure.
    /// </summary>
    [Serializable]
    public class TopUpVoucherInfo : AopObject
    {
        /// <summary>
        /// 当前可用面额（元，去尾零）
        /// </summary>
        [XmlElement("available_amount")]
        public string AvailableAmount { get; set; }

        /// <summary>
        /// 券过期时间，格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("gmt_expired")]
        public string GmtExpired { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 使用门槛（元，去尾零；无门槛为 0）
        /// </summary>
        [XmlElement("threshold")]
        public string Threshold { get; set; }

        /// <summary>
        /// 券id
        /// </summary>
        [XmlElement("voucher_id")]
        public string VoucherId { get; set; }
    }
}
