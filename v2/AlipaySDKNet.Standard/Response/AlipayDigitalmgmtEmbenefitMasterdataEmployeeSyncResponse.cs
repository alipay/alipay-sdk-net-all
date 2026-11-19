using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitMasterdataEmployeeSyncResponse.
    /// </summary>
    public class AlipayDigitalmgmtEmbenefitMasterdataEmployeeSyncResponse : AopResponse
    {
        /// <summary>
        /// 本次导入人员信息失败总量
        /// </summary>
        [XmlElement("fail_count")]
        public long FailCount { get; set; }

        /// <summary>
        /// 本次导入人员信息成功总量
        /// </summary>
        [XmlElement("success_count")]
        public long SuccessCount { get; set; }

        /// <summary>
        /// 本次导入人员信息总量
        /// </summary>
        [XmlElement("total_count")]
        public long TotalCount { get; set; }
    }
}
