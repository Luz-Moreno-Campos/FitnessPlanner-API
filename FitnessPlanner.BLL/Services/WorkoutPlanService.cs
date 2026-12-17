using FitnessPlanner.BLL.DTOs.WorkoutPlans;
using FitnessPlanner.BLL.Mappings;
using FitnessPlanner.DAL.Repositories;
using FitnessPlanner.Models;

namespace FitnessPlanner.BLL.Services
{
    public class WorkoutPlanService
    {
        private readonly WorkoutPlanRepository _workoutPlanRepository;
        private readonly UserRepository _userRepository;
        private readonly ExerciseRepository _exerciseRepository;

        public WorkoutPlanService(
            WorkoutPlanRepository workoutPlanRepository,
            UserRepository userRepository,
            ExerciseRepository exerciseRepository)
        {
            _workoutPlanRepository = workoutPlanRepository;
            _userRepository = userRepository;
            _exerciseRepository = exerciseRepository;
        }

        public async Task<List<WorkoutPlanReadDto>> GetAllAsync(int pageNumber,int pageSize)
        {
            (pageNumber, pageSize) = Paging.Normalize(pageNumber, pageSize);

            var workoutPlans = await _workoutPlanRepository.GetAllAsync(pageNumber, pageSize);

            return workoutPlans.ToDtoList();
        }

        public async Task<WorkoutPlanReadDto> GetByIdAsync(int id)
        {
            var workoutPlan = await _workoutPlanRepository.GetByIdAsync(id);

            if (workoutPlan == null)
            {
                throw new KeyNotFoundException($"Workout plan with ID {id} was not found.");
            }

            return workoutPlan.ToDto();
        }

        public async Task<WorkoutPlanReadDto> CreateAsync(WorkoutPlanCreateDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.UserId);

            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {dto.UserId} was not found.");
            }

            var workoutPlan = dto.ToEntity();

            await _workoutPlanRepository.AddAsync(workoutPlan);

            return workoutPlan.ToDto();
        }

        public async Task<WorkoutPlanReadDto> UpdateAsync(int id,WorkoutPlanUpdateDto dto)
        {
            var workoutPlan = await _workoutPlanRepository.GetByIdAsync(id);

            if (workoutPlan == null)
            {
                throw new KeyNotFoundException($"Workout plan with ID {id} was not found.");
            }

            workoutPlan.UpdateFromDto(dto);

            await _workoutPlanRepository.UpdateAsync();

            return workoutPlan.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var workoutPlan = await _workoutPlanRepository.GetByIdAsync(id);

            if (workoutPlan == null)
            {
                throw new KeyNotFoundException($"Workout plan with ID {id} was not found.");
            }

            await _workoutPlanRepository.DeleteAsync(workoutPlan);
        }

        public async Task<WorkoutExerciseReadDto> AddExerciseAsync(
            int workoutPlanId,
            WorkoutExerciseCreateDto dto)
        {
            var workoutPlan = await GetPlanOrThrowAsync(workoutPlanId);

            var exercise = await _exerciseRepository.GetByIdAsync(dto.ExerciseId);

            if (exercise == null)
            {
                throw new KeyNotFoundException($"Exercise with ID {dto.ExerciseId} was not found.");
            }

            if (workoutPlan.WorkoutExercises.Any(we => we.ExerciseId == dto.ExerciseId))
            {
                throw new InvalidOperationException(
                    $"Exercise with ID {dto.ExerciseId} is already in workout plan {workoutPlanId}.");
            }

            var workoutExercise = new WorkoutExercise
            {
                ExerciseId = exercise.ExerciseId,
                Exercise = exercise,
                Sets = dto.Sets,
                Reps = dto.Reps,
                WeightKg = dto.WeightKg,
                RestSeconds = dto.RestSeconds
            };

            workoutPlan.WorkoutExercises.Add(workoutExercise);

            await _workoutPlanRepository.UpdateAsync();

            return workoutExercise.ToDto();
        }

        public async Task<WorkoutExerciseReadDto> UpdateExerciseAsync(
            int workoutPlanId,
            int exerciseId,
            WorkoutExerciseUpdateDto dto)
        {
            var workoutPlan = await GetPlanOrThrowAsync(workoutPlanId);

            var workoutExercise = FindPlanExerciseOrThrow(workoutPlan, exerciseId);

            workoutExercise.UpdateFromDto(dto);

            await _workoutPlanRepository.UpdateAsync();

            return workoutExercise.ToDto();
        }

        public async Task RemoveExerciseAsync(int workoutPlanId, int exerciseId)
        {
            var workoutPlan = await GetPlanOrThrowAsync(workoutPlanId);

            var workoutExercise = FindPlanExerciseOrThrow(workoutPlan, exerciseId);

            workoutPlan.WorkoutExercises.Remove(workoutExercise);

            await _workoutPlanRepository.UpdateAsync();
        }

        private async Task<WorkoutPlan> GetPlanOrThrowAsync(int id)
        {
            var workoutPlan = await _workoutPlanRepository.GetByIdAsync(id);

            if (workoutPlan == null)
            {
                throw new KeyNotFoundException($"Workout plan with ID {id} was not found.");
            }

            return workoutPlan;
        }

        private static WorkoutExercise FindPlanExerciseOrThrow(WorkoutPlan workoutPlan, int exerciseId)
        {
            var workoutExercise = workoutPlan.WorkoutExercises
                .FirstOrDefault(we => we.ExerciseId == exerciseId);

            if (workoutExercise == null)
            {
                throw new KeyNotFoundException(
                    $"Exercise with ID {exerciseId} is not in workout plan {workoutPlan.WorkoutPlanId}.");
            }

            return workoutExercise;
        }
    }
}
 