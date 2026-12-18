-- ============================================================
-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022
-- Công việc: W7-03/W8-01/W8-02/W8-03 – kịch bản demo, README cài đặt và API, gói bàn giao (tuần 8, nhánh feature/tuan-ban-giao)
-- Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
-- ============================================================

-- Dữ liệu mẫu cho WarehouseManager DT12. Chạy sau scripts/01_tao_csdl.sql.
USE WarehouseManagerDT12;
GO

SET IDENTITY_INSERT dbo.Partners ON;
INSERT INTO dbo.Partners (Id, Name, Phone, Address, Kind) VALUES
 (1, N'Công ty Văn phòng phẩm Hồng Hà', N'024 3825 1234', N'Hà Nội', 1),
 (2, N'Công ty Thiết bị Minh Phát', N'028 3822 5678', N'TP. Hồ Chí Minh', 1),
 (3, N'Phòng Hành chính', N'024 3855 0000', N'Tòa A', 2);
SET IDENTITY_INSERT dbo.Partners OFF;
GO

SET IDENTITY_INSERT dbo.Receipts ON;
INSERT INTO dbo.Receipts (Id, Code, ReceiptDate, WarehouseId, PartnerId, Status, Note, CreatedBy, ConfirmedBy, ConfirmedAt)
VALUES (1, N'PN-DEMO-001', CAST(GETDATE() AS DATE), 1, 1, 2, N'Nhập đầu kỳ', 1, 2, GETUTCDATE());
SET IDENTITY_INSERT dbo.Receipts OFF;
GO

INSERT INTO dbo.ReceiptLines (ReceiptId, ItemId, Quantity, UnitPrice) VALUES
 (1, 1, 200, 65000),
 (1, 2, 500, 4000),
 (1, 4, 300, 12000);
GO

INSERT INTO dbo.Inventories (WarehouseId, ItemId, Quantity) VALUES
 (1, 1, 200),
 (1, 2, 500),
 (1, 4, 300);
GO

INSERT INTO dbo.StockMovements
 (WarehouseId, ItemId, MovementType, DocumentType, DocumentId, DocumentCode, Quantity, BalanceAfter, UserId, OccurredAt)
VALUES
 (1, 1, 1, 1, 1, N'PN-DEMO-001', 200, 200, 1, GETUTCDATE()),
 (1, 2, 1, 1, 1, N'PN-DEMO-001', 500, 500, 1, GETUTCDATE()),
 (1, 4, 1, 1, 1, N'PN-DEMO-001', 300, 300, 1, GETUTCDATE());
GO
