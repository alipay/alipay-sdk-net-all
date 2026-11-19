using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseObglobalSfcloudfeereductionInstancesQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseObglobalSfcloudfeereductionInstancesQueryModel : AopObject
    {
        /// <summary>
        /// 实例ID模糊搜索词，可不传；空白按不筛选处理
        /// </summary>
        [XmlElement("keyword")]
        public string Keyword { get; set; }

        /// <summary>
        /// 商机编码，取Salesforce当前Opportunity记录的Opportunity_Code__c字段；须先将商机同步海图，不能使用SF记录ID代替。
        /// </summary>
        [XmlElement("leads_code")]
        public string LeadsCode { get; set; }

        /// <summary>
        /// 官网UID，允许DO/OS前缀，必须属于商机客户
        /// </summary>
        [XmlElement("ob_passport_id")]
        public string ObPassportId { get; set; }

        /// <summary>
        /// 站点（国内站/国际站）
        /// </summary>
        [XmlElement("region")]
        public string Region { get; set; }
    }
}
