using CSharpPracticum.Common;
using System.Text.Json;
namespace CSharpPracticum.Tasks.Level3;
/// <summary>Управляет Todo List и сохраняет данные в JSON.</summary>
public sealed class Task44_TodoJson : ITask
{
    private sealed class TaskItem { public int Id { get; set; } public string Title { get; set; } = ""; public bool IsDone { get; set; } }
    private sealed class TaskRepository(string path)
    {
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
        public List<TaskItem> Load() { if(!File.Exists(path)) return []; try { return JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(path),_options) ?? []; } catch(JsonException ex) { Console.WriteLine($"JSON повреждён: {ex.Message}"); return []; } }
        public void Save(List<TaskItem> items) => File.WriteAllText(path,JsonSerializer.Serialize(items,_options));
    }
    private sealed class TaskService(TaskRepository repository)
    {
        private List<TaskItem> _items = repository.Load();
        public IReadOnlyList<TaskItem> All => _items;
        public void Add(string title) { _items.Add(new TaskItem { Id=_items.Count==0?1:_items.Max(x=>x.Id)+1, Title=title }); repository.Save(_items); }
        public bool MarkDone(int id) { TaskItem? item=_items.FirstOrDefault(x=>x.Id==id); if(item is null) return false; item.IsDone=true; repository.Save(_items); return true; }
        public bool Remove(int id) { TaskItem? item=_items.FirstOrDefault(x=>x.Id==id); if(item is null) return false; _items.Remove(item); repository.Save(_items); return true; }
    }
    /// <summary>Название задания.</summary>
    public string Title => "Todo List с JSON";
    /// <summary>Описание задания.</summary>
    public string Description => "Добавлять, выводить, отмечать и удалять задачи с сохранением в tasks.json.";
    /// <summary>Требования задания.</summary>
    public string[] Requirements => ["Разделить модель, репозиторий и сервис.", "Обрабатывать ввод и отсутствующий JSON-файл."];
    /// <summary>Запускает интерактивное меню списка задач.</summary>
    public void Run()
    {
        TaskRepository repo=new(Path.Combine(Environment.CurrentDirectory,"tasks.json")); TaskService service=new(repo);
        while(true) { Console.WriteLine("\n1. Все задачи  2. Добавить  3. Выполнить  4. Удалить  0. Выход"); Console.Write("Действие: "); string choice=Console.ReadLine()??"";
            if(choice=="0") return;
            if(choice=="1") { if(service.All.Count==0) Console.WriteLine("Список пуст."); foreach(TaskItem item in service.All) Console.WriteLine($"{item.Id}. [{(item.IsDone?"x":" ")}] {item.Title}"); }
            else if(choice=="2") { Console.Write("Название: "); string title=Console.ReadLine()?.Trim()??""; if(title.Length==0) Console.WriteLine("Название не может быть пустым."); else service.Add(title); }
            else if(choice is "3" or "4") { Console.Write("Id: "); if(!int.TryParse(Console.ReadLine(),out int id)) { Console.WriteLine("Нужен целый Id."); continue; } bool changed=choice=="3"?service.MarkDone(id):service.Remove(id); Console.WriteLine(changed?"Сохранено.":"Задача не найдена."); }
            else Console.WriteLine("Неизвестное действие.");
        }
    }
}
