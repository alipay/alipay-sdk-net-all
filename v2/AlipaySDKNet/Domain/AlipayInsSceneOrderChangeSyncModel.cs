using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayInsSceneOrderChangeSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayInsSceneOrderChangeSyncModel : AopObject
    {
        /// <summary>
        /// 业务id（幂等单号）
        /// </summary>
        [XmlElement("biz_id")]
        public string BizId { get; set; }

        /// <summary>
        /// 变更具体内容
        /// </summary>
        [XmlElement("change_body_dto")]
        public ChangeBodyDTO ChangeBodyDto { get; set; }

        /// <summary>
        /// 变更场景
        /// </summary>
        [XmlElement("change_scene")]
        public string ChangeScene { get; set; }

        /// <summary>
        /// 合作商标识
        /// </summary>
        [XmlElement("partner_org_id")]
        public string PartnerOrgId { get; set; }

        /// <summary>
        /// 预下单号
        /// </summary>
        [XmlElement("pre_order_id")]
        public string PreOrderId { get; set; }
    }
}
