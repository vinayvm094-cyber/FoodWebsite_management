-- ===== COMPLETE REBRANDING SCRIPT =====
-- Change from "FoodWebsite" to "Namma Veedu RGCET"
-- Run this script to update all database references

USE master;
GO

-- 1. Create new database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'NammaVeeduRGCET')
BEGIN
    -- If the old database exists, backup and rename
    IF EXISTS (SELECT name FROM sys.databases WHERE name = 'FoodWebsiteNew')
    BEGIN
        PRINT 'Backing up existing FoodWebsiteNew database...';
        BACKUP DATABASE FoodWebsiteNew 
        TO DISK = 'C:\Temp\FoodWebsiteNew_Backup.bak'
        WITH FORMAT, INIT;
        
        -- Rename the database
        ALTER DATABASE FoodWebsiteNew SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
        ALTER DATABASE FoodWebsiteNew MODIFY NAME = NammaVeeduRGCET;
        ALTER DATABASE NammaVeeduRGCET SET MULTI_USER;
        PRINT 'Database renamed from FoodWebsiteNew to NammaVeeduRGCET';
    END
    ELSE
    BEGIN
        -- Create new database
        CREATE DATABASE NammaVeeduRGCET;
        PRINT 'New database NammaVeeduRGCET created';
    END
END
GO

-- 2. Switch to the new database
USE NammaVeeduRGCET;
GO

-- 3. Update Site Settings
UPDATE SiteSettings 
SET SettingValue = 'Namma Veedu RGCET' 
WHERE SettingKey = 'SiteName';

UPDATE SiteSettings
SET SettingValue = 'Experience the best of South Indian flavors and mouth-watering fast food, made with traditional recipes, fresh ingredients, and home-style cooking — delivered straight to your doorstep'
WHERE SettingKey = 'SiteTagline';

-- 4. Add new branding settings
MERGE SiteSettings AS target
USING (VALUES 
    ('SiteName', 'Namma Veedu RGCET', 'Name of the website', 'General'),
    ('SiteTagline', 'Experience the best of South Indian flavors and mouth-watering fast food, made with traditional recipes, fresh ingredients, and home-style cooking — delivered straight to your doorstep', 'Website tagline', 'General'),
    ('SiteDescription', 'Experience the best of South Indian flavors and mouth-watering fast food, made with traditional recipes, fresh ingredients, and home-style cooking — delivered straight to your doorstep', 'Website description', 'General'),
    ('SiteKeywords', 'South Indian food, RGCET, traditional cuisine, home delivery, authentic recipes', 'SEO keywords', 'General'),
    ('BrandColor', '#FF6B35', 'Primary brand color', 'Branding'),
    ('SecondaryColor', '#2E8B57', 'Secondary brand color', 'Branding'),
    ('LogoText', 'Namma Veedu', 'Logo text', 'Branding'),
    ('SubLogoText', 'RGCET', 'Sub logo text', 'Branding'),
    ('ContactEmail', 'admin@nammaveedu.rgcet.edu.in', 'Contact email address', 'Contact'),
    ('ContactPhone', '+91-9876543210', 'Contact phone number', 'Contact'),
    ('ContactAddress', 'Rajiv Gandhi College of Engineering and Technology, Puducherry', 'Contact address', 'Contact')
) AS source (SettingKey, SettingValue, SettingDescription, SettingCategory)
ON target.SettingKey = source.SettingKey
WHEN MATCHED THEN
    UPDATE SET 
        SettingValue = source.SettingValue,
        SettingDescription = source.SettingDescription,
        SettingCategory = source.SettingCategory,
        IsActive = 1
WHEN NOT MATCHED THEN
    INSERT (SettingKey, SettingValue, SettingDescription, SettingCategory, IsActive)
    VALUES (source.SettingKey, source.SettingValue, source.SettingDescription, source.SettingCategory, 1);

-- 5. Update admin user email
UPDATE Users 
SET Email = 'admin@nammaveedu.rgcet.edu.in',
    Address = 'Admin Office, Rajiv Gandhi College of Engineering and Technology'
WHERE Role = 'Admin' AND Email LIKE '%foodwebsite%';

