using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewAuthModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerJobinterviewAuthModel : AopObject
    {
        /// <summary>
        /// 平台面试订单号，由AI面试系统生成，与out_biz_no一对一关联。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 由商户系统提供，一场面试固定使用一个值。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }
    }
}
