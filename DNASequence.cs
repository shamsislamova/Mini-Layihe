class DNASequence
{
    private string _sequence;

    public string Sequence
    {
        get { return _sequence; }
    }

    public DNASequence(string sequence)
    {
        _sequence = sequence.Trim().ToUpper();
    }
}