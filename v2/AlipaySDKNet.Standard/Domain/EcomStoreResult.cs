using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// EcomStoreResult Data Structure.
    /// </summary>
    [Serializable]
    public class EcomStoreResult : AopObject
    {
        /// <summary>
        /// 近12个月所有店铺销售额总和（万元）
        /// </summary>
        [XmlElement("sales_amount_12_m")]
        public string SalesAmount12M { get; set; }

        /// <summary>
        /// 近12个月所有店铺销售量总和（件）
        /// </summary>
        [XmlElement("sales_volume_12_m")]
        public string SalesVolume12M { get; set; }

        /// <summary>
        /// 店铺数量
        /// </summary>
        [XmlElement("shop_count")]
        public string ShopCount { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("shop_list")]
        [XmlArrayItem("ecom_store_info")]
        public List<EcomStoreInfo> ShopList { get; set; }

        /// <summary>
        /// 法人名下店铺超过100家时，由于数据量巨大会进行数据截取，返回前100家店铺数据。"1"：截断；"0"：未截断
        /// </summary>
        [XmlElement("truncated_flag")]
        public string TruncatedFlag { get; set; }
    }
}
