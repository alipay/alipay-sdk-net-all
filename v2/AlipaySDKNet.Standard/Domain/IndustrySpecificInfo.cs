using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// IndustrySpecificInfo Data Structure.
    /// </summary>
    [Serializable]
    public class IndustrySpecificInfo : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("gas_station_list")]
        [XmlArrayItem("invoice_gas_station_info_d_t_o")]
        public List<InvoiceGasStationInfoDTO> GasStationList { get; set; }
    }
}
