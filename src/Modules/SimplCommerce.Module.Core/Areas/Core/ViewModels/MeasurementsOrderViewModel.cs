using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class MeasurementsOrderMeasuredResultViewModel
    {
        public String EcOrderNo { get; set; }

        public String MeasurementsStoreNo { get; set; }
    }
    public class GetReservationMeasurementsOrder
    {
        public string Message { get; set; }

        public int Code { get; set; }

        public string MeasurementsStoreNo { get; set; }

        public int MeasurementsOrderDataCount { get; set; }

        public List<MeasurementOrderList> MeasurementOrderList { get; set; }
    }

    public class GetMeasurementsOrderResponse
    {
        public int Code { get; set; }  

        public string Message { get; set; }

        public Order? Order { get; set; }
    }

    public class MeasurementOrderList
    {
        public string EcOrder { get; set; }
        public DateTimeOffset OrderTime { get; set; }
        public DateTime? ReservationTime { get; set; }
        public bool? IsMeasured { get; set; }
        public bool IsCancel { get; set; }
        public DateTime? MeasurementsTime { get; set; }
        public string OrderNote { get; set; }
        public string MilitaryNumber { get; set; }
        public string Nickname { get; set; }
        public int? MeasurementsDataConfirmStatus { get; set; }
        public DateTime? MeasurementsDataConfirmTime { get; set; }
        public string MeasurementsData { get; set; }
        public UserClothingSizeData LatestMeasurementsData { get; set; }
        public string LatestUpperMeasurementsData { get; set; }
        public string LatestLowerMeasurementsData { get; set; }
        public string LatestCoatMeasurementsData { get; set; }
        public string LatestOtherMeasurementsData { get; set; }
        public int? MemberSex { get; set; }
        public string OrderMeasrueType { get; set; }
        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }
        public int TransactionType { get; set; }
        public List<MeasurementsOrderProductDetailList> measurementsOrderProductDetailLists { get; set; }
    }

    public class MeasurementsOrderProductDetailList
    {
        public int OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public int SaleQuantity { get; set; }

        public string MeasrueType { get; set; }

        public string MeasurementsNote { get; set; }

        public string OrderDetailNote { get; set; }
    }

    public class MeasurementsOrderProductDetail
    {
        public int OrderDetailNo { get; set; }

        public string ProductBarCode { get; set; }

        // public string MeasurementsNote { get; set; }
    }

    public class UserClothingSizeData
    {
        public DateTime LatestUpdateOn { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string Shoe { get; set; }
        public decimal Head { get; set; }
        public decimal Neck { get; set; }
        public decimal Sleeve { get; set; }
        public decimal Waist { get; set; }
        public decimal Hip { get; set; }
        public decimal Thigh { get; set; }
        public decimal Inseam { get; set; }
    }

    public class GetMeasuredResult
    {
        public string MeasurementsStoreNo { get; set; }
        public string EcOrderNo { get; set; }
        public DateTime? MeasurementsTime { get; set; }
        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }
        public string FixMemo { get; set; }
        public bool? isAccept { get; set; }

        public UserClothingSizeData MeasurementsData { get; set; }
        public List<MeasurementsOrderProductDetail> MeasurementsOrderProductDetailList { get; set; }
    }

    public class MeasuerData
    {
        public string MeasurementsKey { get; set; }

        public string MeasurementsValue { get; set; }
    }
}
