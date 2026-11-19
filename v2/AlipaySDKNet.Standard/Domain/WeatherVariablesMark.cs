using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// WeatherVariablesMark Data Structure.
    /// </summary>
    [Serializable]
    public class WeatherVariablesMark : AopObject
    {
        /// <summary>
        /// 是否查询体感温度。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("apparent_temperature")]
        public bool ApparentTemperature { get; set; }

        /// <summary>
        /// 是否查询总云量。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("cloud_cover")]
        public bool CloudCover { get; set; }

        /// <summary>
        /// 是否查询高云量。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("cloud_cover_high")]
        public bool CloudCoverHigh { get; set; }

        /// <summary>
        /// 是否查询低云量。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("cloud_cover_low")]
        public bool CloudCoverLow { get; set; }

        /// <summary>
        /// 是否查询中云量。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("cloud_cover_mid")]
        public bool CloudCoverMid { get; set; }

        /// <summary>
        /// 是否查询地面2米处露点温度。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("dew_point_2m")]
        public bool DewPoint2m { get; set; }

        /// <summary>
        /// 是否查询散射辐照。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("diffuse_radiation")]
        public bool DiffuseRadiation { get; set; }

        /// <summary>
        /// 是否查询散射辐照瞬时值。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("diffuse_radiation_instant")]
        public bool DiffuseRadiationInstant { get; set; }

        /// <summary>
        /// 是否查询散射辐照平均值。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("diffuse_radiation_mean")]
        public bool DiffuseRadiationMean { get; set; }

        /// <summary>
        /// 是否查询直接法向量辐照。true表示查询，false表示不查询，默认false。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("direct_normal_irradiance")]
        public bool DirectNormalIrradiance { get; set; }

        /// <summary>
        /// 是否查询直接法向量辐照瞬时值。true表示查询，false表示不查询，默认false。支持短期天气预测。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("direct_normal_irradiance_instant")]
        public bool DirectNormalIrradianceInstant { get; set; }

        /// <summary>
        /// 是否查询直接辐照。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("direct_radiation")]
        public bool DirectRadiation { get; set; }

        /// <summary>
        /// 是否查询直接辐照瞬时值。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("direct_radiation_instant")]
        public bool DirectRadiationInstant { get; set; }

        /// <summary>
        /// 是否查询直接辐照平均值。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("direct_radiation_mean")]
        public bool DirectRadiationMean { get; set; }

        /// <summary>
        /// 是否查询降水量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("precipitation")]
        public bool Precipitation { get; set; }

        /// <summary>
        /// 是否查询降雨概率。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("precipitation_probability")]
        public bool PrecipitationProbability { get; set; }

        /// <summary>
        /// 是否查询海平面大气压。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("pressure_msl")]
        public bool PressureMsl { get; set; }

        /// <summary>
        /// 是否查询降雨量。true表示查询，false表示不查询，默认false。支持短期天气预测。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("rain")]
        public bool Rain { get; set; }

        /// <summary>
        /// 是否查询地面2米处相对空气湿度。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("relative_humidity_2m")]
        public bool RelativeHumidity2m { get; set; }

        /// <summary>
        /// 是否查询短临降水。true表示查询，false表示不查询，默认false。分钟级降水量（临近预报），支持未来2小时的降雨预报数据。
        /// </summary>
        [XmlElement("short_term_rain")]
        public bool ShortTermRain { get; set; }

        /// <summary>
        /// 是否查询短波辐照。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("shortwave_radiation")]
        public bool ShortwaveRadiation { get; set; }

        /// <summary>
        /// 是否查询短波辐照瞬时值。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("shortwave_radiation_instant")]
        public bool ShortwaveRadiationInstant { get; set; }

        /// <summary>
        /// 是否查询短波辐照平均值。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("shortwave_radiation_mean")]
        public bool ShortwaveRadiationMean { get; set; }

        /// <summary>
        /// 是否查询降雪量。true表示查询，false表示不查询，默认false。支持短期天气预测。 当前字段已废弃(该字段已废弃，保留定义以兼容历史接口，新接入请勿使用。)
        /// </summary>
        [XmlElement("snowfall")]
        public bool Snowfall { get; set; }

        /// <summary>
        /// 是否查询0至10厘米土壤水分。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_moisture_0_to_10")]
        public bool SoilMoisture0To10 { get; set; }

        /// <summary>
        /// 是否查询0至5厘米土壤水分。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_moisture_0_to_5")]
        public bool SoilMoisture0To5 { get; set; }

        /// <summary>
        /// 是否查询100至200厘米土壤水分。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_moisture_100_to_200")]
        public bool SoilMoisture100To200 { get; set; }

        /// <summary>
        /// 是否查询10至40厘米土壤水分。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_moisture_10_to_40")]
        public bool SoilMoisture10To40 { get; set; }

        /// <summary>
        /// 是否查询40至100厘米土壤水分。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_moisture_40_to_100")]
        public bool SoilMoisture40To100 { get; set; }

        /// <summary>
        /// 是否查询10厘米土壤温度。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_temperature_10")]
        public bool SoilTemperature10 { get; set; }

        /// <summary>
        /// 是否查询100厘米土壤温度。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_temperature_100")]
        public bool SoilTemperature100 { get; set; }

        /// <summary>
        /// 是否查询200厘米土壤温度。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_temperature_200")]
        public bool SoilTemperature200 { get; set; }

        /// <summary>
        /// 是否查询40厘米土壤温度。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_temperature_40")]
        public bool SoilTemperature40 { get; set; }

        /// <summary>
        /// 是否查询5厘米土壤温度。true表示查询，false表示不查询，默认false。支持历史实测天气查询。
        /// </summary>
        [XmlElement("soil_temperature_5")]
        public bool SoilTemperature5 { get; set; }

        /// <summary>
        /// 是否查询地表大气压。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("surface_pressure")]
        public bool SurfacePressure { get; set; }

        /// <summary>
        /// 是否查询地面2米处空气温度。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("temperature_2m")]
        public bool Temperature2m { get; set; }

        /// <summary>
        /// 是否查询地面100米处U风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("u_wind_100m")]
        public bool UWind100m { get; set; }

        /// <summary>
        /// 是否查询地面10米处U风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测及历史实测。
        /// </summary>
        [XmlElement("u_wind_10m")]
        public bool UWind10m { get; set; }

        /// <summary>
        /// 是否查询地面120米处U风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("u_wind_120m")]
        public bool UWind120m { get; set; }

        /// <summary>
        /// 是否查询地面180米处U风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("u_wind_180m")]
        public bool UWind180m { get; set; }

        /// <summary>
        /// 是否查询地面80米处U风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("u_wind_80m")]
        public bool UWind80m { get; set; }

        /// <summary>
        /// 是否查询地面100米处V风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("v_wind_100m")]
        public bool VWind100m { get; set; }

        /// <summary>
        /// 是否查询地面10米处V风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测及历史实测。
        /// </summary>
        [XmlElement("v_wind_10m")]
        public bool VWind10m { get; set; }

        /// <summary>
        /// 是否查询地面120米处V风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("v_wind_120m")]
        public bool VWind120m { get; set; }

        /// <summary>
        /// 是否查询地面180米处V风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("v_wind_180m")]
        public bool VWind180m { get; set; }

        /// <summary>
        /// 是否查询地面80米处V风速分量。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("v_wind_80m")]
        public bool VWind80m { get; set; }

        /// <summary>
        /// 是否查询天气代码。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("weather_code")]
        public bool WeatherCode { get; set; }

        /// <summary>
        /// 是否查询天气现象数值码。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("weather_type_code")]
        public bool WeatherTypeCode { get; set; }

        /// <summary>
        /// 是否查询地面100米处风向。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("wind_direction_100m")]
        public bool WindDirection100m { get; set; }

        /// <summary>
        /// 是否查询地面10米处风向。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("wind_direction_10m")]
        public bool WindDirection10m { get; set; }

        /// <summary>
        /// 是否查询地面120米处风向。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("wind_direction_120m")]
        public bool WindDirection120m { get; set; }

        /// <summary>
        /// 是否查询地面180米处风向。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("wind_direction_180m")]
        public bool WindDirection180m { get; set; }

        /// <summary>
        /// 是否查询地面80米处风向。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("wind_direction_80m")]
        public bool WindDirection80m { get; set; }

        /// <summary>
        /// 是否查询地面10米处阵风。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("wind_gusts_10m")]
        public bool WindGusts10m { get; set; }

        /// <summary>
        /// 是否查询地面100米处风速。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("wind_speed_100m")]
        public bool WindSpeed100m { get; set; }

        /// <summary>
        /// 是否查询地面10米处风速。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("wind_speed_10m")]
        public bool WindSpeed10m { get; set; }

        /// <summary>
        /// 是否查询地面120米处风速。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("wind_speed_120m")]
        public bool WindSpeed120m { get; set; }

        /// <summary>
        /// 是否查询地面180米处风速。true表示查询，false表示不查询，默认false。支持短期天气预测。
        /// </summary>
        [XmlElement("wind_speed_180m")]
        public bool WindSpeed180m { get; set; }

        /// <summary>
        /// 是否查询地面80米处风速。true表示查询，false表示不查询，默认false。
        /// </summary>
        [XmlElement("wind_speed_80m")]
        public bool WindSpeed80m { get; set; }
    }
}
