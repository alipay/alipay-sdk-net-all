using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitWelfareUserinfoQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDigitalmgmtEmbenefitWelfareUserinfoQueryModel : AopObject
    {
        /// <summary>
        /// token信息
        /// </summary>
        [XmlElement("access_token")]
        public string AccessToken { get; set; }

        /// <summary>
        /// 供应商接口标识
        /// </summary>
        [XmlElement("api_key")]
        public string ApiKey { get; set; }

        /// <summary>
        /// 跳转链接中产品id
        /// </summary>
        [XmlElement("biz_id")]
        public string BizId { get; set; }

        /// <summary>
        /// 支付宝小程序登录id
        /// </summary>
        [XmlElement("login_id")]
        public string LoginId { get; set; }

        /// <summary>
        /// 供应商id，由技术提供
        /// </summary>
        [XmlElement("supplier_id")]
        public string SupplierId { get; set; }
    }
}
