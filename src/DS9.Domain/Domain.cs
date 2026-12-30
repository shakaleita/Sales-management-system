namespace DS9.Domain;

public enum OrderState{Draft,Confirmed,Paid,Cancelled}
public sealed record Payment(string Reference,decimal Amount);
public sealed class SalesOrder {
 private readonly object gate=new();
 private readonly Dictionary<string,Payment> payments=new(StringComparer.Ordinal);
 private decimal total;private decimal received;private OrderState state=OrderState.Draft;
 public decimal Total{get{lock(gate)return total;}}
 public decimal Received{get{lock(gate)return received;}}
 public decimal Outstanding{get{lock(gate)return total-received;}}
 public OrderState State{get{lock(gate)return state;}}
 public void Add(int quantity,decimal unitPrice){if(quantity<=0||unitPrice<0||decimal.Round(unitPrice,2)!=unitPrice)throw new ArgumentException("Invalid line");lock(gate){if(state!=OrderState.Draft)throw new InvalidOperationException("Order locked");total=checked(total+quantity*unitPrice);}}
 public void Confirm(){lock(gate){if(state!=OrderState.Draft||total<=0)throw new InvalidOperationException("Cannot confirm");state=OrderState.Confirmed;}}
 public bool Pay(string reference,decimal amount){
  ArgumentException.ThrowIfNullOrWhiteSpace(reference);reference=reference.Trim();
  if(amount<=0||decimal.Round(amount,2)!=amount)throw new ArgumentException("Invalid amount");
  lock(gate){if(payments.TryGetValue(reference,out var p)){if(p.Amount!=amount)throw new InvalidOperationException("Reference conflict");return false;}
   if(state!=OrderState.Confirmed||amount>total-received)throw new InvalidOperationException("Payment exceeds balance or order not payable");
   received+=amount;payments.Add(reference,new(reference,amount));if(received==total)state=OrderState.Paid;return true;}
 }
 public void Cancel(){lock(gate){if(state is OrderState.Paid or OrderState.Cancelled||received!=0)throw new InvalidOperationException("Refund workflow required or terminal");state=OrderState.Cancelled;}}
}
