namespace Studio.Core.Inventory
{
    public readonly struct InventoryChange
    {
        public InventoryChange(bool accepted, int amount, string reason)
        {
            Accepted = accepted;
            Amount = amount;
            Reason = reason;
        }

        public bool Accepted { get; }
        public int Amount { get; }
        public string Reason { get; }
    }
}
