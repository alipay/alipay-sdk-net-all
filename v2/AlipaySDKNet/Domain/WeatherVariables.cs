using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// WeatherVariables Data Structure.
    /// </summary>
    [Serializable]
    public class WeatherVariables : AopObject
    {
        /// <summary>
        /// 体感温度，单位：°C。
        /// </summary>
        [XmlElement("apparent_temperature")]
        public string ApparentTemperature { get; set; }

        /// <summary>
        /// 总云量，单位：%。
        /// </summary>
        [XmlElement("cloud_cover")]
        public string CloudCover { get; set; }

        /// <summary>
        /// 高云量，单位：%。
        /// </summary>
        [XmlElement("cloud_cover_high")]
        public string CloudCoverHigh { get; set; }

        /// <summary>
        /// 低云量，单位：%。
        /// </summary>
        [XmlElement("cloud_cover_low")]
        public string CloudCoverLow { get; set; }

        /// <summary>
        /// 中云量，单位：%。
        /// </summary>
        [XmlElement("cloud_cover_mid")]
        public string CloudCoverMid { get; set; }

        /// <summary>
        /// 地面2米处露点温度，单位：°C。
        /// </summary>
        [XmlElement("dew_point_2_m")]
        public string DewPoint2M { get; set; }

        /// <summary>
        /// 地面2米处露点温度，单位：°C。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("dew_point_2m")]
        public string DewPoint2m { get; set; }

        /// <summary>
        /// 散射辐照，单位：W/m^2。
        /// </summary>
        [XmlElement("diffuse_radiation")]
        public string DiffuseRadiation { get; set; }

        /// <summary>
        /// 散射辐照瞬时值，单位：W/m^2。
        /// </summary>
        [XmlElement("diffuse_radiation_instant")]
        public string DiffuseRadiationInstant { get; set; }

        /// <summary>
        /// 散射辐照平均值，单位：W/m^2，预测支持。
        /// </summary>
        [XmlElement("diffuse_radiation_mean")]
        public string DiffuseRadiationMean { get; set; }

        /// <summary>
        /// 直接法向量辐照，单位：W/m^2。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("direct_normal_irradiance")]
        public string DirectNormalIrradiance { get; set; }

        /// <summary>
        /// 直接法向量辐照瞬时值，单位：W/m^2。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("direct_normal_irradiance_instant")]
        public string DirectNormalIrradianceInstant { get; set; }

        /// <summary>
        /// 直接辐照，单位：W/m^2。
        /// </summary>
        [XmlElement("direct_radiation")]
        public string DirectRadiation { get; set; }

        /// <summary>
        /// 直接辐照瞬时值，单位：W/m^2。
        /// </summary>
        [XmlElement("direct_radiation_instant")]
        public string DirectRadiationInstant { get; set; }

        /// <summary>
        /// 直接辐照平均值，单位：W/m^2，预测支持。
        /// </summary>
        [XmlElement("direct_radiation_mean")]
        public string DirectRadiationMean { get; set; }

        /// <summary>
        /// 该条数据的预测批次时间。
        /// </summary>
        [XmlElement("forecast_batch_time")]
        public string ForecastBatchTime { get; set; }

        /// <summary>
        /// 降水量（包含所有形式），单位：mm。
        /// </summary>
        [XmlElement("precipitation")]
        public string Precipitation { get; set; }

        /// <summary>
        /// 降雨概率（未来一小时）（降雨量大于0.1mm）单位：%。
        /// </summary>
        [XmlElement("precipitation_probability")]
        public string PrecipitationProbability { get; set; }

        /// <summary>
        /// 海平面大气压，单位：hPa。
        /// </summary>
        [XmlElement("pressure_msl")]
        public string PressureMsl { get; set; }

        /// <summary>
        /// 降雨量，单位：mm。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("rain")]
        public string Rain { get; set; }

        /// <summary>
        /// 地面2米处相对空气湿度，单位：%。
        /// </summary>
        [XmlElement("relative_humidity_2_m")]
        public string RelativeHumidity2M { get; set; }

        /// <summary>
        /// 地面2米处相对空气湿度，单位：%。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("relative_humidity_2m")]
        public string RelativeHumidity2m { get; set; }

        /// <summary>
        /// 分钟级降水（临近预报），支持未来2小时降雨预报数据，单位：mm。
        /// </summary>
        [XmlElement("short_term_rain")]
        public string ShortTermRain { get; set; }

        /// <summary>
        /// 短波辐照，单位：W/m^2。
        /// </summary>
        [XmlElement("shortwave_radiation")]
        public string ShortwaveRadiation { get; set; }

        /// <summary>
        /// 短波辐照瞬时值，单位：W/m^2。
        /// </summary>
        [XmlElement("shortwave_radiation_instant")]
        public string ShortwaveRadiationInstant { get; set; }

        /// <summary>
        /// 短波辐照平均值，单位：W/m^2，支持短期天气预测。
        /// </summary>
        [XmlElement("shortwave_radiation_mean")]
        public string ShortwaveRadiationMean { get; set; }

        /// <summary>
        /// 降雪量，单位：cm。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("snowfall")]
        public string Snowfall { get; set; }

        /// <summary>
        /// 0至10厘米土壤水分，单位：m^3/m^3，历史实测支持。
        /// </summary>
        [XmlElement("soil_moisture_0_to_10")]
        public string SoilMoisture0To10 { get; set; }

        /// <summary>
        /// 0至5厘米土壤水分，单位：m^3/m^3，历史实测支持。
        /// </summary>
        [XmlElement("soil_moisture_0_to_5")]
        public string SoilMoisture0To5 { get; set; }

        /// <summary>
        /// 100至200厘米土壤水分，单位：m^3/m^3，历史实测支持。
        /// </summary>
        [XmlElement("soil_moisture_100_to_200")]
        public string SoilMoisture100To200 { get; set; }

        /// <summary>
        /// 10至40厘米土壤水分，单位：m^3/m^3，历史实测支持。
        /// </summary>
        [XmlElement("soil_moisture_10_to_40")]
        public string SoilMoisture10To40 { get; set; }

        /// <summary>
        /// 40至100厘米土壤水分，单位：m^3/m^3，历史实测支持。
        /// </summary>
        [XmlElement("soil_moisture_40_to_100")]
        public string SoilMoisture40To100 { get; set; }

        /// <summary>
        /// 10厘米土壤温度，单位：°C，可为负数，历史实测支持。
        /// </summary>
        [XmlElement("soil_temperature_10")]
        public string SoilTemperature10 { get; set; }

        /// <summary>
        /// 100厘米土壤温度，单位：°C，可为负数，历史实测支持。
        /// </summary>
        [XmlElement("soil_temperature_100")]
        public string SoilTemperature100 { get; set; }

        /// <summary>
        /// 200厘米土壤温度，单位：°C，可为负数，历史实测支持。
        /// </summary>
        [XmlElement("soil_temperature_200")]
        public string SoilTemperature200 { get; set; }

        /// <summary>
        /// 40厘米土壤温度，单位：°C，可为负数，历史实测支持。
        /// </summary>
        [XmlElement("soil_temperature_40")]
        public string SoilTemperature40 { get; set; }

        /// <summary>
        /// 5厘米土壤温度，单位：°C，可为负数，历史实测支持。
        /// </summary>
        [XmlElement("soil_temperature_5")]
        public string SoilTemperature5 { get; set; }

        /// <summary>
        /// 地表大气压，单位：hPa。
        /// </summary>
        [XmlElement("surface_pressure")]
        public string SurfacePressure { get; set; }

        /// <summary>
        /// 地面2米处空气温度，单位：°C。
        /// </summary>
        [XmlElement("temperature_2_m")]
        public string Temperature2M { get; set; }

        /// <summary>
        /// 地面2米处空气温度，单位：°C。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("temperature_2m")]
        public string Temperature2m { get; set; }

        /// <summary>
        /// 地面100米处U风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("u_wind_100_m")]
        public string UWind100M { get; set; }

        /// <summary>
        /// 地面10米处U风速分量，单位：m/s，可为负数。预测和历史实测支持。
        /// </summary>
        [XmlElement("u_wind_10_m")]
        public string UWind10M { get; set; }

        /// <summary>
        /// 地面120米处U风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("u_wind_120_m")]
        public string UWind120M { get; set; }

        /// <summary>
        /// 地面180米处U风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("u_wind_180_m")]
        public string UWind180M { get; set; }

        /// <summary>
        /// 地面80米处U风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("u_wind_80_m")]
        public string UWind80M { get; set; }

        /// <summary>
        /// 地面100米处V风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("v_wind_100_m")]
        public string VWind100M { get; set; }

        /// <summary>
        /// 地面10米处V风速分量，单位：m/s，可为负数。预测和历史实测支持。
        /// </summary>
        [XmlElement("v_wind_10_m")]
        public string VWind10M { get; set; }

        /// <summary>
        /// 地面120米处V风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("v_wind_120_m")]
        public string VWind120M { get; set; }

        /// <summary>
        /// 地面180米处V风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("v_wind_180_m")]
        public string VWind180M { get; set; }

        /// <summary>
        /// 地面80米处V风速分量，单位：m/s，可为负数。预测支持。
        /// </summary>
        [XmlElement("v_wind_80_m")]
        public string VWind80M { get; set; }

        /// <summary>
        /// 气象变量的日期。
        /// </summary>
        [XmlElement("variable_date")]
        public string VariableDate { get; set; }

        /// <summary>
        /// 天气代码。
        /// </summary>
        [XmlElement("weather_code")]
        public string WeatherCode { get; set; }

        /// <summary>
        /// 天气现象数值码，返回天气现象对应的数值枚举。0表示晴，61表示小雨，完整取值及含义见枚举值。
        /// </summary>
        [XmlElement("weather_type_code")]
        public string WeatherTypeCode { get; set; }

        /// <summary>
        /// 地面100米处风向，单位：°，预测支持。
        /// </summary>
        [XmlElement("wind_direction_100_m")]
        public string WindDirection100M { get; set; }

        /// <summary>
        /// 地面10米处风向，单位：°。
        /// </summary>
        [XmlElement("wind_direction_10_m")]
        public string WindDirection10M { get; set; }

        /// <summary>
        /// 地面10米处风向，单位：°。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("wind_direction_10m")]
        public string WindDirection10m { get; set; }

        /// <summary>
        /// 地面120米处风向，单位：°。
        /// </summary>
        [XmlElement("wind_direction_120_m")]
        public string WindDirection120M { get; set; }

        /// <summary>
        /// 地面120米处风向，单位：°。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("wind_direction_120m")]
        public string WindDirection120m { get; set; }

        /// <summary>
        /// 地面180米处风向，单位：°。
        /// </summary>
        [XmlElement("wind_direction_180_m")]
        public string WindDirection180M { get; set; }

        /// <summary>
        /// 地面80米处风向，单位：°。
        /// </summary>
        [XmlElement("wind_direction_80_m")]
        public string WindDirection80M { get; set; }

        /// <summary>
        /// 地面80米处风向，单位：°。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("wind_direction_80m")]
        public string WindDirection80m { get; set; }

        /// <summary>
        /// 地面10米处阵风，单位：m/s，预测支持。
        /// </summary>
        [XmlElement("wind_gusts_10_m")]
        public string WindGusts10M { get; set; }

        /// <summary>
        /// 地面100米处风速，单位：m/s，预测支持。
        /// </summary>
        [XmlElement("wind_speed_100_m")]
        public string WindSpeed100M { get; set; }

        /// <summary>
        /// 地面10米处风速，单位：m/s。
        /// </summary>
        [XmlElement("wind_speed_10_m")]
        public string WindSpeed10M { get; set; }

        /// <summary>
        /// 地面10米处风速，单位：m/s。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("wind_speed_10m")]
        public string WindSpeed10m { get; set; }

        /// <summary>
        /// 地面120米处风速，单位：m/s。
        /// </summary>
        [XmlElement("wind_speed_120_m")]
        public string WindSpeed120M { get; set; }

        /// <summary>
        /// 地面120米处风速，单位：m/s。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("wind_speed_120m")]
        public string WindSpeed120m { get; set; }

        /// <summary>
        /// 地面180米处风速，单位：m/s。
        /// </summary>
        [XmlElement("wind_speed_180_m")]
        public string WindSpeed180M { get; set; }

        /// <summary>
        /// 地面80米处风速，单位：m/s。
        /// </summary>
        [XmlElement("wind_speed_80_m")]
        public string WindSpeed80M { get; set; }

        /// <summary>
        /// 地面80米处风速，单位：m/s。 当前字段已废弃(网关SDK字段映射不一致)
        /// </summary>
        [XmlElement("wind_speed_80m")]
        public string WindSpeed80m { get; set; }
    }
}
