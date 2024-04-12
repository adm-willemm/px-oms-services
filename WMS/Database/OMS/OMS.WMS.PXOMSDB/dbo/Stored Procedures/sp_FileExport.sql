
CREATE PROCEDURE [dbo].[sp_FileExport]
	-- Add the parameters for the stored procedure here
	--@CompanyId uniqueidentifier
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


		IF OBJECT_ID('tempdb..#Agent') IS NOT NULL
		BEGIN
			DROP TABLE #Agent			
		END
    -- Insert statements for procedure here
	--Retailers
	SELECT DISTINCT Agent.RetailerId [outlet_id], LEFT(C.CompanyName, 30) [outlet_name], C.TradingAs [TradingName], Agent.CashingTypeId, Agent.CommissionClassId, Agent.FinancialClassId, Agent.B2BChannelId, 
				    RS.Description [outlet_status], ISNULL(CONVERT(varchar,Agent.Modified,20), CONVERT(varchar,getdate(),20)) [status_chg_datetime],
						  ISNULL( CONVERT(varchar,Agent.Modified,20),  CONVERT(varchar,getdate(),20)) [outlet_chg_datetime], ISNULL(C.HeadOfficeCompId, Agent.RetailerId) [rpt_to_outlet_id], ISNULL(C.HeadOfficeCompId, Agent.RetailerId) [bill_to_outlet_id],
						  3 [business_type], RT.Description [outlet_type], Agent.OnlineTypeId [online_privileges], ISNULL(Agent.ContractExpiryDate, '2050-01-01') [contract_expiration_date], CY.Description [country],
						  '' [store_number], C.Id [CompanyId], ISNULL(WC.Description, '') withold_tax_class, ISNULL(WT.Description, '') withold_tax_type, case when SUBSTRING(Address.GPSCoOrdinates, 0, CHARINDEX(',', Address.GPSCoOrdinates)) = '' then ''
																										else SUBSTRING(Address.GPSCoOrdinates, 0, CHARINDEX(',', Address.GPSCoOrdinates)) end AS address_longitude,
																								   case when SUBSTRING(Address.GPSCoOrdinates, CHARINDEX(',', Address.GPSCoOrdinates)  + 1, LEN(Address.GPSCoOrdinates)) = '' then ''
																								        else SUBSTRING(Address.GPSCoOrdinates, CHARINDEX(',', Address.GPSCoOrdinates)  + 1, LEN(Address.GPSCoOrdinates)) end AS address_latitude
	into #Agent
	FROM crm.company C
	JOIN crm.RetailerProfile Agent on C.Id = Agent.CompanyId
	JOIN crm.Address [Address] on Agent.CompanyId = [Address].CompanyId
	JOIN crm.RetailerType RT on Agent.RetailerTypeId = RT.Id
	JOIN crm.RetailerStatus RS on Agent.RetailerStatusId = RS.Id
	LEFT JOIN crm.WHTClass WC on C.WHTClassId = WC.Id
	LEFT JOIN crm.WHTType WT on WC.WHTTypeId = WT.Id
	LEFT JOIN crm.ContactDetail CD on C.Id = CD.CompanyId
	LEFT JOIN crm.Province P on [address].ProvinceId = P.Id
	LEFT JOIN crm.Country CY on P.CountryId = CY.Id
	WHERE Address.Line1 IS NOT NULL and CY.Description IS NULL and Agent.RetailerId != ''
	AND ISNUMERIC(Agent.RetailerId) > 0

	/*	
	SELECT * FROM #Agent
	crm.company C
	JOIN crm.RetailerProfile Agent on C.Id	 = RP.CompanyId
	JOIN crm.Address [Address] on Agent.CompanyId = [Address].CompanyId
	JOIN crm.RetailerType RT on Agent.RetailerTypeId = RT.Id
	JOIN crm.RetailerStatus RS on Agent.RetailerStatusId = RS.Id
	LEFT JOIN crm.ContactDetail CD on C.Id = CD.CompanyId
	WHERE RP.[CompanyId] = 'D6F6443E-F36B-1410-86C6-009F302A92A7'
	*/
	--Generate the XML
	SELECT Agent.outlet_id [outlet_id], Agent.outlet_name, Agent.TradingName [outlet_trading_name], isnull(Agent.CashingTypeId, 0) [cashing_type], Agent.CommissionClassId [commission_class], 
				   isnull(Agent.FinancialClassId, 0) [financial_class], isnull(Agent.B2BChannelId, 0) [b2b_channelid], Agent.outlet_type [outlet_type], Agent.outlet_status,
				   Agent.status_chg_datetime, Agent.outlet_chg_datetime, Agent.rpt_to_outlet_id, Agent.outlet_id [bill_to_outlet_id],
				   '3' business_type , Agent.online_privileges, Agent.contract_expiration_date, isnull(Agent.store_number, '') [store_number],

       (
	   SELECT WC.Description WHT_Type, case when WC.Description LIKE '%Exempt%' then C.WHTFromDate 
	                                   else ''
									   end as 'from_date', 
									   case when WC.Description LIKE '%Exempt%' then C.WHTToDate 
	                                   else ''
									   end as 'to_date'	                                   	  	  
	   FROM #Agent A
	   JOIN crm.Company C on A.CompanyId = C.Id
	   JOIN crm.WHTClass WC on C.WHTClassId = WC.Id
	   FOR XML PATH('WHT'), TYPE, ELEMENTS),
	   (SELECT  DISTINCT addressType [address_type], Addr_Address1 [address1], Addr_Address2 [address2], Addr_Address3 [address3], Addr_City [city], Addr_PostCode [postal_code], 
	   Addr_Country [country], Phon_Number [email_address], primLong [address_longitude], primLat [address_latitude]  FROM (
		   SELECT 'Primary' primType,
		   PrimaryAddress.Addr_Address1 primAddress1, PrimaryAddress.Addr_Address2 primAddress2,PrimaryAddress. Addr_Address3 primAddress3, PrimaryAddress.Addr_City primCity, PrimaryAddress.Addr_PostCode primPostal_code, ISNULL(PrimaryAddress.Addr_Country, 'South Africa') primCountry, isNull(email.Phon_Number, '') primEmail_address ,
		   Agent.address_longitude, Agent.address_latitude,
		   'Shipping' shipType,
		   ShippingAddress.Addr_Address1 shipAddress1, ShippingAddress.Addr_Address2 shipAddress2,ShippingAddress.Addr_Address3 shipAddress3, ShippingAddress.Addr_City shipCity, ShippingAddress.Addr_PostCode shipPostal_code, ISNULL(ShippingAddress.Addr_Country, 'South Africa') shipCountry, isNull(email.Phon_Number, '') shipEmail_address ,
		   'Mailing' mailType,
		   MailingAddress.Addr_Address1 mailAddress1, MailingAddress.Addr_Address2 mailAddress2, MailingAddress.Addr_Address3 mailAddress3, MailingAddress.Addr_City mailCity, MailingAddress.Addr_PostCode mailPostal_code, ISNULL(MailingAddress.Addr_Country, 'South Africa') mailCountry, isNull(email.Phon_Number, '') mailEmail_address ,
		   Agent.address_longitude primLong, Agent.address_latitude primLat
		FROM
		dbo.fn_GetCompAddress(Agent.CompanyId, 3) PrimaryAddress
		CROSS APPLY dbo.fn_GetCompAddress(Agent.CompanyId, 6) ShippingAddress
		CROSS APPLY dbo.fn_GetCompAddress(Agent.CompanyId, 7) MailingAddress
		--crm.Address [Address] --on Agent.CompanyId = [Address].CompanyId	
		CROSS APPLY fn_GetCompPhone(Agent.CompanyId, 'Email') email) as temp1
		cross apply
		(values	 (primType, isnull(primAddress1, 'NOT SPECIFIED'), 
							ISNULL(primAddress2, 'NOT SPECIFIED')
						  , ISNULL(primAddress3, 'NOT SPECIFIED')
						  , ISNULL(primCity, 'NOT SPECIFIED')
						  , ISNULL(primPostal_code, 'NOT SPECIFIED')
						  , ISNULL(primCountry, 'NOT SPECIFIED')
						  , ISNULL(primEmail_address, 'NOT SPECIFIED')),
				 (shipType, isnull(shipAddress1, primAddress1), 
							ISNULL(shipAddress2, primAddress2)
						  , ISNULL(shipAddress3, primAddress3)
						  , ISNULL(shipCity, primCity)
						  , ISNULL(shipPostal_code, primPostal_code)
						  , ISNULL(shipCountry, primCountry)
						  , ISNULL(shipEmail_address, primEmail_address)),
				 (mailType, isnull(shipAddress1, primAddress1), 
							ISNULL(shipAddress2, primAddress2)
						  , ISNULL(shipAddress3, primAddress3)
						  , ISNULL(shipCity, primCity)
						  , ISNULL(shipPostal_code, primPostal_code)
						  , ISNULL(shipCountry, primCountry)
						  , ISNULL(shipEmail_address, primEmail_address))
					--	  ,
				 --('Mailing', isnull(MailingAddress.Addr_Address1, 'Mailing'), 
					--		ISNULL(MailingAddress.Addr_Address2, PrimaryAddress.Addr_Address2)
					--	  , ISNULL(MailingAddress.Addr_Address3, PrimaryAddress.Addr_Address3)
					--	  , ISNULL(MailingAddress.Addr_City, PrimaryAddress.Addr_City)
					--	  , ISNULL(MailingAddress.Addr_PostCode, PrimaryAddress.Addr_PostCode)
					--	  , ISNULL(MailingAddress.Addr_Country, PrimaryAddress.Addr_Country)
					--	  , ISNULL(Phon_Number, 'NOT SPECIFIED'))
					)
				--('Shipping', isnull(ShippingAddress.Addr_Address1, 'Not Specified', ISNULL(ShippingAddress.Addr_Address2, 'NOT SPECIFIED')),	
				--('Mailing', isnull(STUFF(STUFF(mobPhone, 7, 0, '-'), 4, 0, '-'), '000-000-0000'))) 
			   c (addressType, Addr_Address1, Addr_Address2, Addr_Address3, Addr_City, Addr_PostCode, Addr_Country, Phon_Number )
		--
		--WHERE Agent.CompanyId = [Address].CompanyId
        FOR XML PATH('Address'), TYPE, ELEMENTS),
		(
		 --Get the structure of the contact details for the company
		 select phone_type, phone_number
		 from (SELECT Bus.phon_type busPhonType, Bus.Phon_Number busPhone, fax.phon_type faxPhonType, fax.Phon_Number faxPhone ,mobile.phon_type mobilePhonType, mobile.Phon_Number mobPhone
			   FROM  fn_GetCompPhone(Agent.CompanyId, 'Telephone') Bus 
			   CROSS APPLY fn_GetCompPhone(Agent.CompanyId, 'Fax') fax 
			   CROSS APPLY fn_GetCompPhone(Agent.CompanyId, 'Mobile') mobile) as Test		 										
			   cross apply
			   (values	('Primary Phone', isnull(STUFF(STUFF(busPhone, 7, 0, '-'), 4, 0, '-'), '000-000-0000')), ('Fax', isnull(STUFF(STUFF(faxPhone, 7, 0, '-'), 4, 0, '-'), '000-000-0000')),	('Remote Phone', isnull(STUFF(STUFF(mobPhone, 7, 0, '-'), 4, 0, '-'), '000-000-0000'))) 
			   c (phone_type, phone_number)
			   FOR XML PATH('Phone'), TYPE, ELEMENTS),

			   (
			   SELECT * FROM(
					SELECT DISTINCT BD.[day] [weekday], '09:00:00' open_time, '17:00:00' close_time--, CP.CompanyId
					FROM
					--crm.CompanyBusinessHours BH
					--crm.BusinessHours BH
					crm.BusinessDay BD
					LEFT JOIN  crm.CompanyBusinessHours CBH on CBH.BusinessDayId = BD.Id										
					--WHERE CBH.CompanyId = 'AFA6ABB0-30BF-4FF0-B25E-00383841012E'
					) as hours
					FOR XML AUTO, ROOT('Business_hours'), TYPE),
					--(),
			   
		 --END		
			   			   
		(SELECT P.mig_pers_id [contact_id] , P.mig_pers_type [contact_type], P.Surname [last_name], P.FirstName [first_name], P.OtherName [middle_name],
				case when P.TitleId = 1 then 'UNS'
				when P.TitleId = 2 then 'MR'
				when P.TitleId = 3 then 'MRS'
				when P.TitleId = 4 then 'PROF'
				when P.TitleId = 5 then 'DR'
				when P.TitleId = 6 then 'MS'
				when P.TitleId = 7 then 'MSS'
				else 'UNS' end as [title],
				'' [salutation],
				case when P.GenderId = 1 then 'UNS'
					 when P.GenderId = 2 then 'M'
					 when P.GenderId = 3 then 'F'
					 else 'UNS' end as gender,
			(SELECT top 1 'Physical Address' [address_type],
			 Address.Line1 [address1], Line2 [address2], Line3 [address3], City [city], PostalCode [postal_code], '' [country], isNull(email.Phon_Number, '') [email_address] --,
			 --Agent.address_longitude, Agent.address_latitude
			 FROM 	
			 crm.Address [Address] --on Agent.CompanyId = [Address].CompanyId	
			 CROSS APPLY fn_GetCompPhone(Agent.CompanyId, 'Email') email 
			 LEFT JOIN crm.ContactDetail CD on Agent.CompanyId = CD.CompanyId AND CD.ContactDetailTypeId = 4 
			 WHERE Agent.CompanyId = [Address].CompanyId
			 FOR XML PATH('Address'), TYPE, ELEMENTS),
			(select phone_type, phone_number
			 from (SELECT Bus.phon_type busPhonType, Bus.Phon_Number busPhone, fax.phon_type faxPhonType, fax.Phon_Number faxPhone ,mobile.phon_type mobilePhonType, mobile.Phon_Number mobPhone
			 FROM  fn_GetCompPhone(P.Id, 'Telephone') Bus 
			 CROSS APPLY fn_GetContactPhone(P.Id, 'Fax') fax 
			 CROSS APPLY fn_GetContactPhone(P.Id, 'Mobile') mobile) as Test		 										
			 cross apply
			 (values('Primary Phone', isnull(STUFF(STUFF(busPhone, 7, 0, '-'), 4, 0, '-'), '000-000-0000')), ('Fax', isnull(STUFF(STUFF(faxPhone, 7, 0, '-'), 4, 0, '-'), '000-000-0000')),	('Remote Phone', isnull(STUFF(STUFF(mobPhone, 7, 0,'-'),4,0,'-'), '000-000-0000'))) 
			 c (phone_type, phone_number)
			 FOR XML PATH('Phone'), TYPE, ELEMENTS)
		 FROM 			
		 crm.Person P,
		 crm.CompanyPerson CP --on P.Id = CP.PersonId--on Agent.CompanyId = CD.CompanyId AND CD.ContactDetailTypeId = 5 
		 WHERE Agent.CompanyId = CP.CompanyId
		 AND P.Id = CP.PersonId AND P.FirstName not like '%test%' and P.FirstName not like '%some%' and P.FirstName NOT LIKE '%sdsd%' and P.Surname NOT LIKE '%Test%'
		 --AND ISNUMERIC(P.mig_pers_id) > 0
		 FOR XML path('Contact'), TYPE, ELEMENTS),

		(SELECT comp1.CompanyName [tax_name], comp1.IsVatRegistered [vat_registered], comp1.VatRegNumber [vat_reg_no] 
		FROM crm.Company comp1
		WHERE comp1.Id = Agent.CompanyId
		FOR XML PATH('Financial_info'), TYPE, ELEMENTS),
		(SELECT terminal.TerminalNumber [device_id], TN.Description [template_name], 
		 case when terminal.IsActive = 1 then 'Active' 
		 when terminal.IsActive = 0 then 'InActive' 
		 end as [device_status], terminal.Modified [status_chg_datetime],
		 terminal.Modified [device_chg_datetime], ISNULL(terminal.FinancialClassId, 0) [device_fin_class], 
		 isnull(terminal.CommissionClassId, 0) [comission_class], isnull(terminal.ActivationDate, '') [activation_date], TN.Description [device_type]
		FROM crm.RetailerTerminal Terminal
		JOIN dbo.TemplateName TN on Terminal.TemplateId = TN.Id, wms.TerminalType TT
		WHERE terminal.CompanyId = Agent.CompanyId AND
		      terminal.TerminalTypeId = TT.Id AND ISNUMERIC(terminal.TerminalNumber) > 0 AND ISNUMERIC(terminal.CommissionClassId) > 0 AND ISNUMERIC(terminal.FinancialClassId) > 0 
		FOR XML auto, ROOT('Terminals'), TYPE, ELEMENTS),
		(SELECT Teller.TellerNumber [teller_id], TN.Description [template_name], case when Teller.IsActive = 1 then 'Active' else 'Disabled' end as  [Teller_status], 'English' [language], isnull(Teller.Modified, getdate()) [status_chg_datetime],
		 isnull(Teller.Modified, CONVERT(varchar,getdate(),20)) [teller_chg_datetime], Teller.FinancialClass [teller_fin_class], 
		 Teller.IsSST [sst_flag]		
		FROM crm.RetailerTeller Teller
		JOIN dbo.TemplateName TN on Teller.TemplateId = TN.Id
		WHERE Teller.CompanyId = Agent.CompanyId AND ISNUMERIC(Teller.TellerNumber) > 0 and len(Teller.TellerNumber) = 8
		FOR XML auto, ROOT('Tellers'), TYPE, ELEMENTS)
	FROM 
	 #Agent Agent	 
	 WHERE Agent.CompanyId in (SELECT DISTINCT td.compID as comp_companyId
			                    FROM ##temp1 td)
								
	--ORDER BY ProductCategoryID  
	FOR XML AUTO, root('Agents'), ELEMENTS 
END

--SELECT left('1' + '12345', 10)

--DECLARE @MyPad varchar(8) = '1234';
--SELECT '1' + RIGHT( REPLICATE('0',7)+@MyPad,7);