-- 6. Add South Indian food categories if they don't exist
MERGE Categories AS target
USING (VALUES 
    ('South Indian Breakfast', 'Traditional breakfast items like dosa, idli, vada', 1, 1),
    ('Rice Varieties', 'Different types of rice preparations', 2, 1),
    ('Curries & Gravies', 'Traditional South Indian curries and gravies', 3, 1),
    ('Snacks & Tiffin', 'Evening snacks and tiffin items', 4, 1),
    ('Traditional Sweets', 'Traditional South Indian sweets and desserts', 5, 1)
) AS source (CategoryName, Description, DisplayOrder, IsActive)
ON target.CategoryName = source.CategoryName
WHEN NOT MATCHED THEN
    INSERT (CategoryName, CategoryDescription, DisplayOrder, IsActive, CreatedDate)
    VALUES (source.CategoryName, source.Description, source.DisplayOrder, source.IsActive, GETDATE());

-- 7. Update existing food items to reflect South Indian cuisine
UPDATE FoodItems 
SET Description = 'Traditional South Indian ' + Description 
WHERE Description NOT LIKE '%South Indian%' 
  AND CategoryId IN (
      SELECT CategoryId FROM Categories 
      WHERE CategoryName IN ('Main Course', 'Appetizers', 'Rice Varieties')
  );

-- 8. Add sample South Indian food items
INSERT INTO FoodItems (FoodName, Description, Price, CategoryId, ImageUrl, IsAvailable, IsVegetarian, IsSpicy, StockQuantity, DiscountPercentage, CreatedDate)
SELECT 
    FoodName, Description, Price, 
    (SELECT CategoryId FROM Categories WHERE CategoryName = 'South Indian Breakfast' LIMIT 1),
    ImageUrl, IsAvailable, IsVegetarian, IsSpicy, StockQuantity, DiscountPercentage, GETDATE()
FROM (VALUES 
    ('Masala Dosa', 'Crispy rice crepe filled with spiced potato curry', 80.00, '/Images/FoodItems/masala-dosa.jpg', 1, 1, 0, 50, 0.00),
    ('Idli Sambar', 'Steamed rice cakes served with lentil curry and coconut chutney', 60.00, '/Images/FoodItems/idli-sambar.jpg', 1, 1, 0, 50, 0.00),
    ('Medu Vada', 'Crispy lentil donuts served with sambar and chutney', 70.00, '/Images/FoodItems/medu-vada.jpg', 1, 1, 1, 50, 0.00),
    ('Rava Upma', 'Semolina cooked with vegetables and South Indian spices', 50.00, '/Images/FoodItems/rava-upma.jpg', 1, 1, 0, 50, 0.00),
    ('Curd Rice', 'Comfort food - rice mixed with yogurt and tempered with spices', 45.00, '/Images/FoodItems/curd-rice.jpg', 1, 1, 0, 50, 0.00)
) AS NewItems(FoodName, Description, Price, ImageUrl, IsAvailable, IsVegetarian, IsSpicy, StockQuantity, DiscountPercentage)
WHERE NOT EXISTS (
    SELECT 1 FROM FoodItems WHERE FoodName = NewItems.FoodName
);

-- 9. Verify all changes
SELECT 'Site Settings Updated' as Status, COUNT(*) as Count 
FROM SiteSettings 
WHERE SettingValue LIKE '%Namma Veedu%' OR SettingValue LIKE '%RGCET%'
UNION ALL
SELECT 'Admin Users Updated', COUNT(*) 
FROM Users 
WHERE Role = 'Admin' AND Email LIKE '%nammaveedu%'
UNION ALL
SELECT 'South Indian Categories', COUNT(*) 
FROM Categories 
WHERE CategoryName LIKE '%South Indian%' OR CategoryName LIKE '%Rice%' OR CategoryName LIKE '%Traditional%'
UNION ALL
SELECT 'South Indian Food Items', COUNT(*) 
FROM FoodItems 
WHERE FoodName IN ('Masala Dosa', 'Idli Sambar', 'Medu Vada', 'Rava Upma', 'Curd Rice');

PRINT '=== REBRANDING COMPLETE ===';
PRINT 'Website successfully rebranded to "Namma Veedu RGCET"';
PRINT 'Database: NammaVeeduRGCET';
PRINT 'Theme: Traditional South Indian Cuisine';
PRINT 'Target: RGCET Community';
