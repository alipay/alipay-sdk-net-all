using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DatadigitalAnttechWeatherHistoryforecastQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class DatadigitalAnttechWeatherHistoryforecastQueryModel : AopObject
    {
        /// <summary>
        /// 已签约天气产品的合约编码，须与当前调用应用匹配。
        /// </summary>
        [XmlElement("agreement_code")]
        public string AgreementCode { get; set; }

        /// <summary>
        /// 提交历史预测查询时使用的原请求ID，按当前合约查询对应结果。
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }
    }
}
