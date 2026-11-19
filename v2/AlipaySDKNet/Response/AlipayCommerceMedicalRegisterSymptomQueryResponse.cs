using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterSymptomQueryResponse.
    /// </summary>
    public class AlipayCommerceMedicalRegisterSymptomQueryResponse : AopResponse
    {
        /// <summary>
        /// 症状名称查询模板
        /// </summary>
        [XmlElement("query")]
        public string Query { get; set; }

        /// <summary>
        /// 行业症状搜索返回属性
        /// </summary>
        [XmlElement("res_prop")]
        public string ResProp { get; set; }

        /// <summary>
        /// 症状树
        /// </summary>
        [XmlElement("symp_tree")]
        public RegisterSymptomTreeVO SympTree { get; set; }
    }
}
