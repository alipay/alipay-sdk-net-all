using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseObglobalCustomerinfoModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseObglobalCustomerinfoModifyModel : AopObject
    {
        /// <summary>
        /// BD工号
        /// </summary>
        [XmlElement("bd")]
        public string Bd { get; set; }

        /// <summary>
        /// 海图客户编码
        /// </summary>
        [XmlElement("cid")]
        public string Cid { get; set; }

        /// <summary>
        /// 客户常用名
        /// </summary>
        [XmlElement("customer_short_name")]
        public string CustomerShortName { get; set; }

        /// <summary>
        /// 客户来源
        /// </summary>
        [XmlElement("customer_source")]
        public string CustomerSource { get; set; }

        /// <summary>
        /// 客户所属行业
        /// </summary>
        [XmlElement("industry")]
        public string Industry { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [XmlElement("memo")]
        public string Memo { get; set; }

        /// <summary>
        /// 操作人工号
        /// </summary>
        [XmlElement("operator")]
        public string Operator { get; set; }
    }
}
