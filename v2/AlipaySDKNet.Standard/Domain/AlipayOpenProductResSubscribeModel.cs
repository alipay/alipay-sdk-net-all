using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenProductResSubscribeModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenProductResSubscribeModel : AopObject
    {
        /// <summary>
        /// 幂等键
        /// </summary>
        [XmlElement("biz_request_id")]
        public string BizRequestId { get; set; }

        /// <summary>
        /// OH_AM_SH_PC：三方 ISP_AM_BA_PC：yi fa
        /// </summary>
        [XmlElement("channel_code")]
        public string ChannelCode { get; set; }

        /// <summary>
        /// 签约商家主账户oid
        /// </summary>
        [XmlElement("oid")]
        public string Oid { get; set; }

        /// <summary>
        /// 开放平台open_id
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 产品编码列表
        /// </summary>
        [XmlElement("product_code")]
        public string ProductCode { get; set; }
    }
}
