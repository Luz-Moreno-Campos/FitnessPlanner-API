namespace FitnessPlanner.BLL.DTOs.WorkoutPlans
{
    public class WorkoutExerciseReadDto
    {
        public int WorkoutExerciseId { get; set; }

        public int ExerciseId { get; set; }

        public string ExerciseName { get; set; } = string.Empty;

        public int Sets { get; set; }

        public int Reps { get; set; }

        public decimal WeightKg { get; set; }

        public int RestSeconds { get; set; }
    }
}
