
# 数据库
```

use master;
GO

CREATE DATABASE SjcEBookingDb
ON PRIMARY (
NAME='SjcEBookingDb.MDF',
FILENAME='D:\\Program Files\\Microsoft SQL Server\\MSSQL16.MSSQLSERVER\\MSSQL\\DATA\\SjcEBookingDb.MDF',
SIZE=16MB,
FILEGROWTH=8MB,
MAXSIZE=UNLIMITED
)
LOG ON (
NAME='SjcEBookingDb_log.LDF',
FILENAME='D:\\Program Files\\Microsoft SQL Server\\MSSQL16.MSSQLSERVER\\MSSQL\\DATA\\SjcEBookingDb_log.LDF',
SIZE=16MB,
FILEGROWTH=8MB,
MAXSIZE=UNLIMITED
)

SELECT t.name
FROM sys.databases t;

-- drop
use master;
go

ALTER DATABASE SjcEBookingDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE SjcEBookingDb;
GO

```