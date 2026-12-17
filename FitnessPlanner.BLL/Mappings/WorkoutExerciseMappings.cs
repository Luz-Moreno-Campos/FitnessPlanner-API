using FitnessPlanner.BLL.DTOs.WorkoutPlans;
using FitnessPlanner.Models;

namespace FitnessPlanner.BLL.Mappings
{
    public static class WorkoutExerciseMappings
    {
        public static WorkoutExerciseReadDto ToDto(this WorkoutExercise workoutExercise)
        {
            return new WorkoutExerciseReadDto
            {
                WorkoutExerciseId = workoutExercise.WorkoutExerciseId,
                ExerciseId = workoutExercise.ExerciseId,
                ExerciseName = workoutExercise.Exercise.Name,
                Sets = workoutExercise.Sets,
                Reps = workoutExercise.Reps,
                WeightKg = workoutExercise.WeightKg,
                RestSeconds = workoutExercise.RestSeconds
            };
        }

        public static void UpdateFromDto(this WorkoutExercise workoutExercise, WorkoutExerciseUpdateDto dto)
        {
            workoutExercise.Sets = dto.Sets;
            workoutExercise.Reps = dto.Reps;
            workoutExercise.WeightKg = dto.WeightKg;
            workoutExercise.RestSeconds = dto.RestSeconds;
        }
    }
}
