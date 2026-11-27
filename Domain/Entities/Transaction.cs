using Domain.Common;
using Domain.Enums;

namespace Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public Guid? SenderWalletId { get; set; }
        public Guid? ReceiverWalletId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public bool IsSuccesful { get; set; }
        public string? Description { get; set; }

        public Wallet? SenderWallet { get; set; }
        public Wallet? ReceiverWallet { get; set; }
    }
}