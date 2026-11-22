class GCAnalyzer : DNAAnalyzer
{
    public GCAnalyzer(DNASequence dna) : base(dna)
    {
    }

    public override string Analyze()
    {
        string sequence = Dna.Sequence;

        int gcCount = 0;

        foreach (char nucleotide in sequence)
        {
            if (nucleotide == 'G' || nucleotide == 'C')
            {
                gcCount++;
            }
        }

        double gcPercentage =
            (double)gcCount / sequence.Length * 100;

        return $"GC faizi: {gcPercentage:F2}%";
    }
}
