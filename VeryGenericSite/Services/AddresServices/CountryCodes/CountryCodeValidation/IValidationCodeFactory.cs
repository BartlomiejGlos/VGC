//using VeryGenericSite.Services.AddresServices.CountryCodes.Interfaces;
//
//namespace VeryGenericSite.Services.AddresServices.CountryCodes.CountryCodeValidation
//{
//
//    // the function creating the countrycode should sit here, and nowhere else.
//    // and should be called in the constructor which whould be parameterless.
//    public interface IValidationCodeFactory
//    {
//        // this can't work i just realized c:, needs to be moved out to class. NO interface can handle this.
//        public static IAlphaCountryCode Create(string CountrySpecifier)
//        {
//            //something Config?
//            // like this can't have any dependecies since this is supposed to be a simple factory method..............
//
//            // so i have to fetch from the config based on like.. enums? or actually yeah, this is a config kinda thing where we get the country code 
//            if(CountrySpecifier.Length > 3)
//            {
//                // call populate too find the country by country name..... i could DI this piece of logic to make it configurable...
//                // i need to return a newed up type here.
//
//                //i need to cache this.
//                //All the country codes should be lazy initialized, one by one. And saved to runtime memory.
//                
//
//                //Am i just losing my mind over this? Since we're gonna save all the fucking country to program memory eventually i might as well just
//                // read it during config setup on startup.
//            }
//            if(CountrySpecifier.Length < 4)
//            {
//                // return a newtype by 
//            }
//
//        }
//    }
//        //CountryValdation -> CountryCodeValidation -> CountryCode 
//        //      |                   |                       |
//        //      |                   |                       |
//}       // ValidationFac   <-  CountryCodeFac   <-   CountryCodeFac
//        //                              \                   /
//        //                               \                 /
//        //                                \               /
//        //                                     Config
//        //
//        //
//        //
//        //      ValidationFac
//        //            |
//        //            |     Light dependency through Validation checking.
//        //        CountryCode
//        //            |
//        //            |     Hard dependecy, Client owns structure.
//        //          Client.
//        //
//        //
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
