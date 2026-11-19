using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ZhimaCreditEpAssistantCustomerRecommendModel Data Structure.
    /// </summary>
    [Serializable]
    public class ZhimaCreditEpAssistantCustomerRecommendModel : AopObject
    {
        /// <summary>
        /// 商家二级类目名称，最多30个Unicode码点。建议传入。推荐优先使用企信主营信息，缺失时使用该类目辅助推荐。
        /// </summary>
        [XmlElement("category_lv_2_name")]
        public string CategoryLv2Name { get; set; }

        /// <summary>
        /// 推荐渠道编码，必填。本次1688工作台场景固定传1688_workbench_preview。必须非空，服务端校验调用应用是否获准访问指定租户下的该渠道，不使用默认渠道兜底。
        /// </summary>
        [XmlElement("channel_code")]
        public string ChannelCode { get; set; }

        /// <summary>
        /// 合作方用户标识，可选，传入时为1至64字符。本版本仅预留，不用于账户查询或建号，不影响推荐、快照隔离和会员权益判断。
        /// </summary>
        [XmlElement("parterner_id")]
        public string ParternerId { get; set; }

        /// <summary>
        /// 可选的预设推荐描述，最多200个Unicode码点，仅支持约定的预设模板语义；用户自由输入的检索需求由独立跳转链路承接。
        /// </summary>
        [XmlElement("prompt")]
        public string Prompt { get; set; }

        /// <summary>
        /// 调用追踪标识，必填，1至64字符。仅用于日志排查，不作为幂等键、推荐批次标识或授权凭证；相同值可用于重查，但不绑定原业务参数或原批次，不承诺请求级终态重放。每次调用按当前企业、渠道和北京时间自然日读取或触发推荐。
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// 可选的返回企业数量上限，默认5，范围1至5。结果不足时如实返回，不影响推荐快照隔离。
        /// </summary>
        [XmlElement("size")]
        public long Size { get; set; }

        /// <summary>
        /// 发起推荐的商家企业CRN，与返回的被推荐企业company_crn区分，不作为登录或授权凭证。示例为Mock占位值，不可用于真实请求。
        /// </summary>
        [XmlElement("source_company_crn")]
        public string SourceCompanyCrn { get; set; }

        /// <summary>
        /// 商家企业名称，最多50个Unicode码点。建议传入，作为辅助信息，不覆盖CRN确定的企业身份。
        /// </summary>
        [XmlElement("source_company_name")]
        public string SourceCompanyName { get; set; }

        /// <summary>
        /// 业务租户编码，必填。本次1688场景固定传1688。必须非空，服务端校验调用应用是否获准访问该租户，不使用默认租户兜底。
        /// </summary>
        [XmlElement("tenant")]
        public string Tenant { get; set; }
    }
}
