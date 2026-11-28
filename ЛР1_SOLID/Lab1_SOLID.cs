using System;

namespace DataImport
{
    // Внутрішня модель даних
    public class Transaction
    {
        public string Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public override string ToString() => $"{Id}: {Amount} грн ({Date:d})";
    }

    public class ImportResult
    {
        public int Total { get; set; }
        public int Valid { get; set; }
        public int Invalid { get; set; }
    }
}

using System.Collections.Generic;

namespace DataImport
{
    // S: кожен інтерфейс має одну відповідальність
    public interface IDataReader            // читання вмісту джерела
    { string Read(); }

    public interface ITransactionParser     // розбір тексту у список моделей
    { List<Transaction> Parse(string content); }

    public interface ITransactionValidator  // перевірка коректності
    { bool IsValid(Transaction t); }

    public interface ITransactionRepository  // збереження
    { void Save(Transaction t); }

    // I: інтерфейси звітності розділені
    public interface IProgressReporter
    { void ReportProgress(int percentage); }

    public interface IImportSummaryWriter
    { void WriteSummary(ImportResult result); }
}

using System;
using System.Collections.Generic;
using System.Globalization;

namespace DataImport
{
    // L: обидва читачі взаємозамінні
    public class FileReader : IDataReader
    {
        private readonly string _content;
        public FileReader(string content) { _content = content; }
        public string Read() => _content;
    }

    public class NetworkStreamReader : IDataReader
    {
        private readonly string _content;
        public NetworkStreamReader(string content) { _content = content; }
        public string Read() => _content;
    }

    // O: нові формати додаються новими класами без зміни пайплайну
    public class CsvTransactionParser : ITransactionParser
    {
        public List<Transaction> Parse(string content)
        {
            var list = new List<Transaction>();
            foreach (var line in content.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                list.Add(new Transaction {
                    Id = p[0],
                    Amount = decimal.Parse(p[1], CultureInfo.InvariantCulture),
                    Date = DateTime.Parse(p[2])
                });
            }
            return list;
        }
    }

    public class JsonTransactionParser : ITransactionParser
    {
        // спрощений розбір для навчального прикладу
        public List<Transaction> Parse(string content)
        {
            var list = new List<Transaction>();
            // ... аналогічний розбір JSON ...
            return list;
        }
    }

    public class TransactionValidator : ITransactionValidator
    {
        public bool IsValid(Transaction t) => t != null && t.Amount > 0;
    }

    public class ConsoleRepository : ITransactionRepository
    {
        public void Save(Transaction t) => Console.WriteLine("  збережено: " + t);
    }

    public class ConsoleProgressReporter : IProgressReporter
    {
        public void ReportProgress(int percentage) =>
            Console.WriteLine($"  прогрес: {percentage}%");
    }

    public class ConsoleSummaryWriter : IImportSummaryWriter
    {
        public void WriteSummary(ImportResult r) =>
            Console.WriteLine($"Разом: {r.Total}, валідних: {r.Valid}, невалідних: {r.Invalid}");
    }
}

using System;
using System.Collections.Generic;

namespace DataImport
{
    // D: оркестратор залежить тільки від абстракцій (через конструктор)
    public class ImportProcessor
    {
        private readonly IDataReader _reader;
        private readonly ITransactionParser _parser;
        private readonly ITransactionValidator _validator;
        private readonly ITransactionRepository _repository;
        private readonly IProgressReporter _progress;

        public ImportProcessor(IDataReader reader, ITransactionParser parser,
            ITransactionValidator validator, ITransactionRepository repository,
            IProgressReporter progress)
        {
            _reader = reader;
            _parser = parser;
            _validator = validator;
            _repository = repository;
            _progress = progress;
        }

        public ImportResult Process()
        {
            var content = _reader.Read();
            var items = _parser.Parse(content);
            var result = new ImportResult { Total = items.Count };
            int done = 0;
            foreach (var t in items)
            {
                if (_validator.IsValid(t)) { _repository.Save(t); result.Valid++; }
                else result.Invalid++;
                done++;
                _progress.ReportProgress(done * 100 / items.Count);
            }
            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            string csv = "T1;100;2026-01-10\nT2;-5;2026-01-11\nT3;250;2026-01-12";

            // всі залежності передаються ззовні, без new всередині процесора
            var processor = new ImportProcessor(
                new FileReader(csv),
                new CsvTransactionParser(),
                new TransactionValidator(),
                new ConsoleRepository(),
                new ConsoleProgressReporter());

            ImportResult result = processor.Process();
            new ConsoleSummaryWriter().WriteSummary(result);
        }
    }
}