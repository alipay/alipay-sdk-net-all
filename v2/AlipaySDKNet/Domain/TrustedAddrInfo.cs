using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TrustedAddrInfo Data Structure.
    /// </summary>
    [Serializable]
    public class TrustedAddrInfo : AopObject
    {
        /// <summary>
        /// 市级行政区划
        /// </summary>
        [XmlElement("addr_city")]
        public string AddrCity { get; set; }

        /// <summary>
        /// 区县级行政区划
        /// </summary>
        [XmlElement("addr_district")]
        public string AddrDistrict { get; set; }

        /// <summary>
        /// 省级行政区划
        /// </summary>
        [XmlElement("addr_province")]
        public string AddrProvince { get; set; }

        /// <summary>
        /// 企业18位统一社会信用代码
        /// </summary>
        [XmlElement("credit_code")]
        public string CreditCode { get; set; }

        /// <summary>
        /// 企业名称
        /// </summary>
        [XmlElement("ent_name")]
        public string EntName { get; set; }

        /// <summary>
        /// 登记状态
        /// </summary>
        [XmlElement("ent_status")]
        public string EntStatus { get; set; }

        /// <summary>
        /// 企业类型
        /// </summary>
        [XmlElement("ent_type")]
        public string EntType { get; set; }

        /// <summary>
        /// 联系地址可信度
        /// </summary>
        [XmlElement("ep_addr_confidence")]
        public string EpAddrConfidence { get; set; }

        /// <summary>
        /// 企业联系地址
        /// </summary>
        [XmlElement("ep_address")]
        public string EpAddress { get; set; }

        /// <summary>
        /// 成立日期
        /// </summary>
        [XmlElement("es_date")]
        public string EsDate { get; set; }

        /// <summary>
        /// 法定代表人
        /// </summary>
        [XmlElement("fr_name")]
        public string FrName { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 经营范围
        /// </summary>
        [XmlElement("oprt_scope")]
        public string OprtScope { get; set; }

        /// <summary>
        /// 注册资本(单位万元)
        /// </summary>
        [XmlElement("reg_cap")]
        public string RegCap { get; set; }

        /// <summary>
        /// 企业15位注册号
        /// </summary>
        [XmlElement("reg_no")]
        public string RegNo { get; set; }

        /// <summary>
        /// 登记机关
        /// </summary>
        [XmlElement("reg_org")]
        public string RegOrg { get; set; }
    }
}
