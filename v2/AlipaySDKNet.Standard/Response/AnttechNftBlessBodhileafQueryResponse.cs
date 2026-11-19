using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechNftBlessBodhileafQueryResponse.
    /// </summary>
    public class AnttechNftBlessBodhileafQueryResponse : AopResponse
    {
        /// <summary>
        /// 当前菩提叶余额
        /// </summary>
        [XmlElement("bodhi_leaf_balance")]
        public long BodhiLeafBalance { get; set; }
    }
}
