using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ZhimaCreditEpUboQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class ZhimaCreditEpUboQueryModel : AopObject
    {
        /// <summary>
        /// 只支持传统一社会信用代码
        /// </summary>
        [XmlElement("company_key")]
        public string CompanyKey { get; set; }

        /// <summary>
        /// 产品码
        /// </summary>
        [XmlElement("product_code")]
        public string ProductCode { get; set; }
    }
}
