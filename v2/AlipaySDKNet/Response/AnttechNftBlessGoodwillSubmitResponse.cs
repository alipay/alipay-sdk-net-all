using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechNftBlessGoodwillSubmitResponse.
    /// </summary>
    public class AnttechNftBlessGoodwillSubmitResponse : AopResponse
    {
        /// <summary>
        /// 善念值实际发放个数
        /// </summary>
        [XmlElement("actual_issue_value")]
        public long ActualIssueValue { get; set; }
    }
}
