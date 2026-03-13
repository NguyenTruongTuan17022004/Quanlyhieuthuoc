USE QLHieuThuoc;
GO

-- Insert Suppliers
INSERT INTO Suppliers (Name, Phone, Address) VALUES 
(N'Dược Hậu Giang', '02923891433', N'Cần Thơ'),
(N'Traphaco', '18006612', N'Hà Nội'),
(N'Sanofi Việt Nam', '02838298526', N'TP.HCM');

-- Insert Categories
INSERT INTO Categories (Name) VALUES 
(N'Giảm đau, hạ sốt'),
(N'Kháng sinh'),
(N'Vitamin & Khoáng chất'),
(N'Tiêu hóa'),
(N'Tim mạch');

-- Insert Medicines (20 items)
INSERT INTO Medicines (Name, CategoryId, Price, StockQuantity, ExpiryDate, SupplierId) VALUES 
(N'Paracetamol 500mg', 1, 500, 1000, '2027-12-31', 1),
(N'Panadol Extra', 1, 1500, 500, '2026-06-30', 2),
(N'Amoxicillin 500mg', 2, 2000, 200, '2026-12-31', 1),
(N'Augmentin 625mg', 2, 15000, 100, '2025-10-20', 3),
(N'Berberin 10mg', 4, 500, 2000, '2028-01-01', 2),
(N'Smecta', 4, 3500, 300, '2027-05-15', 3),
(N'Vitamin C 500mg', 3, 1000, 800, '2026-08-08', 1),
(N'Vitamin 3B', 3, 2000, 600, '2026-09-09', 2),
(N'Amlodipin 5mg', 5, 1200, 400, '2027-03-20', 1),
(N'Losartan 50mg', 5, 2500, 300, '2027-04-15', 3),
(N'Efferalgan 500mg', 1, 5500, 400, '2026-11-20', 3),
(N'Cephalexin 500mg', 2, 1800, 250, '2026-02-28', 1),
(N'Oresol Cam', 4, 2000, 1000, '2028-12-31', 2),
(N'Men vi sinh Enterogermina', 4, 8000, 150, '2025-12-12', 3),
(N'Canxi Corbiere', 3, 4000, 300, '2026-10-10', 3),
(N'Dầu cá Omega 3', 3, 3000, 200, '2027-07-07', 2),
(N'Aspirin 81mg', 5, 800, 500, '2026-05-05', 1),
(N'Clorpheniramin 4mg', 1, 200, 1000, '2028-06-06', 1),
(N'Siro ho Prospan', 3, 75000, 50, '2026-01-01', 2),
(N'Miếng dán hạ sốt Aikido', 1, 12000, 100, '2029-01-01', 1);

GO
