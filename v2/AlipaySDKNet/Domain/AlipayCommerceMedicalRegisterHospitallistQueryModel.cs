using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterHospitallistQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalRegisterHospitallistQueryModel : AopObject
    {
        /// <summary>
        /// 机构智能体id
        /// </summary>
        [XmlElement("agent_id")]
        public string AgentId { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        [XmlElement("alipay_user_id")]
        public string AlipayUserId { get; set; }

        /// <summary>
        /// 来源渠道， 健康管家渠道码：HEALTH_BUTLER_REGISTER 安诊儿： AN_ZHEN_ER_REGISTER 挂号频道： CHANNEL_SEARCH_REGISTER SINGLE_HOS_NFYKDZJ 珠江医院（扁鹊单院版）
        /// </summary>
        [XmlElement("channel")]
        public string Channel { get; set; }

        /// <summary>
        /// 会话id
        /// </summary>
        [XmlElement("chat_id")]
        public string ChatId { get; set; }

        /// <summary>
        /// 城市编码
        /// </summary>
        [XmlElement("city_code")]
        public string CityCode { get; set; }

        /// <summary>
        /// 区县编码
        /// </summary>
        [XmlElement("district_code")]
        public string DistrictCode { get; set; }

        /// <summary>
        /// 筛选项
        /// </summary>
        [XmlElement("filter_item")]
        public RegisterFilterItem FilterItem { get; set; }

        /// <summary>
        /// 行业医院机构Id, 针对医院机构搜索意图
        /// </summary>
        [XmlElement("hos_institution_code")]
        public string HosInstitutionCode { get; set; }

        /// <summary>
        /// 行业医院id
        /// </summary>
        [XmlElement("hos_uniq_code")]
        public string HosUniqCode { get; set; }

        /// <summary>
        /// 医院名称
        /// </summary>
        [XmlElement("hospital_name")]
        public string HospitalName { get; set; }

        /// <summary>
        /// 服务商编码
        /// </summary>
        [XmlElement("isv_code")]
        public string IsvCode { get; set; }

        /// <summary>
        /// LBS纬度
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// LBS经度
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 用于标记支付宝用户在应用下的唯一标识
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 分页key
        /// </summary>
        [XmlElement("page_key")]
        public string PageKey { get; set; }

        /// <summary>
        /// 当前页数
        /// </summary>
        [XmlElement("page_no")]
        public long PageNo { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        [XmlElement("platform_code")]
        public string PlatformCode { get; set; }

        /// <summary>
        /// 省份编码
        /// </summary>
        [XmlElement("province_code")]
        public string ProvinceCode { get; set; }

        /// <summary>
        /// 搜索关键词
        /// </summary>
        [XmlElement("query")]
        public string Query { get; set; }

        /// <summary>
        /// MAIN: 主agent SUB: 子agent
        /// </summary>
        [XmlElement("query_agent_type")]
        public string QueryAgentType { get; set; }

        /// <summary>
        /// 可挂号医院列表查询请求属性
        /// </summary>
        [XmlElement("req_prop")]
        public string ReqProp { get; set; }

        /// <summary>
        /// 场景编码，枚举值 管家APP: HEALTH_BUTLER_APP 管家小程序：HEALTH_BUTLER 安诊儿APP: AN_ZHEN_ER_APP 安诊儿小程序 AN_ZHEN_ER 挂号频道小程序 CHANNEL_SEARCH_REGISTER SINGLE_HOS_NFYKDZJ_APP_SCENE 珠江医院（扁鹊单院版APP） SINGLE_HOS_NFYKDZJ_SCENE 珠江医院（扁鹊单院版小程序）
        /// </summary>
        [XmlElement("scene_code")]
        public string SceneCode { get; set; }

        /// <summary>
        /// 二级缓存key 1. 列表查询后，下拉列表是需回传 2. 更改筛选项时，重置该参数
        /// </summary>
        [XmlElement("second_page_key")]
        public string SecondPageKey { get; set; }

        /// <summary>
        /// 排序类型 COMPREHENSIVE :综合排序 DISTANCE_FIRST:医院距离优先 SPECIFIC:口碑专科 
        /// </summary>
        [XmlElement("sort_type")]
        public string SortType { get; set; }

        /// <summary>
        /// 标准科室名称
        /// </summary>
        [XmlElement("univ_department_name")]
        public string UnivDepartmentName { get; set; }
    }
}
