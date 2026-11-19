using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayAipayDelegationPaytokenQueryResponse.
    /// </summary>
    public class AlipayAipayDelegationPaytokenQueryResponse : AopResponse
    {
        /// <summary>
        /// Token绑定的外部业务订单号，由商户生成，须与申请Token时传入的biz_order_no一致。
        /// </summary>
        [XmlElement("biz_order_no")]
        public string BizOrderNo { get; set; }

        /// <summary>
        /// Token绑定的父委托任务唯一标识。
        /// </summary>
        [XmlElement("delegation_id")]
        public string DelegationId { get; set; }

        /// <summary>
        /// Token允许的单笔支付金额上限，单位为人民币元，以十进制金额字符串返回。查询不修改金额上限或父委托额度。
        /// </summary>
        [XmlElement("order_amount")]
        public string OrderAmount { get; set; }

        /// <summary>
        /// Token状态：NORMAL（正常）、CANCEL（已取消）、FINISH（已完成）。返回当前存储状态，不因到期派生新状态；有效期请结合valid_end_time判断。查询结果不保证后续支付成功。
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// Token有效截止时间，格式为yyyy-MM-dd HH:mm:ss，时区为北京时间（UTC+8）。是否过期应结合该时间判断；查询不会续期。
        /// </summary>
        [XmlElement("valid_end_time")]
        public string ValidEndTime { get; set; }
    }
}
