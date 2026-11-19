using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// EpUboResult Data Structure.
    /// </summary>
    [Serializable]
    public class EpUboResult : AopObject
    {
        /// <summary>
        /// 统一社会信用代码或者注册号
        /// </summary>
        [XmlElement("crn")]
        public string Crn { get; set; }

        /// <summary>
        /// 是否豁免识别
        /// </summary>
        [XmlElement("is_exempt")]
        public string IsExempt { get; set; }

        /// <summary>
        /// 是否正常经营
        /// </summary>
        [XmlElement("is_normal_status")]
        public string IsNormalStatus { get; set; }

        /// <summary>
        /// 主体是否透明度较高
        /// </summary>
        [XmlElement("is_transp_high")]
        public string IsTranspHigh { get; set; }

        /// <summary>
        /// 主体名称
        /// </summary>
        [XmlElement("org_name")]
        public string OrgName { get; set; }

        /// <summary>
        /// 监管口径主体类型
        /// </summary>
        [XmlElement("org_type_oversee")]
        public string OrgTypeOversee { get; set; }

        /// <summary>
        /// 法定登记主体类型
        /// </summary>
        [XmlElement("standard_reg_type")]
        public string StandardRegType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("ubo_list")]
        [XmlArrayItem("ep_ubo_info")]
        public List<EpUboInfo> UboList { get; set; }
    }
}
