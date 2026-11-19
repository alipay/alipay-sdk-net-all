using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOfflineProviderCollaborateDevicebindwhitelistBatchcreateResponse.
    /// </summary>
    public class AlipayOfflineProviderCollaborateDevicebindwhitelistBatchcreateResponse : AopResponse
    {
        /// <summary>
        /// 失败明细(逐SN失败原因,空批=全部成功)
        /// </summary>
        [XmlArray("fail_detail_list")]
        [XmlArrayItem("white_list_fail_detail")]
        public List<WhiteListFailDetail> FailDetailList { get; set; }

        /// <summary>
        /// 本次操作成功数(ADD分支=加白数/CANCEL分支=取消数,均含幂等命中)
        /// </summary>
        [XmlElement("success_count")]
        public long SuccessCount { get; set; }
    }
}
