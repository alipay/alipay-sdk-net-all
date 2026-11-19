using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackplanSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackplanSyncModel : AopObject
    {
        /// <summary>
        /// 基础信息，CREATE必填，修改基础信息时必填
        /// </summary>
        [XmlElement("base_info")]
        public string BaseInfo { get; set; }

        /// <summary>
        /// 分众侧投放计划ID，修改时必传
        /// </summary>
        [XmlElement("delivery_plan_id")]
        public string DeliveryPlanId { get; set; }

        /// <summary>
        /// 资金预算配置，部分商品类型CREATE必填，修改资金配置信息时必填
        /// </summary>
        [XmlElement("fund_config")]
        public string FundConfig { get; set; }

        /// <summary>
        /// 操作类型，新增/修改
        /// </summary>
        [XmlElement("operate_type")]
        public string OperateType { get; set; }

        /// <summary>
        /// 触享侧业务唯一键ID，创建时必传
        /// </summary>
        [XmlElement("out_biz_id")]
        public string OutBizId { get; set; }
    }
}
