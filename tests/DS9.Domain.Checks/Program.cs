using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var s=new SalesOrder();Reject(s.Confirm);s.Add(2,49.95m);s.Confirm();Reject(()=>s.Add(1,1m));Check(s.Pay("P1",40m));Check(!s.Pay("P1",40m));Check(s.Outstanding==59.90m);Reject(()=>s.Pay("P1",41m));Reject(()=>s.Pay("P2",60m));Reject(s.Cancel);Check(s.Pay("P2",59.90m));Check(s.State==OrderState.Paid&&s.Outstanding==0);
Console.WriteLine($"PASS: {passed} domain assertions");
