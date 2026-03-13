using System.Text;
using System.Xml.Linq;

namespace ExtractingCounterpartyExIDFromFile;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;

            string projectRoot = FindProjectRoot();
            string inputFolder = Path.Combine(projectRoot, "InputFile");
            string outputFolder = Path.Combine(projectRoot, "OutputFile");
            string outputPath = Path.Combine(outputFolder, "counterparty_external_ids.txt");

            Console.WriteLine($"Путь проекта: {projectRoot}");
            Console.WriteLine($"Папка входа: {inputFolder}");
            Console.WriteLine($"Папка выхода: {outputFolder}");
            Console.WriteLine();

            if (!Directory.Exists(inputFolder))
            {
                Console.WriteLine("Ошибка: папка InputFile не найдена.");
                return;
            }

            string[] xmlFiles = Directory.GetFiles(inputFolder, "*.xml", SearchOption.TopDirectoryOnly);

            if (xmlFiles.Length == 0)
            {
                Console.WriteLine("Ошибка: в папке InputFile нет xml-файлов.");
                return;
            }

            var ids = new List<string>();

            foreach (string file in xmlFiles)
            {
                try
                {
                    XDocument doc = XDocument.Load(file);

                    var values = doc
                        .Descendants()
                        .Where(x => x.Name.LocalName == "CounterpartyExternalId")
                        .Select(x => (x.Value ?? string.Empty).Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x));

                    ids.AddRange(values);

                    Console.WriteLine($"Обработан файл: {Path.GetFileName(file)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при чтении файла {Path.GetFileName(file)}:");
                    Console.WriteLine(ex.Message);
                }
            }

            var uniqueIds = ids
                .Distinct()
                .ToList();

            Directory.CreateDirectory(outputFolder);

            string result = string.Join(", ", uniqueIds);
            File.WriteAllText(outputPath, result, Encoding.UTF8);

            Console.WriteLine();
            Console.WriteLine("Готово.");
            Console.WriteLine($"Всего найдено: {ids.Count}");
            Console.WriteLine($"Уникальных значений: {uniqueIds.Count}");
            Console.WriteLine("Результат сохранён в:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Произошла ошибка:");
            Console.WriteLine(ex.ToString());
        }
    }

    static string FindProjectRoot()
    {
        string current = Directory.GetCurrentDirectory();

        while (!string.IsNullOrEmpty(current))
        {
            string csprojPath = Path.Combine(current, "ExtractingCounterpartyExIDFromFile.csproj");
            string inputDir = Path.Combine(current, "InputFile");
            string outputDir = Path.Combine(current, "OutputFile");

            if (File.Exists(csprojPath) || (Directory.Exists(inputDir) && Directory.Exists(outputDir)))
                return current;

            DirectoryInfo? parent = Directory.GetParent(current);
            if (parent == null)
                break;

            current = parent.FullName;
        }

        throw new DirectoryNotFoundException("Не удалось найти корень проекта.");
    }
}