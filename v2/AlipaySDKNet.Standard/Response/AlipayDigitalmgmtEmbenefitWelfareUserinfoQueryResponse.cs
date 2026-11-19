using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitWelfareUserinfoQueryResponse.
    /// </summary>
    public class AlipayDigitalmgmtEmbenefitWelfareUserinfoQueryResponse : AopResponse
    {
        /// <summary>
        /// 登录人生日
        /// </summary>
        [XmlElement("birthday")]
        public string Birthday { get; set; }

        /// <summary>
        /// 员工的登录渠道唯一id
        /// </summary>
        [XmlElement("emp_login_id")]
        public string EmpLoginId { get; set; }

        /// <summary>
        /// 员工ID
        /// </summary>
        [XmlElement("emp_sid")]
        public string EmpSid { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [XmlElement("gender")]
        public string Gender { get; set; }

        /// <summary>
        /// 是否有权限
        /// </summary>
        [XmlElement("has_auth")]
        public bool HasAuth { get; set; }

        /// <summary>
        /// 登录人手机号
        /// </summary>
        [XmlElement("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 登录人姓名
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 碰一碰的tagId
        /// </summary>
        [XmlElement("tag_id")]
        public string TagId { get; set; }

        /// <summary>
        /// 租户编码
        /// </summary>
        [XmlElement("tenant_code")]
        public string TenantCode { get; set; }
    }
}
