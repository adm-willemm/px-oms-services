namespace OMS.WMS.Retailer.Data.Responses.Contact;

public class CreatePersonResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }

    public int TitleId { get; set; }

    public int GenderId { get; set; }

    public int DesignationId { get; set; }

    public string FirstName { get; set; }

    public string Surname { get; set; }

    public string OtherName { get; set; }

    public DateTime? DOB { get; set; }

    public string IDNumber { get; set; }

    public string PassportNumber { get; set; }

    public string EmployeeNumber { get; set; }

    public string Department { get; set; }
}