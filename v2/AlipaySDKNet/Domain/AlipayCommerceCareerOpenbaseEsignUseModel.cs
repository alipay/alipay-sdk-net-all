using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerOpenbaseEsignUseModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerOpenbaseEsignUseModel : AopObject
    {
        /// <summary>
        /// 电子签服务商与晓叶开放平台约定的能力编码
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// 晓叶平台入驻商户的企业唯一身份标识
        /// </summary>
        [XmlElement("enterprise_no")]
        public string EnterpriseNo { get; set; }

        /// <summary>
        /// 本次核销金额。当核销金额由电子签确定时必填，走平台协议价则不能填写。单位元，2位小数
        /// </summary>
        [XmlElement("estimated_price")]
        public string EstimatedPrice { get; set; }

        /// <summary>
        /// 电子签服务商的唯一单据号
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 能力使用时间，精确到秒
        /// </summary>
        [XmlElement("use_time")]
        public string UseTime { get; set; }
    }
}
