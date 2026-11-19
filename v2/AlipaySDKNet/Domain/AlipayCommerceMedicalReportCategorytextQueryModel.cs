using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalReportCategorytextQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalReportCategorytextQueryModel : AopObject
    {
        /// <summary>
        /// 枚举值 描述 REPORT_NOT_FOUND 报告查不到原因说明
        /// </summary>
        [XmlElement("biz_category")]
        public string BizCategory { get; set; }

        /// <summary>
        /// 枚举值 描述 HEALTH_MANAGER_APP 健康管家App渠道 MINI_PROGRAM 小程序渠道
        /// </summary>
        [XmlElement("biz_scene_code")]
        public string BizSceneCode { get; set; }

        /// <summary>
        /// 二级业务场景,空取DRM默认子组
        /// </summary>
        [XmlElement("biz_subcategory")]
        public string BizSubcategory { get; set; }

        /// <summary>
        /// 预览配置工单ID
        /// </summary>
        [XmlElement("config_id")]
        public string ConfigId { get; set; }

        /// <summary>
        /// 标准机构ID
        /// </summary>
        [XmlElement("org_id")]
        public string OrgId { get; set; }
    }
}
