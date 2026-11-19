using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// BankVerifyDetailInfo Data Structure.
    /// </summary>
    [Serializable]
    public class BankVerifyDetailInfo : AopObject
    {
        /// <summary>
        /// 对公账户户名
        /// </summary>
        [XmlElement("account_name")]
        public string AccountName { get; set; }

        /// <summary>
        /// 对公银行账号
        /// </summary>
        [XmlElement("bank_card_no")]
        public string BankCardNo { get; set; }

        /// <summary>
        /// 打款认证单号
        /// </summary>
        [XmlElement("bank_verify_order_no")]
        public string BankVerifyOrderNo { get; set; }

        /// <summary>
        /// 开户支行联行号
        /// </summary>
        [XmlElement("branch_bank_code")]
        public string BranchBankCode { get; set; }

        /// <summary>
        /// 开户支行名称
        /// </summary>
        [XmlElement("branch_bank_name")]
        public string BranchBankName { get; set; }

        /// <summary>
        /// 认证完成时间
        /// </summary>
        [XmlElement("certify_end_time")]
        public string CertifyEndTime { get; set; }

        /// <summary>
        /// 客户请求号，外部请求幂等号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 总行名称
        /// </summary>
        [XmlElement("root_bank_name")]
        public string RootBankName { get; set; }

        /// <summary>
        /// 认证状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 认证状态描述
        /// </summary>
        [XmlElement("status_desc")]
        public string StatusDesc { get; set; }
    }
}
