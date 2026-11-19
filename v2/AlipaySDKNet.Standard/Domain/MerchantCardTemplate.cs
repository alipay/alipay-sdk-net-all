using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// MerchantCardTemplate Data Structure.
    /// </summary>
    [Serializable]
    public class MerchantCardTemplate : AopObject
    {
        /// <summary>
        /// 续充后是否自动延长有效期
        /// </summary>
        [XmlElement("auto_extend")]
        public bool AutoExtend { get; set; }

        /// <summary>
        /// 不传时默认卡商品类型
        /// </summary>
        [XmlElement("ax_item_type")]
        public string AxItemType { get; set; }

        /// <summary>
        /// 最晚改约时限。最晚提前x小时可改约。取值范围[1, 24]，整数
        /// </summary>
        [XmlElement("booking_cancel_deadline")]
        public string BookingCancelDeadline { get; set; }

        /// <summary>
        /// 预约模式。
        /// </summary>
        [XmlElement("booking_mode")]
        public string BookingMode { get; set; }

        /// <summary>
        /// 商品关联的品牌ID。取自商户已认证的品牌， <a href="https://b.alipay.com/page/brandManage/home">获取品牌ID</a>
        /// </summary>
        [XmlElement("brand_id")]
        public string BrandId { get; set; }

        /// <summary>
        /// 违约金信息
        /// </summary>
        [XmlElement("break_costs_info")]
        public BreakCostsInfo BreakCostsInfo { get; set; }

        /// <summary>
        /// 卡营销优惠信息
        /// </summary>
        [XmlArray("card_promo_list")]
        [XmlArrayItem("card_promo_info")]
        public List<CardPromoInfo> CardPromoList { get; set; }

        /// <summary>
        /// 卡归属的小程序appid
        /// </summary>
        [XmlElement("card_template_app_id")]
        public string CardTemplateAppId { get; set; }

        /// <summary>
        /// 支付宝侧商品ID，创建接口不需要传
        /// </summary>
        [XmlElement("card_template_id")]
        public string CardTemplateId { get; set; }

        /// <summary>
        /// 商品名称（当card_type=AXF_MONEY_CARD时，查询会返回）
        /// </summary>
        [XmlElement("card_template_name")]
        public string CardTemplateName { get; set; }

        /// <summary>
        /// 商品状态，创建接口不需要传
        /// </summary>
        [XmlElement("card_template_status")]
        public string CardTemplateStatus { get; set; }

        /// <summary>
        /// 卡类型
        /// </summary>
        [XmlElement("card_type")]
        public string CardType { get; set; }

        /// <summary>
        /// <a href="https://opendocs.alipay.com/mini/e265db10_alipay.open.app.localitem.allcategory.query?pathHash=186a810a">获取类目接口文档</a>
        /// </summary>
        [XmlElement("category_id")]
        public string CategoryId { get; set; }

        /// <summary>
        /// 履约类型，默认到店服务
        /// </summary>
        [XmlElement("fulfillment_type")]
        public string FulfillmentType { get; set; }

        /// <summary>
        /// 资金模式，预付或先享，新增时不传默认先享，编辑时不传默认不改变原值
        /// </summary>
        [XmlArray("funding_model")]
        [XmlArrayItem("string")]
        public List<string> FundingModel { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        [XmlElement("hotline")]
        public string Hotline { get; set; }

        /// <summary>
        /// （1）如需上传详情图，则字段image_detail_id_list和image_detail_url_list二选一传入，image_detail_id_list优先级更高 （2）查询返回时该字段为空，返回image_detail_url_list
        /// </summary>
        [XmlArray("image_detail_id_list")]
        [XmlArrayItem("string")]
        public List<string> ImageDetailIdList { get; set; }

        /// <summary>
        /// 如需上传详情图，则字段image_detail_id_list和image_detail_url_list二选一传入，image_detail_id_list优先级更高
        /// </summary>
        [XmlArray("image_detail_url_list")]
        [XmlArrayItem("string")]
        public List<string> ImageDetailUrlList { get; set; }

        /// <summary>
        /// （1）当card_type=MERCHANT_TIMES_CARD或MERCHANT_PERIOD_PAY时，字段image_id_list和image_url_list必须二选一传入，image_id_list优先级更高 （2）查询返回时该字段为空，返回image_url_list （3）当card_type=AXF_MERCHANT_PERIOD_PAY或AXF_MONEY_CARD或AXF_PERIOD_PAY_INDIRECT 时，该字段选填，若该字段和image_url_list都不传，固定为一方小程序的图片url
        /// </summary>
        [XmlArray("image_id_list")]
        [XmlArrayItem("string")]
        public List<string> ImageIdList { get; set; }

        /// <summary>
        /// （1）当card_type=MERCHANT_TIMES_CARD或MERCHANT_PERIOD_PAY时，字段image_id_list和image_url_list必须二选一传入，image_id_list优先级更高 （2）当card_type=AXF_MERCHANT_PERIOD_PAY或AXF_MONEY_CARD或AXF_PERIOD_PAY_INDIRECT 时，该字段选填，若该字段和image_url_list都不传，固定为一方小程序的图片url
        /// </summary>
        [XmlArray("image_url_list")]
        [XmlArrayItem("string")]
        public List<string> ImageUrlList { get; set; }

        /// <summary>
        /// 商品属性。具体所需属性见类目模版查询接口
        /// </summary>
        [XmlArray("item_attrs")]
        [XmlArrayItem("axf_item_attr")]
        public List<AxfItemAttr> ItemAttrs { get; set; }

        /// <summary>
        /// 商品类目，具体可使用类目见类目查询接口。
        /// </summary>
        [XmlElement("item_category_code")]
        public string ItemCategoryCode { get; set; }

        /// <summary>
        /// 商品自定义属性。可分组传入，如果不需要分组，group_name设空即可
        /// </summary>
        [XmlArray("item_custom_attrs")]
        [XmlArrayItem("ls_item_custom_attr")]
        public List<LsItemCustomAttr> ItemCustomAttrs { get; set; }

        /// <summary>
        /// 商品版本
        /// </summary>
        [XmlElement("item_version")]
        public string ItemVersion { get; set; }

        /// <summary>
        /// 续充后卡余额上限，单位分。卡续充后总的卡余额上限不能超过该值。
        /// </summary>
        [XmlElement("max_recharge_balance")]
        public long MaxRechargeBalance { get; set; }

        /// <summary>
        /// 金额卡的必要参数。其他卡类型无需传入
        /// </summary>
        [XmlElement("money_card_info")]
        public MoneyCardInfo MoneyCardInfo { get; set; }

        /// <summary>
        /// 消息通知appId
        /// </summary>
        [XmlElement("msg_app_id")]
        public string MsgAppId { get; set; }

        /// <summary>
        /// 用户购买该卡的时候是否需要签署购卡协议
        /// </summary>
        [XmlElement("need_order_agreement")]
        public bool NeedOrderAgreement { get; set; }

        /// <summary>
        /// 线上售卖标识。 01表示已开启线上售卖；02表示未开启线上售卖。
        /// </summary>
        [XmlElement("online_sale_switch")]
        public string OnlineSaleSwitch { get; set; }

        /// <summary>
        /// 该字段作用于阵地页线上商城展示
        /// </summary>
        [XmlElement("online_show_switch")]
        public string OnlineShowSwitch { get; set; }

        /// <summary>
        /// 外部卡ID
        /// </summary>
        [XmlElement("out_card_id")]
        public string OutCardId { get; set; }

        /// <summary>
        /// 续充档位。设置不同的续充档位，最多5个。
        /// </summary>
        [XmlArray("recharge_options")]
        [XmlArrayItem("merchant_card_recharge_option")]
        public List<MerchantCardRechargeOption> RechargeOptions { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        [XmlArray("reject_reasons")]
        [XmlArrayItem("card_reject_reason_info")]
        public List<CardRejectReasonInfo> RejectReasons { get; set; }

        /// <summary>
        /// 售卖信息
        /// </summary>
        [XmlElement("sale_info")]
        public CardTemplateSale SaleInfo { get; set; }

        /// <summary>
        /// 结算方式
        /// </summary>
        [XmlElement("settle_type")]
        public string SettleType { get; set; }

        /// <summary>
        /// SKU列表
        /// </summary>
        [XmlArray("sku_list")]
        [XmlArrayItem("item_sku")]
        public List<ItemSku> SkuList { get; set; }

        /// <summary>
        /// 是否支持续充功能。
        /// </summary>
        [XmlElement("support_recharge")]
        public bool SupportRecharge { get; set; }

        /// <summary>
        /// 是否支持用户主动退卡
        /// </summary>
        [XmlElement("support_withdraw")]
        public string SupportWithdraw { get; set; }

        /// <summary>
        /// 次卡信息
        /// </summary>
        [XmlElement("times_card_info")]
        public TimesCardInfo TimesCardInfo { get; set; }

        /// <summary>
        /// 使用信息
        /// </summary>
        [XmlElement("use_info")]
        public CardTemplateUse UseInfo { get; set; }
    }
}
