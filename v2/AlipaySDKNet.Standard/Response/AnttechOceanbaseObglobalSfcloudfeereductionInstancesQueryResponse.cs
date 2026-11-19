using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechOceanbaseObglobalSfcloudfeereductionInstancesQueryResponse.
    /// </summary>
    public class AnttechOceanbaseObglobalSfcloudfeereductionInstancesQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("result")]
        [XmlArrayItem("salesforce_coupon_instance_response")]
        public List<SalesforceCouponInstanceResponse> Result { get; set; }
    }
}
