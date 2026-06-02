public class PaymentReceiptDto
{
    public int Id { get; set; }
    public int DebtId { get; set; }
    public string DebtType { get; set; }
    public int UnitNumber { get; set; }
    public decimal PaidAmount { get; set; }
    public string BankName { get; set; }
    public string TrackingCode { get; set; }
    public string ReceiptImageUrl { get; set; }
    public string Status { get; set; }
    public DateTime UploadedAt { get; set; }
    public string RejectReason { get; set; }
}
