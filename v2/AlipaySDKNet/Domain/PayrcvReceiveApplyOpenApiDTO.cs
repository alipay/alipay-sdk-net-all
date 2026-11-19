using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PayrcvReceiveApplyOpenApiDTO Data Structure.
    /// </summary>
    [Serializable]
    public class PayrcvReceiveApplyOpenApiDTO : AopObject
    {
        /// <summary>
        /// 申请单金额
        /// </summary>
        [XmlElement("apply_amount")]
        public MultiCurrencyMoneyOpenApi ApplyAmount { get; set; }

        /// <summary>
        /// 申请单ID
        /// </summary>
        [XmlElement("apply_id")]
        public string ApplyId { get; set; }

        /// <summary>
        /// 合约号
        /// </summary>
        [XmlElement("arrangement_no")]
        public string ArrangementNo { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [XmlElement("ccy_code")]
        public string CcyCode { get; set; }

        /// <summary>
        /// 创建时间 yyyymmdd
        /// </summary>
        [XmlElement("gmt_create")]
        public string GmtCreate { get; set; }

        /// <summary>
        /// ou编码
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 已开票金额
        /// </summary>
        [XmlElement("invoiced_amt")]
        public MultiCurrencyMoneyOpenApi InvoicedAmt { get; set; }

        /// <summary>
        /// 开票中金额
        /// </summary>
        [XmlElement("invoicing_amt")]
        public MultiCurrencyMoneyOpenApi InvoicingAmt { get; set; }

        /// <summary>
        /// 销售产品码
        /// </summary>
        [XmlElement("sales_product_code")]
        public string SalesProductCode { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        [XmlElement("sales_product_name")]
        public string SalesProductName { get; set; }

        /// <summary>
        /// 商户pid
        /// </summary>
        [XmlElement("settle_ip_role_id")]
        public string SettleIpRoleId { get; set; }

        /// <summary>
        /// 商户pid名称
        /// </summary>
        [XmlElement("settle_ip_role_name")]
        public string SettleIpRoleName { get; set; }

        /// <summary>
        /// 税率，小数形式：0.060000000 ，表示百6的税率
        /// </summary>
        [XmlElement("tax_rate")]
        public string TaxRate { get; set; }

        /// <summary>
        /// 可开票金额
        /// </summary>
        [XmlElement("un_invoice_amt")]
        public MultiCurrencyMoneyOpenApi UnInvoiceAmt { get; set; }

        /// <summary>
        /// 使用规则
        /// </summary>
        [XmlElement("use_rule")]
        public string UseRule { get; set; }
    }
}
