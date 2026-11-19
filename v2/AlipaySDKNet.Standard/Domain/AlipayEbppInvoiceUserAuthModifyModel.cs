using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayEbppInvoiceUserAuthModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayEbppInvoiceUserAuthModifyModel : AopObject
    {
        /// <summary>
        /// 操作类型：AUTH 表示授权，AUTH_CANCEL 表示取消授权
        /// </summary>
        [XmlElement("auth_action")]
        public string AuthAction { get; set; }

        /// <summary>
        /// 用于标记支付宝用户在应用下的唯一标识
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 调用方来源业务标识，如外部发票 ID
        /// </summary>
        [XmlElement("source_tag")]
        public string SourceTag { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
