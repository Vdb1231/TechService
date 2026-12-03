using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComputerServiceExerciseOff.Models;

public class RepairOrder
{
    public int Id { get; set; }
    
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    
    [MaxLength(300)]
    public string ReportedProblem { get; set; } = null!;
    public DateTime CreatedOn { get; set; }
    public bool IsCompleted { get; set; }
    
    public ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
}