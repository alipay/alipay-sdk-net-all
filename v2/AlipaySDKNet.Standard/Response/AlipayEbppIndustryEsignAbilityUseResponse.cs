using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayEbppIndustryEsignAbilityUseResponse.
    /// </summary>
    public class AlipayEbppIndustryEsignAbilityUseResponse : AopResponse
    {
        /// <summary>
        /// 晓叶开放平台唯一核销单号
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 电子签服务商唯一单号
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }
    }
}
