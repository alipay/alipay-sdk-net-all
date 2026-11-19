using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// EpUboInfo Data Structure.
    /// </summary>
    [Serializable]
    public class EpUboInfo : AopObject
    {
        /// <summary>
        /// 受益比例
        /// </summary>
        [XmlElement("bene_share_ratio")]
        public string BeneShareRatio { get; set; }

        /// <summary>
        /// 控制形式
        /// </summary>
        [XmlElement("control_way")]
        public string ControlWay { get; set; }

        /// <summary>
        /// 识别标准
        /// </summary>
        [XmlElement("identify_criteria")]
        public string IdentifyCriteria { get; set; }

        /// <summary>
        /// 识别方式
        /// </summary>
        [XmlElement("identify_way")]
        public string IdentifyWay { get; set; }

        /// <summary>
        /// 穿透层级
        /// </summary>
        [XmlElement("layer")]
        public string Layer { get; set; }

        /// <summary>
        /// 任职类型
        /// </summary>
        [XmlElement("position_type")]
        public string PositionType { get; set; }

        /// <summary>
        /// 备案类型
        /// </summary>
        [XmlElement("record_type")]
        public string RecordType { get; set; }

        /// <summary>
        /// 受益所有权终止日期
        /// </summary>
        [XmlElement("ubo_end_date")]
        public string UboEndDate { get; set; }

        /// <summary>
        /// 扩展信息（name  名称、ratio 持股比例、crn 统代）
        /// </summary>
        [XmlElement("ubo_ext")]
        public string UboExt { get; set; }

        /// <summary>
        /// 受益所有权形成日期
        /// </summary>
        [XmlElement("ubo_form_date")]
        public string UboFormDate { get; set; }

        /// <summary>
        /// 受益所有人名称
        /// </summary>
        [XmlElement("ubo_name")]
        public string UboName { get; set; }

        /// <summary>
        /// 表决权比例
        /// </summary>
        [XmlElement("vote_right_ratio")]
        public string VoteRightRatio { get; set; }
    }
}
