-- ============================================================
-- Người thực hiện: Hoàng Văn Được – MSSV 2410900027
-- Công việc: W5-S1 – bảng đo p95 ba tác vụ và script sinh 100.000 dòng biến động (tuần 5, nhánh feature/duoc-hieu-nang)
-- Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
-- ============================================================

/* Sinh 100.000 dòng biến động để đo hiệu năng. Chạy trên CSDL thử, không chạy trên bản demo. */
USE WarehouseManagerDT12;
GO

SET NOCOUNT ON;
DECLARE @i INT = 1;
DECLARE @item INT;
DECLARE @qty DECIMAL(18,3);
DECLARE @balance DECIMAL(18,3);

WHILE @i <= 100000
BEGIN
    SET @item = 1 + (@i % 5000);
    SET @qty = 1 + (@i % 7);
    SET @balance = 10 + (@i % 200);

    INSERT INTO dbo.StockMovements
        (WarehouseId, ItemId, MovementType, DocumentType, DocumentId, DocumentCode,
         Quantity, BalanceAfter, UserId, OccurredAt)
    VALUES
        (1 + (@i % 2), @item,
         CASE WHEN @i % 3 = 0 THEN 2 ELSE 1 END,
         CASE WHEN @i % 3 = 0 THEN 2 ELSE 1 END,
         100000 + @i, CONCAT(N'PERF-', @i),
         @qty, @balance, 1 + (@i % 3),
         DATEADD(MINUTE, -@i, SYSUTCDATETIME()));

    SET @i += 1;
END
GO

/* Kiểm tra số dòng và kích thước bảng. */
SELECT COUNT(*) AS SoDong FROM dbo.StockMovements;
EXEC sp_spaceused 'dbo.StockMovements';
GO
