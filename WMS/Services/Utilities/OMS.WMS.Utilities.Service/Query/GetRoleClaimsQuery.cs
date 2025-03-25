namespace OMS.WMS.Utilities.Query;

public record GetRoleClaimsQuery(List<string> roleName, string connectionString) : IRequest<OMSResponse>;