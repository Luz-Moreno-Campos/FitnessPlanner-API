using System.ComponentModel.DataAnnotations;

namespace FitnessPlanner.BLL.DTOs.Exercises
{
    public class ExerciseUpdateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Equipment { get; set; } = string.Empty;

        /// <summary>
        /// Ids of the muscle groups the exercise targets.
        /// Omit it to keep the current muscle groups; send an empty list to remove them.
        /// </summary>
        public List<int>? MuscleGroupIds { get; set; }
    }
}
