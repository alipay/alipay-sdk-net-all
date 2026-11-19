using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayEbppCommunityBillsNotifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayEbppCommunityBillsNotifyModel : AopObject
    {
        /// <summary>
        /// 待缴费金额，正数 单位:分 如欠费 200.20 元，则传入 20020
        /// </summary>
        [XmlElement("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// 账单列表
        /// </summary>
        [XmlArray("bill_list")]
        [XmlArrayItem("remote_external_bill_detail")]
        public List<RemoteExternalBillDetail> BillList { get; set; }

        /// <summary>
        /// 根据账单类型区分不同的消息模板
        /// </summary>
        [XmlElement("bill_type")]
        public string BillType { get; set; }

        /// <summary>
        /// 小区短名
        /// </summary>
        [XmlElement("community_short_name")]
        public string CommunityShortName { get; set; }

        /// <summary>
        /// 待缴费计算结束时间
        /// </summary>
        [XmlElement("end_date")]
        public string EndDate { get; set; }

        /// <summary>
        /// 待缴账单通知用户 Uid 对应的openUid (与alipayUid对应)
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 外部户号
        /// </summary>
        [XmlElement("out_room_id")]
        public string OutRoomId { get; set; }

        /// <summary>
        /// 待缴费计算起始时间
        /// </summary>
        [XmlElement("start_date")]
        public string StartDate { get; set; }

        /// <summary>
        /// 待缴账单通知用户 Uid
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
