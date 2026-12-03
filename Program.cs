using ComputerServiceExerciseOff.Data;
using ComputerServiceExerciseOff.Models;

var db = new TechServiceDbContext();

if (!db.Customers.Any())
{
    var customers = new List<Customer>
    {
        new Customer
        {
            Name = "Иван Петров",
            Phone = "0898898898",
        },
        new Customer
        {
            Name = "Мария Георгиева",
            Phone = null,
        },
        new Customer
        {
            Name = "Николай Димитров",
            Phone = null,
        },
    };

    var devices = new List<Device>
    {
        new Device
        {
            Brand = "Lenovo",
            Model = "ThinkPad T480",
            SerialNumber = "LT480-001",
            Customer = customers[0],
        },
        new Device
        {
            Brand = "Dell",
            Model = "OptiPlex 7070",
            SerialNumber = "DO7070-002",
            Customer = customers[0],
        },
        new Device
        {
            Brand = "HP",
            Model = "Pavilion 15",
            SerialNumber = "HP15-003",
            Customer = customers[1],
        },
        new Device
        {
            Brand = "Asus",
            Model = "VivoBook 15",
            SerialNumber = "AV15-004",
            Customer = customers[1],
        },
        new Device
        {
            Brand = "Acer",
            Model = "Aspire 5",
            SerialNumber = null,
            Customer = customers[2],
        },
    };

    var repairOrders = new List<RepairOrder>
    {
        new RepairOrder
        {
            Device = devices[0],
            ReportedProblem = "Прегрява и се изключва при натоварване.",
            CreatedOn = new DateTime(2026, 11, 2),
            IsCompleted = true,
        },
        new RepairOrder
        {
            Device = devices[0],
            ReportedProblem = "Вентилаторът издава силен шум.",
            CreatedOn = new DateTime(2026, 11, 20),
            IsCompleted = false,
        },
        new RepairOrder
        {
            Device = devices[1],
            ReportedProblem = "Операционната система не стартира.",
            CreatedOn = new DateTime(2026, 11, 5),
            IsCompleted = true,
        },
        new RepairOrder
        {
            Device = devices[2],
            ReportedProblem = "Появява се син екран при работа.",
            CreatedOn = new DateTime(2026, 11, 23),
            IsCompleted = false,
        },
        new RepairOrder
        {
            Device = devices[3],
            ReportedProblem = "Батерията не се зарежда.",
            CreatedOn = new DateTime(2026, 11, 25),
            IsCompleted = false,
        },
        new RepairOrder
        {
            Device = devices[4],
            ReportedProblem = "Устройството работи много бавно.",
            CreatedOn = new DateTime(2026, 11, 10),
            IsCompleted = true,
        },
    };

    var repairTasks = new List<RepairTask>
    {
        new RepairTask
        {
            RepairOrder = repairOrders[0],
            Description = "Почистване на охлаждането",
            Price = 40.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[0],
            Description = "Смяна на термопаста",
            Price = 25.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[1],
            Description = "Диагностика на вентилатора",
            Price = 30.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[1],
            Description = "Смяна на вентилатор",
            Price = 70.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[2],
            Description = "Преинсталация на операционната система",
            Price = 60.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[2],
            Description = "Инсталиране на драйвери",
            Price = 20.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[3],
            Description = "Диагностика на хардуера",
            Price = 25.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[3],
            Description = "Тест на оперативната памет",
            Price = 15.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[4],
            Description = "Ремонт на буксата за зареждане",
            Price = 80.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[4],
            Description = "Почистване на платката",
            Price = 30.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[5],
            Description = "Смяна на SSD",
            Price = 50.00m,
        },
        new RepairTask
        {
            RepairOrder = repairOrders[5],
            Description = "Клониране на данните",
            Price = 40.00m,
        }
    };

db.Customers.AddRange(customers);
db.Devices.AddRange(devices);
db.RepairOrders.AddRange(repairOrders);
db.RepairTasks.AddRange(repairTasks);

db.SaveChanges();

Console.WriteLine("Данните са топ.");
}


var spravka = db.Customers.Select(c => new
{
    c.Name,
    c.Phone,
    Devices = c.Devices.Select(d => new
    {
        d.Model,
        d.Brand
    }).ToList()
}).ToList();

Console.WriteLine("Клиенти и устройства");

foreach (var klient in spravka)
{
    Console.WriteLine(klient.Name);

    foreach (var ustroistvo in klient.Devices)
    {
        Console.WriteLine($"  {ustroistvo.Brand} {ustroistvo.Model}");
    }
}

var pendingOrders = db.RepairOrders
    .Where(order => !order.IsCompleted)
    .OrderBy(order => order.CreatedOn)
    .Select(order => new
    {
        CustomerName = order.Device.Customer.Name,
        order.Device.Brand,
        order.Device.Model,
        order.ReportedProblem,
        order.CreatedOn
    })
    .ToList();

Console.WriteLine("\nНезавършени заявки");

foreach (var order in pendingOrders)
{
    Console.WriteLine(
        $"{order.CustomerName} | {order.Brand} {order.Model} | {order.ReportedProblem} | {order.CreatedOn:dd.MM.yyyy}");
}

Console.WriteLine("\nДейности и обща цена по заявка");

var ordersWithTasks = db.RepairOrders
    .OrderBy(order => order.Id)
    .Select(order => new
    {
        order.Id,
        order.ReportedProblem,
        Tasks = order.RepairTasks
            .OrderBy(task => task.Id)
            .Select(task => new { task.Description, task.Price })
            .ToList()
    })
    .ToList();

foreach (var order in ordersWithTasks)
{
    Console.WriteLine($"Заявка {order.Id} — {order.ReportedProblem}");

    foreach (var task in order.Tasks)
    {
        Console.WriteLine($"  {task.Description} — {task.Price:F2}");
    }

    decimal total = order.Tasks.Sum(task => task.Price);
    Console.WriteLine($"  Общо — {total:F2}");
}

Console.WriteLine("\nИстория на Lenovo ThinkPad T480 (LT480-001)");

var history = db.RepairOrders
    .Where(order => order.Device.Brand == "Lenovo"
        && order.Device.Model == "ThinkPad T480"
        && order.Device.SerialNumber == "LT480-001")
    .OrderBy(order => order.CreatedOn)
    .Select(order => new { order.CreatedOn, order.ReportedProblem, order.IsCompleted })
    .ToList();

foreach (var order in history)
{
    string status = order.IsCompleted ? "завършена" : "незавършена";
    Console.WriteLine($"{order.CreatedOn:dd.MM.yyyy} | {status} | {order.ReportedProblem}");
}
