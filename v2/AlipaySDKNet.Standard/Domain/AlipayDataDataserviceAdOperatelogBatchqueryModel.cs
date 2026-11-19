using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDataDataserviceAdOperatelogBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDataDataserviceAdOperatelogBatchqueryModel : AopObject
    {
        /// <summary>
        /// 结束时间。和开始时间不能相差超过7天
        /// </summary>
        [XmlElement("end_date")]
        public string EndDate { get; set; }

        /// <summary>
        /// 操作来源。如常规、广告助手等
        /// </summary>
        [XmlElement("operate_source")]
        public string OperateSource { get; set; }

        /// <summary>
        /// 操作员工类型。如主账号等
        /// </summary>
        [XmlElement("operation_staff_type")]
        public string OperationStaffType { get; set; }

        /// <summary>
        /// 操作目标。如计划、单元、创意等
        /// </summary>
        [XmlElement("operation_target")]
        public string OperationTarget { get; set; }

        /// <summary>
        /// 操作类型。如新建、更新等
        /// </summary>
        [XmlElement("operation_type")]
        public string OperationType { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        [XmlElement("page_num")]
        public long PageNum { get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        [XmlElement("principal_id")]
        public long PrincipalId { get; set; }

        /// <summary>
        /// 商家标识
        /// </summary>
        [XmlElement("principal_tag")]
        public string PrincipalTag { get; set; }

        /// <summary>
        /// 开始时间。和结束时间不能相差超过7天
        /// </summary>
        [XmlElement("start_date")]
        public string StartDate { get; set; }

        /// <summary>
        /// 操作目标ID。如计划ID、单元ID等
        /// </summary>
        [XmlElement("target_id")]
        public string TargetId { get; set; }
    }
}
