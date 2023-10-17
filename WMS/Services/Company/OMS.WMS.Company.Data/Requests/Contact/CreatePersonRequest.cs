namespace OMS.WMS.Company.Data.Requests.Contact;

public class CreatePersonRequest
{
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
    private readonly bool isActive;
    public bool IsActive
    {
        get { return isActive; }
    }
    private readonly bool isDeleted;
    public bool IsDeleted
    {
        get { return isDeleted; }
    }
    public CreatePersonRequest()
    {
        isActive = true;
        isDeleted = false;
    }
}