using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCustomerGrowthOrderNotifyResponse.
    /// </summary>
    public class ZhimaCustomerGrowthOrderNotifyResponse : AopResponse
    {
        /// <summary>
        /// 订单业务处理结论：PROCESSED表示本次订单已按规则处理；IGNORED_UNAUTHORIZED表示未授权而忽略，不写购买事实不发奖；ALREADY_PROCESSED表示订单先前已处理，本次幂等忽略。该字段不表示接口调用异常，接口异常采用平台标准错误响应。
        /// </summary>
        [XmlElement("process_status")]
        public string ProcessStatus { get; set; }
    }
}
