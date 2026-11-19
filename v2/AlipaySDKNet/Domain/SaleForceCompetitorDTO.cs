using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SaleForceCompetitorDTO Data Structure.
    /// </summary>
    [Serializable]
    public class SaleForceCompetitorDTO : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("competitor")]
        [XmlArrayItem("string")]
        public List<string> Competitor { get; set; }

        /// <summary>
        /// 竞对数据库分类文本，取自Salesforce竞对记录的业务配置，例如KV；该配置可扩展，海图按文本保存，不限定固定枚举值。
        /// </summary>
        [XmlElement("db_type")]
        public string DbType { get; set; }
    }
}
