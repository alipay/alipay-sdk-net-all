using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// DatadigitalAnttechWeatherLongrangeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class DatadigitalAnttechWeatherLongrangeQueryModel : AopObject
    {
        /// <summary>
        /// 蚂蚁数科气象服务产品码，找蚂蚁数科运营同学获取
        /// </summary>
        [XmlElement("agreement_code")]
        public string AgreementCode { get; set; }

        /// <summary>
        /// 查询地区的城市名称，支持全称或简称。
        /// </summary>
        [XmlElement("city")]
        public string City { get; set; }

        /// <summary>
        /// 查询地区的区县名称，支持全称或简称。
        /// </summary>
        [XmlElement("district")]
        public string District { get; set; }

        /// <summary>
        /// 预测天数，限制 16-45。
        /// </summary>
        [XmlElement("forecast_days")]
        public long ForecastDays { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [XmlElement("latitude")]
        public string Latitude { get; set; }

        /// <summary>
        /// 经度，表示地理位置的经度坐标，单位为度。
        /// </summary>
        [XmlElement("longitude")]
        public string Longitude { get; set; }

        /// <summary>
        /// 查询地区的省份名称，支持全称或简称。
        /// </summary>
        [XmlElement("province")]
        public string Province { get; set; }

        /// <summary>
        /// 请求 ID
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// 需要查询的中长期天气要素列表，可填写一个或多个要素名称。要素名称与返回字段一致。取值范围及含义如下： temperature_2_m：2米气温（°C）； dew_point_2_m：2米露点温度（°C）； apparent_temperature：体感温度（°C）； relative_humidity_2_m：2米相对湿度（%）； pressure_msl：海平面气压（hPa）； surface_pressure：地表气压（hPa）； weather_code：天气现象枚举码； weather_type_code：天气现象数值码； precipitation：降水量（mm）； cloud_cover：总云量（%）； wind_speed_10_m：10米风速（m/s）； wind_speed_100_m：100米风速（m/s）； wind_speed_200_m：200米风速（m/s）； wind_direction_10_m：10米风向（度）； wind_direction_100_m：100米风向（度）； wind_direction_200_m：200米风向（度）； shortwave_radiation_instant：短波辐射瞬时值（W/m2）； direct_radiation_instant：直接辐射瞬时值（W/m2）； diffuse_radiation_instant：散射辐射瞬时值（W/m2）； shortwave_radiation：短波辐射（W/m2）； direct_radiation：直接辐射（W/m2）； diffuse_radiation：散射辐射（W/m2）； wind_gusts_10_m：10米阵风风速（m/s）； temperature_max_2_m：2米最高气温（°C）； temperature_min_2_m：2米最低气温（°C）。
        /// </summary>
        [XmlArray("weather_variables")]
        [XmlArrayItem("string")]
        public List<string> WeatherVariables { get; set; }
    }
}
