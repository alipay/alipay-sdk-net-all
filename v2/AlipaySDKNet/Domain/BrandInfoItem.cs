using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// BrandInfoItem Data Structure.
    /// </summary>
    [Serializable]
    public class BrandInfoItem : AopObject
    {
        /// <summary>
        /// 品牌中文名称
        /// </summary>
        [XmlElement("brand_chs_name")]
        public string BrandChsName { get; set; }

        /// <summary>
        /// 品牌英文名称
        /// </summary>
        [XmlElement("brand_eng_name")]
        public string BrandEngName { get; set; }

        /// <summary>
        /// 品牌ID
        /// </summary>
        [XmlElement("brand_id")]
        public string BrandId { get; set; }

        /// <summary>
        /// 品牌名称
        /// </summary>
        [XmlElement("brand_name")]
        public string BrandName { get; set; }

        /// <summary>
        /// logo
        /// </summary>
        [XmlElement("logo_url")]
        public string LogoUrl { get; set; }
    }
}
