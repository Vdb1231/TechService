using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ComputerServiceExerciseOff.Models;

public class RepairTask
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }
    public RepairOrder RepairOrder { get; set; } = null!;

    [MaxLength(100)]
    public string Description { get; set; } = null!;

    [Precision(10, 2)]
    public decimal Price { get; set; }
}