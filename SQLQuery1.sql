-- Step 1: Find the internal ID of EuroTrans in your database
DECLARE @ClientId INT;
SELECT @ClientId = Id FROM Clients WHERE Name LIKE '%EuroTrans%';

-- Step 2: If the client is found, inject an active contract for them
IF @ClientId IS NOT NULL
BEGIN
    INSERT INTO Contracts (ClientId, ServiceLevel, Status, StartDate, EndDate, DocumentPath)
    VALUES (
        @ClientId, 
        'Premium SLA', 
        'Active', 
        GETDATE(), 
        DATEADD(year, 1, GETDATE()), 
        '/documents/signed/eurotrans_sla_2026.pdf'
    );
    
    PRINT 'Success! Operational contract injected for EuroTrans.';
END
ELSE
BEGIN
    PRINT 'Error: Could not find a client named EuroTrans in the database.';
END