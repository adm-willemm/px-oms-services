

--/*
--	procedure name	:	wrkflw.WriteStockTicketTransactions
--	created			:	2024-02-23 15:15:00.100
--	author			:	willemm
--	description		:	
--		submit stock-ticket for approval
--	parameters		:	@StockTicketId, stock-ticket being submitted
--						@CurrentUserId, currently logged on user-id
--						@Result(output) 1 - success/-1 - failure indicator
--	sample usage	:	
--		declare @Result int
--		exec @Result=wrkflw.SubmitStockTicketForApproval @StockTicketId, @CurrentUserId, @Result output
--		select @Result [@Result]
--*/
CREATE   procedure [wrkflw].[WriteStockTicketTransactions](@StockTicketId uniqueidentifier, @CurrentUserId uniqueidentifier, @Result int = -1 output)
as
	begin
		begin try
			set xact_abort on
			begin transaction stockmove

			--First check if there are quantities available to move around		
			declare @QtyOnhand int			

			set @QtyOnhand = 
			(SELECT i.QtyOnHand
			 FROM wms.StockTicket st 
			 join wms.StockTicketItem sti on st.Id=sti.StockTicketId
			 join wms.Inventory i on sti.InventoryId=i.Id and i.WarehouseId in (st.FromWarehouseId, st.ToWarehouseId)
			 join wms.Warehouse	iwh	on i.WarehouseId=iwh.Id
			 left join wms.Product p on i.ProductId=p.Id
			 where st.Id  = @StockTicketId)
			/*
				write transactions for attached to specified stock-ticket	>>	wms.StockTransaction
					nb! where,
							Quantity, is always a positive value >0
							Movement,  is one of either 1 or -1 indicating transaction direction
				simultaneously implement stock-movement between inventories:
					from-wh	-	decrement inventory counts
					to-wh	-	increment inventory counts
					NB! be aware of stock-ticket-item->inventory->product.product-class
						for asset movement(where product-class=2), the counts should be exactly 1
				increment at 
				
			*/	
			
			--If the quantity is > 0 then do the movement, if not raise an error and rollback the transaction
			if(@QtyOnhand > 0)
				BEGIN
					INSERT INTO [wms].[StockTransaction]
				   ([StockTicketId]
				   ,[WareHouseId]
				   ,[InventoryId]
				   ,[Quantity]
				   ,[Movement]
				   ,[IsDeleted]
				   ,[IsActive]
				   ,[Created]
				   ,[CreatedBy])
		   		   		   
				   SELECT @StockTicketId, W.id, STI.InventoryId, 1, case when I.WarehouseId = st.FromWarehouseId then -1 when I.WarehouseId = st.ToWarehouseId then 1 end,
				   0, 1, getdate(), @CurrentUserId
				   FROM wms.Warehouse W
				   JOIN wms.StockTicket ST on W.Id = ST.FromWarehouseId
				   JOIN wms.StockTicketItem STI on ST.Id = STI.StockTicketId
				   JOIN wms.Inventory I on I.WarehouseId in (st.FromWarehouseId, st.ToWarehouseId) AND I.Id = STI.InventoryId 
				   WHERE ST.Id = @StockTicketId

				update i						
				set i.QtyOnHand =						
					case 
				  		when i.WarehouseId = st.FromWarehouseId 
						then i.QtyOnHand-
						case 
							when p.ProductClassId = 2 
							then 1 else sti.Quantity 
						end
						when i.WarehouseId = st.ToWarehouseId 
						then i.QtyOnHand +
						case 
							when p.ProductClassId = 2 
							then 1 
							else sti.Quantity 
						end											
					end,
					Modified = GETDATE(),
					ModifiedBy = @CurrentUserId
					from wms.StockTicket st
					join wms.StockTicketItem sti on st.Id=sti.StockTicketId
					join wms.Inventory i on sti.InventoryId=i.Id and i.WarehouseId in (st.FromWarehouseId, st.ToWarehouseId)
					join wms.Warehouse iwh on i.WarehouseId=iwh.Id
					left join wms.Product p	on i.ProductId=p.Id
					where st.Id  = @StockTicketId

					commit tran stockmove
				END
			else
				BEGIN
					RAISERROR('Qty is "0" and cannot move any stock, transaction failed.', 16, 1)
					rollback transaction stockmove
				END		   								
		end try
		begin catch			
			throw
		end catch
	end
