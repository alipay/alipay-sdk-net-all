using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// QianfanCardItem Data Structure.
    /// </summary>
    [Serializable]
    public class QianfanCardItem : AopObject
    {
        /// <summary>
        /// 卡片名称
        /// </summary>
        [XmlElement("card_name")]
        public string CardName { get; set; }

        /// <summary>
        /// 卡片类型
        /// </summary>
        [XmlElement("card_type")]
        public string CardType { get; set; }

        /// <summary>
        /// 卡片版本
        /// </summary>
        [XmlElement("card_version")]
        public string CardVersion { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("components")]
        [XmlArrayItem("qianfan_card_component")]
        public List<QianfanCardComponent> Components { get; set; }

        /// <summary>
        /// 卡片意图
        /// </summary>
        [XmlElement("intent")]
        public string Intent { get; set; }
    }
}
