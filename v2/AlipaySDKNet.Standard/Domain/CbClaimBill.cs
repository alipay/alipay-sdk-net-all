using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CbClaimBill Data Structure.
    /// </summary>
    [Serializable]
    public class CbClaimBill : AopObject
    {
        /// <summary>
        /// 单位：元，保留俩位小数
        /// </summary>
        [XmlElement("claim_amount")]
        public string ClaimAmount { get; set; }

        /// <summary>
        /// TPA理赔单号
        /// </summary>
        [XmlElement("claim_no")]
        public string ClaimNo { get; set; }

        /// <summary>
        /// 保司类型
        /// </summary>
        [XmlElement("company_type")]
        public string CompanyType { get; set; }

        /// <summary>
        /// 用于标记支付宝用户在应用下的唯一标识
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 付款人账户类型
        /// </summary>
        [XmlElement("payer_account_type")]
        public string PayerAccountType { get; set; }

        /// <summary>
        /// 交易币种
        /// </summary>
        [XmlElement("transaction_currency")]
        public string TransactionCurrency { get; set; }

        /// <summary>
        /// 交易入账编号
        /// </summary>
        [XmlElement("transaction_id")]
        public string TransactionId { get; set; }

        /// <summary>
        /// 交易入帐时间
        /// </summary>
        [XmlElement("transaction_time")]
        public string TransactionTime { get; set; }

        /// <summary>
        /// 支付宝用户的userId。
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
