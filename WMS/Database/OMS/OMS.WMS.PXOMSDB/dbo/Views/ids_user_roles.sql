

--/*
--	view name		:	dbo.ids_user_roles
--	created			:	2024-02-27 12:41:06.440
--	author			:	willemm
--	description		:	
--		list ids user role membership
--	sample usage	:	
--		select top 10 u.*
--		from dbo.ids_user_roles	u
--*/
CREATE view [dbo].[ids_user_roles]
as
	with cte_oms_users as (	select distinct ur.UserId, u.UserName
							from [$(PX_IDS)].dbo.Users							u with(nolock, readuncommitted)
								inner join [$(PX_IDS)].dbo.UserRoles			ur with(nolock, readuncommitted)
									on u.Id=ur.UserId
								inner join [$(PX_IDS)].dbo.Roles				r with(nolock, readuncommitted)
									on ur.RoleId=r.Id
							where lower(r.[Name])='ith.oms.user')

	select ur.UserId, cte.UserName, r.Id AS RoleId, r.[Name] RoleName
	from cte_oms_users				cte
		inner join [$(PX_IDS)].dbo.UserRoles			ur with(nolock, readuncommitted)
			on cte.UserId=ur.UserId
		inner join [$(PX_IDS)].dbo.Roles				r with(nolock, readuncommitted)
			on ur.RoleId=r.Id
	where left(lower(r.[Name]), 8)='ith.oms.'
