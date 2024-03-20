namespace OMS.WMS.Utilities.Query;

public record GetRoleClaimsQuery(string roleName, string connectionString) : IRequest<OMSResponse>;