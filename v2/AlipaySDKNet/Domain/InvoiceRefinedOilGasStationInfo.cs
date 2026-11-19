using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// InvoiceRefinedOilGasStationInfo Data Structure.
    /// </summary>
    [Serializable]
    public class InvoiceRefinedOilGasStationInfo : AopObject
    {
        /// <summary>
        /// 加油枪号
        /// </summary>
        [XmlElement("gas_gun_no")]
        public string GasGunNo { get; set; }

        /// <summary>
        /// 加油车辆车牌号码
        /// </summary>
        [XmlElement("plate_no")]
        public string PlateNo { get; set; }
    }
}
