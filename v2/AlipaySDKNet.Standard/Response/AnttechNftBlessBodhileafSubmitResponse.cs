using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechNftBlessBodhileafSubmitResponse.
    /// </summary>
    public class AnttechNftBlessBodhileafSubmitResponse : AopResponse
    {
        /// <summary>
        /// 实际扣减数值
        /// </summary>
        [XmlElement("actual_deduct_value")]
        public long ActualDeductValue { get; set; }
    }
}
