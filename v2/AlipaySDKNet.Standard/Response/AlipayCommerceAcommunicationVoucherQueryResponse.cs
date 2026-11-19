using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceAcommunicationVoucherQueryResponse.
    /// </summary>
    public class AlipayCommerceAcommunicationVoucherQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("voucher_list")]
        [XmlArrayItem("top_up_voucher_info")]
        public List<TopUpVoucherInfo> VoucherList { get; set; }
    }
}
