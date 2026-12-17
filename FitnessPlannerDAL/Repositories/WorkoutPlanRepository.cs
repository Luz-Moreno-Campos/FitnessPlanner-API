using FitnessPlanner.DAL.Context;
using FitnessPlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlanner.DAL.Repositories
{
    public class WorkoutPlanRepository
    {
        private readonly FitnessPlannerDbContext _context;

        public WorkoutPlanRepository(FitnessPlannerDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkoutPlan>> GetAllAsync(int pageNumber, int pageSize)
        {
            return await _context.WorkoutPlans
                .Include(wp => wp.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                .OrderBy(wp => wp.WorkoutPlanId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<WorkoutPlan?> GetByIdAsync(int id)
        {
            return await _context.WorkoutPlans
                .Include(wp => wp.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                .FirstOrDefaultAsync(wp => wp.WorkoutPlanId == id);
        }

        public async Task AddAsync(WorkoutPlan workoutPlan)
        {
            await _context.WorkoutPlans.AddAsync(workoutPlan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(WorkoutPlan workoutPlan)
        {
            _context.WorkoutPlans.Remove(workoutPlan);
            await _context.SaveChangesAsync();
        }
    }
}