using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using code;

public class WeeklyPlan
{
    public int WeekNumber {get; set;}
    public List<WorkoutSet> BenchSets {get; set;} = new List<WorkoutSet>();
    public List<WorkoutSet> OverheadSets {get; set;} = new List<WorkoutSet>();
    public List<WorkoutSet> DeadliftSets {get; set;} = new List<WorkoutSet>();            
    public List<WorkoutSet> SquatSets {get; set;} = new List<WorkoutSet>();
}
