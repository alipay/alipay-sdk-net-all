using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenSpNordercateringVouchersQueryResponse.
    /// </summary>
    public class AlipayOpenSpNordercateringVouchersQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("vouchers")]
        [XmlArrayItem("voucher_view")]
        public List<VoucherView> Vouchers { get; set; }
    }
}
