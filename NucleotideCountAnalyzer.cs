class NucleotideCountAnalyzer : DNAAnalyzer
{
    public NucleotideCountAnalyzer(DNASequence dna) : base(dna)
    {
    }

    public override string Analyze()
    {
        string sequence = Dna.Sequence;

        int a = 0;
        int t = 0;
        int g = 0;
        int c = 0;

        foreach (char nucleotide in sequence)
        {
            if (nucleotide == 'A')
                a++;
            else if (nucleotide == 'T')
                t++;
            else if (nucleotide == 'G')
                g++;
            else if (nucleotide == 'C')
                c++;
        }

        return
            "Nukleotid sayı:\n" +
            $"A: {a}\n" +
            $"T: {t}\n" +
            $"G: {g}\n" +
            $"C: {c}";
    }
}