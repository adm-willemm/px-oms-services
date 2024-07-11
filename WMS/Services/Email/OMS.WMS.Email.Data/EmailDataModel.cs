namespace OMS.WMS.Email.Data
{
    public class EmailDataModel
    {
        public string CaseReferenceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string Description { get; set; }
        public string ProblemDetail { get; set; }
        public string DateLogged { get; set; }
        public string AssignedTeam { get; set; }
        public string AssignedToFA { get; set; }

        public string TemplateName { get; set; }

        public string TemplatePath { get; set; }

        public string LogoPath { get; set; }

        public string CaseId { get; set; }

        public string JobCardId { get; set; }

        public string CaseLink { get; set; }

        public string JobLink { get; set; }

        public string WebsiteLink { get; set; }
    }
}