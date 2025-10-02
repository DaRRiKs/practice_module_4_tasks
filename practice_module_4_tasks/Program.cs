using System;

public abstract class Document
{
    public abstract void Open();
}

public class Report : Document
{
    public override void Open() => Console.WriteLine("Открыт документ: Report");
}

public class Resume : Document
{
    public override void Open() => Console.WriteLine("Открыт документ: Resume");
}

public class Letter : Document
{
    public override void Open() => Console.WriteLine("Открыт документ: Letter");
}

public class Invoice : Document
{
    public override void Open() => Console.WriteLine("Открыт документ: Invoice");
}

public abstract class DocumentCreator
{
    public abstract Document CreateDocument();
}

public class ReportCreator : DocumentCreator
{
    public override Document CreateDocument() => new Report();
}

public class ResumeCreator : DocumentCreator
{
    public override Document CreateDocument() => new Resume();
}

public class LetterCreator : DocumentCreator
{
    public override Document CreateDocument() => new Letter();
}

public class InvoiceCreator : DocumentCreator
{
    public override Document CreateDocument() => new Invoice();
}

public static class Program
{
    public static void Main()
    {
        UseCreator(new ReportCreator());
        UseCreator(new ResumeCreator());
        UseCreator(new LetterCreator());
        UseCreator(new InvoiceCreator());

        Console.Write("\nВведите тип документа (report/resume/letter/invoice): ");
        var kind = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        DocumentCreator creator = kind switch
        {
            "report" => new ReportCreator(),
            "resume" => new ResumeCreator(),
            "letter" => new LetterCreator(),
            "invoice" => new InvoiceCreator(),
            _ => throw new ArgumentException("Неизвестный тип документа")
        };

        UseCreator(creator);
    }

    private static void UseCreator(DocumentCreator creator)
    {
        Document doc = creator.CreateDocument();
        doc.Open();
    }
}