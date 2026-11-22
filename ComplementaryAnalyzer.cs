class ComplementaryAnalyzer : DNAAnalyzer
{
    public ComplementaryAnalyzer(DNASequence dna) : base(dna)
    {
    }

    public override string Analyze()
    {
        string sequence = Dna.Sequence;
        string complementary = "";

        foreach (char nucleotide in sequence)
        {
            if (nucleotide == 'A')
                complementary += 'T';
            else if (nucleotide == 'T')
                complementary += 'A';
            else if (nucleotide == 'G')
                complementary += 'C';
            else if (nucleotide == 'C')
                complementary += 'G';
        }

        return "Tamamlayıcı zəncir: " + complementary;
    }
}