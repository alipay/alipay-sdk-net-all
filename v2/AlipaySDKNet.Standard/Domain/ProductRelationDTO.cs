using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ProductRelationDTO Data Structure.
    /// </summary>
    [Serializable]
    public class ProductRelationDTO : AopObject
    {
        /// <summary>
        /// BANNER挂件
        /// </summary>
        [XmlElement("display_scene")]
        public string DisplayScene { get; set; }

        /// <summary>
        /// 商品ID，淘宝/神券商品itemId
        /// </summary>
        [XmlElement("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        [XmlElement("product_type")]
        public string ProductType { get; set; }

        /// <summary>
        /// 仅banner挂件起作用；商品排序号，序号越小越优先
        /// </summary>
        [XmlElement("sort_no")]
        public long SortNo { get; set; }
    }
}
