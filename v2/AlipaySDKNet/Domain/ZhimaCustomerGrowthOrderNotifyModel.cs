using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ZhimaCustomerGrowthOrderNotifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class ZhimaCustomerGrowthOrderNotifyModel : AopObject
    {
        /// <summary>
        /// 本次获准访问的外部商户任务ID。
        /// </summary>
        [XmlElement("behavior_id")]
        public string BehaviorId { get; set; }

        /// <summary>
        /// 支付成功时间，格式yyyy-MM-dd HH:mm:ss；保持现有调用方与后端解析协议。
        /// </summary>
        [XmlElement("biz_time")]
        public string BizTime { get; set; }

        /// <summary>
        /// 外部商户用户对应的淘宝用户ID，服务端校验绑定关系。
        /// </summary>
        [XmlElement("havana_user_id")]
        public string HavanaUserId { get; set; }

        /// <summary>
        /// 订单唯一号，用于幂等；重试保持不变。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 人民币分，非负整数。
        /// </summary>
        [XmlElement("pay_amount")]
        public long PayAmount { get; set; }

        /// <summary>
        /// 必须属于该调用方与任务获准的业务场景白名单。
        /// </summary>
        [XmlElement("scene_code")]
        public string SceneCode { get; set; }
    }
}
