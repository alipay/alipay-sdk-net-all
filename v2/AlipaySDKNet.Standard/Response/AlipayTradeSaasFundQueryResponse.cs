using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSaasFundQueryResponse.
    /// </summary>
    public class AlipayTradeSaasFundQueryResponse : AopResponse
    {
        /// <summary>
        /// 真实入金金额，单位为元，最多保留两位小数。
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 已成功认款金额，人民币元字符串；未成功及处理中金额不计入，未成功时为0.00。
        /// </summary>
        [XmlElement("claim_amount")]
        public string ClaimAmount { get; set; }

        /// <summary>
        /// 资金币种。固定为CNY。
        /// </summary>
        [XmlElement("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 资金流水所属的SaaS客户ID。
        /// </summary>
        [XmlElement("customer_id")]
        public string CustomerId { get; set; }

        /// <summary>
        /// SaaS原入金资金流水号。是否允许认款以当前状态及服务端准入校验为准。
        /// </summary>
        [XmlElement("fund_no")]
        public string FundNo { get; set; }

        /// <summary>
        /// 入金资金流水当前状态。WAIT_CLAIM表示待认款；CLAIM_PROCESSING表示认款处理中；REFUND_PROCESSING表示退款处理中；CLAIMED表示已认款；REFUNDED表示已退款。
        /// </summary>
        [XmlElement("fund_status")]
        public string FundStatus { get; set; }

        /// <summary>
        /// 成功认款关联的SaaS订单号。仅已认款CLAIMED且关联可恢复时返回；等待、处理中及无订单全额退款不返回。订单后续退款不改变原认款关联。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 收款方账户信息。
        /// </summary>
        [XmlElement("payee_account_info")]
        public SaasFundAccountInfo PayeeAccountInfo { get; set; }

        /// <summary>
        /// 付款方账户信息。有任一账户信息时返回，仅返回有值的子字段；全部缺失时不返回对象。
        /// </summary>
        [XmlElement("payer_account_info")]
        public SaasFundAccountInfo PayerAccountInfo { get; set; }

        /// <summary>
        /// 原入金已成功退回的金额，人民币元字符串；包括认款差额退款和拒绝/到期全额退款，处理中不计入。不包含认款后普通订单本金退款。
        /// </summary>
        [XmlElement("refund_amount")]
        public string RefundAmount { get; set; }

        /// <summary>
        /// 成功认款关联的渠道交易号。仅已认款CLAIMED且关联可恢复时返回；等待、处理中及无订单全额退款不返回。订单后续退款不改变原认款关联。
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }
    }
}
