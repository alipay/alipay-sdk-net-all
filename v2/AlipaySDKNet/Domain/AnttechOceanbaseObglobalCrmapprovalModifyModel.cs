using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseObglobalCrmapprovalModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseObglobalCrmapprovalModifyModel : AopObject
    {
        /// <summary>
        /// 审批通过：APPROVED 拒绝：REJECTED 代审批： PENDING
        /// </summary>
        [XmlElement("crm_approval_status")]
        public string CrmApprovalStatus { get; set; }

        /// <summary>
        /// 变更人（CRM 操作人或系统标识）
        /// </summary>
        [XmlElement("modifier")]
        public string Modifier { get; set; }

        /// <summary>
        /// 付款结算业务单号
        /// </summary>
        [XmlElement("payment_settlement_no")]
        public string PaymentSettlementNo { get; set; }
    }
}
