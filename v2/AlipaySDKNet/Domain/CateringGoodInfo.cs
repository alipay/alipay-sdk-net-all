using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CateringGoodInfo Data Structure.
    /// </summary>
    [Serializable]
    public class CateringGoodInfo : AopObject
    {
        /// <summary>
        /// 价格符号
        /// </summary>
        [XmlElement("amount_symbol_feeds")]
        public string AmountSymbolFeeds { get; set; }

        /// <summary>
        /// 品牌Logo
        /// </summary>
        [XmlElement("brand_logo")]
        public string BrandLogo { get; set; }

        /// <summary>
        /// 品牌名称
        /// </summary>
        [XmlElement("brand_name")]
        public string BrandName { get; set; }

        /// <summary>
        /// 商品主图
        /// </summary>
        [XmlElement("camp_image")]
        public string CampImage { get; set; }

        /// <summary>
        /// 商品品类名称
        /// </summary>
        [XmlElement("category_name")]
        public string CategoryName { get; set; }

        /// <summary>
        /// 全城可用门店数文案
        /// </summary>
        [XmlElement("city_digital_poi_count")]
        public string CityDigitalPoiCount { get; set; }

        /// <summary>
        /// 距离描述
        /// </summary>
        [XmlElement("distance_desc")]
        public string DistanceDesc { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        [XmlElement("item_id")]
        public string ItemId { get; set; }

        /// <summary>
        /// 原价,单位查看price_unit
        /// </summary>
        [XmlElement("origin_amount")]
        public string OriginAmount { get; set; }

        /// <summary>
        /// 原价分割信息
        /// </summary>
        [XmlElement("origin_amount_part")]
        public AmountPartInfo OriginAmountPart { get; set; }

        /// <summary>
        /// 购买跳转链接
        /// </summary>
        [XmlElement("path")]
        public string Path { get; set; }

        /// <summary>
        /// 价格单位
        /// </summary>
        [XmlElement("price_unit")]
        public string PriceUnit { get; set; }

        /// <summary>
        /// 营销导购文案
        /// </summary>
        [XmlElement("promo_tag")]
        public string PromoTag { get; set; }

        /// <summary>
        /// 到手价/售价，单位查看price_unit
        /// </summary>
        [XmlElement("sale_amount")]
        public string SaleAmount { get; set; }

        /// <summary>
        /// 售价分割信息
        /// </summary>
        [XmlElement("sale_amount_part")]
        public AmountPartInfo SaleAmountPart { get; set; }

        /// <summary>
        /// 吱口令（仅微信端）
        /// </summary>
        [XmlElement("shake_code_text")]
        public string ShakeCodeText { get; set; }

        /// <summary>
        /// 商品店铺跳转链接
        /// </summary>
        [XmlElement("shop_detail_url")]
        public string ShopDetailUrl { get; set; }

        /// <summary>
        /// 商品名称或者商品短标题
        /// </summary>
        [XmlElement("title")]
        public string Title { get; set; }
    }
}
