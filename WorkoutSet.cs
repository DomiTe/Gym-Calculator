using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace code
{
    public class WorkoutSet
    {
        public double Weight {get;set;}
        public int Reps {get; set;}
        public double Percentage{ get; set;}
        public bool IsAmrap{get;set;}

        public override string ToString()
        {
            string plus = IsAmrap ? "+" : "";
            return $"{Percentage*100}%: {Weight}kg x {Reps}{plus}";
        }
    }
    public enum LiftType
    {
        Squat,
        BenchPress,
        Deadlift,
        OverheadPress
    }
}