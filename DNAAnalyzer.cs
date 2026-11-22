abstract class DNAAnalyzer
{
    protected DNASequence Dna;

    public DNAAnalyzer(DNASequence dna)
    {
        Dna = dna;
    }

    public abstract string Analyze();
}