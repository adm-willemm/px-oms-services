namespace OMS.WMS.Company.Service;

public static class RetailerServiceCustomMessages
{
    public static readonly string RetailerNotFound = "Retailer Not Found";
    public static readonly string RetailerNotCreated = "We Could Not Create The Retailer Profile At This Time. Please Try Again Later.";
    public static readonly string RetailerStatusNotUpdated = "We Could Not Update The Retailer Status At This Time. Please Try Again Later.";

    public static readonly string TellerNotCreated = "We Could Not Create The Tellers for the Retailer Profile At This Time. Please Try Again Later.";
    public static readonly string TellerNotUpdated = "We Could Not Update The Teller Information At This Time. Please Try Again Later.";

    public static readonly string TerminalNotCreated = "We Could Not Create The Terminals for the Retailer Profile At This Time. Please Try Again Later.";
}

public static class CompanyServiceCustomMessages
{
    public static readonly string CompanyNotFound = "Company Not Found";
    public static readonly string CompanyNotCreated = "We Could Not Create The Company Profile At This Time. Please Try Again Later.";
    public static readonly string CompanyStatusNotUpdated = "We Could Not Update The Company Status At This Time. Please Try Again Later.";
    public static readonly string CompanyAlreadyExists = "Company Already Exists";
}

public static class AddressServiceCustomMessages
{
    public static readonly string AddressNotCreated = "We Could Not Create The Address At This Time. Please Try Again Later.";
    public static readonly string AddressNotFound = "Address Not Found";
}

public static class CompanyContactServiceCustomMessages
{
    public static readonly string CompanyContactNotCreated = "We Could Not Create The Company Contact Person At This Time. Please Try Again Later.";
    public static readonly string CompanyContactNotFound = "Company Contact Person Not Found";
}

public static class CompanyAddressServiceCustomMessages
{
    public static readonly string CompanyAddressNotCreated = "We Could Not Create The Company Contact Person At This Time. Please Try Again Later.";
    public static readonly string CompanyAddressNotFound = "Company Contact Person Not Found";
    public static readonly string CompanyAddressAlreadyExists = "";
}

public static class RetailerNoteServiceCustomMessages
{
    public static readonly string RetailerNoteNotCreated = "We Could Not Create The Retailer Note At This Time. Please Try Again Later.";
    public static readonly string RetailerNoteNotUpdated = "We Could Not Update The Retailer Note At This Time. Please Try Again Later.";
    public static readonly string RetailerNoteNotDeleted = "We Could Not Delete The Retailer Note At This Time. Please Try Again Later.";
}

public static class CustomResponseMessages
{
    public static string NotCreated(string actor) => $"We Could Not Create The {actor} At This Time. Please Try Again Later.";
    public static string NotFound(string actor) => $"{actor} Not Found";
    public static string NotDeleted(string actor) => $"We Could Not Delete The {actor} At This Time. Please Try Again Later.";
    public static string AlreadyExists(string actor) => $"{actor} Already Exists";
}