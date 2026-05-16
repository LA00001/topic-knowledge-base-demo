using Portfolio.Common;
using System.Text.RegularExpressions;

ITopicRepository repository = new InMemoryTopicRepository();
var input = args.Length > 0 ? string.Join(" ", args) : "101 102";
var ids = Regex.Matches(input, @"\d+").Select(x => int.Parse(x.Value)).Distinct().ToList();
if (ids.Count == 0) ids.AddRange(new[] { 101, 102 });

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Topic Knowledge Base Demo");
Console.WriteLine("=========================\n");

foreach (var id in ids)
{
    var topic = repository.GetById(id);
    Console.WriteLine($"{topic.Id} — {topic.Name}");
    Console.WriteLine($"Инструменты: {topic.Tools}\n");
}

Console.WriteLine("Всего тем в справочнике: " + repository.GetAll().Count);
