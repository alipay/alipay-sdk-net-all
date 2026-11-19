using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOverseasTuitionorderResultNotifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOverseasTuitionorderResultNotifyModel : AopObject
    {
        /// <summary>
        /// 收款方附属信息
        /// </summary>
        [XmlElement("additional_beneficiary_details")]
        public AdditionBeneficiary AdditionalBeneficiaryDetails { get; set; }

        /// <summary>
        /// 收端支付相关附属信息
        /// </summary>
        [XmlElement("additional_transfer_to_details")]
        public AdditionalTransferDetail AdditionalTransferToDetails { get; set; }

        /// <summary>
        /// 汇入机构Id
        /// </summary>
        [XmlElement("beneficiary_agent_id")]
        public string BeneficiaryAgentId { get; set; }

        /// <summary>
        /// 风控结果
        /// </summary>
        [XmlElement("compliance_result")]
        public Compliance ComplianceResult { get; set; }

        /// <summary>
        /// 资金流出状态(ACCC/RJCT/PEND)
        /// </summary>
        [XmlElement("fund_out_status")]
        public string FundOutStatus { get; set; }

        /// <summary>
        /// 汇款指令金额类型
        /// </summary>
        [XmlElement("instructed_amount_type")]
        public string InstructedAmountType { get; set; }

        /// <summary>
        /// Notify type
        /// </summary>
        [XmlElement("notify_type")]
        public string NotifyType { get; set; }

        /// <summary>
        /// 汇出机构Id
        /// </summary>
        [XmlElement("payer_agent_id")]
        public string PayerAgentId { get; set; }

        /// <summary>
        /// 营销详情
        /// </summary>
        [XmlElement("promo_detail")]
        public Promo PromoDetail { get; set; }

        /// <summary>
        /// 汇入金额
        /// </summary>
        [XmlElement("transfer_from_amount")]
        public TransferFromAmount TransferFromAmount { get; set; }

        /// <summary>
        /// 汇款单号
        /// </summary>
        [XmlElement("transfer_id")]
        public string TransferId { get; set; }

        /// <summary>
        /// 汇款报价
        /// </summary>
        [XmlElement("transfer_quote")]
        public RemitTransferQuotew TransferQuote { get; set; }

        /// <summary>
        /// 汇款请求单号
        /// </summary>
        [XmlElement("transfer_request_id")]
        public string TransferRequestId { get; set; }

        /// <summary>
        /// 汇款结果
        /// </summary>
        [XmlElement("transfer_result")]
        public TransferResultInfow TransferResult { get; set; }

        /// <summary>
        /// 汇款完成时间
        /// </summary>
        [XmlElement("transfer_time")]
        public string TransferTime { get; set; }

        /// <summary>
        /// 汇出金额
        /// </summary>
        [XmlElement("transfer_to_amount")]
        public TransferToAmount TransferToAmount { get; set; }

        /// <summary>
        /// GPI端到端追踪号UETR
        /// </summary>
        [XmlElement("uetr")]
        public string Uetr { get; set; }
    }
}
