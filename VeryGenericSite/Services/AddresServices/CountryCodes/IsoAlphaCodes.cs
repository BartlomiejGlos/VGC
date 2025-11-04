using Microsoft.CodeAnalysis.Elfie.Model.Strings;

using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Text.Json.Serialization;
using System.Reflection;

using VeryGenericSite.Services.AddresServices.CountryCodes.CountryCodeValidation.Interfaces;
using VeryGenericSite.Services.AddresServices.CountryCodes.Interfaces;
using Microsoft.CodeAnalysis.Operations;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Writers;
using Microsoft.CodeAnalysis;
using VeryGenericSite.Configuration;
using VeryGenericSite.Configuration.Defaults;
using VeryGenericSite.Configuration.Defaults.Validations;
using VeryGenericSite.Configuration.Defaults.Validations.CountryCodeValidations;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;


namespace VeryGenericSite.Services.AddresServices.CountryCodes
{
    [Serializable]
    //this whole thing has to be tokenized cmon...
    //the datastructure should only hold a number refering to some array to resolve all the other data
    public class IsoAlphaCodes : IAlphaCountryCode
    {
        IAlphaCountryCodeDefault AlphaDefault;
        private string _countryName;
        public string Country {
            get
            {
                return _countryName;
            }
            init
            {
                if(this is not null && _countryName is null)
                {
                    _countryName = value;
                }
            }
        }
        private char[] Alpha2 { get; init; }
        private char[] Alpha3 { get; init; }
        private int Alphanumeric { get; init; }
        public string GetAlpha2Code()
        {
            return Alpha2.ToString()!;
        }
        public string GetAlpha3Code()
        {
            return Alpha3.ToString()!;
        }
        public int GetAlphaNumeric()
        {
            return Alphanumeric!;
        }
        KeyValuePair<string, IAlphaCountryCode> IAlphaCountryCode.GetAlphaNumericPair()
        {
            return new KeyValuePair<string, IAlphaCountryCode>(Country, this);
        }
        public IsoAlphaCodes(
            KeyValuePair<string, IAlphaCountryCode>? countrycode,
            // if something errors out it's User Error.
            // Default initializer should be preffered country of customer.
            // Meaning all customers will default to this if nothing else is specified.
            // infering that the defaultinitialzer refers to config fetched values...
            //  "was this ever the problem this was supposed to solve?" 
            //          me thinks i gots lost in my own sauce over here.
            IAlphaCountryCodeDefault def)
        {
            if (countrycode is not null)
            {
                Alphanumeric = countrycode.Value.Value.GetAlphaNumeric();
                Alpha2 = countrycode.Value.Value.GetAlpha2Code().ToCharArray();
                Alpha3 = countrycode.Value.Value.GetAlpha3Code().ToCharArray();
                Country = countrycode.Value.Key;
            }
            AlphaDefault = def;
        }
    }
    public interface IAlphaCountryCodeDefault : IDefaultInitializer<IAlphaCountryCode>
    {

    }
    //this is a attempt at simple factory pattern initialization of all the values that will need initialization of POD values from config.
    // abstraction layer which can be explored.
    public interface IDefaultInitializer<T>
    {
        T DefaultValue { get; }
    }

   // public static class DefaultInitializer<T>
   // {
   //     //DI needs to resolve the type form interface to implementation, meaning it has to be registered before the config can go through?
   //     public static IServiceCollection DefaultOptionsFromConfig(IServiceCollection collection, IConfiguration config)
   //     {
   //         return collection.Configure<T>(config.GetSection(nameof(T)));
   //     }
   // }


    /// <summary>
    // this needs to be called somewhere along the time of intialization, so whenever the IAlphaCountryCodeDefault is being registered with 
    // the container i need to call DefaultCountryCodeOptions inside the Action which provides the implementation and call this static
    // class factory function. 
    /// </summary>
    public static class DefaultCountryCodeOptions
    {
        public static IServiceCollection DefaultCountryOptions(IServiceCollection serivces, IConfiguration config)
        {
           return serivces.Configure<IAlphaCountryCodeDefault>(config.GetSection(key: nameof(AlphaCountryCodeDefault)));
        }
    }
    public class AlphaCountryCodeDefault : IAlphaCountryCodeDefault
    {
        public IAlphaCountryCode DefaultValue { get; set; }
    }
}







