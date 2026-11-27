Create TRIGGER [dbo].[ComputTotal]
   ON [dbo].tblCash
   AFTER INSERT,DELETE,UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON
	update tblCash SET total = (price*QTY)

    -- Insert statements for trigger here
END


CREATE TRIGGER TryCutStock_By_Insert ON tblCash
	FOR INSERT
AS
DECLARE @ProdQty AS INT
DECLARE @SaleQty AS INT
DECLARE @ProdID AS VARCHAR(50)
DECLARE @Result INT 

SELECT @ProdID = ID.product_id  FROM inserted ID
SELECT @ProdQty= tblProduct.product_QTY FROM tblProduct
WHERE tblProduct.Product_id = @ProdID
SELECT @SaleQty = QTYCASH.QTY FROM inserted QTYCASH
SELECT @Result = @ProdQty - @SaleQty;

BEGIN
	UPDATE tblProduct SET product_QTY = @Result 
	WHERE Product_id = @ProdID
END
PRINT ''


CREATE TRIGGER TryCutStock_By_Delete ON tblCash
	FOR Delete
AS
DECLARE @ProdQty AS INT
DECLARE @SaleQty AS INT
DECLARE @ProdID AS VARCHAR(50)
DECLARE @Result INT 

SELECT @ProdID = ID.product_id  FROM inserted ID
SELECT @ProdQty= tblProduct.product_QTY FROM tblProduct
WHERE tblProduct.Product_id = @ProdID
SELECT @SaleQty = QTYCASH.QTY FROM inserted QTYCASH
SELECT @Result = @ProdQty + @SaleQty;

BEGIN
	UPDATE tblProduct SET product_QTY = @Result 
	WHERE Product_id = @ProdID
END
PRINT ''
