using BuildingManager.Domain.Entities;

public class PaymentReceipt : BaseEntity
{
    public int DebtId { get; set; }
    public virtual UnitDebt UnitDebt { get; set; }
    
    public int UnitId { get; set; }
    public virtual Unit Unit { get; set; }
    
    public string ReceiptImageUrl { get; set; }     // مسیر فایل آپلودی
    public string ReceiptFileName { get; set; }      // نام اصلی فایل
    public decimal PaidAmount { get; set; }          // مبلغ پرداختی
    public string BankName { get; set; }             // نام بانک
    public string TrackingCode { get; set; }         // کد پیگیری
    public string Description { get; set; }          // توضیحات کاربر
    
    public DateTime UploadedAt { get; set; }         // زمان آپلود
    public DateTime? ReviewedAt { get; set; }        // زمان بررسی توسط مدیر
    
    public EPaymentReceiptStatus Status { get; set; } // وضعیت تایید
    public string RejectReason { get; set; }         // دلیل رد (در صورت رد)
}
