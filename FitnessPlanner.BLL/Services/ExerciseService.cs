using FitnessPlanner.BLL.DTOs.Exercises;
using FitnessPlanner.BLL.Mappings;
using FitnessPlanner.DAL.Repositories;
using FitnessPlanner.Models;

namespace FitnessPlanner.BLL.Services
{
    public class ExerciseService
    {
        private readonly ExerciseRepository _exerciseRepository;
        private readonly MuscleGroupRepository _muscleGroupRepository;

        public ExerciseService(
            ExerciseRepository exerciseRepository,
            MuscleGroupRepository muscleGroupRepository)
        {
            _exerciseRepository = exerciseRepository;
            _muscleGroupRepository = muscleGroupRepository;
        }

        public async Task<List<ExerciseReadDto>> GetAllAsync(int pageNumber, int pageSize)
        {
            (pageNumber, pageSize) = Paging.Normalize(pageNumber, pageSize);

            var exercises = await _exerciseRepository.GetAllAsync(pageNumber, pageSize);

            return exercises.ToDtoList();
        }

        public async Task<ExerciseReadDto> GetByIdAsync(int id)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(id);

            if (exercise == null)
            {
                throw new KeyNotFoundException(
                    $"Exercise with ID {id} was not found.");
            }

            return exercise.ToDto();
        }

        public async Task<ExerciseReadDto> CreateAsync(ExerciseCreateDto dto)
        {
            var existingExercise = await _exerciseRepository.GetByNameAsync(dto.Name);

            if (existingExercise != null)
            {
                throw new InvalidOperationException($"Exercise with name {dto.Name} already exists.");
            }

            var exercise = dto.ToEntity();

            foreach (var muscleGroup in await GetMuscleGroupsAsync(dto.MuscleGroupIds))
            {
                exercise.MuscleGroups.Add(muscleGroup);
            }

            await _exerciseRepository.AddAsync(exercise);

            return exercise.ToDto();
        }

        public async Task<ExerciseReadDto> UpdateAsync(int id, ExerciseUpdateDto dto)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(id);

            if (exercise == null)
            {
                throw new KeyNotFoundException($"Exercise with ID {id} was not found.");
            }

            var sameName = await _exerciseRepository.GetByNameAsync(dto.Name);

            if (sameName != null && sameName.ExerciseId != id)
            {
                throw new InvalidOperationException($"Exercise with name {dto.Name} already exists.");
            }

            exercise.UpdateFromDto(dto);

            // null means "keep the current muscle groups"
            if (dto.MuscleGroupIds != null)
            {
                exercise.MuscleGroups.Clear();

                foreach (var muscleGroup in await GetMuscleGroupsAsync(dto.MuscleGroupIds))
                {
                    exercise.MuscleGroups.Add(muscleGroup);
                }
            }

            await _exerciseRepository.UpdateAsync();

            return exercise.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(id);

            if (exercise == null)
            {
                throw new KeyNotFoundException($"Exercise with ID {id} was not found.");
            }

            await _exerciseRepository.DeleteAsync(exercise);
        }

        public async Task<List<ExerciseReadDto>> SearchAsync(
            string? muscleGroup,
            string? equipment,
            int pageNumber,
            int pageSize)
        {
            (pageNumber, pageSize) = Paging.Normalize(pageNumber, pageSize);

            var exercises = await _exerciseRepository
                .SearchAsync(
                    muscleGroup,
                    equipment,
                    pageNumber,
                    pageSize);

            return exercises.ToDtoList();
        }

        private async Task<List<MuscleGroup>> GetMuscleGroupsAsync(List<int>? muscleGroupIds)
        {
            if (muscleGroupIds == null || muscleGroupIds.Count == 0)
            {
                return new List<MuscleGroup>();
            }

            var distinctIds = muscleGroupIds.Distinct().ToList();

            var muscleGroups = await _muscleGroupRepository.GetByIdsAsync(distinctIds);

            var missingIds = distinctIds
                .Except(muscleGroups.Select(mg => mg.MuscleGroupId))
                .ToList();

            if (missingIds.Count > 0)
            {
                throw new KeyNotFoundException(
                    $"Muscle group(s) not found: {string.Join(", ", missingIds)}.");
            }

            return muscleGroups;
        }
    }
}
