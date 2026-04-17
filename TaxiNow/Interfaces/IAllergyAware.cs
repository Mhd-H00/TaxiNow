using System.Collections.Generic;
using TaxiNow.Enums;

namespace TaxiNow.Interfaces
{
    public interface IAllergyAware
    {
        List<AllergyType> GetAllergies();
        void AddAllergy(AllergyType allergy);
        bool HasAllergy(AllergyType allergy);
        bool HasAnyAllergy();
    }
}