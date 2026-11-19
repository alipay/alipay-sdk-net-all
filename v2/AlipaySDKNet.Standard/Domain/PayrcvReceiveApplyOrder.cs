using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PayrcvReceiveApplyOrder Data Structure.
    /// </summary>
    [Serializable]
    public class PayrcvReceiveApplyOrder : AopObject
    {
        /// <summary>
        /// yyyymmdd :   20261028
        /// </summary>
        [XmlElement("apply_end_date")]
        public string ApplyEndDate { get; set; }

        /// <summary>
        /// 申请单号
        /// </summary>
        [XmlElement("apply_id")]
        public string ApplyId { get; set; }

        /// <summary>
        /// yyyymmdd：20261028
        /// </summary>
        [XmlElement("apply_start_date")]
        public string ApplyStartDate { get; set; }

        /// <summary>
        /// ou编码
        /// </summary>
        [XmlElement("inst_id")]
        public string InstId { get; set; }

        /// <summary>
        /// 起始页，分页时必须提供
        /// </summary>
        [XmlElement("page_num")]
        public string PageNum { get; set; }

        /// <summary>
        /// 每页显示数，分页时必须提供
        /// </summary>
        [XmlElement("page_size")]
        public string PageSize { get; set; }

        /// <summary>
        /// 收款单申请单类型: advance-预收 receive-应收
        /// </summary>
        [XmlElement("receive_apply_type_list")]
        public string ReceiveApplyTypeList { get; set; }

        /// <summary>
        /// 销售产品码
        /// </summary>
        [XmlElement("sales_product_code")]
        public string SalesProductCode { get; set; }

        /// <summary>
        /// 结算对象pid：当applyId = null时，必填
        /// </summary>
        [XmlElement("settle_ip_role_id")]
        public string SettleIpRoleId { get; set; }
    }
}
