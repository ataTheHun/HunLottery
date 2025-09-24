namespace HunLottery.Models;

public class WinningNumber
{
    public int SequenceNumber { get; set; }
    public DateTime DrawDate { get; set; }
    public string WinningNumbers { get; set; } = string.Empty; // Numbers 1-6 from lotto_649
    public int MatchingNumber { get; set; } // The matching number from the 85 numbers
    public int MatchCount { get; set; } // 3, 4, 5, or 6
}
