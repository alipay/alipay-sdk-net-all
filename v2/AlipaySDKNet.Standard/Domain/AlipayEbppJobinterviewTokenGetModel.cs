using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayEbppJobinterviewTokenGetModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayEbppJobinterviewTokenGetModel : AopObject
    {
        /// <summary>
        /// candidate_id 为可选参数，用于限定 token 的访问范围。传入时，token 仅可访问指定候选人的面试报告；未传入时，token 可访问当前租户下所有候选人的面试报告。建议传入该参数，遵循最小权限原则。
        /// </summary>
        [XmlElement("candidate_id")]
        public string CandidateId { get; set; }

        /// <summary>
        /// 供应商接入租户唯一标识,由平台分配,所有接口一致透传
        /// </summary>
        [XmlElement("tenant_id")]
        public string TenantId { get; set; }
    }
}
