
--/*
--	view name		:	dbo.ids_user_role_claims
--	created			:	2024-02-27 12:41:06.440
--	author			:	willemm
--	description		:	
--		list ids user role claims
--	sample usage	:	
--		select top 10 d.*
--		from dbo.ids_user_role_claims	d
--		where d.ClaimType='ith.oms.claims.stktkt.approve'
--*/
CREATE view [dbo].[ids_user_role_claims]
as
	select ur.UserId, ur.RoleId, r.[Name] RoleName, rc.Id ClaimId, rc.ClaimType, rc.ClaimValue
	from [$(PX_IDS)].dbo.RoleClaims					rc with(nolock, readuncommitted)
		inner join [$(PX_IDS)].dbo.Roles				r with(nolock, readuncommitted)
			on rc.RoleId=r.Id
		inner join [$(PX_IDS)].dbo.UserRoles			ur with(nolock, readuncommitted)
			on r.Id=ur.RoleId
		inner join [$(PX_IDS)].dbo.Users				u with(nolock, readuncommitted)
			on ur.UserId=u.Id
