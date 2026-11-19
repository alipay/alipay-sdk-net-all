using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerOpenbaseEsignConsultModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerOpenbaseEsignConsultModel : AopObject
    {
        /// <summary>
        /// 电子签服务商与晓叶平台约定的能力编码
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// 晓叶商户企业编号
        /// </summary>
        [XmlElement("enterprise_no")]
        public string EnterpriseNo { get; set; }

        /// <summary>
        /// 核销金额，非自主定价的禁止传入，单位元，币种人名币
        /// </summary>
        [XmlElement("estimated_price")]
        public string EstimatedPrice { get; set; }

        /// <summary>
        /// 商户单据号
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 使用时间，精确到秒
        /// </summary>
        [XmlElement("use_time")]
        public string UseTime { get; set; }
    }
}
