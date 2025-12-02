using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using code;

public class WendlerCalculator
    {
        
        private double RoundToGymPlates(double rawWeight)
        {

            return Math.Round(rawWeight / 2.5) * 2.5;
        }
        private WorkoutSet CreateSet(double trainingMax, double percent, int reps, bool isAmrap)
        {
            return new WorkoutSet
            {
                Percentage = percent,
                Reps = reps,
                Weight = RoundToGymPlates(trainingMax * percent),
                IsAmrap = isAmrap
            };
        }
        
        public List<WorkoutSet> CalculateWeight(double weight, int weekNumber)
        {
            double trainingMax = weight * 0.9;
            List<WorkoutSet> sets = new List<WorkoutSet>();

            if(weekNumber == 1)
            {
                sets.Add(CreateSet(trainingMax, 0.65, 5, false));
                sets.Add(CreateSet(trainingMax, 0.75, 5, false));
                sets.Add(CreateSet(trainingMax, 0.85, 5, true));
            }
            else if (weekNumber == 2)
            {
                sets.Add(CreateSet(trainingMax, 0.70, 3, false));
                sets.Add(CreateSet(trainingMax, 0.80, 3, false));
                sets.Add(CreateSet(trainingMax, 0.90, 3, true));
            }
            else if (weekNumber == 3)
            {
                sets.Add(CreateSet(trainingMax, 0.75, 5, false));
                sets.Add(CreateSet(trainingMax, 0.85, 3, false));
                sets.Add(CreateSet(trainingMax, 0.95, 1, true));
            }
            return sets;
        }
    }