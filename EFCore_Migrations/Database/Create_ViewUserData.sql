CREATE VIEW ViewUserData AS 
SELECT 
    UserName, 
    Role,
    Email,
    IsActive,
    CreatedAt
FROM Users
ORDER BY CreatedAt DESC;
