using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechOceanbaseObglobalCustomercheckQueryResponse.
    /// </summary>
    public class AnttechOceanbaseObglobalCustomercheckQueryResponse : AopResponse
    {
        /// <summary>
        /// 结果
        /// </summary>
        [XmlElement("result")]
        public CustomerCheckInfoDTO Result { get; set; }
    }
}
