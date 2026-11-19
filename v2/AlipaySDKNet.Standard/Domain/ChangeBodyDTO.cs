using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ChangeBodyDTO Data Structure.
    /// </summary>
    [Serializable]
    public class ChangeBodyDTO : AopObject
    {
        /// <summary>
        /// 咨询单id
        /// </summary>
        [XmlElement("consult_order_id")]
        public string ConsultOrderId { get; set; }

        /// <summary>
        /// 变更事件类型枚举
        /// </summary>
        [XmlElement("event_type")]
        public string EventType { get; set; }

        /// <summary>
        /// 主订单号，用来做在途判断
        /// </summary>
        [XmlElement("main_order_id")]
        public string MainOrderId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [XmlElement("new_car_no")]
        public string NewCarNo { get; set; }

        /// <summary>
        /// 新的租车人信息
        /// </summary>
        [XmlElement("new_car_renter")]
        public InsOpenUserDTO NewCarRenter { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [XmlElement("new_car_type")]
        public string NewCarType { get; set; }

        /// <summary>
        /// 保单新的截止时间
        /// </summary>
        [XmlElement("new_end_time")]
        public string NewEndTime { get; set; }

        /// <summary>
        /// 新的发动机号
        /// </summary>
        [XmlElement("new_engine_number")]
        public string NewEngineNumber { get; set; }

        /// <summary>
        /// 新的被保人
        /// </summary>
        [XmlElement("new_insured")]
        public InsOpenUserDTO NewInsured { get; set; }

        /// <summary>
        /// 新的订单信息
        /// </summary>
        [XmlElement("new_order")]
        public EcomOrderDTO NewOrder { get; set; }

        /// <summary>
        /// 座位数
        /// </summary>
        [XmlElement("new_seat_num")]
        public long NewSeatNum { get; set; }

        /// <summary>
        /// 保单新的生效时间
        /// </summary>
        [XmlElement("new_start_time")]
        public string NewStartTime { get; set; }

        /// <summary>
        /// 车辆品牌
        /// </summary>
        [XmlElement("new_vehicle_brand")]
        public string NewVehicleBrand { get; set; }

        /// <summary>
        /// 新的车架号
        /// </summary>
        [XmlElement("new_vin")]
        public string NewVin { get; set; }
    }
}
