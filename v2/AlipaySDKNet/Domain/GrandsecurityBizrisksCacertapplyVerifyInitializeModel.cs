using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// GrandsecurityBizrisksCacertapplyVerifyInitializeModel Data Structure.
    /// </summary>
    [Serializable]
    public class GrandsecurityBizrisksCacertapplyVerifyInitializeModel : AopObject
    {
        /// <summary>
        /// 业务唯一 ID，业务侧可传的标识业务的唯一流水号
        /// </summary>
        [XmlElement("business_id")]
        public string BusinessId { get; set; }

        /// <summary>
        /// 扩展参数
        /// </summary>
        [XmlElement("ext_params")]
        public string ExtParams { get; set; }

        /// <summary>
        /// 核身产品名称列表，不得为空；产品名称以双方约定为准；json格式的双层列表
        /// </summary>
        [XmlElement("product_list")]
        public string ProductList { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        [XmlElement("user")]
        public CaCertApplyUser User { get; set; }
    }
}
