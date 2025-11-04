using Microsoft.CodeAnalysis.CSharp.Syntax;

using VeryGenericSite.Services.AddresServices.CountryCodes.CountryCodeValidation.Interfaces;
using VeryGenericSite.Services.AddresServices.CountryCodes.Interfaces;

namespace VeryGenericSite.Services.AddresServices.CountryCodes
{
    public class AlphaCodeFactory : IAlphaCodeFactory
    {
        ICountryCodeValidator _Validator;
        IDefaultInitializer<IAlphaCountryCode> _DefaultInit;

        public IAlphaCountryCode Create(string country)
        {
            return new IsoAlphaCodes(
                _Validator.isValidCountry(country),
                (IAlphaCountryCodeDefault)_DefaultInit);

        }
        public AlphaCodeFactory(
            ICountryCodeValidator validator,
            IDefaultInitializer<IAlphaCountryCode> defaultInitializer)
        {
            _Validator = validator;
            _DefaultInit = defaultInitializer;

        }
    }
}
