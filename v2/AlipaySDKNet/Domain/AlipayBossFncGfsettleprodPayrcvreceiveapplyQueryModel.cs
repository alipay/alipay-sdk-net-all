using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayBossFncGfsettleprodPayrcvreceiveapplyQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayBossFncGfsettleprodPayrcvreceiveapplyQueryModel : AopObject
    {
        /// <summary>
        /// 收款申请单查询入参
        /// </summary>
        [XmlElement("payrcv_receive_apply_order")]
        public PayrcvReceiveApplyOrder PayrcvReceiveApplyOrder { get; set; }
    }
}
