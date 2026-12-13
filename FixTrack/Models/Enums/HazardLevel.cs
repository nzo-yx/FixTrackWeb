
using System.ComponentModel.DataAnnotations;

namespace FixTrack.Models.Enums
{
    public enum HazardLevel
    {
        [Display(Name = "Inconvenience Only")]
        InconvenienceOnly = 1,

        [Display(Name = "Risk of Injury")]
        RiskOfInjury = 2,

        [Display(Name = "Near School or Hospital")]
        NearSchoolOrHospital = 3,

        [Display(Name = "Blocks the Road")]
        BlocksTheRoad = 4
    }
}
