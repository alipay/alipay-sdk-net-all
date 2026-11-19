using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechNftBlessGoodwillQueryResponse.
    /// </summary>
    public class AnttechNftBlessGoodwillQueryResponse : AopResponse
    {
        /// <summary>
        /// 当前善念值余额
        /// </summary>
        [XmlElement("goodwill_balance")]
        public long GoodwillBalance { get; set; }
    }
}
