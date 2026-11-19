using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// GrandsecurityBizrisksCacertapplyVerifyresultQueryResponse.
    /// </summary>
    public class GrandsecurityBizrisksCacertapplyVerifyresultQueryResponse : AopResponse
    {
        /// <summary>
        /// 失败码
        /// </summary>
        [XmlElement("error_code")]
        public string ErrorCode { get; set; }

        /// <summary>
        /// 失败了
        /// </summary>
        [XmlElement("error_msg")]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// 查询成功与否
        /// </summary>
        [XmlElement("query_success")]
        public bool QuerySuccess { get; set; }

        /// <summary>
        /// 每个成功产品返回一个对象，非该产品适用的字段不返回；successfulProducts仅包含已成功的产品；整体未成功时，仍可返回已成功的部分产品；整体成功的判定规则（全部产品成功或任一产品成功）需在接入前约定；核身处理中、核身失败及核身过期需要通过不同的failCode区分，不能仅凭success=false判断最终失败；查询异常（例如无权访问、verifyId不存在）应与核身结果区分，具体 HTTP 状态码及异常响应结构另行约定。
        /// </summary>
        [XmlArray("successful_products")]
        [XmlArrayItem("validate_product_info")]
        public List<ValidateProductInfo> SuccessfulProducts { get; set; }
    }
}
