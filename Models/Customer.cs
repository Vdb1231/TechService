using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComputerServiceExerciseOff.Models;

public class Customer
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(20)]
    public string? Phone { get; set; }

    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
