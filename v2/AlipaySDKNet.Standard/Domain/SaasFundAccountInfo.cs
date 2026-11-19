using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SaasFundAccountInfo Data Structure.
    /// </summary>
    [Serializable]
    public class SaasFundAccountInfo : AopObject
    {
        /// <summary>
        /// 账户户名。
        /// </summary>
        [XmlElement("account_name")]
        public string AccountName { get; set; }

        /// <summary>
        /// 账户号
        /// </summary>
        [XmlElement("account_no")]
        public string AccountNo { get; set; }

        /// <summary>
        /// 机构名称。
        /// </summary>
        [XmlElement("inst_name")]
        public string InstName { get; set; }
    }
}
