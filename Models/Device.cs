using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComputerServiceExerciseOff.Models;

public class Device
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Brand { get; set; } = null!;

    [MaxLength(100)]
    public string Model { get; set; } = null!;

    [MaxLength(50)]
    public string? SerialNumber { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}