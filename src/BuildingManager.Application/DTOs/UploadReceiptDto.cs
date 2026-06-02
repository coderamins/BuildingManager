using Microsoft.AspNetCore.Http;

public class UploadReceiptDto
{
    public int DebtId { get; set; }
    public decimal PaidAmount { get; set; }
    public string BankName { get; set; }
    public string TrackingCode { get; set; }
    public string Description { get; set; }
    public IFormFile ReceiptImage { get; set; }
}