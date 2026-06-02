using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingManager.Application.Interfaces
{
    public interface IPaymentGateway
    {
        Task<string> CreatePaymentAsync(
            decimal amount);

        Task<bool> VerifyAsync(
            string authority);
    }
}
