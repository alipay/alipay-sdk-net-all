using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechMorseMarketingIdcardRecognizeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechMorseMarketingIdcardRecognizeQueryModel : AopObject
    {
        /// <summary>
        /// 质检请求唯一标识，与质检接口传入的 request_id 一致；(appId, request_id) 唯一定位一条识别记录。无强制长度校验，建议 ≤64 字符。
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }
    }
}
