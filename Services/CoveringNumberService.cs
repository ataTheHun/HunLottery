using HunLottery.Models;

namespace HunLottery.Services;

public class CoveringNumberService
{
    public class Block
    {
        public int[] Tuple { get; set; } = new int[0];
        public int[] Covers { get; set; } = new int[0];
    }

    public List<int[]> GenerateCoveringNumbers(int[] selectedNumbers, int vCount, int k, int t)
    {
        // Build value map from selected numbers
        var valueMap = BuildValueMap(selectedNumbers, vCount, 1, 49);
        
        // Build t-universe and blocks
        var tTuples = BuildTUniverse(vCount, t, out var tIndex);
        var blocks = BuildBlocks(vCount, k, t, tIndex);
        
        // Generate covering numbers using greedy algorithm
        var chosenIdx = GreedyCover(blocks, tTuples.Count);
        PruneRedundant(blocks, chosenIdx, tTuples.Count);
        
        // Convert to actual numbers
        var coveringNumbers = new List<int[]>();
        foreach (var idx in chosenIdx)
        {
            var mapped = MapTuple(blocks[idx].Tuple, valueMap);
            coveringNumbers.Add(mapped);
        }
        
        return coveringNumbers;
    }

    public List<WinningNumber> AnalyzeWinningNumbers(List<Lotto649> historicalData, int[] selectedNumbers, int minMatch)
    {
        var results = new List<WinningNumber>();
        
        // Generate all 85 numbers (1-49) - these are the numbers to check against
        var allNumbers = Enumerable.Range(1, 49).ToArray();
        
        foreach (var draw in historicalData)
        {
            var drawNumbers = draw.GetNumbers();
            Array.Sort(drawNumbers);
            
            // Check each of the 85 numbers to see how many matches they have with the drawn numbers
            foreach (var number in allNumbers)
            {
                // Count how many numbers from selectedNumbers are in the drawn numbers
                var matchCount = drawNumbers.Intersect(selectedNumbers).Count();
                
                if (matchCount >= minMatch)
                {
                    results.Add(new WinningNumber
                    {
                        SequenceNumber = draw.SequenceNumber,
                        DrawDate = draw.DrawDate,
                        WinningNumbers = string.Join(",", drawNumbers),
                        MatchingNumber = number,
                        MatchCount = matchCount
                    });
                }
            }
        }
        
        return results;
    }

    private int[] BuildValueMap(int[] valueMap, int vCount, int minValue, int maxValue)
    {
        if (valueMap == null) throw new ArgumentNullException(nameof(valueMap));
        if (valueMap.Length != vCount) throw new ArgumentException("valueMap must have exactly vCount elements.");
        
        for (int i = 0; i < valueMap.Length; i++)
        {
            int x = valueMap[i];
            if (x < minValue || x > maxValue)
                throw new ArgumentException("valueMap contains value out of allowed range.");
        }
        
        if (valueMap.Distinct().Count() != vCount)
            throw new ArgumentException("valueMap must contain distinct values.");
        
        Array.Sort(valueMap);
        return valueMap;
    }

    private List<int[]> BuildTUniverse(int vCount, int t, out Dictionary<string, int> tIndex)
    {
        var tTuples = Combinations(vCount, t).ToList();
        tIndex = new Dictionary<string, int>(tTuples.Count);
        for (int i = 0; i < tTuples.Count; i++)
            tIndex[string.Join(",", tTuples[i])] = i;
        return tTuples;
    }

    private List<Block> BuildBlocks(int vCount, int k, int t, Dictionary<string, int> tIndex)
    {
        var blocks = new List<Block>();
        foreach (var kset in Combinations(vCount, k))
        {
            var covered = new List<int>(Binom(k, t));
            foreach (var tset in CombinationsFromArray(kset, t))
            {
                var key = string.Join(",", tset);
                if (tIndex.TryGetValue(key, out int idx)) 
                    covered.Add(idx);
            }
            blocks.Add(new Block { Tuple = kset, Covers = covered.ToArray() });
        }
        return blocks;
    }

