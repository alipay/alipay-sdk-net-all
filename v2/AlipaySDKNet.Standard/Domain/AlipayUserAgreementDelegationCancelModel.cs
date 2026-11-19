using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayUserAgreementDelegationCancelModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayUserAgreementDelegationCancelModel : AopObject
    {
        /// <summary>
        /// AI付协议号
        /// </summary>
        [XmlElement("agreement_no")]
        public string AgreementNo { get; set; }

        /// <summary>
        /// 代买委托号
        /// </summary>
        [XmlElement("delegation_id")]
        public string DelegationId { get; set; }

        /// <summary>
        /// 个人签约产品码，与“委托代买任务申请接口”的该值保持一致，为空时默认为UAM_AGENT_AUTH_P，商户可咨询技术支持。
        /// </summary>
        [XmlElement("personal_product_code")]
        public string PersonalProductCode { get; set; }
    }
}
