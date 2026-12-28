/*
   Creates the empty SQL Server databases used by Doccure's EF Core services.
   Tables are created by each service's checked-in EF Core migrations at startup.
   Safe to run repeatedly: existing databases are left untouched.
*/

IF DB_ID(N'DoccureAppointmentDb') IS NULL
    CREATE DATABASE [DoccureAppointmentDb];
GO

IF DB_ID(N'DoccureIdentityDb') IS NULL
    CREATE DATABASE [DoccureIdentityDb];
GO

IF DB_ID(N'DoccureMarketDb') IS NULL
    CREATE DATABASE [DoccureMarketDb];
GO

IF DB_ID(N'DoccureOrderDb') IS NULL
    CREATE DATABASE [DoccureOrderDb];
GO

IF DB_ID(N'DoccurePatientDb') IS NULL
    CREATE DATABASE [DoccurePatientDb];
GO

IF DB_ID(N'PharmacyDb') IS NULL
    CREATE DATABASE [PharmacyDb];
GO

IF DB_ID(N'DoccurePrescriptionDb') IS NULL
    CREATE DATABASE [DoccurePrescriptionDb];
GO

IF DB_ID(N'DoccureQueueDb') IS NULL
    CREATE DATABASE [DoccureQueueDb];
GO

IF DB_ID(N'DoccureSearchDb') IS NULL
    CREATE DATABASE [DoccureSearchDb];
GO
