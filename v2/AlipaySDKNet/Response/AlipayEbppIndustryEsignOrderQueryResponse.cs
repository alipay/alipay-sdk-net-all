using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayEbppIndustryEsignOrderQueryResponse.
    /// </summary>
    public class AlipayEbppIndustryEsignOrderQueryResponse : AopResponse
    {
        /// <summary>
        /// 电子签服务商在晓叶开放平台定义的能力编码
        /// </summary>
        [XmlElement("ability_code")]
        public string AbilityCode { get; set; }

        /// <summary>
        /// 处理完成时间，精确到秒
        /// </summary>
        [XmlElement("completed_time")]
        public string CompletedTime { get; set; }

        /// <summary>
        /// 晓叶商户企业编码
        /// </summary>
        [XmlElement("enterprise_no")]
        public string EnterpriseNo { get; set; }

        /// <summary>
        /// 核销金额，单位元，当指定核销金额的产品会携带该参数
        /// </summary>
        [XmlElement("estimated_price")]
        public string EstimatedPrice { get; set; }

        /// <summary>
        /// 晓叶核销单号
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 商户单据号
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 电子签服务商在晓叶开放平台定义的产品编号
        /// </summary>
        [XmlElement("product_no")]
        public string ProductNo { get; set; }

        /// <summary>
        /// 单据核销状态 （核销中：PROCESSING；核销成功SUCCESS；核销失败：FAILED）
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 能力使用时间，精确到秒
        /// </summary>
        [XmlElement("use_time")]
        public string UseTime { get; set; }
    }
}
