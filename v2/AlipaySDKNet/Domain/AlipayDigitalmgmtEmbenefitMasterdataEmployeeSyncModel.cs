using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDigitalmgmtEmbenefitMasterdataEmployeeSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDigitalmgmtEmbenefitMasterdataEmployeeSyncModel : AopObject
    {
        /// <summary>
        /// 支付宝的openId
        /// </summary>
        [XmlElement("alipay_open_id")]
        public string AlipayOpenId { get; set; }

        /// <summary>
        /// 供应商接口标识
        /// </summary>
        [XmlElement("api_key")]
        public string ApiKey { get; set; }

        /// <summary>
        /// 是否开启自动认证。true：开启自动认证，false：不开启
        /// </summary>
        [XmlElement("auto_authenticate")]
        public bool AutoAuthenticate { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("data_list")]
        [XmlArrayItem("employee_data_item")]
        public List<EmployeeDataItem> DataList { get; set; }

        /// <summary>
        /// 教师：TEACHER 学生：STUDENT
        /// </summary>
        [XmlElement("identity_type")]
        public string IdentityType { get; set; }

        /// <summary>
        /// 钉钉的uniqueid 或者 支付宝的userid
        /// </summary>
        [XmlElement("login_id")]
        public string LoginId { get; set; }
    }
}
