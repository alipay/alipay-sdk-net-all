using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalCommonReflowQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalCommonReflowQueryResponse : AopResponse
    {
        /// <summary>
        /// 返现时间
        /// </summary>
        [XmlElement("award_time")]
        public string AwardTime { get; set; }

        /// <summary>
        /// 是否已有返现记录
        /// </summary>
        [XmlElement("has_cashback")]
        public bool HasCashback { get; set; }
    }
}
