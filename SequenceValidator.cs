class SequenceValidator : DNAAnalyzer
{
    public bool IsValid { get; private set; }

    public SequenceValidator(DNASequence dna) : base(dna)
    {
        IsValid = false;
    }

    public override string Analyze()
    {
        string sequence = Dna.Sequence;

        if (sequence.Length == 0)
        {
            IsValid = false;
            return "DNT ardıcıllığı boşdur.";
        }

        foreach (char nucleotide in sequence)
        {
            if (nucleotide != 'A' &&
                nucleotide != 'T' &&
                nucleotide != 'G' &&
                nucleotide != 'C')
            {
                IsValid = false;
                return "DNT ardıcıllığı yanlışdır. Yalnız A, T, G, C istifadə edilməlidir.";
            }
        }

        IsValid = true;

        return "DNT ardıcıllığı format baxımından düzgündür.";
    }
}