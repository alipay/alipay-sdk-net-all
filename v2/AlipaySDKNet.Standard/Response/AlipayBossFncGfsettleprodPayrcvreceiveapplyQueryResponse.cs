using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayBossFncGfsettleprodPayrcvreceiveapplyQueryResponse.
    /// </summary>
    public class AlipayBossFncGfsettleprodPayrcvreceiveapplyQueryResponse : AopResponse
    {
        /// <summary>
        /// 收款申请单分页信息
        /// </summary>
        [XmlElement("result_set")]
        public PayrcvReceiveApplyPageOpenApiDTO ResultSet { get; set; }
    }
}
