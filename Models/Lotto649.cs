namespace HunLottery.Models;

public class Lotto649
{
    public int SequenceNumber { get; set; }
    public DateTime DrawDate { get; set; }
    public int Number1 { get; set; }
    public int Number2 { get; set; }
    public int Number3 { get; set; }
    public int Number4 { get; set; }
    public int Number5 { get; set; }
    public int Number6 { get; set; }

    public int[] GetNumbers()
    {
        return new int[] { Number1, Number2, Number3, Number4, Number5, Number6 };
    }
}
