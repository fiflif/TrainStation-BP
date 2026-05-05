namespace ZeleznicnaStanica.Models;

public enum TrainDirection
{
    LeftToRight,  // enters T2 (Y=450) from X=-120, exits T1 (Y=350) at X=2420
    RightToLeft   // enters T1 (Y=350) from X=2420, exits T2 (Y=450) at X=-120
}