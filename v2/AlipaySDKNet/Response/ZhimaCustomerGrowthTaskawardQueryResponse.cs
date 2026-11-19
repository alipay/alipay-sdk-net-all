using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCustomerGrowthTaskawardQueryResponse.
    /// </summary>
    public class ZhimaCustomerGrowthTaskawardQueryResponse : AopResponse
    {
        /// <summary>
        /// 固定为AWARD_ADDITION。
        /// </summary>
        [XmlElement("award_type")]
        public string AwardType { get; set; }

        /// <summary>
        /// 预期增加的成长值，单位为成长值；数值取任务配置AwardValue.growthValue，已盖帽返回0；不是人民币金额。
        /// </summary>
        [XmlElement("award_value")]
        public long AwardValue { get; set; }
    }
}
