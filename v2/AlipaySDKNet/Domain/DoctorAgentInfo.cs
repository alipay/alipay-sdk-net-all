using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DoctorAgentInfo Data Structure.
    /// </summary>
    [Serializable]
    public class DoctorAgentInfo : AopObject
    {
        /// <summary>
        /// 智能体id
        /// </summary>
        [XmlElement("agent_id")]
        public string AgentId { get; set; }

        /// <summary>
        /// 智能体图标
        /// </summary>
        [XmlElement("agent_img")]
        public string AgentImg { get; set; }

        /// <summary>
        /// 智能体链接
        /// </summary>
        [XmlElement("agent_url")]
        public string AgentUrl { get; set; }

        /// <summary>
        /// arec智能体id
        /// </summary>
        [XmlElement("arec_agent_id")]
        public string ArecAgentId { get; set; }

        /// <summary>
        /// 头像id
        /// </summary>
        [XmlElement("avatar_id")]
        public string AvatarId { get; set; }

        /// <summary>
        /// 科室名
        /// </summary>
        [XmlElement("department_name")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 医生id
        /// </summary>
        [XmlElement("doctor_id")]
        public string DoctorId { get; set; }

        /// <summary>
        /// 医生名
        /// </summary>
        [XmlElement("doctor_name")]
        public string DoctorName { get; set; }

        /// <summary>
        /// 是否开通智能体，包括阿福智能体和科普智能体
        /// </summary>
        [XmlElement("enabled")]
        public bool Enabled { get; set; }

        /// <summary>
        /// 是否已启用主页
        /// </summary>
        [XmlElement("enabled_home")]
        public bool EnabledHome { get; set; }

        /// <summary>
        /// 医院认证
        /// </summary>
        [XmlElement("hospital_accreditation")]
        public string HospitalAccreditation { get; set; }

        /// <summary>
        /// 医院名
        /// </summary>
        [XmlElement("hospital_name")]
        public string HospitalName { get; set; }

        /// <summary>
        /// 是否是科普智能体
        /// </summary>
        [XmlElement("popular_assistant_flag")]
        public bool PopularAssistantFlag { get; set; }

        /// <summary>
        /// 配置id
        /// </summary>
        [XmlElement("released_config_id")]
        public string ReleasedConfigId { get; set; }

        /// <summary>
        /// 医生职称
        /// </summary>
        [XmlElement("title")]
        public string Title { get; set; }
    }
}
