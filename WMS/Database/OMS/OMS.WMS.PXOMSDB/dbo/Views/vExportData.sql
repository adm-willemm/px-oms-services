
CREATE VIEW [dbo].[vExportData]
AS
SELECT DISTINCT 
                  C.Id, C.CompanyName, C.VatRegNumber, Business.ContactValue AS Business, Email.ContactValue AS Email, Mobile.ContactValue AS Mobile, BusAddress.City, BusAddress.GPSCoOrdinates, BusAddress.Line1, BusAddress.Line2, 
                  BusAddress.Line3, BusAddress.PostalCode, RT.FinancialClassId, RT.TerminalNumber, Teller.TellerNumber AS teller_id, TN.Description AS template_name, Teller.IsActive AS Teller_status, 'English' AS language, 
                  Teller.Modified AS status_chg_datetime, Teller.Modified AS teller_chg_datetime, Teller.FinancialClass AS teller_fin_class, Teller.IsSST AS sst_flag, BH.OpenTime AS MondayOpen, BH.CloseTime AS MondayClose, 
                  BH.OpenTime AS TuesdayOpen, BH.CloseTime AS TuesdayClose, BH.OpenTime AS WedOpen, BH.CloseTime AS WedClose, BH.OpenTime AS ThuOpen, BH.CloseTime AS ThuClose, BH.OpenTime AS FriOpen, BH.CloseTime AS FriClose, 
                  BH.OpenTime AS SatOpen, BH.CloseTime AS SatClose, BH.OpenTime AS SunOpen, BH.CloseTime AS SunClose
FROM     crm.Company AS C INNER JOIN
                  crm.RetailerProfile AS RP ON C.Id = RP.CompanyId LEFT OUTER JOIN
                  crm.ContactDetail AS Business ON Business.CompanyId = C.Id AND Business.ContactDetailTypeId = 1 AND Business.PersonId IS NULL LEFT OUTER JOIN
                  crm.ContactDetail AS Email ON Email.CompanyId = C.Id AND Email.ContactDetailTypeId = 2 LEFT OUTER JOIN
                  crm.ContactDetail AS Mobile ON Mobile.CompanyId = C.Id AND Mobile.ContactDetailTypeId = 5 AND Mobile.PersonId IS NULL LEFT OUTER JOIN
                  crm.ContactDetail AS Fax ON Fax.CompanyId = C.Id AND Fax.ContactDetailTypeId = 3 LEFT OUTER JOIN
                  crm.Address AS BusAddress ON BusAddress.CompanyId = C.Id AND BusAddress.AddressTypeId = 3 LEFT OUTER JOIN
                  crm.RetailerTeller AS Teller ON C.Id = Teller.CompanyId LEFT OUTER JOIN
				  dbo.TemplateName TN on Teller.TemplateId = TN.Id LEFT OUTER JOIN
                  crm.RetailerTerminal AS RT ON C.Id = RT.CompanyId LEFT OUTER JOIN
                  crm.CompanyBusinessHours AS BH ON BH.Id IN (2) LEFT OUTER JOIN
                  crm.ExportHistory AS EH ON C.Id = EH.CompanyId
WHERE  (C.IsDeleted = 0) AND (C.IsActive = 1) AND (ISNULL(C.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(RP.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(Business.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(Email.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(Mobile.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(Fax.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(BusAddress.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(Teller.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01') OR
                  ISNULL(RT.Modified, '1900-01-01') >= ISNULL(EH.Modified, '1900-01-01')) AND (RT.TerminalNumber NOT LIKE '%test%') AND (RT.IsActive = 1) AND (RT.IsDeleted = 0) AND (Teller.IsActive = 1) AND (Teller.IsDeleted = 0)

GO
EXECUTE sp_addextendedproperty @name = N'MS_DiagramPane1', @value = N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "C"
            Begin Extent = 
               Top = 7
               Left = 48
               Bottom = 170
               Right = 326
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "RP"
            Begin Extent = 
               Top = 7
               Left = 374
               Bottom = 170
               Right = 624
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Business"
            Begin Extent = 
               Top = 7
               Left = 672
               Bottom = 170
               Right = 903
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Email"
            Begin Extent = 
               Top = 7
               Left = 951
               Bottom = 170
               Right = 1182
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Mobile"
            Begin Extent = 
               Top = 7
               Left = 1230
               Bottom = 170
               Right = 1461
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Fax"
            Begin Extent = 
               Top = 7
               Left = 1509
               Bottom = 170
               Right = 1740
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "BusAddress"
            Begin Extent = 
               Top = 7
               Left = 1788
               Bottom = 170
               Right = 1991
            End
            DisplayFlags = 280
            To', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'VIEW', @level1name = N'vExportData';


GO
EXECUTE sp_addextendedproperty @name = N'MS_DiagramPane2', @value = N'pColumn = 0
         End
         Begin Table = "Teller"
            Begin Extent = 
               Top = 7
               Left = 2039
               Bottom = 170
               Right = 2250
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "RT"
            Begin Extent = 
               Top = 175
               Left = 48
               Bottom = 338
               Right = 288
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "EH"
            Begin Extent = 
               Top = 175
               Left = 820
               Bottom = 338
               Right = 1014
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "BH"
            Begin Extent = 
               Top = 175
               Left = 336
               Bottom = 338
               Right = 530
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1176
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1356
         SortOrder = 1416
         GroupBy = 1350
         Filter = 1356
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'VIEW', @level1name = N'vExportData';


GO
EXECUTE sp_addextendedproperty @name = N'MS_DiagramPaneCount', @value = 2, @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'VIEW', @level1name = N'vExportData';

