using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenMerchantQualificationQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenMerchantQualificationQueryModel : AopObject
    {
        /// <summary>
        /// 渠道
        /// </summary>
        [XmlElement("channel_code")]
        public string ChannelCode { get; set; }

        /// <summary>
        /// 例如千问要获取幸运咖的的资质，这里是填千问的oid
        /// </summary>
        [XmlElement("oid")]
        public string Oid { get; set; }

        /// <summary>
        /// open_id
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 产品编码
        /// </summary>
        [XmlElement("product_code")]
        public string ProductCode { get; set; }

        /// <summary>
        /// 例如千问要获取幸运咖的的资质,这里是幸运咖的oid
        /// </summary>
        [XmlElement("query_oid")]
        public string QueryOid { get; set; }
    }
}
