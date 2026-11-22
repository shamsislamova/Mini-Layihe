

Console.WriteLine("===== DNA EXPLORER =====");
Console.Write("DNT ardıcıllığını daxil edin: ");

string input = Console.ReadLine() ?? "";

DNASequence dna = new DNASequence(input);

SequenceValidator validator = new SequenceValidator(dna);

Console.WriteLine("\n--- VALIDATION ---");
Console.WriteLine(validator.Analyze());

if (validator.IsValid)
{
    DNAAnalyzer[] analyzers =
    {
        new NucleotideCountAnalyzer(dna),
        new ComplementaryAnalyzer(dna),
        new GCAnalyzer(dna)
    };

    foreach (DNAAnalyzer analyzer in analyzers)
    {
        Console.WriteLine("\n" + analyzer.Analyze());
    }
}
else
{
    Console.WriteLine("Analiz dayandırıldı.");
}
