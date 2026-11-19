using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMerchantGroupOnboardingProxyinvokeCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMerchantGroupOnboardingProxyinvokeCreateModel : AopObject
    {
        /// <summary>
        /// 服务商三方应用appid，须与调用方app_id一致
        /// </summary>
        [XmlElement("isv_app_id")]
        public string IsvAppId { get; set; }

        /// <summary>
        /// 服务商主体PID，须与调用方应用归属一致
        /// </summary>
        [XmlElement("isv_pid")]
        public string IsvPid { get; set; }

        /// <summary>
        /// 神券分配给服务商的线索ID
        /// </summary>
        [XmlElement("leads_id")]
        public string LeadsId { get; set; }

        /// <summary>
        /// 迈进方式枚举，当前仅支持PROXY_INVOKE-代调用
        /// </summary>
        [XmlElement("march_type")]
        public string MarchType { get; set; }

        /// <summary>
        /// 待迈进商家的支付宝PID，须已完成神券入驻
        /// </summary>
        [XmlElement("merchant_pid")]
        public string MerchantPid { get; set; }

        /// <summary>
        /// 服务商侧业务标识，原样回传于消息与查询
        /// </summary>
        [XmlElement("unique_biz_id")]
        public string UniqueBizId { get; set; }
    }
}
