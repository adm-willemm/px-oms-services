

--/*
--	view name		:	dbo.ids_users
--	created			:	2024-02-27 12:41:06.440
--	author			:	willemm
--	description		:	
--		list ids oms users
--	sample usage	:	
--		select top 10 u.*
--		from dbo.ids_users
--*/
CREATE view [dbo].[ids_users]
as
	select top 100 u.Id, u.UserName, u.PhoneNumber, u.Email
	from [$(PX_IDS)].dbo.Users						u with(nolock, readuncommitted)
		inner join [$(PX_IDS)].dbo.UserRoles		ur with(nolock, readuncommitted)
			on u.Id=ur.UserId
		inner join [$(PX_IDS)].dbo.Roles			r with(nolock, readuncommitted)
			on ur.RoleId=r.Id
	where lower(r.[Name])='ith.oms.user'