    private List<int> GreedyCover(List<Block> blocks, int tUniverseSize)
    {
        bool[] coveredU = new bool[tUniverseSize];
        int uncovered = tUniverseSize;
        var chosenIdx = new List<int>();
        var used = new bool[blocks.Count];

        while (uncovered > 0)
        {
            int best = -1, bestGain = -1;
            for (int i = 0; i < blocks.Count; i++)
            {
                if (used[i]) continue;
                int gain = 0;
                var cov = blocks[i].Covers;
                for (int p = 0; p < cov.Length; p++)
                    if (!coveredU[cov[p]]) gain++;
                if (gain > bestGain) { bestGain = gain; best = i; }
            }
            if (best == -1) throw new Exception("Greedy stalled unexpectedly.");

            used[best] = true;
            chosenIdx.Add(best);
            var covBest = blocks[best].Covers;
            for (int p = 0; p < covBest.Length; p++)
            {
                int idx = covBest[p];
                if (!coveredU[idx]) { coveredU[idx] = true; uncovered--; }
            }
        }
        return chosenIdx;
    }

    private void PruneRedundant(List<Block> blocks, List<int> chosenIdx, int tUniverseSize)
    {
        var coverCount = new int[tUniverseSize];
        for (int u = 0; u < chosenIdx.Count; u++)
        {
            var cov = blocks[chosenIdx[u]].Covers;
            for (int p = 0; p < cov.Length; p++) coverCount[cov[p]]++;
        }

        bool changed;
        do
        {
            changed = false;
            for (int i = chosenIdx.Count - 1; i >= 0; i--)
            {
                int bi = chosenIdx[i];
                var cov = blocks[bi].Covers;
                bool removable = true;
                for (int p = 0; p < cov.Length; p++)
                {
                    if (coverCount[cov[p]] <= 1) { removable = false; break; }
                }
                if (removable)
                {
                    for (int p = 0; p < cov.Length; p++) coverCount[cov[p]]--;
                    chosenIdx.RemoveAt(i);
                    changed = true;
                }
            }
        } while (changed);
    }

    private IEnumerable<int[]> Combinations(int n, int k)
    {
        if (k < 0 || k > n) yield break;
        int[] c = Enumerable.Range(1, k).ToArray();
        while (true)
        {
            yield return (int[])c.Clone();
            int i = k - 1;
            while (i >= 0 && c[i] == n - k + 1 + i) i--;
            if (i < 0) yield break;
            c[i]++;
            for (int j = i + 1; j < k; j++) c[j] = c[j - 1] + 1;
        }
    }

    private IEnumerable<int[]> CombinationsFromArray(int[] arr, int k)
    {
        int n = arr.Length;
        if (k < 0 || k > n) yield break;
        int[] idx = Enumerable.Range(0, k).ToArray();
        while (true)
        {
            var pick = new int[k];
            for (int i = 0; i < k; i++) pick[i] = arr[idx[i]];
            yield return pick;

            int i2 = k - 1;
            while (i2 >= 0 && idx[i2] == n - k + i2) i2--;
            if (i2 < 0) yield break;
            idx[i2]++;
            for (int j = i2 + 1; j < k; j++) idx[j] = idx[j - 1] + 1;
        }
    }

    private int IntersectCount(int[] a, int[] b)
    {
        int i = 0, j = 0, c = 0;
        while (i < a.Length && j < b.Length)
        {
            if (a[i] == b[j]) { c++; i++; j++; }
            else if (a[i] < b[j]) i++;
            else j++;
        }
        return c;
    }

    private int[] MapTuple(int[] indexTuple, int[] valueMap)
    {
        var mapped = new int[indexTuple.Length];
        for (int i = 0; i < indexTuple.Length; i++)
            mapped[i] = valueMap[indexTuple[i] - 1];
        return mapped;
    }

    private int Binom(int n, int k)
    {
        if (k < 0 || k > n) return 0;
        if (k == 0 || k == n) return 1;
        k = Math.Min(k, n - k);
        double res = 1.0;
        for (int i = 1; i <= k; i++)
            res = res * (n - (k - i)) / i;
        return (int)Math.Round(res);
    }
}
