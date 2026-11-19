using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackplanBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackplanBatchqueryModel : AopObject
    {
        /// <summary>
        /// FEEDS展示
        /// </summary>
        [XmlElement("delivery_form")]
        public string DeliveryForm { get; set; }

        /// <summary>
        /// 页码（页）
        /// </summary>
        [XmlElement("page_no")]
        public long PageNo { get; set; }

        /// <summary>
        /// 页大小（条）
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        [XmlElement("search_config")]
        public string SearchConfig { get; set; }
    }
}
