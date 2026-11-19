using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMerchantGroupOnboardingProxyinvokeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMerchantGroupOnboardingProxyinvokeQueryModel : AopObject
    {
        /// <summary>
        /// 由神券分配给服务商的线索 ID
        /// </summary>
        [XmlElement("leads_id")]
        public string LeadsId { get; set; }

        /// <summary>
        /// 待迈进商家的支付宝 PID，须已完成神券入驻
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
