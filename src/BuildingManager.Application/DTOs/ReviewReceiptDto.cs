using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingManager.Application.DTOs
{
    public class ReviewReceiptDto
    {
        public bool IsApproved { get; set; }
        public string? RejectReason { get; set; }
    }
}
