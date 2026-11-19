using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOfflineProviderExpoUserawardsQueryResponse.
    /// </summary>
    public class AlipayOfflineProviderExpoUserawardsQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("voucher_list")]
        [XmlArrayItem("voucher_node")]
        public List<VoucherNode> VoucherList { get; set; }
    }
}
