using System.ComponentModel.DataAnnotations;

namespace BackendWizardsStage1.Models
{
    public class Profile
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;
        public double Gender_Probability { get; set; }
        public int Sample_Size { get; set; }

        public int Age { get; set; }
        public string Age_Group { get; set; } = string.Empty;

        public string Country_Id { get; set; } = string.Empty;
        public double Country_Probability { get; set; }

        public DateTime Created_At { get; set; }
    }
}