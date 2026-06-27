using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Core.Models
{
    /// <summary>
    /// 共用常數
    /// </summary>
    public class SimplConstants
    {
        public const string EC_SYSTEM_NAME = "陸軍服裝供售站";

        public const string ThemeConfigKey = "Theme";

        public const string FREE_EC_ORDER_EVALUATION_TIMES = "freeEcOrderEvaluationDays";

        public const string FREE_EC_ORDER_CANCEL_TIMES = "freeEcOrderCancelDays";

        public const string FREE_EC_ORDER_REPAIR_TIMES = "freeEcOrderRepairDays";

        public const string SERVICE_EMAIL = "serviceEmail";

        public const string WORKINGHOUSE_EMAIL = "workingHouseEmail";

        public const string MEDIA_ROOT_FOLDER = "user-content";

        public const string ORDER_NUMBER_ECORD = "ECORD";

        //public const string VIP_ORDER_NUMBER_ECORD = "SECORD";
        public const string VIP_ORDER_NUMBER_ECORD = "ECORD";

        public const string ORDER_NUMBER_ECRTN = "ECRTN";

        //public const string VIP_ORDER_NUMBER_ECRTN = "SECRTN";
        public const string VIP_ORDER_NUMBER_ECRTN = "ECRTN";

        public const string ORDER_NUMBER_ECEXG = "ECEXG";

        //public const string VIP_ORDER_NUMBER_ECEXG = "SECEXG";
        public const string VIP_ORDER_NUMBER_ECEXG = "ECEXG";

        public const string CASE_NUMBER_ECCS = "ECCS";

        //public const string VIP_CASE_NUMBER_ECCS = "SECCS";
        public const string VIP_CASE_NUMBER_ECCS = "ECCS";

        public const string ORDER_NUMBER_PSORD = "PSORD";

        public const string ORDER_NUMBER_PSRTN = "PSRTN";

        public const string ORDER_NUMBER_PSEXG = "PSEXG";

        public const string MOVEMENT_NUMBER_ECECSQ = "ECECSQ";

        public const string MOVEMENT_NUMBER_WHECSQ = "WHECSQ";

        public const string PRE_ORDER_ECPQ = "ECPQ";

        public const string REPORT_EMAIL = "andrew.huang@ebti.com.tw,karland.chen@ebti.com.tw,chunya.lo@ebti.com.tw,jay.chen@ebti.com.tw,leo.lo@ebti.com.tw,lence.liao@ebti.com.tw,megan.lai@ebti.com.tw,ray.chi@ebti.com.tw";

        public const string MESSAGE_API_ACCOUNT = "12364770";

        public const string MESSAGE_API_PASS = "12364770air";

        public const string MESSAGE_BASIC_URL = $"https://www.kotsms.com.tw:8515/kotsms/SmSend?username={MESSAGE_API_ACCOUNT}&password={MESSAGE_API_PASS}&dstaddr=";

        public const string BACKUP_MESSAGE_API_ACCOUNT = "airforceworking";

        public const string BACKUP_MESSAGE_API_PASS = "airforceworking1";

        public const string BACKUP_MESSAGE_BASIC_URL = $"https://smsapi.mitake.com.tw/api/mtk/SmSend?username={BACKUP_MESSAGE_API_ACCOUNT}&password={BACKUP_MESSAGE_API_PASS}&dstaddr=";

        public const string MPUSH_SERVICE_URL = "http://61.20.35.179:6500/mpsiweb/smssubmit";

        public const string MPUSH_QUERYDR_URL = "http://61.20.35.180:6500/drsiweb/smsquerydr";

        public const string MPUSH_SOURCE_ADDRESS = "01916900061131800223";
        
        public const string MPUSH_SYSID = "ENLIGHTCORP";

        public const int PAGE_SIZE = 20;

        public const string AUTO_CANCEL_ORDER = "autoCancelOrder";

        public const string AUTO_FINISH_ORDER = "autoFinishOrder";

        public const string SYSTEM_CANCEL_ORDER = "系統取消訂單";
        // JWT Token ExpireTime
        public const int BEARER_TOKEN_EXPIRE_MINUTE = 100;

        public const long MaleRestriction = 11;

        public const long FemaleRestriction = 12;

        public const long isMaleRestriction = 11;

        public const long isFemaleRestriction = 12;

        public const long MILITARY_RESTRICTED = 1;

        public const int PREORDER_FINAL_QUANTITY = 999999999;

        public const string APP_PASSWORD_EXPIRY = "appPasswordExpiry";

        public const string BACKEND_PASSWORD_EXPIRY = "backendPasswordExpiry";

        public const string ANNUAL_NONRETURNABLE_STARTDATE = "annualNonReturnableStartDate";

        public const string ANNUAL_NONRETURNABLE_ENDDATE = "annualNonReturnableEndDate";

        public const string USER_EXPERIENCE_APP = "1";

        public const string USER_EXPERIENCE_PC = "2";

        public const string DATETIME_CANNOTPLACEORDER_START = "DateTimeCannotPlaceOrderStart";

        public const string DATETIME_CANNOTPLACEORDER_END = "DateTimeCannotPlaceOrderEnd";

        public const string IS_MILITARY_MEMBER_TYPE_LIST = "isMilitaryMemberTypeList";

        public const string CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST = "canUseMilitaryPointMemberTypeList";

        public const string CAN_NOT_USE_MILITARY_POINT_MEMBER_TYPE_LIST = "canNotUseMilitaryPointMemberTypeList";

        public const string MEMBERTYPE = "memberType";

        public const string MEMBERTYPE_POINTS = "memberTypePoints";

        #region 公費點數

        #region 公費點數

        // 現役軍人
        public const int MP_FULLY_FIRST_YEAR = 5120;      //任職1年全點數
        public const int MP_FULLY_SECOND_YEAR = 8020;     //任職2年全點數
        public const int MP_FULLY_THIRD_YEAR = 9860;      //任職3年以上全點數

        // 教官
        public const int MP_INSTRUCTOR = 3000;            //教官固定點數

        // 軍校生
        public const int MP_CADET_SECOND_YEAR = 4660;     //2年級
        public const int MP_CADET_THIRD_YEAR = 7560;     //3年級
        public const int MP_CADET_FOURTH_YEAR = 4660;     //4年級




        #endregion 公費點數

        #region 公費點數類型

        /// <summary> 年初核配 </summary>
        public const string MP_TYPE_YEAR_GIVE = "10";

        /// <summary> 年末清零 </summary>
        public const string MP_TYPE_YEAR_CLEAN = "11";

        /// <summary> 任官滿年份(1, 2, 3) </summary>
        public const string MP_TYPE_MEET_SENIORITY = "12";

        /// <summary> 退伍凍結 </summary>
        public const string MP_TYPE_RETIRE_FREEZE = "13";

        /// <summary> 復官點數退還 </summary>
        public const string MP_TYPE_REINSTATED_GIVE = "14";

        /// <summary> 註冊核配 </summary>
        public const string MP_TYPE_REGISTER_GIVE = "15";

        /// <summary> 特殊處理(點數須補發) </summary>
        public const string MP_TYPE_SPECIAL_CASE = "16";

        /// <summary> 專案暫停點數 </summary>
        public const string MP_TYPE_PAUSE_TO_ZERO = "17";

        /// <summary> 退伍凍結返還 </summary>
        public const string MP_TYPE_RETURN_RETIRE_FREEZE = "18";

        /// <summary>  專案扣/還點(點數不補發) </summary>
        public const string MP_TYPE_SPECIAL_CASE_NO_RETURN = "19";

        /// <summary> EC訂單 </summary>
        public const string MP_TYPE_EC_ORDER = "20";

        /// <summary> 退貨作業保留點數 </summary>
        public const string MP_TYPE_POS_RETURN_MINUS = "29";

        /// <summary> 門市POS </summary>
        public const string MP_TYPE_POS_ORDER = "30";

        /// <summary> 年初核配 </summary>
        public const string MP_TYPE_YEAR_GIVE_DESC = "年初核配";

        /// <summary> 年末清零 </summary>
        public const string MP_TYPE_YEAR_CLEAN_DESC = "年末清零";

        /// <summary> 任官滿年份(1, 2, 3) </summary>
        public const string MP_TYPE_MEET_SENIORITY_DESC = "任官滿年份(1, 2, 3)";

        /// <summary> 專案補發 </summary>
        public const string MP_TYPE_MEET_CASE_GIVE = "專案補發";

        /// <summary> 退伍凍結 </summary>
        public const string MP_TYPE_RETIRE_FREEZE_DESC = "退伍凍結";

        /// <summary> 復官點數退還 </summary>
        public const string MP_TYPE_REINSTATED_GIVE_DESC = "復官點數退還";
        
        /// <summary>退伍凍結返還 </summary>
        public const string MP_TYPE_RETURN_RETIRE_FREEZE_DESC = "退伍凍結返還";

        /// <summary>  專案扣/還點(點數不補發) </summary>
        public const string MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC = "專案點數異動";

        /// <summary> 註冊核配 </summary>
        public const string MP_TYPE_REGISTER_GIVE_DESC = "註冊核配";

        /// <summary> 特殊處理 </summary>
        public const string MP_TYPE_SPECIAL_CASE_DESC = "特殊處理";

        /// <summary> 專案暫停點數 </summary>
        public const string MP_TYPE_PAUSE_TO_ZERO_DESC = "專案暫停點數";

        /// <summary> EC訂單 </summary>
        public const string MP_TYPE_EC_ORDER_DESC = "EC訂單";

        /// <summary> 退貨作業保留點數 </summary>
        public const string MP_TYPE_POS_RETURN_MINUS_DESC = "退貨作業保留點數";

        /// <summary> 門市POS </summary>
        public const string MP_TYPE_POS_ORDER_DESC = "門市POS";

        #endregion 公費點數類型

        #endregion 公費點數

        #region 紅利點數

        /// <summary> 生日發放 </summary>
        public const string BONUS_TYPE_BIRTHDAY_GIVE = "10";

        /// <summary> 月底清零 </summary>
        public const string BONUS_TYPE_MONTH_CLEAN = "11";

        /// <summary> 人工異動 </summary>
        public const string BONUS_TYPE_BACKGROUND = "12";

        /// <summary> EC訂單 </summary>
        public const string BONUS_TYPE_EC_ORDER = "20";

        /// <summary> 生日發放 </summary>
        public const string BONUS_TYPE_BIRTHDAY_GIVE_DESC = "生日發放";

        /// <summary> 月底清零 </summary>
        public const string BONUS_TYPE_MONTH_CLEAN_DESC = "月底清零";

        /// <summary> 人工異動 </summary>
        public const string BONUS_TYPE_BACKGROUND_DESC = "人工異動";

        /// <summary> EC訂單 </summary>
        public const string BONUS_TYPE_EC_ORDER_DESC = "EC訂單";

        /// <summary> 紅利點數1點折抵金額 VALUE_TYPE</summary>
        public const string BONUS_SYSTEM_TYPE = "bonusDiscountAmount";

        #endregion

        #region 購物金
        /// <summary> 購物金 最低自費金額 </summary>
        public const int VOUCHER_LOWEST_PAYMENT = 5;

        /// <summary> 購物金發放 </summary>
        public const string VOUCHER_TYPE_GIVE = "10";

        /// <summary> 人工異動 </summary>
        public const string VOUCHER_TYPE_BACKGROUND = "12";

        /// <summary> EC訂單 </summary>
        public const string VOUCHER_TYPE_EC_ORDER = "20";

        /// <summary> 購物金發放 </summary>
        public const string VOUCHER_TYPE_GIVE_DESC = "購物金發放";

        /// <summary> 人工異動 </summary>
        public const string VOUCHER_TYPE_BACKGROUND_DESC = "人工異動";

        /// <summary> EC訂單 </summary>
        public const string VOUCHER_TYPE_EC_ORDER_DESC = "EC訂單";

        #endregion

        #region ERP API

        public const string EC_API_KEY = "X1F92X4yE890deVm";                    //固定Key
        public const string EC_SECRET = "Y11GJhrGfRMtmdERoCi3AMqA8kki5S1A";     //固定Secret
        public const string ERP_API_URL_PREFIX = "https://web2016.workinghouse.com.tw:53186";       //URL路徑
        public const string ERP_API_16 = "/HQ_ECOM/AIR/EC-SALE-ORDER-CREATE_webhook.asp";           //訂單成立
        public const string ERP_API_18 = "/HQ_ECOM/AIR/EC-SALE-ORDER-CANCEL_webhook.asp";           //訂單取消
        public const string ERP_API_20 = "/HQ_ECOM/AIR/EC-SALE-ORDER-EXCHANGE_webhook.ASP";         //訂單換貨
        public const string ERP_API_22 = "/HQ_ECOM/AIR/EC-SALE-ORDER-RETURN_webhook.asp";           //訂單退貨
        public const string ERP_API_42 = "/HQ_ECOM/AIR/EC-CUSTOMER-SERVICE-NOTICE_webhook.asp";     //客服案件通知
        public const string ERP_API_44 = "/HQ_ECOM/AIR/EC-SALE-ORDER-PAID_webhook.asp";             //訂單付款完成

        #endregion ERP API

        #region iCashPay Setting API

        public const string STORE_NAME = "陸軍國軍服裝供售站";

        public const string PAY_CALLBACK_URL = "/api/public/icashpay/recive-pay-result";

        public const string WEB_REDIRCT_URL = "/api/public/icashpay/finish?orderNo=";

        public const string APP_REDIRCT_URL = "/api/public/icashpay/finishapp?orderNo=";

        public const int TRADE_STATUS_NON_PAY = 0;

        public const int TRADE_STATUS_TRADE_SUCCESS = 1;

        public const int TRADE_STATUS_FULL_REFUND = 2;

        public const int TRADE_STATUS_PARTIAL_REFUND = 3;

        public const int TRADE_STATUS_TRADE_FAIL = 4;

        #endregion

        #region Send Message Config

        public const string CHECK_SALEABLE_ERROR = "checkSaleableError";                    //確認EC產品庫存數量異常
        public const string CHECK_SALEABLE_SUCCESS = "checkSaleableSuccess";     //確認EC產品庫存數量正常
        public const string CHECK_SALEABLE_DAILY_CLOSE = "checkSaleableDailyClose";       //確認EC產品日結庫存
        public const string PAY_RESULT_SUCCESS = "payResultSuccess";           //付款成功通知
        public const string PAY_RESULT_FAILURE = "payResultFailure";           //付款失敗通知
        public const string ORDER_RESULT_SUCCESS = "orderResultSuccess";         //訂單付款成功通知
        public const string ORDER_RESULT_FAILURE = "orderResultFailure";           //訂單付款失敗通知
        public const string AIO_PAY_RESULT_SUCCESS = "aioPayResultSuccess";     //綠界付款成功通知
        public const string AIO_PAY_RESULT_FAILURE = "aioPayResultFailure";             //綠界付款失敗通知
        public const string AIO_ORDER_RESULT_SUCCESS = "aioOrderResultSuccess";     //綠界訂單付款成功通知
        public const string AIO_ORDER_RESULT_FAILURE = "aioOrderResultFailure";       //綠界訂單付款失敗通知
        public const string FULL_REFUND_TRADE_STATUS_FAILURE = "fullRefundTradeStatusFailure";           //執行綠界退款，查詢交易狀態失敗
        public const string FULL_REFUND_SUCCESS = "fullRefundSuccess";           //訂單退款成功
        public const string FULL_REFUND_FAILURE = "fullRefundFailure";         //訂單退款失敗
        public const string PARTIAL_REFUND_TRADE_STATUS_FAILURE = "partialRefundTradeStatusFailure";           //執行綠界部分退款，查詢交易狀態失敗
        public const string PARTIAL_REFUND_SUCCESS = "partialRefundSuccess";     //訂單部分退款成功
        public const string PARTIAL_REFUND_FAILURE = "partialRefundFailure";             //訂單部分退款失敗
        public const string LINE_PAY_CONFIRM_SUCCESS = "linePayConfirmSuccess";     //LinePay付款成功通知
        public const string LINE_PAY_CONFIRM_FAILURE = "linePayConfirmFailure";       //LinePay付款失敗通知
        public const string LINE_PAY_FULL_REFUND_SUCCESS = "linePayFullRefundSuccess";           //LinePay退款成功
        public const string LINE_PAY_FULL_REFUND_FAILURE = "linePayFullRefundFailure";           //LinePay退款失敗
        public const string LINE_PAY_FULL_REFUND_CHECK_STATUS_FAILURE = "linePayFullRefundCheckStatusFailure";         //檢查LinePay訂單狀態為付款成功以外的狀態，所以導致無法退款
        public const string LINE_PAY_PARTIAL_REFUND_SUCCESS = "linePayPartialRefundSuccess";           //LinePay部分退款成功
        public const string LINE_PAY_PARTIAL_REFUND_FAILURE = "linePayPartialRefundFailure";     //LinePay部分退款失敗
        public const string LINE_PAY_PARTIAL_REFUND_CHECK_STATUS_FAILURE = "linePayPartialRefundCheckStatusFailure";             //檢查LinePay訂單狀態為付款成功以外的狀態，所以導致無法部分退款
        public const string MILITARY_NOTICE = "militaryNotice";     //發放點數通知
        public const string BONUS_NOTICE = "bonusNotice"; //發放紅利點數通知
        public const string ORDER_NOTICE = "orderNotice";       //訂單通知
        public const string MEASURE_ORDER_NOTICE = "measureOrderNotice";           //預約門市 量身訂單通知
        public const string ORDER_NOT_PICKED_UP_NOTICE = "orderNotPickedUpNotice";           //訂單未取貨通知
        public const string CREATE_VERIFICATION_CODE_NOTICE = "createVerificationCodeNotice";         //發送驗證碼通知
        public const string CREATE_REGISTER_VERIFICATION_CODE_NOTICE = "createRegisterVerificationCodeNotice";           //發送註冊驗證碼通知
        public const string UPDATE_MILITARY_FAMILYEM_EMAIL_NOTIFICATION = "updateMilitaryFamilyEmailNotification";           //發送軍眷變更信箱驗證碼
        public const string MILITARY_POINTS_REGISTER_NOTICE = "militaryPointsRegisterNotice";     //註冊發放點數通知
        public const string CASE_NOTICE = "caseNotice";             //客服案件推播通知
        public const string AGENT_NOTICE_REQ = "agentNoticeReq";     //設定代領人通知
        public const string AGENT_NOTICE_RESP = "agentNoticeResp";       //設定代領人回覆通知
        public const string SEND_CANCEL_ORDER_AGENT_NOTICE = "sendCancelOrderAgentNotice";           //取消訂單代領人設定通知
        public const string SEND_MEASURE_ORDER_REMIND_NOTICE = "sendMeasureOrderRemindNotice";           //量身預約提醒信件通知
        public const string SEND_ORDER_OVERDUE_NOTICE = "sendOrderOverdueNotice";         //一般及換貨訂單配送將逾期提醒通知
        public const string SEND_PRE_ORDER_OVERDUE_NOTICE = "sendPreOrderOverdueNotice";           //預購訂單出貨將逾期提醒通知
        public const string DEPEND_SETTING = "dependentSettings";           //眷屬設定
        public const string FORGET_PASSWORD_VERIFICATION_SMS = "forgetPasswordVerificationSMS"; //忘記密碼-發送簡訊驗證碼
        public const string FORGET_PASSWORD_VERIFICATION_EMAIL = "forgetPasswordVerificationEmail"; //忘記密碼-發送Email驗證碼
        #endregion Send Message Config

        #region 通知管理端

        public const string ADMIN_EMAIL = "jay.chen@ebti.com.tw,karland.chen@ebti.com.tw";     //確認EC產品庫存數量正常

        #endregion 通知管理端

        #region 匯入會員資料相關參數
        public const string IMPORT_TOTAL_COUNT = "TotalCnt";
        public const string IMPORT_MANUAL_COUNT = "ManualCnt";
        public const string IMPORT_FAIL_COUNT = "FailCnt";
        public const string IMPORT_REPEAT_COUNT = "RepeatCnt";
        public const string IMPORT_ADD_COUNT = "AddCnt";
        public const string IMPORT_ID = "ImportId";

        public const string EDIT_TYPE_ADD = "ADD";
        public const string EDIT_TYPE_PAUSE = "PAUSE";
        public const string EDIT_TYPE_RETURN = "RETURN";
        public const string EDIT_TYPE_EDIT = "EDIT";
        public const string EDIT_TYPE_RETIRE = "RETIRE";
        public const string EDIT_TYPE_CANCEL_RETIRE = "CANCEL";
        public const string EDIT_TYPE_VIP_ENABLE = "ENABLE";
        public const string EDIT_TYPE_VIP_DISABLE = "DISABLE";
        public const string EDIT_TYPE_MP_INC = "MPINC";
        public const string EDIT_TYPE_MP_DEC = "MPDEC";
        public const string EDIT_TYPE_CHANGE = "CHANGE";
        #endregion

        public const string EDIT_TYPE_ADD_DESC = "新增人員名單";
        public const string EDIT_TYPE_PAUSE_DESC = "專案暫停";
        public const string EDIT_TYPE_RETURN_DESC = "取消專案暫停";
        public const string EDIT_TYPE_RETIRE_DESC = "修改退伍日期";
        public const string EDIT_TYPE_EDIT_DESC = "日期異動";
        public const string EDIT_TYPE_CANCEL_RETIRE_DESC = "刪除退伍日期";
        public const string EDIT_TYPE_VIP_ENABLE_DESC = "屬於VIP會員";
        public const string EDIT_TYPE_VIP_DISABLE_DESC = "移除VIP會員";
        public const string EDIT_TYPE_MP_INC_DESC = "專案還點";
        public const string EDIT_TYPE_MP_DEC_DESC = "專案扣點";
        public const string EDIT_TYPE_CHANGE_DESC = "身分轉變";

        public const string ADD_MEMBERTYPE_NORMAL = "M";
        public const string ADD_MEMBERTYPE_INSTRUCTOR = "I";
        public const string ADD_MEMBERTYPE_STUDENT = "S";


        public const string NO_USER_MESSAGE = "查詢不到使用者資訊，請重新登入後再試一次。";
    }

    public enum OrderSource
    {
        [Display(Description = "EC")]
        EC = 1,
        [Display(Description = "POS")]
        POS = 2
    }

    public enum OrderTransactionType
    {
        /// <summary>銷售</summary>
        [Display(Description = "銷售")]
        Sale = 1,

        /// <summary>退貨</summary>
        [Display(Description = "退貨")]
        Return = 2,

        /// <summary>換貨</summary>
        [Display(Description = "換貨/返修")]
        Exchange = 3
    }

    /// <summary>
    /// 銷售訂單狀態
    /// </summary>
    public enum OrderStatusSale
    {
        /// <summary>取消</summary>
        [Display(Description = "銷售-取消")]
        Canceled = 100,

        /// <summary>訂單成立-待付款</summary>
        [Display(Description = "銷售-已成立")]
        PendingPayment = 101,

        /// <summary>訂單成立-付款失敗</summary>
        [Display(Description = "銷售-付款失敗")]
        PaymentFailed = 102,

        /// <summary>已付款</summary>
        [Display(Description = "銷售-已付款")]
        PaymentReceived = 110,

        /// <summary>揀貨中</summary>
        [Display(Description = "銷售-揀貨中")]
        Picking = 115,

        /// <summary>揀貨中</summary>
        [Display(Description = "銷售-部分揀貨")]
        PickingPart = 116,

        /// <summary>已出貨</summary>
        [Display(Description = "銷售-配送中")]
        Shipped = 120,

        /// <summary>部分出貨</summary>
        [Display(Description = "銷售-部分出貨")] // 註解原因，因為用不到'部分'類型，目前是多餘的
        ShippedPart = 121,

        /// <summary>已送達指定門市(待取貨)</summary>
        [Display(Description = "銷售-已送達門市")]
        Arrived = 130,

        /// <summary>部分送達指定門市(待取貨)</summary>
        [Display(Description = "銷售-部分送達指定門市")] // 註解原因，因為用不到'部分'類型，目前是多餘的
        ArrivedPart = 131,

        /// <summary>[EC平台銷售訂單]完成(門市取貨 / 已送達指定地址)</summary>
        [Display(Description = "銷售-已取貨")]
        Complete = 190,

        /// <summary>[EC平台銷售訂單]部分完成(門市取貨 / 已送達指定地址)</summary>
        [Display(Description = "銷售-已部分取貨")] // 註解原因，因為用不到'部分'類型，目前是多餘的
        CompletePart = 191,

        /// <summary>[EC平台銷售訂單]未取貨訂單退貨</summary>
        [Display(Description = "銷售-未取貨訂單退貨")]
        NoPickUpCanceled = 192,

        /// <summary>[EC平台銷售訂單]部分完成(門市取貨 / 已送達指定地址)</summary>
        [Display(Description = "銷售-SendImage")]
        SendImage = 195,

        /// <summary>[EC平台銷售訂單]未取貨訂單退貨-補物流紀錄至已取貨/summary>
        [Display(Description = "銷售-未取貨訂單退貨-補物流紀錄至已取貨")]
        UpdateOrderStatus192To190 = 192190
    }

    /// <summary>
    /// 退貨訂單狀態
    /// </summary>
    public enum OrderStatusReturn
    {
        /// <summary>取消</summary>
        [Display(Description = "退貨-取消")]
        Canceled = 200,

        /// <summary>退貨訂單成立</summary>
        [Display(Description = "退貨-訂單成立")]
        Created = 201,

        /// <summary>已安排退貨物流</summary>
        [Display(Description = "退貨-已安排退貨物流")]
        Logistics = 210,

        /// <summary>退貨商品已收件(已簽收)</summary>
        [Display(Description = "退貨-退貨商品已收件")]
        Received = 220,

        /// <summary>部分退貨商品已收件(已簽收)</summary>
        //[Display(Description = "退貨-部分退貨商品已收件")] // 註解原因，因為用不到'部分'類型，目前是多餘的
        //ReceivedPart = 221,

        /// <summary>退貨商品已返回倉庫</summary>
        [Display(Description = "退貨-退貨商品已返回倉庫")]
        ReturnedWarehouse = 230,

        /// <summary>部分退貨商品已返回倉庫</summary>
        [Display(Description = "退貨-部分退貨商品已返回倉庫")] // 註解原因，因為用不到'部分'類型，目前是多餘的
        ReturnedWarehousePart = 231,

        /// <summary>[EC平台退貨訂單]完成確認</summary>
        [Display(Description = "退貨-完成確認")]
        Complete = 290,

        /// <summary>[EC平台退貨訂單]部分完成</summary>
        //[Display(Description = "退貨-部分完成")] // 註解原因，因為用不到'部分'類型，目前是多餘的
        //CompletePart = 291
    }

    /// <summary>
    /// 返修訂單狀態
    /// </summary>
    public enum OrderStatusExchange
    {
        /// <summary>取消</summary>
        [Display(Description = "返修-取消")]
        Canceled = 300,

        /// <summary>換貨訂單成立</summary>
        [Display(Description = "返修-訂單成立")]
        PendingPayment = 301,

        /// <summary>換貨訂單成立-付款失敗</summary>
        //PaymentFailed = 301,

        /// <summary>返修訂單-已確認</summary>
        [Display(Description = "返修-量身訂單確認")]
        PaymentReceived = 310,

        /// <summary>訂製中</summary>
        [Display(Description = "返修-訂製中")]
        Picking = 315,

        /// <summary>配送中</summary>
        [Display(Description = "返修-配送中")]
        Shipped = 320,

        /// <summary>部分出貨</summary>
        [Display(Description = "返修-部分出貨")]
        ShippedPart = 321,

        /// <summary>已送達指定門市(待取貨)</summary>
        [Display(Description = "返修-已送達指定門市")]
        Arrived = 330,

        /// <summary>部分送達指定門市(待取貨)</summary>
        [Display(Description = "返修-部分送達指定門市")]
        ArrivedPart = 331,

        /// <summary>[EC平台銷售訂單]完成(門市取貨 / 已送達指定地址)</summary>
        //PickUpComplete = 340,

        ///// <summary>[EC平台銷售訂單]部分完成(門市取貨 / 已送達指定地址)</summary>
        //Complete = 341,

        ///// <summary>換貨商品返回倉庫</summary>
        //ReturnedWarehouse = 350,

        ///// <summary>部分退貨商品已收件(已簽收))</summary>
        //Complete = 351,

        ///// <summary>退貨商品已返回倉庫</summary>
        //Complete = 360,

        ///// <summary>部分退貨商品已返回倉庫</summary>
        //Complete = 361,

        /// <summary>已取貨</summary>
        [Display(Description = "返修-已取貨")]
        Complete = 390,

        /// <summary>[EC平台換貨訂單]完成，退貨商品已確認</summary>
        [Display(Description = "返修-部分已取貨")]
        CompletePart = 391,

        /// <summary>已返還(換貨商品返回倉庫檢查無誤)</summary>
        [Display(Description = "換貨-已返回倉庫")]
        ReturnedWarehouse = 396
    }

    public enum OrderPaymentMethod
    {
        [Display(Description = "不需支付任何款項")]
        None = 0,
        [Display(Description = "信用卡")]
        EcPay = 1,
        [Display(Description = "LinePay")]
        LinePay = 2,
        [Display(Description = "現金")]
        Cash = 3,
        [Display(Description = "iCashPay")]
        iCashPay = 4
    }

    public enum OrderShippingMethod
    {
        [Display(Description = "門市取貨")]
        Store = 1,
        [Display(Description = "宅配")]
        Delivery = 2
    }
    public enum OrderType
    {
        /// <summary>一般軍品訂單</summary>
        [Display(Description = "一般軍品訂單")]
        General = 1,
        /// <summary>量身軍品訂單</summary>
        [Display(Description = "量身軍品訂單")]
        Measure = 2,
        /// <summary>預購軍品訂單</summary>
        [Display(Description = "預購軍品訂單")]
        PreOrder = 3,
        /// <summary>一般商品訂單</summary>
        [Display(Description = "一般商品訂單")]
        NonMilitaryGeneral = 4,
        /// <summary>量身商品訂單</summary>
        [Display(Description = "量身商品訂單")]
        NonMilitaryMeasure = 5,
        /// <summary>預購商品訂單</summary>
        [Display(Description = "預購商品訂單")]
        NonMilitaryPreOrder = 6
    }

    public class AccountType
    {
        /// <summary>
        /// 分割點，小於SPLIT_POINT是測試帳號、大於等於SPLIT_POINT是正式帳號
        /// </summary>
        public const int SPLIT_POINT = 26878;

        /// <summary>
        /// 正式帳號
        /// </summary>
        public const int PROD_ACCOUNT = 1;

        /// <summary>
        /// 測試帳號
        /// </summary>
        public const int TEST_ACCOUNT = 2;
    }

    public class CommissioningSeniority
    {
        /// <summary>
        /// 尚未任官
        /// </summary>
        public const int NONE = 1;

        /// <summary>
        /// 小於一年
        /// </summary>
        public const int LESS_THAN_ONE_YEAR = 2;

        /// <summary>
        /// 一年
        /// </summary>
        public const int ONE_YEAR = 3;

        /// <summary>
        /// 兩年
        /// </summary>
        public const int TWO_YEARS = 4;

        /// <summary>
        /// 大於等於三年
        /// </summary>
        public const int GREATER_OR_EQUAL_3_YEARS = 5;
    }

    public class LogInfoConstants
    {
        public const string TYPE_API = "API";

        public const string BACKGROUND = "後臺";

        public const string AUTO_CHANGE_PUBLISHED = "自動下架";

        public const string BATCH_PRODUCT = "API-03";

        public const string BATCH_PRODUCT_PUBLISH = "API-05";

        public const string INSERT_OR_UPDATE_BONUS = "API-52";

        public const string CREATE_ORDER = "建立訂單";

        public const string QUANTITY_CHECK = "檢查庫存";

        public const string UPDATE_PRODUCTPRICE = "修改商品金額";

        public const string UPDATE_PRODUCTMAINMENU = "修改商品主館別";

    }

    public class WidhtConstants
    {
        //天(頁首靜態內容)
        public const string FIRST_CONTENT = "FirstContent";

        //頁首輪播圖
        public const string FIRST_CAROUSEL = "FirstCarousel";

        //腰帶廣告(頁中靜態內容)
        public const string SECOND_CONTENT = "SecondContent";

        //頁中輪播圖
        public const string SECOND_CAROUSEL = "SecondCarousel";

        //首頁下四格廣告(頁尾四格靜態內容)
        public const string CONTENT_BEFORE_FOOTER = "ContentBeforeFooter";

        //首頁上四格廣告
        public const string FIRST_ADS = "FirstAds";

        //品牌促銷
        public const string BRAND_SALE = "BrandSale";

        //蓋版
        public const string FRONT_CONTENT = "FrontContent";
    }

    public class MemberTypeConstants
    {
        public const string ACTIVE_DUTY_MILITARY = "現役軍人";

        public const string VETERAN = "退伍軍人";

        public const string MILITARY_DEPENDENTS = "軍人眷屬";

        public const string CADET = "軍校生";

        public const string CADET_WITHDRAWN = "退學生";

        public const string INSTRUCTOR = "教育部教官";

        public const string INSTRUCTOR_END = "教育部教官(專案結束)";

        public const string CONTRACTOR = "約聘人員";

        public const int TYPE_ACTIVE_DUTY_MILITARY = 1;

        public const int TYPE_VETERAN = 2;

        public const int TYPE_MILITARY_DEPENDENTS = 3;

        public const int TYPE_CADET = 4;

        public const int TYPE_CADET_WITHDRAWN = 5;

        public const int TYPE_INSTRUCTOR = 6;

        public const int TYPE_INSTRUCTOR_END = 7;

        public const int TYPE_CONTRACTOR = 8;

    }

    public class FunctionConstants
    {
        public const int USER_LIST = 1;

        public const int ORDER_LIST = 2;

        public const int PRODUCT = 3;

        public const int CATALOG_MENU = 4;

        public const int CATEGORY = 5;

        public const int EC_STOCK = 6;

        public const int EC_STOCK_DAILYCLOSE = 7;

        public const int EC_STOCK_MOVEMENT = 9;

        public const int PC_STOCK = 10;

        public const int WIDGET = 11;

        public const int FAQ_CATEGORIES = 12;

        public const int FAQ_ITEMS = 13;

        public const int NOTICE = 14;

        public const int APILOG = 15;

        public const int MESSAGESENDLOG = 16;

        public const int MESSAGESENDLOGFORM = 17;

        public const int CASE_LIST = 18;

        public const int CASE_CATEGORIES = 19;

        public const int PHYSICAL_CHANNEL = 20;

        public const int MEASURE = 21;

        public const int REPORT = 22;

        public const int ACCOUNTLIST = 23;

        public const int SYSLOG = 24;

        public const int TEST = 25;

        public const int ROLES = 26;

        public const int PRODUCT_PREORDER = 27;

    }

    public class DataBaseConstants
    {
        public const string CORE_WIDGETINSTANCE = "Core_WidgetInstance";

        public const string CORE_WIDGETFILE = "Core_WidgetFile";

        public const string SYSTEM_OPERATIONLOG = "System_OperationLog";

        public const string PHYSICAL_CHANNEL = "PhysicalChannel";

        public const string PHYSICAL_CHANNEL_RESERVATION_SETTING = "PhysicalChannel_ReservationSetting";

        public const string CATALOG_MENU = "Catalog_Menu";

        public const string FAQ_FAQCATEGORY = "Faq_FaqCategory";

        public const string FAQ_FAQITEM = "Faq_FaqItem";

        public const string CS_CASECATEGORY = "CS_CaseCategory";

        public const string CS_CASE = "CS_Case";

        public const string CS_CASEREPLY = "CS_CaseReply";

        public const string NOTICE = "Notice";

        public const string CORE_USER = "Core_User";

        public const string CORE_ROLE = "Core_Role";

        public const string CORE_USER_ROLE = "Core_UserRole";

        public const string CORE_USER_SUB_DATA = "Core_UserSubData";

        public const string CORE_PRIVILEGE = "Core_Privilege";

        public const string CORE_PRIVILEGEDETAIL = "Core_PrivilegeDetail";

        public const string SALEABLE_ECPREORDERQUANTITY = "Saleable_EcPreOrderQuantity";

        public const string SALEABLE_ECPREORDERQUANTITYMOVMENT = "Saleable_EcPreOrderQuantityMovment";

        public const string SALEABLE_ECPREORDERQUANTITYMOVMENTDETAIL = "Saleable_EcPreOrderQuantityMovmentDetail";

        public const string SYSTEM_MESSAGESENDLOG = "System_MessageSendLog";

        public const string SYSTEM_MESSAGESENDBATCH = "System_MessageSendBatch";

        public const string ORDERS_ORDER = "Orders_order";

        public const string ORDERS_ORDERLOGISTICSDETAIL = "Orders_OrderLogisticsDetail ";

        public const string ORDERS_ORDERPRODUCTDETAIL = "Orders_OrderProductDetail";

        public const string CATALOG_MENUPRODUCTCOMBINATION = "Catalog_MenuProductCombination";

        public const string MILITARY_POINTS_ADJUSTMENT_RECORD = "MilitaryPoints_AdjustmentRecord";

        public const string CATALOG_PRODUCTFILE = "Catalog_ProductFile";

        public const string BONUS_ADJUSTMENTRECORD = "Bonus_AdjustmentRecord";

        public const string CORE_USERHASHHISTORY = "Core_UserHashHistory";

        public const string CORE_USERPRODUCTALLOWED = "Core_UserProductAllowed";

        public const string CATALOG_PRODUCT= "Catalog_Product";

        public const string CORE_USERREMARK = "Core_UserRemark";

        public const string VOUCHER_ADJUSTMENTRECORD = "Voucher_AdjustmentRecord";
    }

    public class OperationType
    {
        public const int ADD = 1;

        public const int DELETE = 2;

        public const int MODIFY = 3;

        public const int QUERY = 4;
        // 匯入檔案
        public const int IMPORT = 5;
    }

    public class InvoiceStatus
    {
        public const int INVOICE_FAILED = 0;

        public const int ISSUE_INVOICE = 1;

        public const int APPLY_DISCOUNT_INVOICE = 2;

        public const int INVALID_INVOICE = 3;

        public const int DISCOUNT_INVOICE = 4;
    }

    /// <summary>
    /// 庫存異動原因
    /// </summary>
    public class SaleableQuantityMovmentReason
    {
        public const string BATCH_INSERT = "整批新增";

        public const string SINGLE_MODIFY = "單筆異動";

        public const string CREATE_ORDER = "建立訂單";

        public const string CANCEL_ORDER = "取消訂單";

    }

    public class EcPreOrderIsFinalStatus
    {
        public const int NOT_FINAL = 0;

        public const int IS_FINAL = 1;

        public const int DISABLE_FINAL = 2;
    }

    public class SendStatus
    {
        public const int WAIT = 1;

        public const int FINISH = 2;

        public const int CANCEL = 3;
    }

    public class DiscountType
    {
        public const int DISCOUNTTYPE_BONUS = 1;

        public const int DISCOUNTTYPE_VOUCHER = 2;
    }
    public class SpecialAdjExecuteStatus
    {
        /// <summary>
        /// 未執行
        /// </summary>
        public const int NOTEXECUTED = 0;
        public const string NOTEXECUTED_DESC = "未執行";

        /// <summary>
        /// 已執行
        /// </summary>
        public const int EXECUTED = 1;
        public const string EXECUTED_DESC = "已執行未完成";

        /// <summary>
        /// 已結束
        /// </summary>
        public const int FINISH = 2;
        public const string FINISH_DESC = "已完成";
    }
}
