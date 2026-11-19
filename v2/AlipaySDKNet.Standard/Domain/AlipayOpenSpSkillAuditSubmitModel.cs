using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenSpSkillAuditSubmitModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenSpSkillAuditSubmitModel : AopObject
    {
        /// <summary>
        /// SKILL能力编码code
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// 评测集
        /// </summary>
        [XmlElement("eval_info")]
        public EvalInfo EvalInfo { get; set; }
    }
}
