using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseDocsyncBanklogQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseDocsyncBanklogQueryModel : AopObject
    {
        /// <summary>
        /// 当前页码，默认值为1
        /// </summary>
        [XmlElement("current_page")]
        public long CurrentPage { get; set; }

        /// <summary>
        /// 打标备注
        /// </summary>
        [XmlElement("dist_memo")]
        public string DistMemo { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("dist_type_list")]
        [XmlArrayItem("string")]
        public List<string> DistTypeList { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("drct_list")]
        [XmlArrayItem("string")]
        public List<string> DrctList { get; set; }

        /// <summary>
        /// 客资类目
        /// </summary>
        [XmlElement("erecon_biz_type_code")]
        public string EreconBizTypeCode { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("fin_biz_code_list")]
        [XmlArrayItem("string")]
        public List<string> FinBizCodeList { get; set; }

        /// <summary>
        /// 查询流水来源
        /// </summary>
        [XmlElement("fundlog_source")]
        public string FundlogSource { get; set; }

        /// <summary>
        /// 内部户账号
        /// </summary>
        [XmlElement("inner_account_no")]
        public string InnerAccountNo { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("inst_id_list")]
        [XmlArrayItem("string")]
        public List<string> InstIdList { get; set; }

        /// <summary>
        /// 银行流水号
        /// </summary>
        [XmlElement("inst_serial_no")]
        public string InstSerialNo { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("log_status")]
        [XmlArrayItem("string")]
        public List<string> LogStatus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [XmlElement("memo")]
        public string Memo { get; set; }

        /// <summary>
        /// 对方开户名称
        /// </summary>
        [XmlElement("other_account_name")]
        public string OtherAccountName { get; set; }

        /// <summary>
        /// 对方开户账号
        /// </summary>
        [XmlElement("other_account_no")]
        public string OtherAccountNo { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("own_account_no_list")]
        [XmlArrayItem("string")]
        public List<string> OwnAccountNoList { get; set; }

        /// <summary>
        /// 每页条数，默认值为20
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 排序方式，可选值为ASC或DESC
        /// </summary>
        [XmlElement("sort_type")]
        public string SortType { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [XmlElement("source")]
        public string Source { get; set; }

        /// <summary>
        /// 银行交易结束日期，格式为yyyyMMdd
        /// </summary>
        [XmlElement("trans_end_date")]
        public string TransEndDate { get; set; }

        /// <summary>
        /// 银行交易起始日期，格式为yyyyMMdd
        /// </summary>
        [XmlElement("trans_start_date")]
        public string TransStartDate { get; set; }

        /// <summary>
        /// 流水ID
        /// </summary>
        [XmlElement("voucher_id")]
        public string VoucherId { get; set; }
    }
}
