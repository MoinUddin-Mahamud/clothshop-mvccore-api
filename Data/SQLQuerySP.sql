CREATE OR ALTER PROCEDURE sp_SaveOrder
    @OrderId         INT = NULL,
    @CustomerName    NVARCHAR(100),
    @ContactNumber   NVARCHAR(20),
    @ContactAddress  NVARCHAR(200),
    @OrderItemsJson  NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CustomerId INT

    -- Guard: check order items JSON is not empty
    IF @OrderItemsJson IS NULL OR @OrderItemsJson = '[]' OR LEN(TRIM(@OrderItemsJson)) = 0
    BEGIN
        RAISERROR('Order items cannot be empty', 16, 1); RETURN
    END

    -- Validate all products exist
    IF EXISTS (
        SELECT 1 FROM OPENJSON(@OrderItemsJson)
        WITH (ProductId INT '$.ProductId', Quantity INT '$.Quantity') AS items
        LEFT JOIN Product p ON p.ProductId = items.ProductId
        WHERE p.ProductId IS NULL
    )
    BEGIN
        RAISERROR('One or more products do not exist', 16, 1); RETURN
    END

    -- Validate sufficient stock
    IF EXISTS (
        SELECT 1 FROM OPENJSON(@OrderItemsJson)
        WITH (ProductId INT '$.ProductId', Quantity INT '$.Quantity') AS items
        JOIN Product p ON p.ProductId = items.ProductId
        WHERE p.AvailableQuantity < items.Quantity
    )
    BEGIN
        RAISERROR('One or more products have insufficient stock', 16, 1); RETURN
    END

    -- ── UPDATE MODE ──────────────────────────────────────────────────────────
    IF @OrderId IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Orders WHERE OrderId = @OrderId)
        BEGIN
            RAISERROR('Order not found', 16, 1); RETURN
        END

        SELECT @CustomerId = CustomerId FROM Orders WHERE OrderId = @OrderId

        UPDATE Customer SET
            CustomerName   = @CustomerName,
            ContactNumber  = @ContactNumber,
            ContactAddress = @ContactAddress
        WHERE CustomerId = @CustomerId

        -- Restore old stock before deleting details
        UPDATE p SET p.AvailableQuantity += od.OrderQuantity
        FROM Product p
        JOIN OrderDetails od ON p.ProductId = od.ProductId
        WHERE od.OrderId = @OrderId

        DELETE FROM OrderDetails WHERE OrderId = @OrderId
    END

    -- ── CREATE MODE ──────────────────────────────────────────────────────────
    ELSE
    BEGIN
        SELECT @CustomerId = CustomerId FROM Customer WHERE ContactNumber = @ContactNumber

        IF @CustomerId IS NULL
        BEGIN
            INSERT INTO Customer (CustomerName, ContactNumber, ContactAddress, CreatedDate)
            VALUES (@CustomerName, @ContactNumber, @ContactAddress, GETDATE())
            SET @CustomerId = SCOPE_IDENTITY()
        END
        ELSE
        BEGIN
            UPDATE Customer SET
                CustomerName   = @CustomerName,
                ContactAddress = @ContactAddress
            WHERE CustomerId = @CustomerId
        END

        INSERT INTO Orders (CustomerId, OrderDate, TotalAmount)
        VALUES (@CustomerId, GETDATE(), 0)
        SET @OrderId = SCOPE_IDENTITY()
    END

  
    INSERT INTO OrderDetails (OrderId, ProductCategoryId, ProductId, OrderQuantity, OrderUnit, UnitPrice, Amount)
    SELECT
        @OrderId,
        p.ProductCategoryId,          -- ← FIX: was missing
        p.ProductId,
        items.Quantity,
        'Pcs',
        p.UnitPrice,
        p.UnitPrice * items.Quantity
    FROM OPENJSON(@OrderItemsJson)
    WITH (ProductId INT '$.ProductId', Quantity INT '$.Quantity') AS items
    JOIN Product p ON p.ProductId = items.ProductId

    -- Deduct stock
    UPDATE p SET p.AvailableQuantity -= items.Quantity
    FROM Product p
    JOIN OPENJSON(@OrderItemsJson)
    WITH (ProductId INT '$.ProductId', Quantity INT '$.Quantity') AS items
    ON p.ProductId = items.ProductId

    -- Recalculate order total
    UPDATE Orders
    SET TotalAmount = (SELECT SUM(Amount) FROM OrderDetails WHERE OrderId = @OrderId)
    WHERE OrderId = @OrderId

    -- Return result to EF Core SqlQueryRaw
    SELECT
        @OrderId    AS OrderId,
        @CustomerId AS CustomerId,
        (SELECT TotalAmount FROM Orders WHERE OrderId = @OrderId) AS TotalAmount
END
