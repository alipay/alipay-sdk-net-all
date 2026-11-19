using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalInsuranceTpaclaimbillQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalInsuranceTpaclaimbillQueryResponse : AopResponse
    {
        /// <summary>
        /// 理赔款账单列表
        /// </summary>
        [XmlElement("claim_bill_list")]
        public CbClaimBill ClaimBillList { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        [XmlElement("current_page")]
        public long CurrentPage { get; set; }

        /// <summary>
        /// 本次查询结果的总条目数
        /// </summary>
        [XmlElement("total_count")]
        public long TotalCount { get; set; }

        /// <summary>
        /// 查询结果的总页数
        /// </summary>
        [XmlElement("total_page")]
        public long TotalPage { get; set; }
    }
}
