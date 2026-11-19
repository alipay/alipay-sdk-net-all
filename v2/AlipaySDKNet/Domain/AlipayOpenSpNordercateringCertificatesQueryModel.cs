using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenSpNordercateringCertificatesQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenSpNordercateringCertificatesQueryModel : AopObject
    {
        /// <summary>
        /// 点餐端类型
        /// </summary>
        [XmlElement("client_type")]
        public string ClientType { get; set; }

        /// <summary>
        /// 桌号
        /// </summary>
        [XmlElement("desk_no")]
        public string DeskNo { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        [XmlElement("page_no")]
        public long PageNo { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 当client_type为WECHAT必填
        /// </summary>
        [XmlElement("phone")]
        public string Phone { get; set; }

        /// <summary>
        /// 神券门店ID
        /// </summary>
        [XmlElement("shop_id")]
        public string ShopId { get; set; }

        /// <summary>
        /// 当client_type为ALIPAY必填
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }

        /// <summary>
        /// 当client_type为ALIPAY必填
        /// </summary>
        [XmlElement("user_open_id")]
        public string UserOpenId { get; set; }

        /// <summary>
        /// 微信用户辅助标识
        /// </summary>
        [XmlElement("wx_id")]
        public string WxId { get; set; }
    }
}
