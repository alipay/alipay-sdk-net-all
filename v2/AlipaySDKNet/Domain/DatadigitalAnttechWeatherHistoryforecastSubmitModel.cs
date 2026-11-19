using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DatadigitalAnttechWeatherHistoryforecastSubmitModel Data Structure.
    /// </summary>
    [Serializable]
    public class DatadigitalAnttechWeatherHistoryforecastSubmitModel : AopObject
    {
        /// <summary>
        /// 已签约天气产品的合约编码，须与当前调用应用匹配。
        /// </summary>
        [XmlElement("agreement_code")]
        public string AgreementCode { get; set; }

        /// <summary>
        /// 地区方式的城市名称，可与province和district组合。存在同名城市时补充省份；使用行政区中心点查询，并受合约站点授权限制。
        /// </summary>
        [XmlElement("city")]
        public string City { get; set; }

        /// <summary>
        /// 严格yyyy-MM-dd，包含当天；date_start≤date_end≤当前日期。
        /// </summary>
        [XmlElement("date_end")]
        public string DateEnd { get; set; }

        /// <summary>
        /// 严格yyyy-MM-dd，包含当天；不得早于当前日期减三年，且不得晚于date_end。
        /// </summary>
        [XmlElement("date_start")]
        public string DateStart { get; set; }

        /// <summary>
        /// 地区方式的区县名称。同名区县请补充省市以消除歧义；地区方式不可同时传longitude和latitude。
        /// </summary>
        [XmlElement("district")]
        public string District { get; set; }

        /// <summary>
        /// 与经度成对传入，多个纬度用英文逗号分隔，数量和顺序必须与longitude对应，最多100组，范围[-90,90]。传经纬度时不可同时传省市区。
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 与纬度成对传入，多个经度用英文逗号分隔，和latitude按位置一一对应，最多100组，范围[-180,180]。经纬度与省市区输入二选一，解析后还需满足合约站点授权。
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 地区方式与经纬度方式二选一。地区方式至少填写一个省市区字段，并应唯一匹配行政区；可使用全称或简称，同名地区请补充上级地区，不支持逗号批量地区。
        /// </summary>
        [XmlElement("province")]
        public string Province { get; set; }

        /// <summary>
        /// 客户生成的唯一请求ID，最长128字符。同合约、同ID和相同规范化条件重复提交返回原受理结果，不创建新任务；同ID条件不同报冲突，重新导出请使用新ID。
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("weather_variables")]
        [XmlArrayItem("string")]
        public List<string> WeatherVariables { get; set; }
    }
}
