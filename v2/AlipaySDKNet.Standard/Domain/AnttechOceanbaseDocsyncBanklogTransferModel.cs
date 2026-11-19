using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseDocsyncBanklogTransferModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseDocsyncBanklogTransferModel : AopObject
    {
        /// <summary>
        /// 客资流水银行账号，来源为客资时必填
        /// </summary>
        [XmlElement("account_no")]
        public string AccountNo { get; set; }

        /// <summary>
        /// 银行流水明细
        /// </summary>
        [XmlElement("bank_log_dto")]
        public BankLogDTO BankLogDto { get; set; }

        /// <summary>
        /// 业务身份
        /// </summary>
        [XmlElement("business_code")]
        public string BusinessCode { get; set; }

        /// <summary>
        /// 充值金额，单位元，小数点2位
        /// </summary>
        [XmlElement("charge_amount")]
        public string ChargeAmount { get; set; }

        /// <summary>
        /// 充值币种，如156(CNY)、840(USD)
        /// </summary>
        [XmlElement("charge_ccy")]
        public string ChargeCcy { get; set; }

        /// <summary>
        /// 跨币种标识
        /// </summary>
        [XmlElement("crossccy_flag")]
        public bool CrossccyFlag { get; set; }

        /// <summary>
        /// 充值汇率（单位：CNY/USD，即1美元兑人民币汇率）
        /// </summary>
        [XmlElement("exchange")]
        public string Exchange { get; set; }

        /// <summary>
        /// 流水来源，财资或客资
        /// </summary>
        [XmlElement("fundlog_source")]
        public string FundlogSource { get; set; }

        /// <summary>
        /// 银行流水log_id
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 收入类型
        /// </summary>
        [XmlElement("income_type")]
        public string IncomeType { get; set; }

        /// <summary>
        /// 机构ID
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 目标pid
        /// </summary>
        [XmlElement("ip_role_id")]
        public string IpRoleId { get; set; }

        /// <summary>
        /// 客资流水关联键，来源为客资时必填
        /// </summary>
        [XmlElement("link_no")]
        public string LinkNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [XmlElement("memo")]
        public string Memo { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        [XmlElement("operator")]
        public string Operator { get; set; }

        /// <summary>
        /// 关联方库中标准往来段编码
        /// </summary>
        [XmlElement("trading_partner_code")]
        public string TradingPartnerCode { get; set; }

        /// <summary>
        /// 关联方类型
        /// </summary>
        [XmlElement("trading_partner_type")]
        public string TradingPartnerType { get; set; }

        /// <summary>
        /// 交易日期，格式为yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("trans_dt")]
        public string TransDt { get; set; }
    }
}
