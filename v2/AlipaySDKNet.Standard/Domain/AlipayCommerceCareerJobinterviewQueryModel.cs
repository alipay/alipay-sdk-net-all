using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceCareerJobinterviewQueryModel : AopObject
    {
        /// <summary>
        /// 身份证ID。 平台面试订单号、商户业务流水号、身份证ID三选一传入。
        /// </summary>
        [XmlElement("id_card")]
        public string IdCard { get; set; }

        /// <summary>
        /// 平台面试订单号，由AI面试系统生成，与out_biz_no一对一关联。 平台面试订单号、商户业务流水号、身份证ID三选一传入。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 由商户系统提供，一场面试固定使用一个值。 平台面试订单号、商户业务流水号、身份证ID三选一传入。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 传入身份证ID时，可以同步进行面试记录过滤。
        /// </summary>
        [XmlElement("room_id")]
        public string RoomId { get; set; }
    }
}
