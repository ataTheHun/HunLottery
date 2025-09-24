using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HunLottery.Models;
using HunLottery.Services;

namespace HunLottery.Controllers;

public class LotteryController : Controller
{
    private readonly LotteryContext _context;
    private readonly CoveringNumberService _coveringService;

    public LotteryController(LotteryContext context, CoveringNumberService coveringService)
    {
        _context = context;
        _coveringService = coveringService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> GenerateCoveringNumbers([FromBody] GenerateCoveringRequest request)
    {
        try
        {
            // Clear existing covering numbers
            _context.CoveringNumbers.RemoveRange(_context.CoveringNumbers);
            await _context.SaveChangesAsync();

            // Generate new covering numbers
            var coveringNumbers = _coveringService.GenerateCoveringNumbers(
                request.SelectedNumbers, 
                request.VCount, 
                request.K, 
                request.T
            );

            // Save covering numbers to database
            var coveringEntities = new List<CoveringNumber>();
            for (int i = 0; i < coveringNumbers.Count; i++)
            {
                coveringEntities.Add(new CoveringNumber
                {
                    SequenceNumber = i + 1,
                    CoveringCombo = $"[{string.Join(",", coveringNumbers[i])}]"
                });
            }

            _context.CoveringNumbers.AddRange(coveringEntities);
            await _context.SaveChangesAsync();

            return Json(new { success = true, coveringNumbers = coveringNumbers });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AnalyzeWinningNumbers([FromBody] AnalyzeWinningRequest request)
    {
        try
        {
            // Don't clear or save anything yet - just analyze

            // Build query with date filtering
            var query = _context.Lotto649.AsQueryable();
            
            if (request.DateFrom.HasValue)
            {
                var dateFrom = DateTime.SpecifyKind(request.DateFrom.Value, DateTimeKind.Utc);
                query = query.Where(x => x.DrawDate >= dateFrom);
            }
            
            if (request.DateTo.HasValue)
            {
                var dateTo = DateTime.SpecifyKind(request.DateTo.Value, DateTimeKind.Utc);
                query = query.Where(x => x.DrawDate <= dateTo);
            }
            
            // Get total counts for progress tracking (using filtered query)
            var totalLottoRecords = await query.CountAsync();
            var totalCoveringNumbers = await _context.CoveringNumbers.CountAsync();

            if (totalCoveringNumbers == 0)
            {
                return Json(new { success = false, error = "No covering numbers found. Please generate covering numbers first." });
            }

            // Get offset from request or default to 0
            var offset = request.Offset ?? 0;
            
            // Get next 80 lotto records to process (to get ~800 comparisons)
            var lottoRecords = await query
                .OrderBy(x => x.SequenceNumber)
                .Skip(offset)
                .Take(80)
                .ToListAsync();

            // Get all covering numbers from database
            var coveringNumbers = await _context.CoveringNumbers
                .OrderBy(x => x.SequenceNumber)
                .ToListAsync();

            var comparisonResults = new List<object>();
            var processedCount = 0;
            var matchCount2 = 0;
            var matchCount3 = 0;
            var matchCount4 = 0;
            var matchCount5 = 0;
            var matchCount6 = 0;
            var totalComparisons = 0;

            // For each lotto_649 record (next 10)
            foreach (var lottoRecord in lottoRecords)
            {
                processedCount++;
                
                // Get the 6 winning numbers from this lotto record
                var winningNumbers = new int[] 
                { 
                    lottoRecord.Number1, 
                    lottoRecord.Number2, 
                    lottoRecord.Number3, 
                    lottoRecord.Number4, 
                    lottoRecord.Number5, 
                    lottoRecord.Number6 
                };

                var winningNumbersString = $"[{string.Join(",", winningNumbers)}]";

                // For each covering combo - show ALL comparisons
                foreach (var coveringCombo in coveringNumbers)
                {
                    totalComparisons++;
                    
                    // Parse the covering combo string [1,2,3,4,5,6] to get the numbers
                    var comboString = coveringCombo.CoveringCombo.Trim('[', ']');
                    var comboNumbers = comboString.Split(',')
                        .Select(x => int.Parse(x.Trim()))
                        .ToArray();

                    // Check for matches (2, 3, 4, 5, and 6 numbers)
                    var matchingNumbers = winningNumbers.Intersect(comboNumbers).ToArray();
                    var matches = matchingNumbers.Length;
                    var isMatch2 = matches == 2;
                    var isMatch3 = matches == 3;
                    var isMatch4 = matches == 4;
                    var isMatch5 = matches == 5;
                    var isMatch6 = matches == 6;
                    
                    if (isMatch2)
                    {
                        matchCount2++;
                    }
                    if (isMatch3)
                    {
                        matchCount3++;
                    }
                    if (isMatch4)
                    {
                        matchCount4++;
                    }
                    if (isMatch5)
                    {
                        matchCount5++;
                    }
                    if (isMatch6)
                    {
                        matchCount6++;
                    }

                    // Create result messages
                    string resultMessage2 = "";
                    string resultMessage3 = "";
                    string resultMessage4 = "";
                    string resultMessage5 = "";
                    string resultMessage6 = "";
                    if (isMatch2)
                    {
                        resultMessage2 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch3)
                    {
                        resultMessage3 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch4)
                    {
                        resultMessage4 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch5)
                    {
                        resultMessage5 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch6)
                    {
                        resultMessage6 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }

                    // Add each comparison to results (show all, but only show text for matches)
                    comparisonResults.Add(new {
                        lottoSequence = lottoRecord.SequenceNumber,
                        lottoDrawDate = lottoRecord.DrawDate.ToString("yyyy-MM-dd"),
                        lottoNumbers = winningNumbersString,
                        coveringSequence = coveringCombo.SequenceNumber,
                        coveringNumbers = coveringCombo.CoveringCombo,
                        matches = matches,
                        isMatch2 = isMatch2,
                        isMatch3 = isMatch3,
                        isMatch4 = isMatch4,
                        isMatch5 = isMatch5,
                        isMatch6 = isMatch6,
                        message2 = resultMessage2,
                        message3 = resultMessage3,
                        message4 = resultMessage4,
                        message5 = resultMessage5,
                        message6 = resultMessage6
                    });
                }
            }

            // Don't save to database yet - just return analysis results

            // Check if analysis is complete
            var isComplete = (offset + processedCount) >= totalLottoRecords;
            
            // For now, we'll track this on the frontend since we don't have session state
            // The frontend will accumulate the matches from each page
            
            return Json(new { 
                success = true, 
                message = $"Processed records {offset + 1}-{offset + processedCount}. Found {matchCount2} individual 2-number matches, {matchCount3} individual 3-number matches, {matchCount4} individual 4-number matches, {matchCount5} individual 5-number matches, and {matchCount6} individual 6-number matches out of {totalComparisons} total comparisons.",
                details = new {
                    offset = offset,
                    processedLottoRecords = processedCount,
                    totalLottoRecords = totalLottoRecords,
                    coveringNumbersCount = totalCoveringNumbers,
                    totalComparisons = totalComparisons,
                    individualMatches2 = matchCount2,
                    individualMatches3 = matchCount3,
                    individualMatches4 = matchCount4,
                    individualMatches5 = matchCount5,
                    individualMatches6 = matchCount6,
                    nextOffset = offset + processedCount,
                    isComplete = isComplete
                },
                comparisons = comparisonResults.Take(25).ToList(), // Show first 25 comparisons
                continueAnalysis = (offset + processedCount) < totalLottoRecords
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetWinningAnalysis()
    {
        try
        {
            var winningNumbers = await _context.WinningNumbers
                .OrderByDescending(x => x.MatchCount)
                .ThenBy(x => x.DrawDate)
                .ToListAsync();

            var summary = winningNumbers
                .GroupBy(x => x.MatchCount)
                .Select(g => new { MatchCount = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.MatchCount)
                .ToList();

            return Json(new { 
                success = true, 
                winningNumbers = winningNumbers.Take(800), // Limit for performance
                summary = summary
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AnalyzeWinningNumbersToEnd([FromBody] AnalyzeWinningRequest request)
    {
        try
        {
            // Build query with date filtering
            var query = _context.Lotto649.AsQueryable();
            
            if (request.DateFrom.HasValue)
            {
                var dateFrom = DateTime.SpecifyKind(request.DateFrom.Value, DateTimeKind.Utc);
                query = query.Where(x => x.DrawDate >= dateFrom);
            }
            
            if (request.DateTo.HasValue)
            {
                var dateTo = DateTime.SpecifyKind(request.DateTo.Value, DateTimeKind.Utc);
                query = query.Where(x => x.DrawDate <= dateTo);
            }
            
            // Get total counts for progress tracking (using filtered query)
            var totalLottoRecords = await query.CountAsync();
            var totalCoveringNumbers = await _context.CoveringNumbers.CountAsync();

            if (totalCoveringNumbers == 0)
            {
                return Json(new { success = false, error = "No covering numbers found. Please generate covering numbers first." });
            }

            // Process ALL remaining records from the offset
            var offset = request.Offset ?? 0;
            var lottoRecords = await query
                .OrderBy(x => x.SequenceNumber)
                .Skip(offset)
                .ToListAsync();

            // Get all covering numbers from database
            var coveringNumbers = await _context.CoveringNumbers
                .OrderBy(x => x.SequenceNumber)
                .ToListAsync();

            var comparisonResults = new List<object>();
            var processedCount = 0;
            var matchCount2 = 0;
            var matchCount3 = 0;
            var matchCount4 = 0;
            var matchCount5 = 0;
            var matchCount6 = 0;
            var totalComparisons = 0;

            // For each lotto_649 record (all remaining)
            foreach (var lottoRecord in lottoRecords)
            {
                processedCount++;
                
                // Get the 6 winning numbers from this lotto record
                var winningNumbers = new int[] 
                { 
                    lottoRecord.Number1, 
                    lottoRecord.Number2, 
                    lottoRecord.Number3, 
                    lottoRecord.Number4, 
                    lottoRecord.Number5, 
                    lottoRecord.Number6 
                };

                var winningNumbersString = $"[{string.Join(",", winningNumbers)}]";

                // For each covering combo - show ALL comparisons
                foreach (var coveringCombo in coveringNumbers)
                {
                    totalComparisons++;
                    
                    // Parse the covering combo string [1,2,3,4,5,6] to get the numbers
                    var comboString = coveringCombo.CoveringCombo.Trim('[', ']');
                    var comboNumbers = comboString.Split(',')
                        .Select(x => int.Parse(x.Trim()))
                        .ToArray();

                    // Check for matches (2, 3, 4, 5, and 6 numbers)
                    var matchingNumbers = winningNumbers.Intersect(comboNumbers).ToArray();
                    var matches = matchingNumbers.Length;
                    var isMatch2 = matches == 2;
                    var isMatch3 = matches == 3;
                    var isMatch4 = matches == 4;
                    var isMatch5 = matches == 5;
                    var isMatch6 = matches == 6;
                    
                    if (isMatch2)
                    {
                        matchCount2++;
                    }
                    if (isMatch3)
                    {
                        matchCount3++;
                    }
                    if (isMatch4)
                    {
                        matchCount4++;
                    }
                    if (isMatch5)
                    {
                        matchCount5++;
                    }
                    if (isMatch6)
                    {
                        matchCount6++;
                    }

                    // Create result messages
                    string resultMessage2 = "";
                    string resultMessage3 = "";
                    string resultMessage4 = "";
                    string resultMessage5 = "";
                    string resultMessage6 = "";
                    if (isMatch2)
                    {
                        resultMessage2 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch3)
                    {
                        resultMessage3 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch4)
                    {
                        resultMessage4 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch5)
                    {
                        resultMessage5 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }
                    if (isMatch6)
                    {
                        resultMessage6 = $"[{string.Join(", ", matchingNumbers.OrderBy(x => x))}]";
                    }

                    // Add each comparison to results (show all, but only show text for matches)
                    comparisonResults.Add(new {
                        lottoSequence = lottoRecord.SequenceNumber,
                        lottoDrawDate = lottoRecord.DrawDate.ToString("yyyy-MM-dd"),
                        lottoNumbers = winningNumbersString,
                        coveringSequence = coveringCombo.SequenceNumber,
                        coveringNumbers = coveringCombo.CoveringCombo,
                        matches = matches,
                        isMatch2 = isMatch2,
                        isMatch3 = isMatch3,
                        isMatch4 = isMatch4,
                        isMatch5 = isMatch5,
                        isMatch6 = isMatch6,
                        message2 = resultMessage2,
                        message3 = resultMessage3,
                        message4 = resultMessage4,
                        message5 = resultMessage5,
                        message6 = resultMessage6
                    });
                }
            }

            return Json(new { 
                success = true, 
                message = $"Processed all remaining records {offset + 1}-{offset + processedCount}. Found {matchCount2} individual 2-number matches, {matchCount3} individual 3-number matches, {matchCount4} individual 4-number matches, {matchCount5} individual 5-number matches, and {matchCount6} individual 6-number matches out of {totalComparisons} total comparisons.",
                details = new {
                    offset = offset,
                    processedLottoRecords = processedCount,
                    totalLottoRecords = totalLottoRecords,
                    coveringNumbersCount = totalCoveringNumbers,
                    totalComparisons = totalComparisons,
                    individualMatches2 = matchCount2,
                    individualMatches3 = matchCount3,
                    individualMatches4 = matchCount4,
                    individualMatches5 = matchCount5,
                    individualMatches6 = matchCount6,
                    nextOffset = offset + processedCount,
                    isComplete = true
                },
                comparisons = comparisonResults.Take(25).ToList(), // Show first 25 comparisons
                continueAnalysis = false
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetDateRange()
    {
        try
        {
            var minDate = await _context.Lotto649.MinAsync(x => x.DrawDate);
            var maxDate = await _context.Lotto649.MaxAsync(x => x.DrawDate);

            return Json(new { 
                success = true, 
                minDate = minDate.ToString("yyyy-MM-dd"),
                maxDate = maxDate.ToString("yyyy-MM-dd")
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCoveringNumbers()
    {
        try
        {
            var coveringNumbers = await _context.CoveringNumbers
                .OrderBy(x => x.SequenceNumber)
                .ToListAsync();

            return Json(new { 
                success = true, 
                coveringNumbers = coveringNumbers,
                totalCount = coveringNumbers.Count
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }
}

public class GenerateCoveringRequest
{
    public int[] SelectedNumbers { get; set; } = new int[0];
    public int VCount { get; set; } = 20;
    public int K { get; set; } = 6;
    public int T { get; set; } = 3;
}

public class AnalyzeWinningRequest
{
    public int[] SelectedNumbers { get; set; } = new int[0];
    public int VCount { get; set; } = 20;
    public int K { get; set; } = 6;
    public int T { get; set; } = 3;
    public int MinMatch { get; set; } = 3;
    public int? Offset { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
