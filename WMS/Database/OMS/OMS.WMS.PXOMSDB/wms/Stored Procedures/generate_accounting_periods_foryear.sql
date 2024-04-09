

CREATE proc [wms].[generate_accounting_periods_foryear]
	@year_no int
as
	declare @start_date date=datefromparts(@year_no, 1, 1)
		, @end_date date=datefromparts(@year_no, 12, 31);

	with cte_months as (
			select dateadd(month, sptv.number, @start_date) AS month_start_date
			from master.dbo.spt_values		sptv
			where sptv.type='P'
				and sptv.number<=datediff(month, @start_date, @end_date))

	select dateadd(day, -1, dateadd(month, 1, d.month_start_date)) as last_day_of_month
		, case 
				when datediff(month, getdate(), d.month_start_date)<0 then -1
				when datediff(month, getdate(), d.month_start_date)>0 then 1
				else datediff(month, d.month_start_date, getdate()) 
				end active_status
	from cte_months		d
	order by last_day_of_month
