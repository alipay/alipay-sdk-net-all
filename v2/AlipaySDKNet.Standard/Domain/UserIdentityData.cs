using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// UserIdentityData Data Structure.
    /// </summary>
    [Serializable]
    public class UserIdentityData : AopObject
    {
        /// <summary>
        /// AI付协议号
        /// </summary>
        [XmlElement("agreement_no")]
        public string AgreementNo { get; set; }

        /// <summary>
        /// 委托任务id
        /// </summary>
        [XmlElement("delegation_id")]
        public string DelegationId { get; set; }
    }
}
