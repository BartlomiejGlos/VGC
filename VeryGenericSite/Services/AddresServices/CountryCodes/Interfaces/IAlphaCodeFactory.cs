using System.Reflection.Metadata.Ecma335;

using VeryGenericSite.Services.AddresServices.CountryCodes.CountryCodeValidation.Interfaces;

namespace VeryGenericSite.Services.AddresServices.CountryCodes.Interfaces
{
    public interface IAlphaCodeFactory
    {
         IAlphaCountryCode Create(string country);
    }
}
