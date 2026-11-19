using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayNowpayProductModifyResponse.
    /// </summary>
    public class AlipayAipayNowpayProductModifyResponse : AopResponse
    {
        /// <summary>
        /// 新简短描述
        /// </summary>
        [XmlElement("product_description")]
        public string ProductDescription { get; set; }

        /// <summary>
        /// 新图标地址
        /// </summary>
        [XmlElement("product_icon_url")]
        public string ProductIconUrl { get; set; }

        /// <summary>
        /// 新商品名称
        /// </summary>
        [XmlElement("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 新商品详情地址
        /// </summary>
        [XmlElement("product_url")]
        public string ProductUrl { get; set; }
    }
}
