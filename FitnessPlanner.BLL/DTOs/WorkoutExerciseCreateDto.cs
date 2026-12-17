using System.ComponentModel.DataAnnotations;

namespace FitnessPlanner.BLL.DTOs.WorkoutPlans
{
    public class WorkoutExerciseCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ExerciseId { get; set; }

        [Range(1, 100)]
        public int Sets { get; set; }

        [Range(1, 1000)]
        public int Reps { get; set; }

        [Range(0, 1000)]
        public decimal WeightKg { get; set; }

        [Range(0, 3600)]
        public int RestSeconds { get; set; }
    }
}
