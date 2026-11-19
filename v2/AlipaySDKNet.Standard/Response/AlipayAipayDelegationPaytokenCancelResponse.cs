using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayDelegationPaytokenCancelResponse.
    /// </summary>
    public class AlipayAipayDelegationPaytokenCancelResponse : AopResponse
    {
        /// <summary>
        /// 本次取消的委托支付凭证，与请求中的pay_token一致。
        /// </summary>
        [XmlElement("pay_token")]
        public string PayToken { get; set; }

        /// <summary>
        /// 取消成功返回CANCEL（已取消），重复取消同样返回CANCEL。仅表示支付凭证已撤销，不表示交易关单或退款；已受理的在途支付仍可能完成。
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
