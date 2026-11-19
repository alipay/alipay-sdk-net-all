using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// BankLogDTO Data Structure.
    /// </summary>
    [Serializable]
    public class BankLogDTO : AopObject
    {
        /// <summary>
        /// 本方银行户名
        /// </summary>
        [XmlElement("account_name")]
        public string AccountName { get; set; }

        /// <summary>
        /// 本方银行账号
        /// </summary>
        [XmlElement("account_no")]
        public string AccountNo { get; set; }

        /// <summary>
        /// 本方账号类型
        /// </summary>
        [XmlElement("account_type")]
        public string AccountType { get; set; }

        /// <summary>
        /// 交易后余额，单位美元，小数点2位
        /// </summary>
        [XmlElement("balance")]
        public string Balance { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [XmlElement("ccy")]
        public string Ccy { get; set; }

        /// <summary>
        /// 收款金额，贷方金额，单位美元，小数点2位
        /// </summary>
        [XmlElement("credit_amount")]
        public string CreditAmount { get; set; }

        /// <summary>
        /// 付款金额，借方金额，单位美元，小数点2位
        /// </summary>
        [XmlElement("debit_amount")]
        public string DebitAmount { get; set; }

        /// <summary>
        /// 打标备注
        /// </summary>
        [XmlElement("distinguish_memo")]
        public string DistinguishMemo { get; set; }

        /// <summary>
        /// 打标结果
        /// </summary>
        [XmlElement("distinguish_result")]
        public string DistinguishResult { get; set; }

        /// <summary>
        /// 打标结果说明
        /// </summary>
        [XmlElement("distinguish_result_msg")]
        public string DistinguishResultMsg { get; set; }

        /// <summary>
        /// 打标类型
        /// </summary>
        [XmlElement("distinguish_type")]
        public string DistinguishType { get; set; }

        /// <summary>
        /// 业务类型编码
        /// </summary>
        [XmlElement("fin_biz_code")]
        public string FinBizCode { get; set; }

        /// <summary>
        /// 业务类型名称
        /// </summary>
        [XmlElement("fin_biz_name")]
        public string FinBizName { get; set; }

        /// <summary>
        /// 流水来源，财资或客资
        /// </summary>
        [XmlElement("fundlog_source")]
        public string FundlogSource { get; set; }

        /// <summary>
        /// 流水ID
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 财务机构ID
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 银行流水号
        /// </summary>
        [XmlElement("inst_serial_no")]
        public string InstSerialNo { get; set; }

        /// <summary>
        /// 机构账单与客资账单的关联号
        /// </summary>
        [XmlElement("link_no")]
        public string LinkNo { get; set; }

        /// <summary>
        /// 机构账单与客资账单的状态
        /// </summary>
        [XmlElement("link_status")]
        public string LinkStatus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [XmlElement("memo")]
        public string Memo { get; set; }

        /// <summary>
        /// 对方银行户名
        /// </summary>
        [XmlElement("other_account_name")]
        public string OtherAccountName { get; set; }

        /// <summary>
        /// 对方银行账号
        /// </summary>
        [XmlElement("other_account_no")]
        public string OtherAccountNo { get; set; }

        /// <summary>
        /// 对方账号类型
        /// </summary>
        [XmlElement("other_account_type")]
        public string OtherAccountType { get; set; }

        /// <summary>
        /// 关联凭证
        /// </summary>
        [XmlElement("rel_voucher_id")]
        public string RelVoucherId { get; set; }

        /// <summary>
        /// 流水状态
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 子账户号，目前仅招行流水可能返回
        /// </summary>
        [XmlElement("sub_account_no")]
        public string SubAccountNo { get; set; }

        /// <summary>
        /// 流水去向
        /// </summary>
        [XmlElement("target")]
        public string Target { get; set; }

        /// <summary>
        /// 流水去向账号
        /// </summary>
        [XmlElement("target_account_no")]
        public string TargetAccountNo { get; set; }

        /// <summary>
        /// 交易金额，单位美元，小数点2位
        /// </summary>
        [XmlElement("trans_amount")]
        public string TransAmount { get; set; }

        /// <summary>
        /// 交易方向
        /// </summary>
        [XmlElement("trans_direction")]
        public string TransDirection { get; set; }

        /// <summary>
        /// 银行交易日期，格式为yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("trans_dt")]
        public string TransDt { get; set; }

        /// <summary>
        /// 流水类型
        /// </summary>
        [XmlElement("voucher_type")]
        public string VoucherType { get; set; }
    }
}
