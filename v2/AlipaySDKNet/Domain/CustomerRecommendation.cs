using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CustomerRecommendation Data Structure.
    /// </summary>
    [Serializable]
    public class CustomerRecommendation : AopObject
    {
        /// <summary>
        /// 被推荐企业CRN，最多64字符，用于点击卡片后定位目标企业详情，不可使用请求中的商家CRN代替。示例为Mock占位值，不可用于真实跳转。
        /// </summary>
        [XmlElement("company_crn")]
        public string CompanyCrn { get; set; }

        /// <summary>
        /// 被推荐企业名称，展示最多50个Unicode码点。示例为Mock企业。
        /// </summary>
        [XmlElement("company_name")]
        public string CompanyName { get; set; }

        /// <summary>
        /// 符合约定有效性、去重、企业归属及展示授权口径的企业电话数量，不是当前账户已解锁数量。未知、查询失败或口径未核实时为null；确认没有才为0。为null时1688隐藏数量，不展示0个联系方式。本接口不返回具体号码。示例3仅为Mock，不代表实际数量或覆盖率；最大值为技术类型边界。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("contact_count")]
        public long ContactCount { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("ecommerce_platforms")]
        [XmlArrayItem("string")]
        public List<string> EcommercePlatforms { get; set; }

        /// <summary>
        /// 可展示的企业主营业务，最多200个Unicode码点，由服务端根据事实主营信息整理。缺失时为null，1688隐藏该区域，不以行业分类直接冒充。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("main_business")]
        public string MainBusiness { get; set; }

        /// <summary>
        /// 可直接展示的推荐理由，最多200个Unicode码点。由服务端根据实际企业画像、召回命中及加权依据组装为完整文案，1688无需拼接。仅在有可靠依据时描述品类相关、本地经营、电商开店或联系方式等信息，不虚构采购意愿、采购金额或平台内商家排名；无可靠理由时为null，1688隐藏该区域。示例仅用于展示格式。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("recommendation_reason")]
        public string RecommendationReason { get; set; }

        /// <summary>
        /// 企业经营地，各级缺失时为null。不使用注册地址、店铺所在地或发货地冒充。1688按省、市、区顺序展示非空值，全部为空时隐藏地区。
        /// </summary>
        [XmlElement("region")]
        public RecommendationRegion Region { get; set; }

        /// <summary>
        /// 可直接展示的近一年电商销售额文案，最多64个Unicode码点。由服务端依据可靠的近12个月国内多源电商销售额区间组装，包含金额单位和边界含义，不等同于采购额，也不限定为六个平台之和。数据缺失、查询失败、无授权或口径不明确时为null，1688隐藏该区域，不补0。金额仅用于展示，不参与召回、过滤或排序。 无值时字段可省略或返回null；调用方统一按未知处理，不补0或空字符串。
        /// </summary>
        [XmlElement("sales_amount_text")]
        public string SalesAmountText { get; set; }
    }
}
